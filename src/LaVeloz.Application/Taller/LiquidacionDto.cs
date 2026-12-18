using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed record LiquidacionDto(
    int OrdenTrabajoId,
    string Codigo,
    decimal TotalRepuestos,
    decimal TotalManoObra,
    decimal Total,
    MedioPago MedioPago,
    int MovimientoCajaId);
