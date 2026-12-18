using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Reportes;

public sealed class ReporteService : IReporteService
{
    private readonly IReporteRepository _reportes;

    public ReporteService(IReporteRepository reportes)
    {
        _reportes = reportes;
    }

    public async Task<ReporteIngresosDto> ObtenerIngresosAsync(
        DateOnly desde,
        DateOnly hasta,
        MedioPago? medioPago = null,
        CancellationToken cancellationToken = default)
    {
        var (desdeUtc, hastaUtc) = RangoUtc(desde, hasta);
        var movimientos = await _reportes.BuscarMovimientosCajaAsync(
            TipoMovimientoCaja.Ingreso,
            desdeUtc,
            hastaUtc,
            medioPago,
            null,
            cancellationToken);

        var filas = movimientos
            .Select(movimiento => new IngresoReporteFilaDto(
                movimiento.Id,
                movimiento.FechaHora,
                movimiento.Concepto,
                movimiento.OrigenReferencia,
                movimiento.OrigenTipo,
                movimiento.MedioPago,
                movimiento.Importe,
                movimiento.Usuario.Nombre))
            .ToList();

        return new ReporteIngresosDto(
            desde,
            hasta,
            medioPago,
            filas.Sum(fila => fila.Importe),
            filas.Where(fila => fila.MedioPago == MedioPago.Efectivo).Sum(fila => fila.Importe),
            filas.Where(fila => fila.MedioPago == MedioPago.Tarjeta).Sum(fila => fila.Importe),
            filas.Where(fila => fila.MedioPago == MedioPago.Transferencia).Sum(fila => fila.Importe),
            filas);
    }

    public async Task<ReporteEgresosDto> ObtenerEgresosAsync(
        DateOnly desde,
        DateOnly hasta,
        OrigenMovimientoCaja? origenTipo = null,
        CancellationToken cancellationToken = default)
    {
        var (desdeUtc, hastaUtc) = RangoUtc(desde, hasta);
        var movimientos = await _reportes.BuscarMovimientosCajaAsync(
            TipoMovimientoCaja.Egreso,
            desdeUtc,
            hastaUtc,
            null,
            origenTipo,
            cancellationToken);

        var filas = movimientos
            .Select(movimiento => new EgresoReporteFilaDto(
                movimiento.Id,
                movimiento.FechaHora,
                movimiento.Concepto,
                movimiento.OrigenReferencia,
                movimiento.OrigenTipo,
                movimiento.MedioPago,
                movimiento.Importe,
                movimiento.Usuario.Nombre))
            .ToList();

        var subtotales = filas
            .GroupBy(fila => fila.OrigenTipo)
            .Select(grupo => new SubtotalEgresoDto(grupo.Key, grupo.Sum(fila => fila.Importe)))
            .OrderBy(subtotal => subtotal.OrigenTipo)
            .ToList();

        return new ReporteEgresosDto(
            desde,
            hasta,
            origenTipo,
            filas.Sum(fila => fila.Importe),
            subtotales,
            filas);
    }

    public async Task<ReporteSectorDto> ObtenerPorSectorAsync(
        DateOnly desde,
        DateOnly hasta,
        CancellationToken cancellationToken = default)
    {
        var (desdeUtc, hastaUtc) = RangoUtc(desde, hasta);

        var ordenes = await _reportes.ObtenerOrdenesEntregadasAsync(desdeUtc, hastaUtc, cancellationToken);
        var ventas = await _reportes.ObtenerVentasAsync(desdeUtc, hastaUtc, cancellationToken);

        var manoObra = 0m;
        var repuestos = 0m;

        foreach (var orden in ordenes)
        {
            repuestos += orden.Repuestos.Sum(repuesto => repuesto.Cantidad * repuesto.PrecioUnitario);
            manoObra += CalcularManoObra(orden);
        }

        var mostrador = ventas.Sum(venta => venta.Total);
        var total = manoObra + repuestos + mostrador;

        return new ReporteSectorDto(
            desde,
            hasta,
            manoObra,
            repuestos,
            mostrador,
            total,
            total > 0 ? Math.Round(manoObra / total * 100, 1) : 0,
            total > 0 ? Math.Round(repuestos / total * 100, 1) : 0,
            total > 0 ? Math.Round(mostrador / total * 100, 1) : 0);
    }

    public async Task<ReporteRotacionDto> ObtenerRotacionAsync(
        DateOnly desde,
        DateOnly hasta,
        string? categoria = null,
        CancellationToken cancellationToken = default)
    {
        var (desdeUtc, hastaUtc) = RangoUtc(desde, hasta);

        var productos = await _reportes.ObtenerProductosActivosAsync(categoria, cancellationToken);
        var productosPorId = productos.ToDictionary(producto => producto.Id);
        var ventas = await _reportes.ObtenerVentasAsync(desdeUtc, hastaUtc, cancellationToken);
        var ordenes = await _reportes.ObtenerOrdenesEntregadasAsync(desdeUtc, hastaUtc, cancellationToken);

        var unidades = new Dictionary<int, int>();

        void Sumar(int productoId, int cantidad)
        {
            if (!productosPorId.ContainsKey(productoId))
            {
                return;
            }

            unidades[productoId] = unidades.GetValueOrDefault(productoId) + cantidad;
        }

        foreach (var venta in ventas)
        {
            foreach (var item in venta.Items)
            {
                Sumar(item.ProductoId, item.Cantidad);
            }
        }

        foreach (var orden in ordenes)
        {
            foreach (var repuesto in orden.Repuestos)
            {
                Sumar(repuesto.ProductoId, repuesto.Cantidad);
            }
        }

        var ranking = productos
            .Where(producto => unidades.GetValueOrDefault(producto.Id) > 0)
            .Select(producto => new RotacionProductoDto(
                producto.Id,
                producto.Codigo,
                producto.Descripcion,
                producto.Categoria,
                unidades[producto.Id]))
            .OrderByDescending(fila => fila.Unidades)
            .ThenBy(fila => fila.Descripcion)
            .ToList();

        var sinMovimiento = productos
            .Where(producto => unidades.GetValueOrDefault(producto.Id) == 0)
            .OrderBy(producto => producto.Descripcion)
            .Select(producto => new ProductoSinMovimientoDto(
                producto.Id,
                producto.Codigo,
                producto.Descripcion,
                producto.Categoria,
                producto.StockActual,
                producto.StockActual * producto.PrecioCosto))
            .ToList();

        return new ReporteRotacionDto(desde, hasta, categoria, ranking, sinMovimiento);
    }

    private static decimal CalcularManoObra(OrdenTrabajo orden)
    {
        var presupuesto = orden.RequierePresupuesto
            ? orden.Presupuestos
                .Where(candidato => candidato.Estado == EstadoPresupuesto.Aprobado)
                .OrderByDescending(candidato => candidato.Version)
                .ThenByDescending(candidato => candidato.FechaCreacion)
                .FirstOrDefault()
            : orden.Presupuestos
                .OrderByDescending(candidato => candidato.Version)
                .ThenByDescending(candidato => candidato.FechaCreacion)
                .FirstOrDefault();

        return presupuesto?.Items
            .Where(item => item.Tipo == TipoItemPresupuesto.ManoObra)
            .Sum(item => item.Cantidad * item.PrecioUnitario) ?? 0m;
    }

    private static (DateTime DesdeUtc, DateTime HastaExclusivaUtc) RangoUtc(DateOnly desde, DateOnly hasta)
    {
        var inicio = desde.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var finExclusivo = hasta.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        return (inicio, finExclusivo);
    }
}
