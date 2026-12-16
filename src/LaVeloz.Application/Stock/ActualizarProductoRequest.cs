namespace LaVeloz.Application.Stock;

/// <summary>
/// Edicion de producto: no incluye StockActual. El stock solo cambia por
/// ajustes manuales (HU2.4) o movimientos automaticos de taller/venta.
/// </summary>
public sealed class ActualizarProductoRequest : ProductoRequestBase
{
}
