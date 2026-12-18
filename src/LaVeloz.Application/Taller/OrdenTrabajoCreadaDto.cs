namespace LaVeloz.Application.Taller;

public sealed record OrdenTrabajoCreadaDto(
    int Id,
    string Codigo,
    DateTime FechaEntregaEstimada);
