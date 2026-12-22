using LaVeloz.Application.Caja;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Repositories;

public sealed class CajaRepository : ICajaRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public CajaRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<Caja?> ObtenerAbiertaAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await QueryCajaCompleta(db)
            .Where(caja => caja.Estado == EstadoCaja.Abierta)
            .OrderByDescending(caja => caja.Fecha)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Caja?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await QueryCajaCompleta(db)
            .FirstOrDefaultAsync(caja => caja.Id == id, cancellationToken);
    }

    public async Task<Caja?> ObtenerPorFechaAsync(DateOnly fecha, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        var (desde, hasta) = RangoFecha(fecha);

        return await QueryCajaCompleta(db)
            .Where(caja => caja.Fecha >= desde && caja.Fecha < hasta)
            .OrderByDescending(caja => caja.Fecha)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<MovimientoCaja?> ObtenerMovimientoAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.MovimientosCaja
            .AsNoTracking()
            .Include(movimiento => movimiento.Usuario)
            .FirstOrDefaultAsync(movimiento => movimiento.Id == id, cancellationToken);
    }

    public async Task<Venta?> ObtenerVentaPorCodigoAsync(
        string codigo,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Ventas
            .AsNoTracking()
            .Include(venta => venta.Cliente)
            .Include(venta => venta.Items)
                .ThenInclude(item => item.Producto)
            .FirstOrDefaultAsync(venta => venta.Codigo == codigo, cancellationToken);
    }

    public async Task<OrdenTrabajo?> ObtenerOrdenPorCodigoAsync(
        string codigo,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.OrdenesTrabajo
            .AsNoTracking()
            .AsSplitQuery()
            .Include(orden => orden.Cliente)
            .Include(orden => orden.Rodado)
            .Include(orden => orden.Repuestos)
                .ThenInclude(repuesto => repuesto.Producto)
            .Include(orden => orden.Presupuestos)
                .ThenInclude(presupuesto => presupuesto.Items)
            .FirstOrDefaultAsync(orden => orden.Codigo == codigo, cancellationToken);
    }

    public async Task<bool> ExisteAbiertaAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.Cajas.AnyAsync(caja => caja.Estado == EstadoCaja.Abierta, cancellationToken);
    }

    public async Task<bool> ExisteFechaAsync(DateOnly fecha, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        var (desde, hasta) = RangoFecha(fecha);

        return await db.Cajas.AnyAsync(
            caja => caja.Fecha >= desde && caja.Fecha < hasta,
            cancellationToken);
    }

    public async Task<Caja> AbrirAsync(Caja caja, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        db.Cajas.Add(caja);
        await db.SaveChangesAsync(cancellationToken);
        return caja;
    }

    public async Task<bool> RegistrarMovimientoAsync(
        int cajaId,
        MovimientoCaja movimiento,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var caja = await db.Cajas.FirstOrDefaultAsync(
            candidato => candidato.Id == cajaId,
            cancellationToken);

        if (caja is null)
        {
            return false;
        }

        if (caja.Estado != EstadoCaja.Abierta)
        {
            throw new InvalidOperationException("La caja ya esta cerrada; no se pueden registrar movimientos.");
        }

        movimiento.CajaId = caja.Id;
        db.MovimientosCaja.Add(movimiento);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> CerrarAsync(
        int cajaId,
        decimal declaradoEfectivo,
        decimal declaradoTarjeta,
        decimal declaradoTransferencia,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var caja = await db.Cajas.FirstOrDefaultAsync(
            candidato => candidato.Id == cajaId,
            cancellationToken);

        if (caja is null)
        {
            return false;
        }

        caja.Cerrar(declaradoEfectivo, declaradoTarjeta, declaradoTransferencia);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ReabrirAsync(
        int cajaId,
        int usuarioId,
        DateTime fechaReapertura,
        DateOnly fechaActual,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var caja = await db.Cajas.FirstOrDefaultAsync(
            candidato => candidato.Id == cajaId,
            cancellationToken);

        if (caja is null)
        {
            return false;
        }

        caja.Reabrir(usuarioId, fechaReapertura, fechaActual);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static IQueryable<Caja> QueryCajaCompleta(AppDbContext db)
    {
        return db.Cajas
            .AsNoTracking()
            .AsSplitQuery()
            .Include(caja => caja.Movimientos)
                .ThenInclude(movimiento => movimiento.Usuario);
    }

    private static (DateTime Desde, DateTime Hasta) RangoFecha(DateOnly fecha)
    {
        var desde = fecha.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        return (desde, desde.AddDays(1));
    }
}
