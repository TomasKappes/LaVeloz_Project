using LaVeloz.Application.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Stock;

public sealed class StockService : IStockService
{
    private readonly IInventarioRepository _inventario;

    public StockService(IInventarioRepository inventario)
    {
        _inventario = inventario;
    }

    public async Task<List<ProductoReposicionDto>> ObtenerReposicionAsync(
        string? filtro,
        string? categoria,
        CancellationToken cancellationToken = default)
    {
        var productos = await _inventario.ObtenerProductosReposicionAsync(filtro, categoria, cancellationToken);

        return productos
            .Select(producto => new ProductoReposicionDto(
                producto.Id,
                producto.Codigo,
                producto.Descripcion,
                producto.Categoria,
                producto.StockActual,
                producto.StockMinimo,
                CalcularNivel(producto)))
            .ToList();
    }

    public async Task<Result> ConfigurarStockMinimoAsync(
        ConfigurarStockMinimoRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result.Fallo(error);
        }

        var actualizado = await _inventario.ActualizarStockMinimoAsync(
            request.ProductoId,
            request.NuevoStockMinimo,
            cancellationToken);

        return actualizado
            ? Result.Ok()
            : Result.Fallo("El producto seleccionado no existe.");
    }

    public async Task<Result<int>> RegistrarAjusteAsync(
        int usuarioId,
        RegistrarAjusteRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request);
        if (error is not null)
        {
            return Result<int>.Fallo(error);
        }

        var producto = await _inventario.ObtenerProductoAsync(request.ProductoId, cancellationToken);
        if (producto is null)
        {
            return Result<int>.Fallo("El producto seleccionado no existe.");
        }

        if (producto.StockActual == request.ConteoFisico)
        {
            return Result<int>.Fallo("El conteo fisico coincide con el stock del sistema; no hay diferencia para ajustar.");
        }

        var movimiento = await _inventario.RegistrarAjusteAsync(
            request.ProductoId,
            request.ConteoFisico,
            request.Motivo,
            request.Justificacion.Trim(),
            usuarioId,
            cancellationToken);

        return movimiento is null
            ? Result<int>.Fallo("No se pudo registrar el ajuste porque el producto ya no existe.")
            : Result<int>.Ok(movimiento.Id);
    }

    public async Task<List<MovimientoStockDto>> BuscarMovimientosAsync(
        string? filtroProducto,
        TipoMovimientoStock? tipo,
        DateOnly? desde,
        DateOnly? hasta,
        int? productoId = null,
        CancellationToken cancellationToken = default)
    {
        var movimientos = await _inventario.BuscarMovimientosAsync(
            filtroProducto,
            tipo,
            desde,
            hasta,
            productoId,
            cancellationToken);

        return movimientos.Select(MapearMovimiento).ToList();
    }

    public async Task<PaginaDto<MovimientoStockDto>> BuscarMovimientosPaginaAsync(
        string? filtroProducto,
        TipoMovimientoStock? tipo,
        DateOnly? desde,
        DateOnly? hasta,
        int pagina = 1,
        int tamanoPagina = 25,
        int? productoId = null,
        CancellationToken cancellationToken = default)
    {
        var paginaNormalizada = Math.Max(1, pagina);
        var tamanoNormalizado = Math.Clamp(tamanoPagina, 1, 100);
        var (items, total) = await _inventario.BuscarMovimientosPaginaAsync(
            filtroProducto,
            tipo,
            desde,
            hasta,
            paginaNormalizada,
            tamanoNormalizado,
            productoId,
            cancellationToken);

        return new PaginaDto<MovimientoStockDto>(
            items.Select(MapearMovimiento).ToList(),
            total,
            paginaNormalizada,
            tamanoNormalizado);
    }

    private static MovimientoStockDto MapearMovimiento(MovimientoStock movimiento)
    {
        return new MovimientoStockDto(
            movimiento.Id,
            movimiento.Fecha,
            movimiento.ProductoId,
            movimiento.Producto.Codigo,
            movimiento.Producto.Descripcion,
            movimiento.Tipo,
            movimiento.Motivo,
            movimiento.OrigenReferencia,
            movimiento.Justificacion,
            movimiento.Cantidad,
            movimiento.StockAntes,
            movimiento.StockDespues,
            movimiento.UsuarioId,
            movimiento.Usuario.Nombre);
    }

    private static NivelStock CalcularNivel(Producto producto)
    {
        if (producto.StockActual == 0)
        {
            return NivelStock.Agotado;
        }

        if (producto.StockActual < producto.StockMinimo)
        {
            return NivelStock.Critico;
        }

        if (producto.StockActual == producto.StockMinimo)
        {
            return NivelStock.EnElLimite;
        }

        return NivelStock.Disponible;
    }
}
