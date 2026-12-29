namespace LaVeloz.Application.Reportes;

public interface IBalanceService
{
    Task<ReporteBalanceDto> ObtenerBalanceAsync(
        DateOnly desde,
        DateOnly hasta,
        CancellationToken cancellationToken = default);
}
