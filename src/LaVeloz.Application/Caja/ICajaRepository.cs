using LaVeloz.Domain.Entities;

namespace LaVeloz.Application.Caja;

public interface ICajaRepository
{
    Task<LaVeloz.Domain.Entities.Caja?> ObtenerAbiertaAsync(CancellationToken cancellationToken = default);

    Task<LaVeloz.Domain.Entities.Caja?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    Task<LaVeloz.Domain.Entities.Caja?> ObtenerPorFechaAsync(DateOnly fecha, CancellationToken cancellationToken = default);

    Task<MovimientoCaja?> ObtenerMovimientoAsync(int id, CancellationToken cancellationToken = default);

    Task<Venta?> ObtenerVentaPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<OrdenTrabajo?> ObtenerOrdenPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<bool> ExisteAbiertaAsync(CancellationToken cancellationToken = default);

    Task<bool> ExisteFechaAsync(DateOnly fecha, CancellationToken cancellationToken = default);

    Task<LaVeloz.Domain.Entities.Caja> AbrirAsync(
        LaVeloz.Domain.Entities.Caja caja,
        CancellationToken cancellationToken = default);

    Task<bool> RegistrarMovimientoAsync(
        int cajaId,
        MovimientoCaja movimiento,
        CancellationToken cancellationToken = default);

    Task<bool> CerrarAsync(
        int cajaId,
        decimal declaradoEfectivo,
        decimal declaradoTarjeta,
        decimal declaradoTransferencia,
        CancellationToken cancellationToken = default);

    Task<bool> ReabrirAsync(
        int cajaId,
        int usuarioId,
        DateTime fechaReapertura,
        DateOnly fechaActual,
        CancellationToken cancellationToken = default);
}
