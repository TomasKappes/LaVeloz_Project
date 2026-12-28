using LaVeloz.Domain.Entities;

namespace LaVeloz.Application.Dashboard;

public interface IDashboardRepository
{
    Task<List<Venta>> ObtenerVentasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default);

    Task<int> ContarEntregasPendientesAsync(CancellationToken cancellationToken = default);

    Task<(decimal Total, int Cantidad)> ObtenerCobrosDiaAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default);

    Task<int> ContarVentasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default);

    Task<int> ContarOrdenesEntregadasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default);
}
