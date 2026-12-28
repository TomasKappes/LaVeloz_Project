using LaVeloz.Application.Common;
using LaVeloz.Application.Stock;
using LaVeloz.Domain.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Repositories;

public sealed class InventarioRepository : IInventarioRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public InventarioRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Producto>> BuscarProductosAsync(
        string? filtro,
        string? categoria,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var query = AplicarFiltroProductos(db.Productos.AsNoTracking(), filtro, categoria);

        return await query
            .OrderBy(producto => producto.Descripcion)
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<Producto> Items, int Total)> BuscarProductosPaginaAsync(
        string? filtro,
        string? categoria,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var query = AplicarFiltroProductos(db.Productos.AsNoTracking(), filtro, categoria);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(producto => producto.Descripcion)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    private static IQueryable<Producto> AplicarFiltroProductos(
        IQueryable<Producto> query,
        string? filtro,
        string? categoria)
    {
        query = query.Where(producto => producto.Activo);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLowerInvariant();
            query = query.Where(producto =>
                producto.Codigo.ToLower().Contains(texto) ||
                producto.Descripcion.ToLower().Contains(texto));
        }

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            var categoriaNormalizada = categoria.Trim();
            query = query.Where(producto => producto.Categoria == categoriaNormalizada);
        }

        return query;
    }

    public async Task<List<string>> ObtenerCategoriasAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Productos
            .AsNoTracking()
            .Where(producto => producto.Activo)
            .Select(producto => producto.Categoria)
            .Distinct()
            .OrderBy(categoria => categoria)
            .ToListAsync(cancellationToken);
    }

    public async Task<Producto?> ObtenerProductoAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(producto => producto.Id == id, cancellationToken);
    }

    public async Task<bool> ExisteCodigoAsync(
        string codigo,
        int? excluirId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        var normalizado = Normalizador.Codigo(codigo);

        return await db.Productos.AnyAsync(
            producto => producto.Codigo == normalizado && (excluirId == null || producto.Id != excluirId),
            cancellationToken);
    }

    public async Task<int> CrearProductoAsync(
        Producto producto,
        MovimientoStock? movimientoInicial,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        producto.Codigo = Normalizador.Codigo(producto.Codigo);
        db.Productos.Add(producto);

        if (movimientoInicial is not null)
        {
            movimientoInicial.Producto = producto;
            db.MovimientosStock.Add(movimientoInicial);
        }

        // Un unico SaveChanges: producto + movimiento inicial se guardan
        // en la misma transaccion (si falla uno, no queda nada a medias).
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictoDatosException("Ya existe un producto con ese codigo.");
        }

        return producto.Id;
    }

    public async Task<bool> ActualizarProductoAsync(
        Producto producto,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var existente = await db.Productos.FirstOrDefaultAsync(
            candidato => candidato.Id == producto.Id,
            cancellationToken);

        if (existente is null)
        {
            return false;
        }

        // StockActual no se toca en la edicion: solo cambia por ajustes o movimientos.
        existente.Codigo = Normalizador.Codigo(producto.Codigo);
        existente.Descripcion = producto.Descripcion;
        existente.Categoria = producto.Categoria;
        existente.Marca = producto.Marca;
        existente.PrecioCosto = producto.PrecioCosto;
        existente.PrecioVenta = producto.PrecioVenta;
        existente.StockMinimo = producto.StockMinimo;
        existente.Unidad = producto.Unidad;
        existente.Disponibilidad = producto.Disponibilidad;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictoDatosException("Ya existe otro producto con ese codigo.");
        }

        return true;
    }

    public async Task<List<Producto>> ObtenerProductosReposicionAsync(
        string? filtro,
        string? categoria,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        IQueryable<Producto> query = db.Productos
            .AsNoTracking()
            .Where(producto => producto.Activo && producto.StockActual <= producto.StockMinimo);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLowerInvariant();
            query = query.Where(producto =>
                producto.Codigo.ToLower().Contains(texto) ||
                producto.Descripcion.ToLower().Contains(texto));
        }

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            var categoriaNormalizada = categoria.Trim();
            query = query.Where(producto => producto.Categoria == categoriaNormalizada);
        }

        return await query
            .OrderBy(producto => producto.StockActual)
            .ThenBy(producto => producto.Descripcion)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ActualizarStockMinimoAsync(
        int productoId,
        int stockMinimo,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var producto = await db.Productos.FirstOrDefaultAsync(
            candidato => candidato.Id == productoId,
            cancellationToken);

        if (producto is null)
        {
            return false;
        }

        producto.StockMinimo = stockMinimo;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<MovimientoStock?> RegistrarAjusteAsync(
        int productoId,
        int conteoFisico,
        MotivoAjuste motivo,
        string justificacion,
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var productos = await db.Productos
            .FromSqlInterpolated($"SELECT * FROM producto WHERE id = {productoId} FOR UPDATE")
            .ToListAsync(cancellationToken);
        var producto = productos.FirstOrDefault();

        if (producto is null)
        {
            return null;
        }

        var stockAntes = producto.StockActual;
        producto.StockActual = conteoFisico;

        var movimiento = new MovimientoStock
        {
            ProductoId = producto.Id,
            Tipo = TipoMovimientoStock.Ajuste,
            Motivo = motivo,
            Justificacion = justificacion,
            Cantidad = conteoFisico - stockAntes,
            StockAntes = stockAntes,
            StockDespues = conteoFisico,
            UsuarioId = usuarioId,
            Fecha = DateTime.UtcNow
        };

        db.MovimientosStock.Add(movimiento);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return movimiento;
    }

    public async Task<List<MovimientoStock>> BuscarMovimientosAsync(
        string? filtroProducto,
        TipoMovimientoStock? tipo,
        DateOnly? desde,
        DateOnly? hasta,
        int? productoId = null,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var query = AplicarFiltroMovimientos(
            db.MovimientosStock.AsNoTracking(),
            filtroProducto,
            tipo,
            desde,
            hasta,
            productoId);

        return await query
            .Include(movimiento => movimiento.Producto)
            .Include(movimiento => movimiento.Usuario)
            .OrderByDescending(movimiento => movimiento.Fecha)
            .ThenByDescending(movimiento => movimiento.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<MovimientoStock> Items, int Total)> BuscarMovimientosPaginaAsync(
        string? filtroProducto,
        TipoMovimientoStock? tipo,
        DateOnly? desde,
        DateOnly? hasta,
        int pagina,
        int tamanoPagina,
        int? productoId = null,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var query = AplicarFiltroMovimientos(
            db.MovimientosStock.AsNoTracking(),
            filtroProducto,
            tipo,
            desde,
            hasta,
            productoId);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(movimiento => movimiento.Producto)
            .Include(movimiento => movimiento.Usuario)
            .OrderByDescending(movimiento => movimiento.Fecha)
            .ThenByDescending(movimiento => movimiento.Id)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    private static IQueryable<MovimientoStock> AplicarFiltroMovimientos(
        IQueryable<MovimientoStock> query,
        string? filtroProducto,
        TipoMovimientoStock? tipo,
        DateOnly? desde,
        DateOnly? hasta,
        int? productoId)
    {
        if (!string.IsNullOrWhiteSpace(filtroProducto))
        {
            var texto = filtroProducto.Trim().ToLowerInvariant();
            query = query.Where(movimiento =>
                movimiento.Producto.Codigo.ToLower().Contains(texto) ||
                movimiento.Producto.Descripcion.ToLower().Contains(texto));
        }

        if (tipo.HasValue)
        {
            query = query.Where(movimiento => movimiento.Tipo == tipo.Value);
        }

        if (productoId.HasValue)
        {
            query = query.Where(movimiento => movimiento.ProductoId == productoId.Value);
        }

        if (desde.HasValue)
        {
            var desdeUtc = FechaNegocio.InicioDiaUtc(desde.Value);
            query = query.Where(movimiento => movimiento.Fecha >= desdeUtc);
        }

        if (hasta.HasValue)
        {
            var hastaExclusivaUtc = FechaNegocio.InicioDiaUtc(hasta.Value.AddDays(1));
            query = query.Where(movimiento => movimiento.Fecha < hastaExclusivaUtc);
        }

        return query;
    }
}
