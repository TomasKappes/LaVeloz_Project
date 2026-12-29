using LaVeloz.Application.Reportes;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Repositories;

public sealed class BalanceRepository : IBalanceRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public BalanceRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Venta>> ObtenerVentasAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        // AsSplitQuery evita el producto cartesiano entre items y productos
        // cuando una venta tiene varios articulos.
        return await db.Ventas
            .AsNoTracking()
            .AsSplitQuery()
            .Include(venta => venta.Items)
                .ThenInclude(item => item.Producto)
            .Where(venta => venta.Fecha >= desdeUtc && venta.Fecha < hastaExclusivaUtc)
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
                .ThenInclude(repuesto => repuesto.Producto)
            .Include(orden => orden.Presupuestos)
                .ThenInclude(presupuesto => presupuesto.Items)
            .Where(orden =>
                orden.Estado == EstadoOrdenTrabajo.Entregado &&
                orden.FechaEntregado >= desdeUtc &&
                orden.FechaEntregado < hastaExclusivaUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<MovimientoCaja>> ObtenerMovimientosEgresoAsync(
        DateTime desdeUtc,
        DateTime hastaExclusivaUtc,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        // Solo Gasto, Otro y Retiro participan del resultado o se informan
        // aparte. En v1.0 no existe un origen Compra (se registra por ajuste
        // de stock); si se agrega en v2.0 debera excluirse del resultado.
        return await db.MovimientosCaja
            .AsNoTracking()
            .Where(movimiento =>
                movimiento.Tipo == TipoMovimientoCaja.Egreso &&
                movimiento.FechaHora >= desdeUtc &&
                movimiento.FechaHora < hastaExclusivaUtc &&
                (movimiento.OrigenTipo == OrigenMovimientoCaja.Gasto ||
                 movimiento.OrigenTipo == OrigenMovimientoCaja.Otro ||
                 movimiento.OrigenTipo == OrigenMovimientoCaja.Retiro))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<MovimientoCaja>> ObtenerCobrosTallerAsync(
        IReadOnlyCollection<string> codigosOrden,
        CancellationToken cancellationToken = default)
    {
        if (codigosOrden.Count == 0)
        {
            return [];
        }

        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        // La OT no guarda el medio de pago: se obtiene del movimiento de caja
        // generado al liquidarla, enlazado por OrigenReferencia = Codigo de OT.
        return await db.MovimientosCaja
            .AsNoTracking()
            .Where(movimiento =>
                movimiento.Tipo == TipoMovimientoCaja.Ingreso &&
                movimiento.OrigenTipo == OrigenMovimientoCaja.CobroTaller &&
                movimiento.OrigenReferencia != null &&
                codigosOrden.Contains(movimiento.OrigenReferencia))
            .ToListAsync(cancellationToken);
    }
}
