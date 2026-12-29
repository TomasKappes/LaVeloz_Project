using System.Text;
using LaVeloz.Application.Caja;
using LaVeloz.Application.Exportacion;
using LaVeloz.Application.Reportes;
using LaVeloz.Application.Ventas;
using LaVeloz.Domain.Common;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class ExportacionTests : IntegrationTestBase
{
    private readonly ExportacionService _exportacion;

    public ExportacionTests(PostgresTestFixture fixture) : base(fixture)
    {
        _exportacion = new ExportacionService(
            new ReporteService(new ReporteRepository(fixture.Factory)),
            new CajaService(new CajaRepository(fixture.Factory)),
            new BalanceService(new BalanceRepository(fixture.Factory)));
    }

    [Fact]
    public async Task Exportar_ingresos_genera_csv_con_bom_y_datos_del_reporte()
    {
        await CrearVentaAsync(totalEsperado: 200m);

        var archivo = await _exportacion.ExportarIngresosAsync(FechaNegocio.Hoy, FechaNegocio.Hoy);
        var texto = LeerCsv(archivo);

        Assert.Equal("\uFEFF", texto[..1]);
        Assert.EndsWith(".csv", archivo.NombreArchivo);
        Assert.Contains("Fecha;Concepto;Origen;Comprobante;Medio;Importe;Usuario", texto);
        Assert.Contains("Venta mostrador", texto);
        Assert.Contains("200,00", texto);
        Assert.Contains("TOTAL", texto);
    }

    [Fact]
    public async Task Exportar_por_sector_y_rotacion_reflejan_los_datos_del_reporte()
    {
        await CrearVentaAsync(totalEsperado: 200m);

        var sector = LeerCsv(await _exportacion.ExportarPorSectorAsync(FechaNegocio.Hoy, FechaNegocio.Hoy));
        var rotacion = LeerCsv(await _exportacion.ExportarRotacionAsync(FechaNegocio.Hoy, FechaNegocio.Hoy));

        Assert.Contains("Rubro;Importe;Porcentaje", sector);
        Assert.Contains("Ventas mostrador;200,00;100", sector);
        Assert.Contains("Con movimiento;P-001", rotacion);
    }

    [Fact]
    public async Task Exportar_balance_incluye_resumen_y_detalle_de_costos()
    {
        await CrearVentaAsync(totalEsperado: 200m);

        var archivo = await _exportacion.ExportarBalanceAsync(FechaNegocio.Hoy, FechaNegocio.Hoy);
        var texto = LeerCsv(archivo);

        Assert.Equal("\uFEFF", texto[..1]);
        Assert.EndsWith(".csv", archivo.NombreArchivo);
        Assert.Contains("Balance General (base devengada)", texto);
        Assert.Contains("TOTAL INGRESOS OPERATIVOS;200,00", texto);
        Assert.Contains("Detalle de costo de repuestos", texto);
        Assert.Contains("P-001;Producto de prueba;Mostrador;2;100,00;200,00", texto);
    }

    [Fact]
    public async Task Exportar_caja_actual_incluye_movimientos_y_devuelve_null_sin_caja()
    {
        var sinCaja = await _exportacion.ExportarCajaActualAsync();
        Assert.Null(sinCaja);

        await CrearVentaAsync(totalEsperado: 200m);

        var archivo = await _exportacion.ExportarCajaActualAsync();
        Assert.NotNull(archivo);
        var texto = LeerCsv(archivo!);
        Assert.Contains("Jornada;", texto);
        Assert.Contains("Estado;Abierta", texto);
        Assert.Contains("Fecha;Hora;Concepto;Origen;Comprobante;Medio;Tipo;Importe;Usuario", texto);
        Assert.Contains("Venta mostrador", texto);
    }

    private async Task CrearVentaAsync(decimal totalEsperado)
    {
        var vendedor = await Fixture.CrearUsuarioAsync("vendedor", RolUsuario.Vendedor);
        var producto = await Fixture.CrearProductoAsync("P-001", precioVenta: totalEsperado / 2, stockActual: 10);
        var caja = new CajaService(new CajaRepository(Fixture.Factory));
        Assert.True((await caja.AbrirAsync(new AbrirCajaRequest { MontoInicial = 500m })).Exito);

        var ventas = new VentaService(
            new VentaRepository(Fixture.Factory),
            new ClienteRepository(Fixture.Factory));
        var venta = await ventas.RegistrarAsync(vendedor.Id, new RegistrarVentaRequest
        {
            MedioPago = MedioPago.Tarjeta,
            Items = [new VentaItemSolicitado { ProductoId = producto.Id, Cantidad = 2 }]
        });
        Assert.True(venta.Exito);
    }

    private static string LeerCsv(ArchivoExportacionDto archivo)
    {
        return Encoding.UTF8.GetString(archivo.Contenido);
    }
}
