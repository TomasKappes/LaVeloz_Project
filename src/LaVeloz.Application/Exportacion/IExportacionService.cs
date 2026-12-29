using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Exportacion;

public interface IExportacionService
{
    Task<ArchivoExportacionDto> ExportarIngresosAsync(
        DateOnly desde,
        DateOnly hasta,
        MedioPago? medioPago = null,
        CancellationToken cancellationToken = default);

    Task<ArchivoExportacionDto> ExportarEgresosAsync(
        DateOnly desde,
        DateOnly hasta,
        OrigenMovimientoCaja? origenTipo = null,
        CancellationToken cancellationToken = default);

    Task<ArchivoExportacionDto> ExportarPorSectorAsync(
        DateOnly desde,
        DateOnly hasta,
        CancellationToken cancellationToken = default);

    Task<ArchivoExportacionDto> ExportarBalanceAsync(
        DateOnly desde,
        DateOnly hasta,
        CancellationToken cancellationToken = default);

    Task<ArchivoExportacionDto> ExportarRotacionAsync(
        DateOnly desde,
        DateOnly hasta,
        string? categoria = null,
        CancellationToken cancellationToken = default);

    Task<ArchivoExportacionDto?> ExportarCajaActualAsync(CancellationToken cancellationToken = default);
}
