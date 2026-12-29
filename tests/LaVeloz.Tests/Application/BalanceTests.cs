using LaVeloz.Application.Reportes;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class BalanceTests : IntegrationTestBase
{
    private readonly BalanceService _balance;

    public BalanceTests(PostgresTestFixture fixture) : base(fixture)
    {
        _balance = new BalanceService(new BalanceRepository(fixture.Factory));
    }

    [Fact]
    public async Task Balance_integra_ventas_y_ots_entregadas_con_costo_historico()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 15, 15, 0, 0, DateTimeKind.Utc);
        var dia = new DateOnly(2026, 12, 15);
        var cliente = await Fixture.CrearClienteAsync();
        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);
        var productoVenta = await Fixture.CrearProductoAsync("PV-1", precioCosto: 400m, precioVenta: 1000m, stockActual: 10);
        var productoOt = await Fixture.CrearProductoAsync("PT-1", precioCosto: 100m, precioVenta: 500m, stockActual: 5);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var venta = new Venta
            {
                Codigo = "V-9001",
                VendedorId = usuario.Id,
                MedioPago = MedioPago.Efectivo,
                Fecha = fecha
            };
            var itemVenta = new VentaItem
            {
                ProductoId = productoVenta.Id,
                Cantidad = 3,
                PrecioUnitario = 1000m,
                PrecioCostoUnitario = 400m
            };
            itemVenta.RecalcularSubtotal();
            venta.Items.Add(itemVenta);
            venta.RecalcularTotales();
            db.Ventas.Add(venta);

            var orden = CrearOrdenEntregada(cliente.Id, rodado.Id, usuario.Id, fecha, productoOt.Id, 2, 100m, 2000m);
            db.OrdenesTrabajo.Add(orden);

            await db.SaveChangesAsync();
        }

        var reporte = await _balance.ObtenerBalanceAsync(dia, dia);

        Assert.Equal(3000m, reporte.IngresosMostrador);
        Assert.Equal(1000m, reporte.IngresosTallerRepuestos);
        Assert.Equal(2000m, reporte.IngresosTallerManoObra);
        Assert.Equal(6000m, reporte.IngresosOperativos);
        Assert.Equal(1200m, reporte.CostoRepuestosMostrador);
        Assert.Equal(200m, reporte.CostoRepuestosTaller);
        Assert.Equal(1400m, reporte.CostoRepuestos);
        Assert.Equal(4600m, reporte.GananciaBruta);
        Assert.Equal(76.7m, reporte.MargenBrutoPorcentaje);
        Assert.Equal(2, reporte.DetalleCostos.Count);
        Assert.Contains(reporte.DetalleCostos, fila =>
            fila.Codigo == "PV-1" &&
            fila.Origen == OrigenCostoRepuesto.Mostrador &&
            fila.Cantidad == 3 &&
            fila.CostoUnitario == 400m &&
            fila.CostoTotal == 1200m);

        var efectivo = Assert.Single(reporte.IngresosPorMedioPago, fila => fila.MedioPago == MedioPago.Efectivo);
        Assert.Equal(3000m, efectivo.Importe);
        Assert.Equal(50m, efectivo.Porcentaje);
        // La OT del test no tiene movimiento de cobro asociado.
        var sinEspecificar = Assert.Single(reporte.IngresosPorMedioPago, fila => fila.MedioPago is null);
        Assert.Equal(3000m, sinEspecificar.Importe);
        Assert.Equal("Sin especificar", sinEspecificar.Etiqueta);
    }

    [Fact]
    public async Task Balance_desglosa_ingresos_por_medio_de_pago()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 18, 15, 0, 0, DateTimeKind.Utc);
        var dia = new DateOnly(2026, 12, 18);
        var cliente = await Fixture.CrearClienteAsync();
        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);
        var caja = await Fixture.CrearCajaAsync(0m, fecha);
        var producto = await Fixture.CrearProductoAsync("PM-1", precioCosto: 100m, precioVenta: 500m, stockActual: 20);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var ventaEfectivo = new Venta
            {
                Codigo = "V-9101",
                VendedorId = usuario.Id,
                MedioPago = MedioPago.Efectivo,
                Fecha = fecha
            };
            var itemEfectivo = new VentaItem
            {
                ProductoId = producto.Id,
                Cantidad = 2,
                PrecioUnitario = 500m,
                PrecioCostoUnitario = 100m
            };
            itemEfectivo.RecalcularSubtotal();
            ventaEfectivo.Items.Add(itemEfectivo);
            ventaEfectivo.RecalcularTotales();

            var ventaTarjeta = new Venta
            {
                Codigo = "V-9102",
                VendedorId = usuario.Id,
                MedioPago = MedioPago.Tarjeta,
                Fecha = fecha
            };
            var itemTarjeta = new VentaItem
            {
                ProductoId = producto.Id,
                Cantidad = 1,
                PrecioUnitario = 500m,
                PrecioCostoUnitario = 100m
            };
            itemTarjeta.RecalcularSubtotal();
            ventaTarjeta.Items.Add(itemTarjeta);
            ventaTarjeta.RecalcularTotales();

            db.Ventas.AddRange(ventaEfectivo, ventaTarjeta);

            var orden = CrearOrdenEntregada(cliente.Id, rodado.Id, usuario.Id, fecha, producto.Id, 1, 100m, 2000m);
            db.OrdenesTrabajo.Add(orden);
            db.MovimientosCaja.Add(new MovimientoCaja
            {
                CajaId = caja.Id,
                UsuarioId = usuario.Id,
                FechaHora = fecha,
                Concepto = "Cobro OT-9001",
                OrigenReferencia = "OT-9001",
                MedioPago = MedioPago.Transferencia,
                Tipo = TipoMovimientoCaja.Ingreso,
                OrigenTipo = OrigenMovimientoCaja.CobroTaller,
                Importe = 2500m
            });

            await db.SaveChangesAsync();
        }

        var reporte = await _balance.ObtenerBalanceAsync(dia, dia);

        Assert.Equal(4000m, reporte.IngresosOperativos);
        Assert.Equal(3, reporte.IngresosPorMedioPago.Count);
        var efectivo = Assert.Single(reporte.IngresosPorMedioPago, fila => fila.MedioPago == MedioPago.Efectivo);
        Assert.Equal(1000m, efectivo.Importe);
        Assert.Equal(25m, efectivo.Porcentaje);
        var tarjeta = Assert.Single(reporte.IngresosPorMedioPago, fila => fila.MedioPago == MedioPago.Tarjeta);
        Assert.Equal(500m, tarjeta.Importe);
        Assert.Equal(12.5m, tarjeta.Porcentaje);
        var transferencia = Assert.Single(reporte.IngresosPorMedioPago, fila => fila.MedioPago == MedioPago.Transferencia);
        Assert.Equal(2500m, transferencia.Importe);
        Assert.Equal(62.5m, transferencia.Porcentaje);
        Assert.Equal(100m, reporte.IngresosPorMedioPago.Sum(fila => fila.Porcentaje));
    }

    [Fact]
    public async Task Retiro_no_reduce_ganancia_y_gastos_otro_si_son_egresos_operativos()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
        var dia = new DateOnly(2026, 12, 10);
        var caja = await Fixture.CrearCajaAsync(0m, fecha);
        var producto = await Fixture.CrearProductoAsync("PV-1", precioCosto: 300m, precioVenta: 1000m, stockActual: 10);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var venta = new Venta
            {
                Codigo = "V-9002",
                VendedorId = usuario.Id,
                MedioPago = MedioPago.Efectivo,
                Fecha = fecha
            };
            var item = new VentaItem
            {
                ProductoId = producto.Id,
                Cantidad = 2,
                PrecioUnitario = 1000m,
                PrecioCostoUnitario = 300m
            };
            item.RecalcularSubtotal();
            venta.Items.Add(item);
            venta.RecalcularTotales();
            db.Ventas.Add(venta);

            db.MovimientosCaja.AddRange(
                new MovimientoCaja
                {
                    CajaId = caja.Id,
                    UsuarioId = usuario.Id,
                    FechaHora = fecha,
                    Concepto = "Flete",
                    Tipo = TipoMovimientoCaja.Egreso,
                    OrigenTipo = OrigenMovimientoCaja.Gasto,
                    MedioPago = MedioPago.Efectivo,
                    Importe = 200m
                },
                new MovimientoCaja
                {
                    CajaId = caja.Id,
                    UsuarioId = usuario.Id,
                    FechaHora = fecha,
                    Concepto = "Devolucion flete",
                    Tipo = TipoMovimientoCaja.Egreso,
                    OrigenTipo = OrigenMovimientoCaja.Otro,
                    MedioPago = MedioPago.Efectivo,
                    Importe = 50m
                },
                new MovimientoCaja
                {
                    CajaId = caja.Id,
                    UsuarioId = usuario.Id,
                    FechaHora = fecha,
                    Concepto = "Retiro dueno",
                    Tipo = TipoMovimientoCaja.Egreso,
                    OrigenTipo = OrigenMovimientoCaja.Retiro,
                    MedioPago = MedioPago.Efectivo,
                    Importe = 500m
                });

            await db.SaveChangesAsync();
        }

        var reporte = await _balance.ObtenerBalanceAsync(dia, dia);

        Assert.Equal(2000m, reporte.IngresosOperativos);
        Assert.Equal(600m, reporte.CostoRepuestos);
        Assert.Equal(1400m, reporte.GananciaBruta);
        Assert.Equal(250m, reporte.EgresosOperativos);
        Assert.Equal(1150m, reporte.GananciaNetaOperativa);
        Assert.Equal(500m, reporte.Retiros);
    }

    [Fact]
    public async Task Balance_respeta_periodo_local()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        // 22:00 hora argentina del 22/12 = 01:00 UTC del 23/12.
        var fecha = new DateTime(2026, 12, 23, 1, 0, 0, DateTimeKind.Utc);
        var producto = await Fixture.CrearProductoAsync("PZ-1", precioCosto: 0m, precioVenta: 500m, stockActual: 5);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var venta = new Venta
            {
                Codigo = "V-9003",
                VendedorId = usuario.Id,
                MedioPago = MedioPago.Efectivo,
                Fecha = fecha
            };
            var item = new VentaItem
            {
                ProductoId = producto.Id,
                Cantidad = 1,
                PrecioUnitario = 500m,
                PrecioCostoUnitario = 0m
            };
            item.RecalcularSubtotal();
            venta.Items.Add(item);
            venta.RecalcularTotales();
            db.Ventas.Add(venta);
            await db.SaveChangesAsync();
        }

        var dia22 = await _balance.ObtenerBalanceAsync(new DateOnly(2026, 12, 22), new DateOnly(2026, 12, 22));
        var dia23 = await _balance.ObtenerBalanceAsync(new DateOnly(2026, 12, 23), new DateOnly(2026, 12, 23));

        Assert.Equal(500m, dia22.IngresosOperativos);
        Assert.Equal(0m, dia23.IngresosOperativos);
    }

    [Fact]
    public async Task Serie_agrupa_por_dia_semana_o_mes_segun_el_rango()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 15, 15, 0, 0, DateTimeKind.Utc);
        var producto = await Fixture.CrearProductoAsync("PZ-1", precioCosto: 100m, precioVenta: 500m, stockActual: 5);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var venta = new Venta
            {
                Codigo = "V-9004",
                VendedorId = usuario.Id,
                MedioPago = MedioPago.Efectivo,
                Fecha = fecha
            };
            var item = new VentaItem
            {
                ProductoId = producto.Id,
                Cantidad = 1,
                PrecioUnitario = 500m,
                PrecioCostoUnitario = 100m
            };
            item.RecalcularSubtotal();
            venta.Items.Add(item);
            venta.RecalcularTotales();
            db.Ventas.Add(venta);
            await db.SaveChangesAsync();
        }

        var mensual = await _balance.ObtenerBalanceAsync(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31));
        var semestral = await _balance.ObtenerBalanceAsync(new DateOnly(2026, 9, 1), new DateOnly(2026, 12, 31));
        var anual = await _balance.ObtenerBalanceAsync(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        Assert.Equal("Día", mensual.Agrupacion);
        Assert.Equal(31, mensual.Serie.Count);
        Assert.Equal(500m, mensual.Serie.Single(fila => fila.Mostrador > 0).Mostrador);

        Assert.Equal("Semana", semestral.Agrupacion);
        Assert.Equal("Mes", anual.Agrupacion);
        Assert.Equal(12, anual.Serie.Count);
        Assert.Equal(500m, anual.Serie.Single(fila => fila.Etiqueta == "12/2026").Mostrador);
    }

    private static OrdenTrabajo CrearOrdenEntregada(
        int clienteId,
        int rodadoId,
        int mecanicoId,
        DateTime fecha,
        int productoId,
        int cantidad,
        decimal precioCosto,
        decimal manoObra)
    {
        var orden = new OrdenTrabajo
        {
            Codigo = "OT-9001",
            ClienteId = clienteId,
            RodadoId = rodadoId,
            MecanicoId = mecanicoId,
            FallaDeclarada = "Service",
            RequierePresupuesto = false,
            FechaIngreso = fecha.AddDays(-1),
            FechaEntregaEstimada = fecha
        };
        orden.IniciarReparacionSinPresupuesto();
        orden.Repuestos.Add(new OrdenTrabajoRepuesto
        {
            ProductoId = productoId,
            Cantidad = cantidad,
            PrecioUnitario = 500m,
            PrecioCostoUnitario = precioCosto
        });
        var presupuesto = new Presupuesto { Version = 1 };
        var itemManoObra = new PresupuestoItem
        {
            Tipo = TipoItemPresupuesto.ManoObra,
            Descripcion = "Mano de obra",
            Cantidad = 1,
            PrecioUnitario = manoObra
        };
        itemManoObra.RecalcularSubtotal();
        presupuesto.Items.Add(itemManoObra);
        presupuesto.RecalcularTotales();
        orden.Presupuestos.Add(presupuesto);
        orden.Finalizar(fecha);
        orden.Entregar(fecha);
        return orden;
    }
}
