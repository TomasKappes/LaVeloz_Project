using LaVeloz.Application.Exportacion;

namespace LaVeloz.Application.Reportes;

public interface IBalancePanelPdfService
{
    Task<ArchivoExportacionDto> GenerarAsync(
        DateOnly desde,
        DateOnly hasta,
        CancellationToken cancellationToken = default);
}
