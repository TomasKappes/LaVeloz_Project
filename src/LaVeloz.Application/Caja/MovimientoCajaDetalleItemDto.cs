namespace LaVeloz.Application.Caja;

public sealed record MovimientoCajaDetalleItemDto(
    string Descripcion,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal);
