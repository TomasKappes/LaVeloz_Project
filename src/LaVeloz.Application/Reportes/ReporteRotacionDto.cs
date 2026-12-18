namespace LaVeloz.Application.Reportes;

public sealed record RotacionProductoDto(
    int ProductoId,
    string Codigo,
    string Descripcion,
    string Categoria,
    int Unidades);

public sealed record ProductoSinMovimientoDto(
    int ProductoId,
    string Codigo,
    string Descripcion,
    string Categoria,
    int StockActual,
    decimal CapitalInmovilizado);

public sealed record ReporteRotacionDto(
    DateOnly Desde,
    DateOnly Hasta,
    string? CategoriaFiltro,
    List<RotacionProductoDto> Ranking,
    List<ProductoSinMovimientoDto> SinMovimiento);
