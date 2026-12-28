using LaVeloz.Application.Common;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Stock;

public interface IStockService
{
    Task<List<ProductoReposicionDto>> ObtenerReposicionAsync(
        string? filtro,
        string? categoria,
        CancellationToken cancellationToken = default);

    Task<Result> ConfigurarStockMinimoAsync(
        ConfigurarStockMinimoRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<int>> RegistrarAjusteAsync(
        int usuarioId,
        RegistrarAjusteRequest request,
        CancellationToken cancellationToken = default);

    Task<List<MovimientoStockDto>> BuscarMovimientosAsync(
        string? filtroProducto,
        TipoMovimientoStock? tipo,
        DateOnly? desde,
        DateOnly? hasta,
        int? productoId = null,
        CancellationToken cancellationToken = default);

    Task<PaginaDto<MovimientoStockDto>> BuscarMovimientosPaginaAsync(
        string? filtroProducto,
        TipoMovimientoStock? tipo,
        DateOnly? desde,
        DateOnly? hasta,
        int pagina = 1,
        int tamanoPagina = 25,
        int? productoId = null,
        CancellationToken cancellationToken = default);
}
