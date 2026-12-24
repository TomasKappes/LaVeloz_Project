using LaVeloz.Application.Reportes;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class ReportesTests : IntegrationTestBase
{
    private readonly ReporteService _reportes;

    public ReportesTests(PostgresTestFixture fixture) : base(fixture)
    {
        _reportes = new ReporteService(new ReporteRepository(fixture.Factory));
    }

    [Fact]
    public async Task Reporte_de_ingresos_totaliza_por_medio_y_permite_filtrar()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
        var caja = await Fixture.CrearCajaAsync(1000m, fecha);
        await AgregarMovimientoAsync(caja.Id, usuario.Id, fecha, "Venta 1", TipoMovimientoCaja.Ingreso,
            OrigenMovimientoCaja.VentaMostrador, MedioPago.Efectivo, 1000m);
        await AgregarMovimientoAsync(caja.Id, usuario.Id, fecha.AddMinutes(5), "Cobro OT", TipoMovimientoCaja.Ingreso,
            OrigenMovimientoCaja.CobroTaller, MedioPago.Tarjeta, 500m);
        await AgregarMovimientoAsync(caja.Id, usuario.Id, fecha.AddMinutes(10), "Gasto", TipoMovimientoCaja.Egreso,
            OrigenMovimientoCaja.Gasto, MedioPago.Efectivo, 200m);

        var dia = new DateOnly(2026, 12, 10);
        var todos = await _reportes.ObtenerIngresosAsync(dia, dia);
        Assert.Equal(1500m, todos.Total);
        Assert.Equal(1000m, todos.TotalEfectivo);
        Assert.Equal(500m, todos.TotalTarjeta);
        Assert.Equal(0m, todos.TotalTransferencia);
        Assert.Equal(2, todos.Filas.Count);

        var soloTarjeta = await _reportes.ObtenerIngresosAsync(dia, dia, MedioPago.Tarjeta);
        Assert.Equal(500m, soloTarjeta.Total);
        Assert.Single(soloTarjeta.Filas);
    }

    [Fact]
    public async Task Reporte_de_egresos_totaliza_y_agrupa_por_origen()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
        var caja = await Fixture.CrearCajaAsync(0m, fecha);
        await AgregarMovimientoAsync(caja.Id, usuario.Id, fecha, "Flete", TipoMovimientoCaja.Egreso,
            OrigenMovimientoCaja.Gasto, MedioPago.Efectivo, 200m);
        await AgregarMovimientoAsync(caja.Id, usuario.Id, fecha.AddMinutes(1), "Compra", TipoMovimientoCaja.Egreso,
            OrigenMovimientoCaja.Gasto, MedioPago.Transferencia, 100m);
        await AgregarMovimientoAsync(caja.Id, usuario.Id, fecha.AddMinutes(2), "Retiro", TipoMovimientoCaja.Egreso,
            OrigenMovimientoCaja.Retiro, MedioPago.Efectivo, 150m);

        var dia = new DateOnly(2026, 12, 10);
        var reporte = await _reportes.ObtenerEgresosAsync(dia, dia);

        Assert.Equal(450m, reporte.Total);
        Assert.Equal(2, reporte.SubtotalesPorOrigen.Count);
        Assert.Equal(300m, reporte.SubtotalesPorOrigen.Single(s => s.OrigenTipo == OrigenMovimientoCaja.Gasto).Total);
        Assert.Equal(150m, reporte.SubtotalesPorOrigen.Single(s => s.OrigenTipo == OrigenMovimientoCaja.Retiro).Total);
    }

    [Fact]
    public async Task Ingreso_de_las_22_hora_argentina_pertenece_al_dia_local_aunque_en_utc_sea_el_dia_siguiente()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 23, 1, 0, 0, DateTimeKind.Utc);
        var caja = await Fixture.CrearCajaAsync(0m, fecha);
        await AgregarMovimientoAsync(caja.Id, usuario.Id, fecha, "Venta nocturna", TipoMovimientoCaja.Ingreso,
            OrigenMovimientoCaja.VentaMostrador, MedioPago.Efectivo, 700m);

        var dia22 = await _reportes.ObtenerIngresosAsync(new DateOnly(2026, 12, 22), new DateOnly(2026, 12, 22));
        var dia23 = await _reportes.ObtenerIngresosAsync(new DateOnly(2026, 12, 23), new DateOnly(2026, 12, 23));

        Assert.Equal(700m, dia22.Total);
        Assert.Equal(0m, dia23.Total);
    }

    [Fact]
    public async Task Reportes_por_sector_y_rotacion_integran_ventas_y_ordenes_entregadas()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var fecha = new DateTime(2026, 12, 15, 15, 0, 0, DateTimeKind.Utc);
        var dia = DateOnly.FromDateTime(fecha);
        var cliente = await Fixture.CrearClienteAsync();
        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);
        var productoVenta = await Fixture.CrearProductoAsync("PV-1", precioCosto: 400m, precioVenta: 1000m, stockActual: 10);
        var productoOt = await Fixture.CrearProductoAsync("PT-1", precioCosto: 100m, precioVenta: 500m, stockActual: 5);
        await Fixture.CrearProductoAsync("PS-1", precioCosto: 300m, precioVenta: 900m, stockActual: 2);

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
                PrecioUnitario = 1000m
            };
            itemVenta.RecalcularSubtotal();
            venta.Items.Add(itemVenta);
            venta.RecalcularTotales();
            db.Ventas.Add(venta);

            var orden = new OrdenTrabajo
            {
                Codigo = "OT-9001",
                ClienteId = cliente.Id,
                RodadoId = rodado.Id,
                FallaDeclarada = "Service",
                RequierePresupuesto = false,
                FechaIngreso = fecha.AddDays(-1),
                FechaEntregaEstimada = fecha
            };
            orden.IniciarReparacionSinPresupuesto();
            orden.Repuestos.Add(new OrdenTrabajoRepuesto
            {
                ProductoId = productoOt.Id,
                Cantidad = 2,
                PrecioUnitario = 500m
            });
            var presupuesto = new Presupuesto { Version = 1 };
            var manoObra = new PresupuestoItem
            {
                Tipo = TipoItemPresupuesto.ManoObra,
                Descripcion = "Mano de obra",
                Cantidad = 1,
                PrecioUnitario = 2000m
            };
            manoObra.RecalcularSubtotal();
            presupuesto.Items.Add(manoObra);
            presupuesto.RecalcularTotales();
            orden.Presupuestos.Add(presupuesto);
            orden.Finalizar(fecha);
            orden.Entregar(fecha);
            db.OrdenesTrabajo.Add(orden);

            await db.SaveChangesAsync();
        }

        var sector = await _reportes.ObtenerPorSectorAsync(dia, dia);
        Assert.Equal(2000m, sector.ManoObraTaller);
        Assert.Equal(1000m, sector.RepuestosTaller);
        Assert.Equal(3000m, sector.VentasMostrador);
        Assert.Equal(6000m, sector.Total);
        Assert.Equal(33.3m, sector.PorcentajeManoObra);
        Assert.Equal(16.7m, sector.PorcentajeRepuestos);
        Assert.Equal(50m, sector.PorcentajeMostrador);

        var rotacion = await _reportes.ObtenerRotacionAsync(dia, dia);
        Assert.Equal(2, rotacion.Ranking.Count);
        Assert.Equal(3, rotacion.Ranking[0].Unidades);
        Assert.Equal("PV-1", rotacion.Ranking[0].Codigo);
        Assert.Equal("PT-1", rotacion.Ranking[1].Codigo);
        Assert.Equal(2, rotacion.Ranking[1].Unidades);
        var sinMovimiento = Assert.Single(rotacion.SinMovimiento);
        Assert.Equal("PS-1", sinMovimiento.Codigo);
        Assert.Equal(600m, sinMovimiento.CapitalInmovilizado);
    }

    private async Task AgregarMovimientoAsync(
        int cajaId,
        int usuarioId,
        DateTime fecha,
        string concepto,
        TipoMovimientoCaja tipo,
        OrigenMovimientoCaja origen,
        MedioPago medio,
        decimal importe)
    {
        await using var db = Fixture.Factory.CreateDbContext();
        db.MovimientosCaja.Add(new MovimientoCaja
        {
            CajaId = cajaId,
            UsuarioId = usuarioId,
            FechaHora = fecha,
            Concepto = concepto,
            Tipo = tipo,
            OrigenTipo = origen,
            MedioPago = medio,
            Importe = importe
        });
        await db.SaveChangesAsync();
    }
}
