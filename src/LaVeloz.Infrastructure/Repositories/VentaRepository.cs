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

        var caja = await db.Cajas
            .OrderByDescending(candidato => candidato.Fecha)
            .FirstOrDefaultAsync(candidato => candidato.Estado == EstadoCaja.Abierta, cancellationToken);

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

        var productoIds = cantidades.Keys.ToList();
        var productos = await db.Productos
            .Where(producto => productoIds.Contains(producto.Id))
            .ToListAsync(cancellationToken);

        var codigos = await db.Ventas
            .AsNoTracking()
            .Select(venta => venta.Codigo)
            .ToListAsync(cancellationToken);

        var ultimoNumero = 0;
        foreach (var codigo in codigos)
        {
            if (codigo.StartsWith("V-", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(codigo[2..], out var numero) &&
                numero > ultimoNumero)
            {
                ultimoNumero = numero;
            }
        }

        var ahora = DateTime.UtcNow;
        var venta = new Venta
        {
            Codigo = $"V-{ultimoNumero + 1:D4}",
            ClienteId = clienteId,
            VendedorId = vendedorId,
            MedioPago = medioPago,
            Fecha = ahora
        };

        foreach (var (productoId, cantidad) in cantidades)
        {
            var producto = productos.FirstOrDefault(candidato => candidato.Id == productoId);
            if (producto is null)
            {
                throw new InvalidOperationException("Uno de los productos seleccionados no existe.");
            }

            if (!producto.Activo)
            {
                throw new InvalidOperationException($"El producto {producto.Descripcion} esta inactivo.");
            }

            if (producto.Disponibilidad == DisponibilidadProducto.Taller)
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
                PrecioUnitario = producto.PrecioVenta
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

        await db.SaveChangesAsync(cancellationToken);
        return venta;
    }
}
