using LaVeloz.Application.Common;
using LaVeloz.Application.Ventas;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Repositories;

public sealed class VentaRepository : IVentaRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public VentaRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<Venta?> RegistrarVentaAsync(
        int? clienteId,
        int vendedorId,
        MedioPago medioPago,
        IReadOnlyCollection<VentaItemSolicitado> items,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // La caja abierta se bloquea para que no se pueda cerrar mientras se
        // registra la venta (ni registrar movimientos despues del cierre).
        var cajasAbiertas = await db.Cajas
            .FromSqlRaw("SELECT * FROM caja WHERE estado = 'Abierta' ORDER BY fecha DESC LIMIT 1 FOR UPDATE")
            .ToListAsync(cancellationToken);
        var caja = cajasAbiertas.FirstOrDefault();

        if (caja is null)
        {
            throw new InvalidOperationException("No hay una caja abierta. Abri la caja antes de registrar una venta.");
        }

        var cantidades = items
            .GroupBy(item => item.ProductoId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(item => item.Cantidad));

        if (cantidades.Count == 0 || cantidades.Any(cantidad => cantidad.Value <= 0))
        {
            throw new InvalidOperationException("Las cantidades de la venta deben ser mayores a cero.");
        }

        // Bloquear los productos en orden de id evita deadlocks entre ventas
        // concurrentes que comparten mas de un producto.
        var productos = new List<Producto>();
        foreach (var productoId in cantidades.Keys.OrderBy(id => id))
        {
            var productosBloqueados = await db.Productos
                .FromSqlInterpolated($"SELECT * FROM producto WHERE id = {productoId} FOR UPDATE")
                .ToListAsync(cancellationToken);
            var producto = productosBloqueados.FirstOrDefault();

            if (producto is null)
            {
                throw new InvalidOperationException("Uno de los productos seleccionados no existe.");
            }

            productos.Add(producto);
        }

        var ahora = DateTime.UtcNow;
        var numero = await ContadorCodigoStore.SiguienteAsync(db, ContadorCodigoStore.Venta, cancellationToken);
        var venta = new Venta
        {
            Codigo = $"V-{numero:D4}",
            ClienteId = clienteId,
            VendedorId = vendedorId,
            MedioPago = medioPago,
            Fecha = ahora
        };

        foreach (var (productoId, cantidad) in cantidades)
        {
            var producto = productos.First(candidato => candidato.Id == productoId);

            if (!producto.Activo)
            {
                throw new InvalidOperationException($"El producto {producto.Descripcion} esta inactivo.");
            }

            if (!producto.DisponibleParaVenta)
            {
                throw new InvalidOperationException($"El producto {producto.Descripcion} no esta disponible para venta.");
            }

            if (producto.StockActual < cantidad)
            {
                throw new InvalidOperationException(
                    $"Stock insuficiente para {producto.Descripcion}. Disponible: {producto.StockActual}.");
            }

            var stockAntes = producto.StockActual;
            producto.StockActual -= cantidad;

            var item = new VentaItem
            {
                ProductoId = producto.Id,
                Cantidad = cantidad,
                PrecioUnitario = producto.PrecioVenta,
                // Snapshot del costo dentro del bloqueo FOR UPDATE: el COGS
                // refleja lo que costo el producto en el momento de la venta.
                PrecioCostoUnitario = producto.PrecioCosto
            };
            item.RecalcularSubtotal();
            venta.Items.Add(item);

            db.MovimientosStock.Add(new MovimientoStock
            {
                ProductoId = producto.Id,
                Tipo = TipoMovimientoStock.Venta,
                OrigenReferencia = venta.Codigo,
                Justificacion = $"Venta {venta.Codigo}",
                Cantidad = -cantidad,
                StockAntes = stockAntes,
                StockDespues = producto.StockActual,
                UsuarioId = vendedorId,
                Fecha = ahora
            });
        }

        venta.RecalcularTotales();
        db.Ventas.Add(venta);

        db.MovimientosCaja.Add(new MovimientoCaja
        {
            CajaId = caja.Id,
            FechaHora = ahora,
            Concepto = $"Venta {venta.Codigo}",
            OrigenReferencia = venta.Codigo,
            MedioPago = medioPago,
            Tipo = TipoMovimientoCaja.Ingreso,
            OrigenTipo = OrigenMovimientoCaja.VentaMostrador,
            Importe = venta.Total,
            UsuarioId = vendedorId
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictoDatosException("No se pudo registrar la venta por un conflicto de datos. Reintenta la operacion.");
        }

        await transaction.CommitAsync(cancellationToken);
        return venta;
    }
}
