using LaVeloz.Application.Caja;
using LaVeloz.Application.Common;
using LaVeloz.Application.Taller;
using LaVeloz.Application.Ventas;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class ConcurrenciaTests : IntegrationTestBase
{
    public ConcurrenciaTests(PostgresTestFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task Dos_ventas_simultaneas_no_sobrevenden_stock()
    {
        var vendedor = await Fixture.CrearUsuarioAsync("vendedor", RolUsuario.Vendedor);
        var producto = await Fixture.CrearProductoAsync("P-001", precioVenta: 100m, stockActual: 1);
        var caja = new CajaService(new CajaRepository(Fixture.Factory));
        Assert.True((await caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 0m })).Exito);

        Task<Result<VentaRegistradaDto>> VenderAsync()
        {
            var ventas = new VentaService(
                new VentaRepository(Fixture.Factory),
                new ClienteRepository(Fixture.Factory));

            return ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
            {
                MedioPago = MedioPago.Efectivo,
                Items = [new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 1 }]
            });
        }

        var resultados = await Task.WhenAll(VenderAsync(), VenderAsync());

        Assert.Equal(1, resultados.Count(resultado => resultado.Exito));
        Assert.Equal(1, resultados.Count(resultado => !resultado.Exito));

        await using var db = Fixture.Factory.CreateDbContext();
        Assert.Equal(0, (await db.Productos.SingleAsync(p => p.Id == producto.Id)).StockActual);
        Assert.Equal(1, await db.Ventas.CountAsync());
        Assert.Equal(1, await db.MovimientosStock.CountAsync(m => m.Tipo == TipoMovimientoStock.Venta));
    }

    [Fact]
    public async Task Dos_liquidaciones_simultaneas_cobran_una_sola_vez()
    {
        var usuario = await Fixture.CrearUsuarioAsync();
        var cliente = await Fixture.CrearClienteAsync();
        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);
        var producto = await Fixture.CrearProductoAsync("R-001", precioVenta: 1000m, stockActual: 5);

        var taller = new TallerRepository(Fixture.Factory);
        var ordenes = new OrdenTrabajoService(
            taller,
            new ClienteRepository(Fixture.Factory),
            new RodadoRepository(Fixture.Factory));
        var presupuestos = new PresupuestoService(taller, new InventarioRepository(Fixture.Factory));

        var creada = await ordenes.CrearAsync(new CrearOrdenTrabajoRequest
        {
            ClienteId = cliente.Id,
            RodadoId = rodado.Id,
            FallaDeclarada = "Service",
            RequierePresupuesto = false
        });
        Assert.True(creada.Exito);

        Assert.True((await ordenes.AsignarRepuestoAsync(creada.Valor!.Id, usuario.Id, new AsignarRepuestoRequest
        {
            ProductoId = producto.Id,
            Cantidad = 1
        })).Exito);
        Assert.True((await presupuestos.AgregarManoObraAsync(creada.Valor.Id, new AgregarManoObraRequest
        {
            Descripcion = "Mano de obra",
            Cantidad = 1,
            PrecioUnitario = 500m
        })).Exito);
        Assert.True((await ordenes.FinalizarAsync(creada.Valor.Id)).Exito);

        var caja = new CajaService(new CajaRepository(Fixture.Factory));
        Assert.True((await caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 0m })).Exito);

        Task<Result<LiquidacionDto>> LiquidarAsync()
        {
            var service = new OrdenTrabajoService(
                new TallerRepository(Fixture.Factory),
                new ClienteRepository(Fixture.Factory),
                new RodadoRepository(Fixture.Factory));

            return service.LiquidarAsync(creada.Valor.Id, usuario.Id, new LiquidarOrdenRequest
            {
                MedioPago = MedioPago.Efectivo
            });
        }

        var resultados = await Task.WhenAll(LiquidarAsync(), LiquidarAsync());

        Assert.Equal(1, resultados.Count(resultado => resultado.Exito));
        Assert.Equal(1, resultados.Count(resultado => !resultado.Exito));

        await using var db = Fixture.Factory.CreateDbContext();
        Assert.Equal(1, await db.MovimientosCaja.CountAsync(m => m.OrigenTipo == OrigenMovimientoCaja.CobroTaller));
        Assert.Equal(EstadoOrdenTrabajo.Entregado, (await db.OrdenesTrabajo.SingleAsync(o => o.Id == creada.Valor.Id)).Estado);
    }

    [Fact]
    public async Task Dos_ordenes_simultaneas_generan_codigos_distintos_y_correlativos()
    {
        var cliente = await Fixture.CrearClienteAsync();
        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);

        Task<Result<OrdenTrabajoCreadaDto>> CrearAsync()
        {
            var service = new OrdenTrabajoService(
                new TallerRepository(Fixture.Factory),
                new ClienteRepository(Fixture.Factory),
                new RodadoRepository(Fixture.Factory));

            return service.CrearAsync(new CrearOrdenTrabajoRequest
            {
                ClienteId = cliente.Id,
                RodadoId = rodado.Id,
                FallaDeclarada = "Falla concurrente",
                RequierePresupuesto = false
            });
        }

        var resultados = await Task.WhenAll(CrearAsync(), CrearAsync());

        Assert.All(resultados, resultado => Assert.True(resultado.Exito));
        var codigos = resultados.Select(resultado => resultado.Valor!.Codigo).OrderBy(codigo => codigo).ToList();
        Assert.Equal(["OT-0001", "OT-0002"], codigos);
    }

    [Fact]
    public async Task Venta_y_cierre_de_caja_simultaneos_no_dejan_movimientos_en_caja_cerrada()
    {
        var vendedor = await Fixture.CrearUsuarioAsync("vendedor", RolUsuario.Vendedor);
        var producto = await Fixture.CrearProductoAsync("P-001", precioVenta: 100m, stockActual: 5);
        var caja = new CajaService(new CajaRepository(Fixture.Factory));
        var apertura = await caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 0m });
        Assert.True(apertura.Exito);
        var cajaId = apertura.Valor!.Id;

        var ventaTask = Task.Run(async () =>
        {
            var ventas = new VentaService(
                new VentaRepository(Fixture.Factory),
                new ClienteRepository(Fixture.Factory));
            return await ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
            {
                MedioPago = MedioPago.Efectivo,
                Items = [new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 1 }]
            });
        });
        var cierreTask = Task.Run(async () =>
        {
            var servicioCaja = new CajaService(new CajaRepository(Fixture.Factory));
            return await servicioCaja.CerrarAsync(new CerrarCajaRequest { CajaId = cajaId });
        });

        var venta = await ventaTask;
        var cierre = await cierreTask;

        Assert.True(cierre.Exito);
        Assert.Equal(EstadoCaja.Cerrada, cierre.Valor!.Estado);

        await using var db = Fixture.Factory.CreateDbContext();
        Assert.Equal(venta.Exito ? 1 : 0, await db.MovimientosCaja.CountAsync(m => m.OrigenTipo == OrigenMovimientoCaja.VentaMostrador));
        Assert.Equal(venta.Exito ? 1 : 0, await db.Ventas.CountAsync());
        Assert.Equal(venta.Exito ? 4 : 5, (await db.Productos.SingleAsync(p => p.Id == producto.Id)).StockActual);
    }

    [Fact]
    public async Task Apertura_simultanea_de_caja_solo_crea_una_y_no_lanza_excepcion()
    {
        Task<Result<CajaActualDto>> AbrirAsync()
        {
            var caja = new CajaService(new CajaRepository(Fixture.Factory));
            return caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 100m });
        }

        var resultados = await Task.WhenAll(AbrirAsync(), AbrirAsync());

        Assert.Equal(1, resultados.Count(resultado => resultado.Exito));
        Assert.Equal(1, resultados.Count(resultado => !resultado.Exito));

        await using var db = Fixture.Factory.CreateDbContext();
        Assert.Equal(1, await db.Cajas.CountAsync());
    }
}
