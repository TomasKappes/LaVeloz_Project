using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Ventas;

public sealed record VentaRegistradaDto(
    int Id,
    string Codigo,
    DateTime Fecha,
    decimal Subtotal,
    decimal Descuento,
    decimal Recargo,
    decimal Total,
    MedioPago MedioPago,
    int CantidadItems);
