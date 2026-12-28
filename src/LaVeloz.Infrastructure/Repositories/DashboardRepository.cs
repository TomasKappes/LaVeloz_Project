using LaVeloz.Application.Dashboard;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Repositories;

public sealed class DashboardRepository : IDashboardRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public DashboardRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Venta>> ObtenerVentasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Ventas
            .AsNoTracking()
            .Include(venta => venta.Cliente)
            .Where(venta => venta.Fecha >= desdeUtc && venta.Fecha < hastaExclusivaUtc)
            .OrderByDescending(venta => venta.Fecha)
            .ThenByDescending(venta => venta.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> ContarEntregasPendientesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.OrdenesTrabajo
            .AsNoTracking()
            .CountAsync(orden => orden.Estado == EstadoOrdenTrabajo.Finalizado, cancellationToken);
    }

    public async Task<(decimal Total, int Cantidad)> ObtenerCobrosDiaAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var query = db.MovimientosCaja
            .AsNoTracking()
            .Where(movimiento =>
                movimiento.Tipo == TipoMovimientoCaja.Ingreso &&
                movimiento.FechaHora >= desdeUtc &&
                movimiento.FechaHora < hastaExclusivaUtc);

        var cantidad = await query.CountAsync(cancellationToken);
        var total = await query.SumAsync(movimiento => (decimal?)movimiento.Importe, cancellationToken) ?? 0m;
        return (total, cantidad);
    }

    public async Task<int> ContarVentasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Ventas
            .AsNoTracking()
            .CountAsync(
                venta => venta.Fecha >= desdeUtc && venta.Fecha < hastaExclusivaUtc,
                cancellationToken);
    }

    public async Task<int> ContarOrdenesEntregadasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.OrdenesTrabajo
            .AsNoTracking()
            .CountAsync(
                orden => orden.Estado == EstadoOrdenTrabajo.Entregado &&
                         orden.FechaEntregado >= desdeUtc &&
                         orden.FechaEntregado < hastaExclusivaUtc,
                cancellationToken);
    }
}
