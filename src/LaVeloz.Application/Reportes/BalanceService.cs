using System.Globalization;
using LaVeloz.Domain.Common;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Reportes;

public sealed class BalanceService : IBalanceService
{
    private static readonly CultureInfo EsAr = CultureInfo.GetCultureInfo("es-AR");

    private readonly IBalanceRepository _balance;

    public BalanceService(IBalanceRepository balance)
    {
        _balance = balance;
    }

    public async Task<ReporteBalanceDto> ObtenerBalanceAsync(
        DateOnly desde,
        DateOnly hasta,
        CancellationToken cancellationToken = default)
    {
        var (desdeUtc, hastaExclusivaUtc) = FechaNegocio.RangoUtc(desde, hasta);

        var ventas = await _balance.ObtenerVentasAsync(desdeUtc, hastaExclusivaUtc, cancellationToken);
        var ordenes = await _balance.ObtenerOrdenesEntregadasAsync(desdeUtc, hastaExclusivaUtc, cancellationToken);
        var movimientos = await _balance.ObtenerMovimientosEgresoAsync(desdeUtc, hastaExclusivaUtc, cancellationToken);
        var cobrosTaller = await _balance.ObtenerCobrosTallerAsync(
            ordenes.Select(orden => orden.Codigo).Distinct().ToList(),
            cancellationToken);

        var medioPorCodigoOrden = new Dictionary<string, MedioPago>();
        foreach (var cobro in cobrosTaller)
        {
            if (!string.IsNullOrWhiteSpace(cobro.OrigenReferencia))
            {
                medioPorCodigoOrden[cobro.OrigenReferencia] = cobro.MedioPago;
            }
        }

        var importesPorMedio = new Dictionary<MedioPago, decimal>
        {
            [MedioPago.Efectivo] = 0m,
            [MedioPago.Tarjeta] = 0m,
            [MedioPago.Transferencia] = 0m
        };
        var importeSinEspecificar = 0m;

        var agrupacion = ElegirAgrupacion(desde, hasta);
        var claves = ConstruirClaves(desde, hasta, agrupacion);
        var indices = claves
            .Select((clave, indice) => (clave.Inicio, indice))
            .ToDictionary(par => par.Inicio, par => par.indice);

        var serieManoObra = new decimal[claves.Count];
        var serieRepuestos = new decimal[claves.Count];
        var serieMostrador = new decimal[claves.Count];

        void AcumularSerie(DateOnly fechaLocal, decimal manoObra, decimal repuestos, decimal mostrador)
        {
            if (!indices.TryGetValue(ClaveGrupo(fechaLocal, agrupacion), out var indice))
            {
                return;
            }

            serieManoObra[indice] += manoObra;
            serieRepuestos[indice] += repuestos;
            serieMostrador[indice] += mostrador;
        }

        var detalle = new Dictionary<(int ProductoId, OrigenCostoRepuesto Origen), AcumuladoCosto>();

        void SumarDetalle(Producto producto, OrigenCostoRepuesto origen, int cantidad, decimal costoUnitario)
        {
            var clave = (producto.Id, origen);
            var costoTotal = cantidad * costoUnitario;

            if (detalle.TryGetValue(clave, out var acumulado))
            {
                detalle[clave] = acumulado with
                {
                    Cantidad = acumulado.Cantidad + cantidad,
                    CostoTotal = acumulado.CostoTotal + costoTotal
                };
            }
            else
            {
                detalle[clave] = new AcumuladoCosto(
                    producto.Codigo,
                    producto.Descripcion,
                    cantidad,
                    costoTotal);
            }
        }

        // Ingresos y costo de repuestos de ventas de mostrador.
        var ingresosMostrador = 0m;
        var costoMostrador = 0m;

        foreach (var venta in ventas)
        {
            ingresosMostrador += venta.Total;
            importesPorMedio[venta.MedioPago] = importesPorMedio.GetValueOrDefault(venta.MedioPago) + venta.Total;
            var fechaLocal = FechaNegocio.FechaOperativa(venta.Fecha);
            AcumularSerie(fechaLocal, 0m, 0m, venta.Total);

            foreach (var item in venta.Items)
            {
                costoMostrador += item.Cantidad * item.PrecioCostoUnitario;
                SumarDetalle(item.Producto, OrigenCostoRepuesto.Mostrador, item.Cantidad, item.PrecioCostoUnitario);
            }
        }

        // Ingresos y costo de repuestos de ordenes de trabajo entregadas.
        // Se reutiliza CalcularTotales() de OrdenTrabajo (regla unica).
        var ingresosTallerRepuestos = 0m;
        var ingresosTallerManoObra = 0m;
        var costoTaller = 0m;

        foreach (var orden in ordenes)
        {
            var totales = orden.CalcularTotales();
            ingresosTallerRepuestos += totales.Repuestos;
            ingresosTallerManoObra += totales.ManoObra;

            // Si una OT no tiene movimiento de cobro asociado (por ejemplo,
            // datos historicos incompletos), se agrupa como "Sin especificar"
            // para que la suma por medio siga igualando los ingresos totales.
            if (medioPorCodigoOrden.TryGetValue(orden.Codigo, out var medioOrden))
            {
                importesPorMedio[medioOrden] = importesPorMedio.GetValueOrDefault(medioOrden) + totales.Total;
            }
            else
            {
                importeSinEspecificar += totales.Total;
            }

            var fechaLocal = FechaNegocio.FechaOperativa(
                orden.FechaEntregado ?? orden.FechaFinalizado ?? orden.FechaIngreso);
            AcumularSerie(fechaLocal, totales.ManoObra, totales.Repuestos, 0m);

            foreach (var repuesto in orden.Repuestos)
            {
                costoTaller += repuesto.Cantidad * repuesto.PrecioCostoUnitario;
                SumarDetalle(repuesto.Producto, OrigenCostoRepuesto.Taller, repuesto.Cantidad, repuesto.PrecioCostoUnitario);
            }
        }

        // Los gastos operativos son Gasto u Otro. El Retiro es distribucion
        // del dueno: se informa aparte y no reduce la ganancia.
        var egresosOperativos = movimientos
            .Where(movimiento =>
                movimiento.OrigenTipo == OrigenMovimientoCaja.Gasto ||
                movimiento.OrigenTipo == OrigenMovimientoCaja.Otro)
            .Sum(movimiento => movimiento.Importe);

        var retiros = movimientos
            .Where(movimiento => movimiento.OrigenTipo == OrigenMovimientoCaja.Retiro)
            .Sum(movimiento => movimiento.Importe);

        var ingresosOperativos = ingresosMostrador + ingresosTallerRepuestos + ingresosTallerManoObra;
        var costoRepuestos = costoMostrador + costoTaller;
        var gananciaBruta = ingresosOperativos - costoRepuestos;
        var gananciaNetaOperativa = gananciaBruta - egresosOperativos;

        var ingresosPorMedioPago = new List<BalanceMedioPagoDto>();

        void AgregarMedio(MedioPago? medio, decimal importe)
        {
            var porcentaje = ingresosOperativos > 0
                ? Math.Round(importe / ingresosOperativos * 100, 1)
                : 0m;
            ingresosPorMedioPago.Add(new BalanceMedioPagoDto(TextoMedioPago(medio), medio, importe, porcentaje));
        }

        AgregarMedio(MedioPago.Efectivo, importesPorMedio.GetValueOrDefault(MedioPago.Efectivo));
        AgregarMedio(MedioPago.Tarjeta, importesPorMedio.GetValueOrDefault(MedioPago.Tarjeta));
        AgregarMedio(MedioPago.Transferencia, importesPorMedio.GetValueOrDefault(MedioPago.Transferencia));
        if (importeSinEspecificar > 0)
        {
            AgregarMedio(null, importeSinEspecificar);
        }

        var serie = claves
            .Select((clave, indice) => new BalanceSerieDto(
                clave.Etiqueta,
                serieManoObra[indice],
                serieRepuestos[indice],
                serieMostrador[indice]))
            .ToList();

        var detalleCostos = detalle
            .Select(par => new BalanceDetalleCostoDto(
                par.Key.ProductoId,
                par.Value.Codigo,
                par.Value.Descripcion,
                par.Key.Origen,
                par.Value.Cantidad,
                par.Value.Cantidad > 0
                    ? Math.Round(par.Value.CostoTotal / par.Value.Cantidad, 2)
                    : 0m,
                par.Value.CostoTotal))
            .OrderByDescending(fila => fila.CostoTotal)
            .ThenBy(fila => fila.Descripcion)
            .ThenBy(fila => fila.Origen)
            .ToList();

        return new ReporteBalanceDto(
            desde,
            hasta,
            agrupacion,
            ingresosMostrador,
            ingresosTallerRepuestos,
            ingresosTallerManoObra,
            ingresosOperativos,
            costoMostrador,
            costoTaller,
            costoRepuestos,
            gananciaBruta,
            egresosOperativos,
            retiros,
            gananciaNetaOperativa,
            ingresosPorMedioPago,
            detalleCostos,
            serie);
    }

    private static string TextoMedioPago(MedioPago? medio)
    {
        if (medio is null)
        {
            return "Sin especificar";
        }

        return medio.Value switch
        {
            MedioPago.Efectivo => "Efectivo",
            MedioPago.Tarjeta => "Tarjeta",
            MedioPago.Transferencia => "Transferencia",
            _ => medio.Value.ToString()
        };
    }

    private static string ElegirAgrupacion(DateOnly desde, DateOnly hasta)
    {
        var dias = hasta.DayNumber - desde.DayNumber + 1;
        return dias <= 31 ? "Día" : dias <= 180 ? "Semana" : "Mes";
    }

    private static List<ClaveBucket> ConstruirClaves(DateOnly desde, DateOnly hasta, string agrupacion)
    {
        var claves = new List<ClaveBucket>();

        switch (agrupacion)
        {
            case "Día":
                for (var fecha = desde; fecha <= hasta; fecha = fecha.AddDays(1))
                {
                    claves.Add(new ClaveBucket(fecha, fecha.ToString("dd/MM", EsAr)));
                }

                break;

            case "Semana":
                for (var semana = InicioSemana(desde); semana <= hasta; semana = semana.AddDays(7))
                {
                    claves.Add(new ClaveBucket(semana, semana.ToString("dd/MM", EsAr)));
                }

                break;

            default:
                var primerMes = new DateOnly(desde.Year, desde.Month, 1);
                for (var mes = primerMes; mes <= hasta; mes = mes.AddMonths(1))
                {
                    claves.Add(new ClaveBucket(mes, mes.ToString("MM/yyyy", EsAr)));
                }

                break;
        }

        return claves;
    }

    private static DateOnly ClaveGrupo(DateOnly fecha, string agrupacion)
    {
        return agrupacion switch
        {
            "Día" => fecha,
            "Semana" => InicioSemana(fecha),
            _ => new DateOnly(fecha.Year, fecha.Month, 1)
        };
    }

    private static DateOnly InicioSemana(DateOnly fecha)
    {
        var diasDesdeLunes = ((int)fecha.DayOfWeek + 6) % 7;
        return fecha.AddDays(-diasDesdeLunes);
    }

    private sealed record ClaveBucket(DateOnly Inicio, string Etiqueta);

    private readonly record struct AcumuladoCosto(
        string Codigo,
        string Descripcion,
        int Cantidad,
        decimal CostoTotal);
}
