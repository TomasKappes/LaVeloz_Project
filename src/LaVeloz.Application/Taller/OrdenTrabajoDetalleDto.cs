using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed record OrdenTrabajoDetalleDto(
    int Id,
    string Codigo,
    int ClienteId,
    string ClienteNombre,
    string ClienteTelefono,
    int RodadoId,
    string RodadoDescripcion,
    string? RodadoNumeroCuadro,
    int? MecanicoId,
    string MecanicoNombre,
    string FallaDeclarada,
    string? TrabajosSolicitados,
    string? Diagnostico,
    bool RequierePresupuesto,
    EstadoOrdenTrabajo Estado,
    DateTime FechaIngreso,
    DateTime FechaEntregaEstimada,
    DateTime? FechaFinalizado,
    DateTime? FechaEntregado,
    PresupuestoDto? Presupuesto,
    List<RepuestoAsignadoDto> Repuestos,
    List<TareaDto> Tareas,
    decimal TotalRepuestosAsignados,
    decimal TotalManoObraAprobada,
    decimal TotalLiquidacion);
