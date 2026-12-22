using LaVeloz.Application.Common;

namespace LaVeloz.Application.Caja;

public interface ICajaService
{
    Task<CajaActualDto?> ObtenerCajaActualAsync(CancellationToken cancellationToken = default);

    Task<MovimientoCajaDetalleDto?> ObtenerDetalleMovimientoAsync(
        int movimientoId,
        CancellationToken cancellationToken = default);

    Task<Result<CajaActualDto>> AbrirAsync(
        AbrirCajaRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<CajaActualDto>> RegistrarMovimientoAsync(
        int usuarioId,
        RegistrarMovimientoCajaRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<CajaActualDto>> CerrarAsync(
        CerrarCajaRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<CajaActualDto>> ReabrirAsync(
        int usuarioId,
        ReabrirCajaRequest request,
        CancellationToken cancellationToken = default);
}
