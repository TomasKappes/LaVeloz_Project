using LaVeloz.Application.Common;

namespace LaVeloz.Application.Taller;

public interface IOrdenTrabajoService
{
    Task<TallerPanelDto> ObtenerPanelAsync(
        string? filtro,
        CancellationToken cancellationToken = default);

    Task<List<OrdenTrabajoResumenDto>> ObtenerEntregasPendientesAsync(
        string? filtro,
        CancellationToken cancellationToken = default);

    Task<OrdenTrabajoDetalleDto?> ObtenerAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<MecanicoDto>> ObtenerMecanicosAsync(CancellationToken cancellationToken = default);

    Task<Result<OrdenTrabajoCreadaDto>> CrearAsync(
        CrearOrdenTrabajoRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> RegistrarDiagnosticoAsync(
        int ordenId,
        RegistrarDiagnosticoRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> AsignarRepuestoAsync(
        int ordenId,
        int usuarioId,
        AsignarRepuestoRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> QuitarRepuestoAsync(
        int ordenId,
        int repuestoId,
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<Result<int>> AgregarTareaAsync(
        int ordenId,
        AgregarTareaRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> IniciarTareaAsync(
        int ordenId,
        int tareaId,
        CancellationToken cancellationToken = default);

    Task<Result> MarcarTareaHechaAsync(
        int ordenId,
        int tareaId,
        CancellationToken cancellationToken = default);

    Task<Result> FinalizarAsync(
        int ordenId,
        CancellationToken cancellationToken = default);

    Task<Result<LiquidacionDto>> LiquidarAsync(
        int ordenId,
        int usuarioId,
        LiquidarOrdenRequest request,
        CancellationToken cancellationToken = default);
}
