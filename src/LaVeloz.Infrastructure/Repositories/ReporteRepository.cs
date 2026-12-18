using LaVeloz.Application.Reportes;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Repositories;

public sealed class ReporteRepository : IReporteRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public ReporteRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<MovimientoCaja>> BuscarMovimientosCajaAsync(
        TipoMovimientoCaja tipo,
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        MedioPago? medioPago,
        OrigenMovimientoCaja? origenTipo,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        IQueryable<MovimientoCaja> query = db.MovimientosCaja
            .AsNoTracking()
            .Include(movimiento => movimiento.Usuario)
            .Where(movimiento =>
                movimiento.Tipo == tipo &&
                movimiento.FechaHora >= desdeUtc &&
                movimiento.FechaHora < hastaExclusivaUtc);

        if (medioPago.HasValue)
        {
            query = query.Where(movimiento => movimiento.MedioPago == medioPago.Value);
        }

        if (origenTipo.HasValue)
        {
            query = query.Where(movimiento => movimiento.OrigenTipo == origenTipo.Value);
        }

        return await query
            .OrderBy(movimiento => movimiento.FechaHora)
            .ThenBy(movimiento => movimiento.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<OrdenTrabajo>> ObtenerOrdenesEntregadasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.OrdenesTrabajo
            .AsNoTracking()
            .AsSplitQuery()
            .Include(orden => orden.Repuestos)
            .Include(orden => orden.Presupuestos)
                .ThenInclude(presupuesto => presupuesto.Items)
            .Where(orden =>
                orden.Estado == EstadoOrdenTrabajo.Entregado &&
                orden.FechaEntregado >= desdeUtc &&
                orden.FechaEntregado < hastaExclusivaUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Venta>> ObtenerVentasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Ventas
            .AsNoTracking()
            .Include(venta => venta.Items)
            .Where(venta => venta.Fecha >= desdeUtc && venta.Fecha < hastaExclusivaUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Producto>> ObtenerProductosActivosAsync(
        string? categoria,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        IQueryable<Producto> query = db.Productos
            .AsNoTracking()
            .Where(producto => producto.Activo);

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            var categoriaNormalizada = categoria.Trim();
            query = query.Where(producto => producto.Categoria == categoriaNormalizada);
        }

        return await query
            .OrderBy(producto => producto.Descripcion)
            .ToListAsync(cancellationToken);
    }
}
