namespace LaVeloz.Application.Dashboard;

public interface IDashboardService
{
    Task<DashboardVentasDto> ObtenerVentasAsync(CancellationToken cancellationToken = default);
    Task<DashboardStockDto> ObtenerStockAsync(CancellationToken cancellationToken = default);
    Task<DashboardDireccionDto> ObtenerDireccionAsync(CancellationToken cancellationToken = default);
}
