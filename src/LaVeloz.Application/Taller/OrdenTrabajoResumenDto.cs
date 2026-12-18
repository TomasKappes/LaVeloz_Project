using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed record OrdenTrabajoResumenDto(
    int Id,
    string Codigo,
    string ClienteNombre,
    string RodadoDescripcion,
    string MecanicoNombre,
    bool RequierePresupuesto,
    EstadoOrdenTrabajo Estado,
    DateTime FechaIngreso,
    DateTime FechaEntregaEstimada,
    DateTime? FechaFinalizado);
