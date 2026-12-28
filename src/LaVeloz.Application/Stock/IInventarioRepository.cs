using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Stock;

public interface IInventarioRepository
{
    Task<List<Producto>> BuscarProductosAsync(
        string? filtro,
        string? categoria,
        CancellationToken cancellationToken = default);

    Task<(List<Producto> Items, int Total)> BuscarProductosPaginaAsync(
        string? filtro,
        string? categoria,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default);

    Task<List<string>> ObtenerCategoriasAsync(CancellationToken cancellationToken = default);

    Task<Producto?> ObtenerProductoAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExisteCodigoAsync(
        string codigo,
        int? excluirId,
        CancellationToken cancellationToken = default);

    Task<int> CrearProductoAsync(
        Producto producto,
        MovimientoStock? movimientoInicial,
        CancellationToken cancellationToken = default);

    Task<bool> ActualizarProductoAsync(
        Producto producto,
        CancellationToken cancellationToken = default);

    Task<List<Producto>> ObtenerProductosReposicionAsync(
        string? filtro,
        string? categoria,
        CancellationToken cancellationToken = default);

    Task<bool> ActualizarStockMinimoAsync(
        int productoId,
        int stockMinimo,
        CancellationToken cancellationToken = default);

    Task<MovimientoStock?> RegistrarAjusteAsync(
        int productoId,
        int conteoFisico,
        MotivoAjuste motivo,
        string justificacion,
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<List<MovimientoStock>> BuscarMovimientosAsync(
        string? filtroProducto,
        TipoMovimientoStock? tipo,
        DateOnly? desde,
        DateOnly? hasta,
        int? productoId = null,
        CancellationToken cancellationToken = default);

    Task<(List<MovimientoStock> Items, int Total)> BuscarMovimientosPaginaAsync(
        string? filtroProducto,
        TipoMovimientoStock? tipo,
        DateOnly? desde,
        DateOnly? hasta,
        int pagina,
        int tamanoPagina,
        int? productoId = null,
        CancellationToken cancellationToken = default);
}
