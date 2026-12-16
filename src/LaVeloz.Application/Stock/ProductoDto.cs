using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Stock;

public sealed record ProductoDto(
    int Id,
    string Codigo,
    string Descripcion,
    string Categoria,
    string? Marca,
    decimal PrecioCosto,
    decimal PrecioVenta,
    int StockActual,
    int StockMinimo,
    string Unidad,
    DisponibilidadProducto Disponibilidad,
    bool Activo)
{
    public bool TieneStockBajo => StockActual <= StockMinimo;
}
