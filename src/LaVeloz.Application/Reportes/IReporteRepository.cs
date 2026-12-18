using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Reportes;

public interface IReporteRepository
{
    Task<List<MovimientoCaja>> BuscarMovimientosCajaAsync(
        TipoMovimientoCaja tipo,
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        MedioPago? medioPago,
        OrigenMovimientoCaja? origenTipo,
        CancellationToken cancellationToken = default);

    Task<List<OrdenTrabajo>> ObtenerOrdenesEntregadasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default);

    Task<List<Venta>> ObtenerVentasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default);

    Task<List<Producto>> ObtenerProductosActivosAsync(
        string? categoria,
        CancellationToken cancellationToken = default);
}
