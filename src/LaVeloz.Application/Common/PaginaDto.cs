namespace LaVeloz.Application.Common;

public sealed record PaginaDto<T>(
    List<T> Items,
    int Total,
    int Pagina,
    int TamanoPagina)
{
    public int TotalPaginas =>
        TamanoPagina <= 0 ? 0 : (int)Math.Ceiling(Total / (double)TamanoPagina);

    public bool HayPaginaAnterior => Pagina > 1;
    public bool HayPaginaSiguiente => Pagina < TotalPaginas;
}
