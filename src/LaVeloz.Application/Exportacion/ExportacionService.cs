using System.Globalization;
using System.Text;
using LaVeloz.Application.Caja;
using LaVeloz.Application.Reportes;
using LaVeloz.Domain.Common;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Exportacion;

public sealed class ExportacionService : IExportacionService
{
    private const string ContentTypeCsv = "text/csv; charset=utf-8";
    private static readonly CultureInfo EsAr = CultureInfo.GetCultureInfo("es-AR");

    private readonly IReporteService _reportes;
    private readonly ICajaService _caja;

    public ExportacionService(IReporteService reportes, ICajaService caja)
    {
        _reportes = reportes;
        _caja = caja;
    }

    public async Task<ArchivoExportacionDto> ExportarIngresosAsync(
        DateOnly desde,
        DateOnly hasta,
        MedioPago? medioPago = null,
        CancellationToken cancellationToken = default)
    {
        var reporte = await _reportes.ObtenerIngresosAsync(desde, hasta, medioPago, cancellationToken);
        var csv = new CsvBuilder();
        csv.Linea("Fecha", "Concepto", "Origen", "Comprobante", "Medio", "Importe", "Usuario");
        foreach (var fila in reporte.Filas)
        {
            csv.Linea(
                FechaNegocio.Formatear(fila.Fecha, "dd/MM/yyyy HH:mm"),
                fila.Concepto,
                TextoOrigen(fila.OrigenTipo),
                fila.OrigenReferencia ?? string.Empty,
                TextoMedio(fila.MedioPago),
                Importe(fila.Importe),
                fila.UsuarioNombre);
        }

        csv.Linea("TOTAL", string.Empty, string.Empty, string.Empty, string.Empty, Importe(reporte.Total), string.Empty);
        return Archivo($"ingresos_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.csv", csv);
    }

    public async Task<ArchivoExportacionDto> ExportarEgresosAsync(
        DateOnly desde,
        DateOnly hasta,
        OrigenMovimientoCaja? origenTipo = null,
        CancellationToken cancellationToken = default)
    {
        var reporte = await _reportes.ObtenerEgresosAsync(desde, hasta, origenTipo, cancellationToken);
        var csv = new CsvBuilder();
        csv.Linea("Fecha", "Concepto", "Categoria", "Referencia", "Medio", "Importe", "Usuario");
        foreach (var fila in reporte.Filas)
        {
            csv.Linea(
                FechaNegocio.Formatear(fila.Fecha, "dd/MM/yyyy HH:mm"),
                fila.Concepto,
                TextoOrigen(fila.OrigenTipo),
                fila.OrigenReferencia ?? string.Empty,
                TextoMedio(fila.MedioPago),
                Importe(fila.Importe),
                fila.UsuarioNombre);
        }

        csv.Linea("TOTAL", string.Empty, string.Empty, string.Empty, string.Empty, Importe(reporte.Total), string.Empty);
        return Archivo($"egresos_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.csv", csv);
    }

    public async Task<ArchivoExportacionDto> ExportarPorSectorAsync(
        DateOnly desde,
        DateOnly hasta,
        CancellationToken cancellationToken = default)
    {
        var reporte = await _reportes.ObtenerPorSectorAsync(desde, hasta, cancellationToken);
        var csv = new CsvBuilder();
        csv.Linea("Rubro", "Importe", "Porcentaje");
        csv.Linea("Mano de obra taller", Importe(reporte.ManoObraTaller), Porcentaje(reporte.PorcentajeManoObra));
        csv.Linea("Repuestos en taller", Importe(reporte.RepuestosTaller), Porcentaje(reporte.PorcentajeRepuestos));
        csv.Linea("Ventas mostrador", Importe(reporte.VentasMostrador), Porcentaje(reporte.PorcentajeMostrador));
        csv.Linea("TOTAL", Importe(reporte.Total), "100");
        return Archivo($"por_sector_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.csv", csv);
    }

    public async Task<ArchivoExportacionDto> ExportarRotacionAsync(
        DateOnly desde,
        DateOnly hasta,
        string? categoria = null,
        CancellationToken cancellationToken = default)
    {
        var reporte = await _reportes.ObtenerRotacionAsync(desde, hasta, categoria, cancellationToken);
        var csv = new CsvBuilder();
        csv.Linea("Tipo", "Codigo", "Producto", "Categoria", "Unidades", "Stock", "Capital inmovilizado");
        foreach (var fila in reporte.Ranking)
        {
            csv.Linea("Con movimiento", fila.Codigo, fila.Descripcion, fila.Categoria, fila.Unidades.ToString(), string.Empty, string.Empty);
        }

        foreach (var fila in reporte.SinMovimiento)
        {
            csv.Linea("Sin movimiento", fila.Codigo, fila.Descripcion, fila.Categoria, "0", fila.StockActual.ToString(), Importe(fila.CapitalInmovilizado));
        }

        return Archivo($"rotacion_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.csv", csv);
    }

    public async Task<ArchivoExportacionDto?> ExportarCajaActualAsync(CancellationToken cancellationToken = default)
    {
        var caja = await _caja.ObtenerCajaActualAsync(cancellationToken);
        if (caja is null)
        {
            return null;
        }

        var csv = new CsvBuilder();
        csv.Linea("Jornada", caja.FechaOperativa.ToString("dd/MM/yyyy", EsAr));
        csv.Linea("Estado", caja.Estado == EstadoCaja.Abierta ? "Abierta" : "Cerrada");
        csv.Linea("Monto inicial", Importe(caja.MontoInicial));
        csv.Linea("Saldo esperado", Importe(caja.SaldoEsperado));
        csv.Linea();
        csv.Linea("Fecha", "Hora", "Concepto", "Origen", "Comprobante", "Medio", "Tipo", "Importe", "Usuario");
        foreach (var movimiento in caja.Movimientos)
        {
            csv.Linea(
                FechaNegocio.Formatear(movimiento.FechaHora, "dd/MM/yyyy"),
                FechaNegocio.Formatear(movimiento.FechaHora, "HH:mm"),
                movimiento.Concepto,
                TextoOrigen(movimiento.OrigenTipo),
                movimiento.OrigenReferencia ?? string.Empty,
                TextoMedio(movimiento.MedioPago),
                movimiento.Tipo == TipoMovimientoCaja.Ingreso ? "Ingreso" : "Egreso",
                Importe(movimiento.Importe),
                movimiento.UsuarioNombre);
        }

        return Archivo($"caja_{caja.FechaOperativa:yyyyMMdd}.csv", csv);
    }

    private static ArchivoExportacionDto Archivo(string nombre, CsvBuilder csv)
    {
        return new ArchivoExportacionDto(nombre, ContentTypeCsv, csv.ConstruirBytes());
    }

    private static string Importe(decimal valor)
    {
        return valor.ToString("0.00", EsAr);
    }

    private static string Porcentaje(decimal valor)
    {
        return valor.ToString("0.#", EsAr);
    }

    private static string TextoMedio(MedioPago medio)
    {
        return medio switch
        {
            MedioPago.Efectivo => "Efectivo",
            MedioPago.Tarjeta => "Tarjeta",
            MedioPago.Transferencia => "Transferencia",
            _ => medio.ToString()
        };
    }

    private static string TextoOrigen(OrigenMovimientoCaja origen)
    {
        return origen switch
        {
            OrigenMovimientoCaja.CobroTaller => "Cobro de taller",
            OrigenMovimientoCaja.VentaMostrador => "Venta mostrador",
            OrigenMovimientoCaja.Gasto => "Gasto",
            OrigenMovimientoCaja.Retiro => "Retiro",
            OrigenMovimientoCaja.Otro => "Otro",
            _ => origen.ToString()
        };
    }

    private sealed class CsvBuilder
    {
        private readonly StringBuilder _builder = new();

        public void Linea(params string[] valores)
        {
            _builder.AppendLine(string.Join(";", valores.Select(Escapar)));
        }

        public byte[] ConstruirBytes()
        {
            var contenido = Encoding.UTF8.GetBytes(_builder.ToString());
            var bom = Encoding.UTF8.GetPreamble();
            var resultado = new byte[bom.Length + contenido.Length];
            Buffer.BlockCopy(bom, 0, resultado, 0, bom.Length);
            Buffer.BlockCopy(contenido, 0, resultado, bom.Length, contenido.Length);
            return resultado;
        }

        private static string Escapar(string? valor)
        {
            var texto = valor ?? string.Empty;
            if (!texto.Contains(';') && !texto.Contains('"') && !texto.Contains('\n') && !texto.Contains('\r'))
            {
                return texto;
            }

            return $"\"{texto.Replace("\"", "\"\"")}\"";
        }
    }
}
