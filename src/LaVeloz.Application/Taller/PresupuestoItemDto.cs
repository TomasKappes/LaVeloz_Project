using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed record PresupuestoItemDto(
    int Id,
    TipoItemPresupuesto Tipo,
    int? ProductoId,
    string Descripcion,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal);
