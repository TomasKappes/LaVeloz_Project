using LaVeloz.Application.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Stock;

public sealed class ProductoService : IProductoService
{
    private readonly IInventarioRepository _inventario;

    public ProductoService(IInventarioRepository inventario)
    {
        _inventario = inventario;
    }

    public async Task<List<ProductoDto>> BuscarAsync(
        string? filtro,
        string? categoria,
        CancellationToken cancellationToken = default)
    {
        var productos = await _inventario.BuscarProductosAsync(filtro, categoria, cancellationToken);
        return productos.Select(Mapear).ToList();
    }

    public async Task<PaginaDto<ProductoDto>> BuscarPaginaAsync(
        string? filtro,
        string? categoria,
        int pagina = 1,
        int tamanoPagina = 25,
        CancellationToken cancellationToken = default)
    {
        var paginaNormalizada = Math.Max(1, pagina);
        var tamanoNormalizado = Math.Clamp(tamanoPagina, 1, 100);
        var (items, total) = await _inventario.BuscarProductosPaginaAsync(
            filtro,
            categoria,
            paginaNormalizada,
            tamanoNormalizado,
            cancellationToken);

        return new PaginaDto<ProductoDto>(
            items.Select(Mapear).ToList(),
            total,
            paginaNormalizada,
            tamanoNormalizado);
    }

    public Task<List<string>> ObtenerCategoriasAsync(CancellationToken cancellationToken = default)
    {
        return _inventario.ObtenerCategoriasAsync(cancellationToken);
    }

    public async Task<ProductoDto?> ObtenerAsync(int id, CancellationToken cancellationToken = default)
    {
        var producto = await _inventario.ObtenerProductoAsync(id, cancellationToken);
        return producto is null ? null : Mapear(producto);
    }

    public async Task<Result<int>> CrearAsync(
        int usuarioId,
        CrearProductoRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request) ?? ValidarPrecios(request);
        if (error is not null)
        {
            return Result<int>.Fallo(error);
        }

        var codigo = Normalizador.Codigo(request.Codigo);
        if (await _inventario.ExisteCodigoAsync(codigo, null, cancellationToken))
        {
            return Result<int>.Fallo("Ya existe un producto con ese codigo.");
        }

        var producto = new Producto
        {
            Codigo = codigo,
            Descripcion = request.Descripcion.Trim(),
            Categoria = request.Categoria.Trim(),
            Marca = LimpiarOpcional(request.Marca),
            PrecioCosto = request.PrecioCosto,
            PrecioVenta = request.PrecioVenta,
            StockActual = request.StockInicial,
            StockMinimo = request.StockMinimo,
            Unidad = string.IsNullOrWhiteSpace(request.Unidad) ? "Unidad" : request.Unidad.Trim(),
            Disponibilidad = request.Disponibilidad,
            Activo = true
        };

        MovimientoStock? movimientoInicial = null;
        if (request.StockInicial > 0)
        {
            movimientoInicial = new MovimientoStock
            {
                Producto = producto,
                Tipo = TipoMovimientoStock.Ajuste,
                Motivo = MotivoAjuste.Balance,
                OrigenReferencia = codigo,
                Justificacion = "Carga inicial de stock",
                Cantidad = request.StockInicial,
                StockAntes = 0,
                StockDespues = request.StockInicial,
                UsuarioId = usuarioId,
                Fecha = DateTime.UtcNow
            };
        }

        try
        {
            var id = await _inventario.CrearProductoAsync(producto, movimientoInicial, cancellationToken);
            return Result<int>.Ok(id);
        }
        catch (ConflictoDatosException ex)
        {
            return Result<int>.Fallo(ex.Message);
        }
    }

    public async Task<Result> ActualizarAsync(
        int id,
        ActualizarProductoRequest request,
        CancellationToken cancellationToken = default)
    {
        var error = Validador.Validar(request) ?? ValidarPrecios(request);
        if (error is not null)
        {
            return Result.Fallo(error);
        }

        var codigo = Normalizador.Codigo(request.Codigo);
        if (await _inventario.ExisteCodigoAsync(codigo, id, cancellationToken))
        {
            return Result.Fallo("Ya existe otro producto con ese codigo.");
        }

        var producto = new Producto
        {
            Id = id,
            Codigo = codigo,
            Descripcion = request.Descripcion.Trim(),
            Categoria = request.Categoria.Trim(),
            Marca = LimpiarOpcional(request.Marca),
            PrecioCosto = request.PrecioCosto,
            PrecioVenta = request.PrecioVenta,
            StockMinimo = request.StockMinimo,
            Unidad = string.IsNullOrWhiteSpace(request.Unidad) ? "Unidad" : request.Unidad.Trim(),
            Disponibilidad = request.Disponibilidad,
            Activo = true
        };

        try
        {
            var actualizado = await _inventario.ActualizarProductoAsync(producto, cancellationToken);
            return actualizado
                ? Result.Ok()
                : Result.Fallo("El producto que intentas editar ya no existe.");
        }
        catch (ConflictoDatosException ex)
        {
            return Result.Fallo(ex.Message);
        }
    }

    private static ProductoDto Mapear(Producto producto)
    {
        return new ProductoDto(
            producto.Id,
            producto.Codigo,
            producto.Descripcion,
            producto.Categoria,
            producto.Marca,
            producto.PrecioCosto,
            producto.PrecioVenta,
            producto.StockActual,
            producto.StockMinimo,
            producto.Unidad,
            producto.Disponibilidad,
            producto.Activo);
    }

    private static string? ValidarPrecios(ProductoRequestBase request)
    {
        return request.PrecioCosto < 0 || request.PrecioVenta < 0
            ? "Los precios de costo y venta no pueden ser negativos."
            : null;
    }

    private static string? LimpiarOpcional(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }
}
