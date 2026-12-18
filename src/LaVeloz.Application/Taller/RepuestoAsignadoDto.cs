namespace LaVeloz.Application.Taller;

public sealed record RepuestoAsignadoDto(
    int Id,
    int ProductoId,
    string ProductoCodigo,
    string ProductoDescripcion,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal,
    int StockActualProducto);
