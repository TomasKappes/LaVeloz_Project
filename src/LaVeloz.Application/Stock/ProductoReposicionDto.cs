namespace LaVeloz.Application.Stock;

public sealed record ProductoReposicionDto(
    int Id,
    string Codigo,
    string Descripcion,
    string Categoria,
    int StockActual,
    int StockMinimo,
    NivelStock Nivel);
