using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed record PresupuestoDto(
    int Id,
    int Version,
    EstadoPresupuesto Estado,
    string? Justificacion,
    DateTime FechaCreacion,
    decimal TotalRepuestos,
    decimal TotalManoObra,
    decimal Total,
    List<PresupuestoItemDto> Items);
