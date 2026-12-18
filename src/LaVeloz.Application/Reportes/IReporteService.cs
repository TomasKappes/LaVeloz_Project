using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Reportes;

public interface IReporteService
{
    Task<ReporteIngresosDto> ObtenerIngresosAsync(
        DateOnly desde,
        DateOnly hasta,
        MedioPago? medioPago = null,
        CancellationToken cancellationToken = default);

    Task<ReporteEgresosDto> ObtenerEgresosAsync(
        DateOnly desde,
        DateOnly hasta,
        OrigenMovimientoCaja? origenTipo = null,
        CancellationToken cancellationToken = default);

    Task<ReporteSectorDto> ObtenerPorSectorAsync(
        DateOnly desde,
        DateOnly hasta,
        CancellationToken cancellationToken = default);

    Task<ReporteRotacionDto> ObtenerRotacionAsync(
        DateOnly desde,
        DateOnly hasta,
        string? categoria = null,
        CancellationToken cancellationToken = default);
}
