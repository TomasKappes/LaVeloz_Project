using System.Globalization;
using LaVeloz.Application.Caja;
using LaVeloz.Application.Reportes;
using LaVeloz.Application.Stock;
using LaVeloz.Domain.Common;

namespace LaVeloz.Application.Dashboard;

public sealed class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboard;
    private readonly ICajaService _caja;
    private readonly IStockService _stock;
    private readonly IProductoService _productos;
    private readonly IReporteService _reportes;

    public DashboardService(
        IDashboardRepository dashboard,
        ICajaService caja,
        IStockService stock,
        IProductoService productos,
        IReporteService reportes)
    {
        _dashboard = dashboard;
        _caja = caja;
        _stock = stock;
        _productos = productos;
        _reportes = reportes;
    }

    public async Task<DashboardVentasDto> ObtenerVentasAsync(CancellationToken cancellationToken = default)
    {
        var fecha = FechaNegocio.Hoy;
        var (desdeUtc, hastaUtc) = FechaNegocio.RangoUtc(fecha, fecha);
        var ventas = await _dashboard.ObtenerVentasAsync(desdeUtc, hastaUtc, cancellationToken);
        var (totalCobros, cantidadCobros) = await _dashboard.ObtenerCobrosDiaAsync(desdeUtc, hastaUtc, cancellationToken);
        var caja = await _caja.ObtenerCajaActualAsync(cancellationToken);
        var entregasPendientes = await _dashboard.ContarEntregasPendientesAsync(cancellationToken);

        var ultimas = ventas
            .OrderByDescending(venta => venta.Fecha)
            .ThenByDescending(venta => venta.Id)
            .Take(10)
            .Select(venta => new VentaResumenDto(
                venta.Id,
                venta.Codigo,
                venta.Cliente?.Nombre ?? "Consumidor final",
                venta.Total,
                venta.MedioPago,
                venta.Fecha))
            .ToList();

        var cajaResumen = caja is null
            ? null
            : new CajaResumenDto(caja.Estado, caja.MontoInicial, caja.SaldoEsperado, caja.Fecha);

        return new DashboardVentasDto(
            fecha,
            totalCobros,
            cantidadCobros,
            cajaResumen,
            entregasPendientes,
            ultimas);
    }

    public async Task<DashboardStockDto> ObtenerStockAsync(CancellationToken cancellationToken = default)
    {
        var productos = await _productos.BuscarPaginaAsync(null, null, pagina: 1, tamanoPagina: 1, cancellationToken);
        var categorias = await _productos.ObtenerCategoriasAsync(cancellationToken);
        var reposicion = await _stock.ObtenerReposicionAsync(null, null, cancellationToken);

        var stockCritico = reposicion.Count(item =>
            item.Nivel is NivelStock.Agotado or NivelStock.Critico);

        var sugerida = reposicion
            .Take(15)
            .Select(item => new ReposicionResumenDto(
                item.Id,
                item.Codigo,
                item.Descripcion,
                item.StockActual,
                item.StockMinimo,
                item.Nivel))
            .ToList();

        return new DashboardStockDto(
            productos.Total,
            categorias.Count,
            stockCritico,
            sugerida);
    }

    public async Task<DashboardDireccionDto> ObtenerDireccionAsync(CancellationToken cancellationToken = default)
    {
        var hoy = FechaNegocio.Hoy;
        var inicioMes = new DateOnly(hoy.Year, hoy.Month, 1);
        var sector = await _reportes.ObtenerPorSectorAsync(inicioMes, hoy, cancellationToken);

        var (desdeMesUtc, hastaMesUtc) = FechaNegocio.RangoUtc(inicioMes, hoy);
        var operaciones =
            await _dashboard.ContarVentasAsync(desdeMesUtc, hastaMesUtc, cancellationToken) +
            await _dashboard.ContarOrdenesEntregadasAsync(desdeMesUtc, hastaMesUtc, cancellationToken);

        var totalTaller = sector.ManoObraTaller + sector.RepuestosTaller;
        var totalMostrador = sector.VentasMostrador;
        var total = totalTaller + totalMostrador;

        var serieMensual = new List<FacturacionMensualDto>();
        var primerMes = inicioMes.AddMonths(-5);
        var cultura = CultureInfo.GetCultureInfo("es-AR");

        for (var i = 0; i < 6; i++)
        {
            var mes = primerMes.AddMonths(i);
            var hasta = mes == inicioMes ? hoy : mes.AddMonths(1).AddDays(-1);
            var reporteMes = await _reportes.ObtenerPorSectorAsync(mes, hasta, cancellationToken);
            var tallerMes = reporteMes.ManoObraTaller + reporteMes.RepuestosTaller;
            var etiqueta = mes.ToString("MMM yy", cultura);
            serieMensual.Add(new FacturacionMensualDto(
                char.ToUpper(etiqueta[0], cultura) + etiqueta[1..],
                tallerMes,
                reporteMes.VentasMostrador));
        }

        return new DashboardDireccionDto(
            inicioMes,
            hoy,
            total,
            operaciones,
            totalTaller,
            totalMostrador,
            total > 0 ? Math.Round(totalTaller / total * 100, 1) : 0,
            total > 0 ? Math.Round(totalMostrador / total * 100, 1) : 0,
            serieMensual);
    }
}
