using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public interface ITallerRepository
{
    Task<OrdenTrabajo?> ObtenerOrdenAsync(int id, CancellationToken cancellationToken = default);

    Task<List<OrdenTrabajo>> BuscarOrdenesAsync(
        string? filtro,
        IReadOnlyCollection<EstadoOrdenTrabajo>? estados,
        CancellationToken cancellationToken = default);

    Task<List<Usuario>> ObtenerMecanicosAsync(CancellationToken cancellationToken = default);

    Task<bool> EsMecanicoActivoAsync(int usuarioId, CancellationToken cancellationToken = default);

    Task<OrdenTrabajo> CrearOrdenAsync(
        OrdenTrabajo orden,
        CancellationToken cancellationToken = default);

    Task<bool> RegistrarDiagnosticoAsync(
        int ordenId,
        string diagnostico,
        CancellationToken cancellationToken = default);

    Task<bool> GuardarPresupuestoAsync(
        int ordenId,
        Presupuesto presupuesto,
        CancellationToken cancellationToken = default);

    Task<bool> EnviarPresupuestoAsync(int ordenId, CancellationToken cancellationToken = default);

    Task<bool> AprobarPresupuestoAsync(int ordenId, CancellationToken cancellationToken = default);

    Task<bool> RechazarPresupuestoAsync(int ordenId, CancellationToken cancellationToken = default);

    Task<int?> AgregarManoObraAsync(
        int ordenId,
        string descripcion,
        int cantidad,
        decimal precioUnitario,
        CancellationToken cancellationToken = default);

    Task<bool> QuitarManoObraAsync(
        int ordenId,
        int itemId,
        CancellationToken cancellationToken = default);

    Task<bool> AsignarRepuestoAsync(
        int ordenId,
        int productoId,
        int cantidad,
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<bool> QuitarRepuestoAsync(
        int ordenId,
        int repuestoId,
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<int> AgregarTareaAsync(
        int ordenId,
        string tarea,
        CancellationToken cancellationToken = default);

    Task<bool> IniciarTareaAsync(
        int ordenId,
        int tareaId,
        CancellationToken cancellationToken = default);

    Task<bool> MarcarTareaHechaAsync(
        int ordenId,
        int tareaId,
        CancellationToken cancellationToken = default);

    Task<bool> FinalizarOrdenAsync(int ordenId, CancellationToken cancellationToken = default);

    Task<MovimientoCaja?> LiquidarOrdenAsync(
        int ordenId,
        MedioPago medioPago,
        int usuarioId,
        CancellationToken cancellationToken = default);
}
