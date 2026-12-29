using LaVeloz.Domain.Entities;

namespace LaVeloz.Application.Reportes;

public interface IBalanceRepository
{
    Task<List<Venta>> ObtenerVentasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default);

    Task<List<OrdenTrabajo>> ObtenerOrdenesEntregadasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default);

    Task<List<MovimientoCaja>> ObtenerMovimientosEgresoAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default);

    Task<List<MovimientoCaja>> ObtenerCobrosTallerAsync(
        IReadOnlyCollection<string> codigosOrden,
        CancellationToken cancellationToken = default);
}
