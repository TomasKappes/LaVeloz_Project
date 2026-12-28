using LaVeloz.Application.Caja;
using LaVeloz.Application.Dashboard;
using LaVeloz.Application.Reportes;
using LaVeloz.Application.Stock;
using LaVeloz.Application.Taller;
using LaVeloz.Application.Ventas;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class DashboardTests : IntegrationTestBase
{
    private readonly DashboardService _dashboard;

    public DashboardTests(PostgresTestFixture fixture) : base(fixture)
    {
        _dashboard = new DashboardService(
            new DashboardRepository(fixture.Factory),
            new CajaService(new CajaRepository(fixture.Factory)),
            new StockService(new InventarioRepository(fixture.Factory)),
            new ProductoService(new InventarioRepository(fixture.Factory)),
            new ReporteService(new ReporteRepository(fixture.Factory)));
    }

    [Fact]
    public async Task Panel_de_ventas_resume_ventas_del_dia_caja_y_entregas_pendientes()
    {
        var vendedor = await Fixture.CrearUsuarioAsync("vendedor", RolUsuario.Vendedor);
        var producto = await Fixture.CrearProductoAsync("P-001", precioVenta: 100m, stockActual: 10);
        var caja = new CajaService(new CajaRepository(Fixture.Factory));
        var apertura = await caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 500m });
        Assert.True(apertura.Exito);
        var aperturaId = apertura.Valor!.Id;

        var ventas = new VentaService(
            new VentaRepository(Fixture.Factory),
            new ClienteRepository(Fixture.Factory));
        var venta = await ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
        {
            MedioPago = MedioPago.Efectivo,
            Items = [new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 2 }]
        });
        Assert.True(venta.Exito);

        // Un cobro de taller del mismo dia tambien debe sumar en "Cobros del dia".
        await using (var db = Fixture.Factory.CreateDbContext())
        {
            db.MovimientosCaja.Add(new MovimientoCaja
            {
                CajaId = aperturaId,
                FechaHora = DateTime.UtcNow,
                Concepto = "Cobro OT-0001",
                OrigenReferencia = "OT-0001",
                Tipo = TipoMovimientoCaja.Ingreso,
                OrigenTipo = OrigenMovimientoCaja.CobroTaller,
                MedioPago = MedioPago.Efectivo,
                Importe = 300m,
                UsuarioId = vendedor.Id
            });
            await db.SaveChangesAsync();
        }

        var cliente = await Fixture.CrearClienteAsync();
        var rodado = await Fixture.CrearRodadoAsync(cliente.Id);
        var ordenes = new OrdenTrabajoService(
            new TallerRepository(Fixture.Factory),
            new ClienteRepository(Fixture.Factory),
            new RodadoRepository(Fixture.Factory));
        var ot = await ordenes.CrearAsync(new CrearOrdenTrabajoRequest
        {
            ClienteId = cliente.Id,
            RodadoId = rodado.Id,
            FallaDeclarada = "Lista para entregar",
            RequierePresupuesto = false
        });
        Assert.True(ot.Exito);
        Assert.True((await ordenes.FinalizarAsync(ot.Valor!.Id)).Exito);

        var panel = await _dashboard.ObtenerVentasAsync();

        Assert.Equal(500m, panel.TotalCobrosDia);
        Assert.Equal(2, panel.CantidadCobrosDia);
        Assert.Equal(1, panel.EntregasPendientes);
        Assert.NotNull(panel.Caja);
        Assert.Equal(EstadoCaja.Abierta, panel.Caja!.Estado);
        Assert.Equal(1000m, panel.Caja.SaldoEsperado);
        var ultima = Assert.Single(panel.UltimasVentas);
        Assert.Equal("Consumidor final", ultima.ClienteNombre);
        Assert.Equal(200m, ultima.Total);
        Assert.Equal(MedioPago.Efectivo, ultima.MedioPago);
    }

    [Fact]
    public async Task Panel_de_stock_resume_productos_categorias_y_stock_critico()
    {
        await Fixture.CrearProductoAsync("P-001", "Agotado", stockActual: 0, stockMinimo: 5);
        await Fixture.CrearProductoAsync("P-002", "Critico", stockActual: 2, stockMinimo: 5);
        await Fixture.CrearProductoAsync("P-003", "Disponible", stockActual: 10, stockMinimo: 5);

        var panel = await _dashboard.ObtenerStockAsync();

        Assert.Equal(3, panel.ProductosActivos);
        Assert.Equal(1, panel.Categorias);
        Assert.Equal(2, panel.StockCritico);
        Assert.Equal(2, panel.ReposicionSugerida.Count);
    }

    [Fact]
    public async Task Panel_de_direccion_resume_facturacion_mensual_y_serie_de_seis_meses()
    {
        var vendedor = await Fixture.CrearUsuarioAsync("vendedor", RolUsuario.Vendedor);
        var producto = await Fixture.CrearProductoAsync("P-001", precioVenta: 1000m, stockActual: 5);
        var caja = new CajaService(new CajaRepository(Fixture.Factory));
        Assert.True((await caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 0m })).Exito);

        var ventas = new VentaService(
            new VentaRepository(Fixture.Factory),
            new ClienteRepository(Fixture.Factory));
        Assert.True((await ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
        {
            MedioPago = MedioPago.Tarjeta,
            Items = [new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 1 }]
        })).Exito);

        var panel = await _dashboard.ObtenerDireccionAsync();

        Assert.Equal(1000m, panel.TotalFacturado);
        Assert.Equal(1, panel.Operaciones);
        Assert.Equal(0m, panel.TotalTaller);
        Assert.Equal(1000m, panel.TotalMostrador);
        Assert.Equal(100m, panel.PorcentajeMostrador);
        Assert.Equal(6, panel.FacturacionMensual.Count);
        Assert.Equal(1000m, panel.FacturacionMensual[^1].Mostrador);
        Assert.False(string.IsNullOrWhiteSpace(panel.FacturacionMensual[^1].Etiqueta));
    }
}
