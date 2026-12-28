using LaVeloz.Application.Common;

namespace LaVeloz.Application.Stock;

public interface IProductoService
{
    Task<List<ProductoDto>> BuscarAsync(
        string? filtro,
        string? categoria,
        CancellationToken cancellationToken = default);

    Task<PaginaDto<ProductoDto>> BuscarPaginaAsync(
        string? filtro,
        string? categoria,
        int pagina = 1,
        int tamanoPagina = 25,
        CancellationToken cancellationToken = default);

    Task<List<string>> ObtenerCategoriasAsync(CancellationToken cancellationToken = default);

    Task<ProductoDto?> ObtenerAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<int>> CrearAsync(
        int usuarioId,
        CrearProductoRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> ActualizarAsync(
        int id,
        ActualizarProductoRequest request,
        CancellationToken cancellationToken = default);
}
