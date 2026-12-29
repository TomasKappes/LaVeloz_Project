using LaVeloz.Application.Caja;
using LaVeloz.Application.Common;
using LaVeloz.Application.Ventas;
using LaVeloz.Domain.Common;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class CajaYVentaTests : IntegrationTestBase
{
    private readonly CajaService _caja;
    private readonly VentaService _ventas;

    public CajaYVentaTests(PostgresTestFixture fixture) : base(fixture)
    {
        _caja = new CajaService(new CajaRepository(fixture.Factory));
        _ventas = new VentaService(new VentaRepository(fixture.Factory), new ClienteRepository(fixture.Factory));
    }

    [Fact]
    public async Task Caja_se_abre_registra_movimiento_se_cierra_y_se_reabre_una_sola_vez()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var apertura = await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 1000m });
        Assert.True(apertura.Exito);
        Assert.Equal(FechaNegocio.Hoy, apertura.Valor!.FechaOperativa);
        var cajaId = apertura.Valor!.Id;

        var movimiento = await _caja.RegistrarMovimientoAsync(usuario.Id, new RegistrarMovimientoCajaRequest
        {
            CajaId = cajaId,
            Tipo = TipoMovimientoCaja.Egreso,
            OrigenTipo = OrigenMovimientoCaja.Gasto,
            MedioPago = MedioPago.Efectivo,
            Concepto = "Pago flete",
            Importe = 200m
        });
        Assert.True(movimiento.Exito);
        Assert.Equal(800m, movimiento.Valor!.SaldoEsperado);
        Assert.Equal(800m, movimiento.Valor.EfectivoRegistrado);

        var cierre = await _caja.CerrarAsync(new CerrarCajaRequest
        {
            CajaId = cajaId,
            DeclaradoEfectivo = 800m
        });
        Assert.True(cierre.Exito);
        Assert.Equal(EstadoCaja.Cerrada, cierre.Valor!.Estado);

        var reapertura = await _caja.ReabrirAsync(usuario.Id, new ReabrirCajaRequest { CajaId = cajaId });
        Assert.True(reapertura.Exito);
        Assert.Equal(EstadoCaja.Abierta, reapertura.Valor!.Estado);
        Assert.NotNull(reapertura.Valor.FechaReapertura);

        Assert.True((await _caja.CerrarAsync(new CerrarCajaRequest { CajaId = cajaId })).Exito);
        var segundaReapertura = await _caja.ReabrirAsync(usuario.Id, new ReabrirCajaRequest { CajaId = cajaId });
        Assert.False(segundaReapertura.Exito);
        Assert.Contains("una vez", segundaReapertura.Error);
    }

    [Fact]
    public async Task No_se_puede_abrir_dos_cajas_ni_registrar_movimientos_en_caja_cerrada()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var primera = await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 500m });
        Assert.True(primera.Exito);

        var segunda = await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 500m });
        Assert.False(segunda.Exito);
        Assert.Contains("Ya hay una caja abierta", segunda.Error);

        await _caja.CerrarAsync(new CerrarCajaRequest { CajaId = primera.Valor!.Id });
        var movimiento = await _caja.RegistrarMovimientoAsync(usuario.Id, new RegistrarMovimientoCajaRequest
        {
            CajaId = primera.Valor.Id,
            Tipo = TipoMovimientoCaja.Ingreso,
            OrigenTipo = OrigenMovimientoCaja.Otro,
            MedioPago = MedioPago.Efectivo,
            Concepto = "Ingreso tardio",
            Importe = 100m
        });
        Assert.False(movimiento.Exito);
        Assert.Contains("cerrada", movimiento.Error);
    }

    [Fact]
    public async Task Movimientos_manuales_de_caja_solo_aceptan_origenes_compatibles()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var apertura = await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 500m });
        Assert.True(apertura.Exito);
        var cajaId = apertura.Valor!.Id;

        async Task<Result<CajaActualDto>> RegistrarAsync(TipoMovimientoCaja tipo, OrigenMovimientoCaja origen)
        {
            return await _caja.RegistrarMovimientoAsync(usuario.Id, new RegistrarMovimientoCajaRequest
            {
                CajaId = cajaId,
                Tipo = tipo,
                OrigenTipo = origen,
                MedioPago = MedioPago.Efectivo,
                Concepto = "Movimiento manual",
                Importe = 100m
            });
        }

        var ingresoVenta = await RegistrarAsync(TipoMovimientoCaja.Ingreso, OrigenMovimientoCaja.VentaMostrador);
        var ingresoTaller = await RegistrarAsync(TipoMovimientoCaja.Ingreso, OrigenMovimientoCaja.CobroTaller);
        var egresoVenta = await RegistrarAsync(TipoMovimientoCaja.Egreso, OrigenMovimientoCaja.VentaMostrador);

        Assert.False(ingresoVenta.Exito);
        Assert.False(ingresoTaller.Exito);
        Assert.False(egresoVenta.Exito);
        Assert.Contains("origen", ingresoVenta.Error!);
        Assert.Contains("origen", ingresoTaller.Error!);
        Assert.Contains("origen", egresoVenta.Error!);

        Assert.True((await RegistrarAsync(TipoMovimientoCaja.Ingreso, OrigenMovimientoCaja.Otro)).Exito);
        Assert.True((await RegistrarAsync(TipoMovimientoCaja.Egreso, OrigenMovimientoCaja.Gasto)).Exito);
        Assert.True((await RegistrarAsync(TipoMovimientoCaja.Egreso, OrigenMovimientoCaja.Retiro)).Exito);
    }

    [Fact]
    public async Task No_se_puede_abrir_otra_caja_el_mismo_dia_local_aunque_la_anterior_este_cerrada()
    {
        var primera = await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 500m });
        Assert.True(primera.Exito);
        Assert.True((await _caja.CerrarAsync(new CerrarCajaRequest { CajaId = primera.Valor!.Id })).Exito);

        var segunda = await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 500m });

        Assert.False(segunda.Exito);
        Assert.Contains("fecha de hoy", segunda.Error);
    }

    [Fact]
    public async Task La_base_de_datos_impide_dos_cajas_en_el_mismo_dia_y_dos_cajas_abiertas()
    {
        var fecha = new DateTime(2026, 12, 22, 12, 0, 0, DateTimeKind.Utc);
        await Fixture.CrearCajaAsync(100m, fecha);

        await Assert.ThrowsAsync<DbUpdateException>(() => Fixture.CrearCajaAsync(100m, fecha));
        await Assert.ThrowsAsync<DbUpdateException>(() => Fixture.CrearCajaAsync(100m, fecha.AddDays(1)));
    }

    [Fact]
    public async Task Venta_sin_caja_abierta_es_rechazada()
    {
        var vendedor = await Fixture.CrearUsuarioAsync("vendedor", RolUsuario.Vendedor);
        var producto = await Fixture.CrearProductoAsync(stockActual: 5);

        var venta = await _ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
        {
            MedioPago = MedioPago.Efectivo,
            Items = [new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 1 }]
        });

        Assert.False(venta.Exito);
        Assert.Contains("caja abierta", venta.Error);
    }

    [Fact]
    public async Task Venta_agrupa_items_registra_movimientos_y_actualiza_stock_y_caja()
    {
        var vendedor = await Fixture.CrearUsuarioAsync("vendedor", RolUsuario.Vendedor);
        var producto = await Fixture.CrearProductoAsync("P-001", precioVenta: 200m, stockActual: 10);
        var otro = await Fixture.CrearProductoAsync("P-002", precioVenta: 500m, stockActual: 4);
        var apertura = await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 1000m });
        Assert.True(apertura.Exito);

        var venta = await _ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
        {
            MedioPago = MedioPago.Tarjeta,
            Items =
            [
                new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 1 },
                new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 2 },
                new VentaItemSolicitado { ProductoId = otro.Id, Cantidad = 1 }
            ]
        });

        Assert.True(venta.Exito);
        Assert.Equal("V-0001", venta.Valor!.Codigo);
        Assert.Equal(1100m, venta.Valor.Total);
        Assert.Equal(2, venta.Valor.CantidadItems);

        await using var db = Fixture.Factory.CreateDbContext();
        Assert.Equal(7, (await db.Productos.SingleAsync(p => p.Id == producto.Id)).StockActual);
        Assert.Equal(3, (await db.Productos.SingleAsync(p => p.Id == otro.Id)).StockActual);

        var item = await db.VentasItems.SingleAsync(i => i.ProductoId == producto.Id);
        Assert.Equal(3, item.Cantidad);
        Assert.Equal(600m, item.Subtotal);
        Assert.Equal(100m, item.PrecioCostoUnitario);
        var movimientoStock = await db.MovimientosStock.SingleAsync(m => m.ProductoId == producto.Id && m.Tipo == TipoMovimientoStock.Venta);
        Assert.Equal(-3, movimientoStock.Cantidad);
        var movimientoCaja = await db.MovimientosCaja.SingleAsync(m => m.OrigenTipo == OrigenMovimientoCaja.VentaMostrador);
        Assert.Equal(1100m, movimientoCaja.Importe);
        Assert.Equal(MedioPago.Tarjeta, movimientoCaja.MedioPago);

        var detalle = await _caja.ObtenerDetalleMovimientoAsync(movimientoCaja.Id);
        Assert.NotNull(detalle);
        Assert.Equal("Consumidor final", detalle.ClienteNombre);
        Assert.Equal(2, detalle.Items.Count);
        Assert.Contains(detalle.Items, i => i.Descripcion.Contains("P-001") && i.Cantidad == 3);
    }

    [Fact]
    public async Task Venta_conserva_el_costo_historico_aunque_cambie_el_producto()
    {
        var vendedor = await Fixture.CrearUsuarioAsync("vendedor", RolUsuario.Vendedor);
        var producto = await Fixture.CrearProductoAsync("P-030", precioCosto: 120m, precioVenta: 300m, stockActual: 5);
        Assert.True((await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 0m })).Exito);

        var venta = await _ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
        {
            Items = [new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 2 }]
        });
        Assert.True(venta.Exito);

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var guardado = await db.Productos.SingleAsync(p => p.Id == producto.Id);
            guardado.PrecioCosto = 999m;
            await db.SaveChangesAsync();
        }

        await using (var db = Fixture.Factory.CreateDbContext())
        {
            var item = await db.VentasItems.SingleAsync(i => i.ProductoId == producto.Id);
            Assert.Equal(120m, item.PrecioCostoUnitario);
        }
    }

    [Fact]
    public async Task Venta_valida_stock_suficiente_y_disponibilidad()
    {
        var vendedor = await Fixture.CrearUsuarioAsync("vendedor", RolUsuario.Vendedor);
        var producto = await Fixture.CrearProductoAsync("P-001", stockActual: 2);
        var soloTaller = await Fixture.CrearProductoAsync("P-002", stockActual: 5, disponibilidad: DisponibilidadProducto.Taller);
        Assert.True((await _caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 0m })).Exito);

        var sinStock = await _ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
        {
            Items = [new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 3 }]
        });
        Assert.False(sinStock.Exito);
        Assert.Contains("Stock insuficiente", sinStock.Error);

        var noVendible = await _ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
        {
            Items = [new VentaItemSolicitado { ProductoId = soloTaller.Id, Cantidad = 1 }]
        });
        Assert.False(noVendible.Exito);
        Assert.Contains("no esta disponible para venta", noVendible.Error);
    }
}
