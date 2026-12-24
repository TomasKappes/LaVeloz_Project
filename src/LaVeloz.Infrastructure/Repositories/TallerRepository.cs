using LaVeloz.Application.Common;
using LaVeloz.Application.Taller;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Repositories;

public sealed class TallerRepository : ITallerRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public TallerRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<OrdenTrabajo?> ObtenerOrdenAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        return await QueryOrdenCompleta(db)
            .FirstOrDefaultAsync(orden => orden.Id == id, cancellationToken);
    }

    public async Task<List<OrdenTrabajo>> BuscarOrdenesAsync(
        string? filtro,
        IReadOnlyCollection<EstadoOrdenTrabajo>? estados,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        IQueryable<OrdenTrabajo> query = db.OrdenesTrabajo
            .AsNoTracking()
            .Include(orden => orden.Cliente)
            .Include(orden => orden.Rodado)
            .Include(orden => orden.Mecanico);

        if (estados is { Count: > 0 })
        {
            var estadosLista = estados.ToList();
            query = query.Where(orden => estadosLista.Contains(orden.Estado));
        }

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLowerInvariant();
            query = query.Where(orden =>
                orden.Codigo.ToLower().Contains(texto) ||
                orden.Cliente.Nombre.ToLower().Contains(texto) ||
                orden.Rodado.Marca.ToLower().Contains(texto) ||
                orden.Rodado.Modelo.ToLower().Contains(texto));
        }

        return await query
            .OrderByDescending(orden => orden.FechaIngreso)
            .ThenByDescending(orden => orden.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<OrdenTrabajo> CrearOrdenAsync(
        OrdenTrabajo orden,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var numero = await ContadorCodigoStore.SiguienteAsync(
            db,
            ContadorCodigoStore.OrdenTrabajo,
            cancellationToken);

        orden.Codigo = $"OT-{numero:D4}";
        db.OrdenesTrabajo.Add(orden);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictoDatosException("No se pudo generar un codigo unico para la OT. Reintenta la operacion.");
        }

        await transaction.CommitAsync(cancellationToken);
        return orden;
    }

    public async Task<bool> RegistrarDiagnosticoAsync(
        int ordenId,
        string diagnostico,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await db.OrdenesTrabajo.FirstOrDefaultAsync(
            candidato => candidato.Id == ordenId,
            cancellationToken);

        if (orden is null)
        {
            return false;
        }

        orden.RegistrarDiagnostico(diagnostico);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> GuardarPresupuestoAsync(
        int ordenId,
        Presupuesto presupuesto,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await db.OrdenesTrabajo
            .Include(candidato => candidato.Presupuestos)
            .ThenInclude(actual => actual.Items)
            .FirstOrDefaultAsync(candidato => candidato.Id == ordenId, cancellationToken);

        if (orden is null)
        {
            return false;
        }

        var existente = orden.Presupuestos
            .OrderByDescending(actual => actual.Version)
            .FirstOrDefault();

        if (existente is null)
        {
            presupuesto.OrdenTrabajoId = orden.Id;
            db.Presupuestos.Add(presupuesto);
        }
        else
        {
            if (existente.Estado == EstadoPresupuesto.Aprobado)
            {
                throw new InvalidOperationException("El presupuesto ya fue aprobado y no se puede modificar.");
            }

            if (existente.Estado == EstadoPresupuesto.Rechazado)
            {
                existente.Reabrir();
            }

            db.PresupuestosItems.RemoveRange(existente.Items);
            existente.Items.Clear();
            existente.Justificacion = presupuesto.Justificacion;

            foreach (var item in presupuesto.Items)
            {
                item.Id = 0;
                item.PresupuestoId = 0;
                item.Presupuesto = null!;
                existente.Items.Add(item);
            }

            existente.RecalcularTotales();
        }

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> EnviarPresupuestoAsync(int ordenId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await db.OrdenesTrabajo
            .Include(candidato => candidato.Presupuestos)
            .ThenInclude(presupuesto => presupuesto.Items)
            .FirstOrDefaultAsync(candidato => candidato.Id == ordenId, cancellationToken);

        if (orden is null)
        {
            return false;
        }

        var presupuesto = orden.Presupuestos
            .OrderByDescending(candidato => candidato.Version)
            .FirstOrDefault();

        if (presupuesto is null)
        {
            throw new InvalidOperationException("La OT no tiene un presupuesto guardado.");
        }

        if (presupuesto.Items.Count == 0)
        {
            throw new InvalidOperationException("El presupuesto debe tener al menos un item.");
        }

        if (presupuesto.Estado != EstadoPresupuesto.Pendiente)
        {
            throw new InvalidOperationException("El presupuesto no esta pendiente de aprobacion.");
        }

        orden.EnviarPresupuesto();
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> AprobarPresupuestoAsync(int ordenId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await CargarOrdenConPresupuestosAsync(db, ordenId, cancellationToken);
        if (orden is null)
        {
            return false;
        }

        var presupuesto = ObtenerUltimoPresupuesto(orden);
        if (presupuesto is null)
        {
            throw new InvalidOperationException("La OT no tiene un presupuesto guardado.");
        }

        presupuesto.Aprobar();
        orden.AprobarPresupuesto();
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RechazarPresupuestoAsync(int ordenId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await CargarOrdenConPresupuestosAsync(db, ordenId, cancellationToken);
        if (orden is null)
        {
            return false;
        }

        var presupuesto = ObtenerUltimoPresupuesto(orden);
        if (presupuesto is null)
        {
            throw new InvalidOperationException("La OT no tiene un presupuesto guardado.");
        }

        presupuesto.Rechazar();
        orden.RechazarPresupuesto();
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> AsignarRepuestoAsync(
        int ordenId,
        int productoId,
        int cantidad,
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var orden = await BloquearOrdenAsync(db, ordenId, cancellationToken);
        if (orden is null)
        {
            return false;
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            throw new InvalidOperationException("Solo se pueden asignar repuestos a una OT en reparacion.");
        }

        var yaAsignado = await db.OrdenesTrabajoRepuestos.AnyAsync(
            repuesto => repuesto.OrdenTrabajoId == ordenId && repuesto.ProductoId == productoId,
            cancellationToken);

        if (yaAsignado)
        {
            throw new InvalidOperationException("El repuesto ya esta asignado a esta OT.");
        }

        var producto = await BloquearProductoAsync(db, productoId, cancellationToken);
        if (producto is null || !producto.Activo)
        {
            throw new InvalidOperationException("El producto seleccionado no existe o esta inactivo.");
        }

        if (producto.Disponibilidad == DisponibilidadProducto.Venta)
        {
            throw new InvalidOperationException("El producto no esta disponible para taller.");
        }

        if (producto.StockActual < cantidad)
        {
            throw new InvalidOperationException(
                $"Stock insuficiente para {producto.Descripcion}. Disponible: {producto.StockActual}.");
        }

        var stockAntes = producto.StockActual;
        producto.StockActual -= cantidad;

        db.OrdenesTrabajoRepuestos.Add(new OrdenTrabajoRepuesto
        {
            OrdenTrabajoId = orden.Id,
            ProductoId = producto.Id,
            Cantidad = cantidad,
            PrecioUnitario = producto.PrecioVenta
        });

        db.MovimientosStock.Add(new MovimientoStock
        {
            ProductoId = producto.Id,
            Tipo = TipoMovimientoStock.SalidaOt,
            OrigenReferencia = orden.Codigo,
            Justificacion = $"Asignacion a {orden.Codigo}",
            Cantidad = -cantidad,
            StockAntes = stockAntes,
            StockDespues = producto.StockActual,
            UsuarioId = usuarioId,
            Fecha = DateTime.UtcNow
        });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> QuitarRepuestoAsync(
        int ordenId,
        int repuestoId,
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var orden = await BloquearOrdenAsync(db, ordenId, cancellationToken);
        if (orden is null)
        {
            return false;
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            throw new InvalidOperationException("Solo se pueden quitar repuestos de una OT en reparacion.");
        }

        var repuesto = await db.OrdenesTrabajoRepuestos.FirstOrDefaultAsync(
            candidato => candidato.Id == repuestoId && candidato.OrdenTrabajoId == ordenId,
            cancellationToken);

        if (repuesto is null)
        {
            return false;
        }

        var producto = await BloquearProductoAsync(db, repuesto.ProductoId, cancellationToken);
        if (producto is null)
        {
            throw new InvalidOperationException("El producto del repuesto ya no existe.");
        }

        var stockAntes = producto.StockActual;
        producto.StockActual += repuesto.Cantidad;

        db.MovimientosStock.Add(new MovimientoStock
        {
            ProductoId = producto.Id,
            Tipo = TipoMovimientoStock.Reversa,
            OrigenReferencia = orden.Codigo,
            Justificacion = $"Reversion por quita de repuesto de {orden.Codigo}",
            Cantidad = repuesto.Cantidad,
            StockAntes = stockAntes,
            StockDespues = producto.StockActual,
            UsuarioId = usuarioId,
            Fecha = DateTime.UtcNow
        });

        db.OrdenesTrabajoRepuestos.Remove(repuesto);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<int> AgregarTareaAsync(
        int ordenId,
        string tarea,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await db.OrdenesTrabajo.FirstOrDefaultAsync(
            candidato => candidato.Id == ordenId,
            cancellationToken);

        if (orden is null)
        {
            throw new InvalidOperationException("La orden de trabajo no existe.");
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            throw new InvalidOperationException("Solo se pueden agregar tareas a una OT en reparacion.");
        }

        var nueva = new OrdenTrabajoTarea
        {
            OrdenTrabajoId = orden.Id,
            Tarea = tarea
        };

        db.OrdenesTrabajoTareas.Add(nueva);
        await db.SaveChangesAsync(cancellationToken);
        return nueva.Id;
    }

    public async Task<bool> IniciarTareaAsync(
        int ordenId,
        int tareaId,
        CancellationToken cancellationToken = default)
    {
        return await CambiarTareaAsync(
            ordenId,
            tareaId,
            tarea => tarea.Iniciar(),
            cancellationToken);
    }

    public async Task<bool> MarcarTareaHechaAsync(
        int ordenId,
        int tareaId,
        CancellationToken cancellationToken = default)
    {
        return await CambiarTareaAsync(
            ordenId,
            tareaId,
            tarea => tarea.MarcarHecha(),
            cancellationToken);
    }

    public async Task<bool> FinalizarOrdenAsync(int ordenId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await db.OrdenesTrabajo.FirstOrDefaultAsync(
            candidato => candidato.Id == ordenId,
            cancellationToken);

        if (orden is null)
        {
            return false;
        }

        orden.Finalizar();
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int?> AgregarManoObraAsync(
        int ordenId,
        string descripcion,
        int cantidad,
        decimal precioUnitario,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await db.OrdenesTrabajo
            .Include(candidato => candidato.Presupuestos)
            .ThenInclude(presupuesto => presupuesto.Items)
            .FirstOrDefaultAsync(candidato => candidato.Id == ordenId, cancellationToken);

        if (orden is null)
        {
            return null;
        }

        var existente = orden.Presupuestos
            .OrderByDescending(presupuesto => presupuesto.Version)
            .ThenByDescending(presupuesto => presupuesto.FechaCreacion)
            .FirstOrDefault();

        if (existente is not null && existente.Estado == EstadoPresupuesto.Aprobado)
        {
            throw new InvalidOperationException("El presupuesto ya fue aprobado y no se puede modificar.");
        }

        var presupuesto = existente ?? new Presupuesto
        {
            OrdenTrabajoId = orden.Id,
            Version = 1
        };

        var item = new PresupuestoItem
        {
            Tipo = TipoItemPresupuesto.ManoObra,
            Descripcion = descripcion,
            Cantidad = cantidad,
            PrecioUnitario = precioUnitario
        };
        item.RecalcularSubtotal();

        presupuesto.Items.Add(item);
        presupuesto.RecalcularTotales();

        if (existente is null)
        {
            db.Presupuestos.Add(presupuesto);
        }

        await db.SaveChangesAsync(cancellationToken);
        return item.Id;
    }

    public async Task<bool> QuitarManoObraAsync(
        int ordenId,
        int itemId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await db.OrdenesTrabajo
            .Include(candidato => candidato.Presupuestos)
            .ThenInclude(presupuesto => presupuesto.Items)
            .FirstOrDefaultAsync(candidato => candidato.Id == ordenId, cancellationToken);

        if (orden is null)
        {
            return false;
        }

        var presupuesto = orden.Presupuestos
            .OrderByDescending(candidato => candidato.Version)
            .ThenByDescending(candidato => candidato.FechaCreacion)
            .FirstOrDefault();

        if (presupuesto is null)
        {
            return false;
        }

        if (presupuesto.Estado == EstadoPresupuesto.Aprobado)
        {
            throw new InvalidOperationException("El presupuesto ya fue aprobado y no se puede modificar.");
        }

        var item = presupuesto.Items.FirstOrDefault(
            candidato => candidato.Id == itemId && candidato.Tipo == TipoItemPresupuesto.ManoObra);

        if (item is null)
        {
            return false;
        }

        presupuesto.Items.Remove(item);
        db.PresupuestosItems.Remove(item);

        if (presupuesto.Items.Count == 0)
        {
            db.Presupuestos.Remove(presupuesto);
        }
        else
        {
            presupuesto.RecalcularTotales();
        }

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<MovimientoCaja?> LiquidarOrdenAsync(
        int ordenId,
        MedioPago medioPago,
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // Bloquear la OT serializa dos liquidaciones simultaneas: la segunda
        // espera y, al releer el estado actualizado, ya no la encuentra Finalizada.
        var orden = await BloquearOrdenAsync(db, ordenId, cancellationToken);
        if (orden is null)
        {
            return null;
        }

        if (orden.Estado != EstadoOrdenTrabajo.Finalizado)
        {
            throw new InvalidOperationException("Solo se puede entregar y liquidar una OT finalizada.");
        }

        await db.Entry(orden).Collection(candidato => candidato.Repuestos).LoadAsync(cancellationToken);
        await db.Entry(orden).Collection(candidato => candidato.Presupuestos)
            .Query()
            .Include(presupuesto => presupuesto.Items)
            .LoadAsync(cancellationToken);

        var totalRepuestos = orden.Repuestos.Sum(repuesto => repuesto.Cantidad * repuesto.PrecioUnitario);

        // Con presupuesto previo se usa solo la mano de obra del presupuesto
        // Aprobado. Sin presupuesto previo, el presupuesto interno opcional
        // (normalmente Pendiente) tambien define la mano de obra a cobrar.
        var presupuestoReferencia = orden.RequierePresupuesto
            ? orden.Presupuestos
                .Where(presupuesto => presupuesto.Estado == EstadoPresupuesto.Aprobado)
                .OrderByDescending(presupuesto => presupuesto.Version)
                .ThenByDescending(presupuesto => presupuesto.FechaCreacion)
                .FirstOrDefault()
            : orden.Presupuestos
                .OrderByDescending(presupuesto => presupuesto.Version)
                .ThenByDescending(presupuesto => presupuesto.FechaCreacion)
                .FirstOrDefault();

        var totalManoObra = presupuestoReferencia?.Items
            .Where(item => item.Tipo == TipoItemPresupuesto.ManoObra)
            .Sum(item => item.Cantidad * item.PrecioUnitario) ?? 0m;

        var total = totalRepuestos + totalManoObra;
        if (total <= 0)
        {
            throw new InvalidOperationException("La OT no tiene importes a cobrar.");
        }

        // La caja abierta tambien se bloquea para que no se cierre mientras
        // se esta cobrando la OT.
        var cajasAbiertas = await db.Cajas
            .FromSqlRaw("SELECT * FROM caja WHERE estado = 'Abierta' ORDER BY fecha DESC LIMIT 1 FOR UPDATE")
            .ToListAsync(cancellationToken);
        var caja = cajasAbiertas.FirstOrDefault();

        if (caja is null)
        {
            throw new InvalidOperationException("No hay una caja abierta. Abri la caja antes de liquidar.");
        }

        orden.Entregar();

        var movimiento = new MovimientoCaja
        {
            CajaId = caja.Id,
            FechaHora = DateTime.UtcNow,
            Concepto = $"Cobro {orden.Codigo}",
            OrigenReferencia = orden.Codigo,
            MedioPago = medioPago,
            Tipo = TipoMovimientoCaja.Ingreso,
            OrigenTipo = OrigenMovimientoCaja.CobroTaller,
            Importe = total,
            UsuarioId = usuarioId
        };

        db.MovimientosCaja.Add(movimiento);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return movimiento;
    }

    private static async Task<OrdenTrabajo?> BloquearOrdenAsync(
        AppDbContext db,
        int ordenId,
        CancellationToken cancellationToken)
    {
        var ordenes = await db.OrdenesTrabajo
            .FromSqlInterpolated($"SELECT * FROM orden_trabajo WHERE id = {ordenId} FOR UPDATE")
            .ToListAsync(cancellationToken);

        return ordenes.FirstOrDefault();
    }

    private static async Task<Producto?> BloquearProductoAsync(
        AppDbContext db,
        int productoId,
        CancellationToken cancellationToken)
    {
        var productos = await db.Productos
            .FromSqlInterpolated($"SELECT * FROM producto WHERE id = {productoId} FOR UPDATE")
            .ToListAsync(cancellationToken);

        return productos.FirstOrDefault();
    }

    private static IQueryable<OrdenTrabajo> QueryOrdenCompleta(AppDbContext db)
    {
        return db.OrdenesTrabajo
            .AsNoTracking()
            .AsSplitQuery()
            .Include(orden => orden.Cliente)
            .Include(orden => orden.Rodado)
            .Include(orden => orden.Mecanico)
            .Include(orden => orden.Presupuestos)
                .ThenInclude(presupuesto => presupuesto.Items)
            .Include(orden => orden.Repuestos)
                .ThenInclude(repuesto => repuesto.Producto)
            .Include(orden => orden.Tareas);
    }

    private static Task<OrdenTrabajo?> CargarOrdenConPresupuestosAsync(
        AppDbContext db,
        int ordenId,
        CancellationToken cancellationToken)
    {
        return db.OrdenesTrabajo
            .Include(orden => orden.Presupuestos)
            .FirstOrDefaultAsync(orden => orden.Id == ordenId, cancellationToken);
    }

    private static Presupuesto? ObtenerUltimoPresupuesto(OrdenTrabajo orden)
    {
        return orden.Presupuestos
            .OrderByDescending(presupuesto => presupuesto.Version)
            .ThenByDescending(presupuesto => presupuesto.FechaCreacion)
            .FirstOrDefault();
    }

    private async Task<bool> CambiarTareaAsync(
        int ordenId,
        int tareaId,
        Action<OrdenTrabajoTarea> cambiarEstado,
        CancellationToken cancellationToken)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var orden = await db.OrdenesTrabajo
            .Include(candidato => candidato.Tareas)
            .FirstOrDefaultAsync(candidato => candidato.Id == ordenId, cancellationToken);

        if (orden is null)
        {
            return false;
        }

        if (orden.Estado != EstadoOrdenTrabajo.EnReparacion)
        {
            throw new InvalidOperationException("Las tareas solo se actualizan mientras la OT esta en reparacion.");
        }

        var tarea = orden.Tareas.FirstOrDefault(candidato => candidato.Id == tareaId);
        if (tarea is null)
        {
            return false;
        }

        cambiarEstado(tarea);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
