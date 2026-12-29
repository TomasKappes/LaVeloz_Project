using System.Globalization;
using System.Text;
using LaVeloz.Application.Exportacion;
using LaVeloz.Domain.Common;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LaVeloz.Application.Reportes;

public sealed class BalancePanelPdfService : IBalancePanelPdfService
{
    private const string ColorManoObra = "#0F766E";
    private const string ColorRepuestos = "#D97706";
    private const string ColorMostrador = "#2563EB";
    private const string ColorNeutro = "#64748B";
    private const string ColorTexto = "#0F172A";
    private const string ColorMuted = "#64748B";
    private const string ColorBorde = "#E2E8F0";
    private const string ColorFondoSuave = "#F8FAFC";
    private const string ColorRojo = "#B91C1C";

    private static readonly CultureInfo EsAr = CultureInfo.GetCultureInfo("es-AR");

    private readonly IBalanceService _balance;

    static BalancePanelPdfService()
    {
        // La bicicleteria entra en la licencia comunitaria de QuestPDF.
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public BalancePanelPdfService(IBalanceService balance)
    {
        _balance = balance;
    }

    public async Task<ArchivoExportacionDto> GenerarAsync(
        DateOnly desde,
        DateOnly hasta,
        CancellationToken cancellationToken = default)
    {
        var reporte = await _balance.ObtenerBalanceAsync(desde, hasta, cancellationToken);
        var documento = CrearDocumento(reporte);
        var bytes = documento.GeneratePdf();

        return new ArchivoExportacionDto(
            $"panel_balance_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.pdf",
            "application/pdf",
            bytes);
    }

    private static IDocument CrearDocumento(ReporteBalanceDto reporte)
    {
        var graficoOrigen = ConstruirGraficoOrigen(reporte);
        var graficoMedios = ConstruirGraficoMedios(reporte);
        var graficoResultado = ConstruirGraficoResultado(reporte);
        var generado = FechaNegocio.AHoraLocal(DateTime.UtcNow);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(estilo => estilo.FontSize(9).FontColor(ColorTexto));

                page.Header().Element(contenedor => ComposeHeader(contenedor, reporte, generado));

                page.Content().Element(contenedor => contenedor.Column(columna =>
                {
                    columna.Item().Element(c => ComposeKpis(c, reporte));
                    columna.Item().PaddingTop(4)
                        .Text($"Retiros del dueno (no reducen la ganancia): {Moneda(reporte.Retiros)}")
                        .FontSize(8)
                        .FontColor(ColorMuted);

                    columna.Item().PaddingTop(12).Row(fila =>
                    {
                        fila.RelativeItem().Padding(3).Element(c =>
                            ComposeChartCard(c, "Ingresos por origen", graficoOrigen));
                        fila.RelativeItem().Padding(3).Element(c =>
                            ComposeChartCard(c, "Ingresos por medio de pago", graficoMedios));
                    });

                    columna.Item().PaddingTop(4).Padding(3).Element(c =>
                        ComposeChartCard(
                            c,
                            $"Resultado operativo - Ingresos operativos totales: {Moneda(reporte.IngresosOperativos)}",
                            graficoResultado));
                }));

                page.Footer().AlignRight().Text(texto =>
                {
                    texto.DefaultTextStyle(estilo => estilo.FontSize(8).FontColor(ColorMuted));
                    texto.Span("Sistema de gestion La Veloz - ");
                    texto.Span(FechaNegocio.Formatear(DateTime.UtcNow, "dd/MM/yyyy HH:mm"));
                });
            });
        });
    }

    private static void ComposeHeader(IContainer container, ReporteBalanceDto reporte, DateTime generado)
    {
        container.PaddingBottom(10).Row(fila =>
        {
            fila.RelativeItem().Column(columna =>
            {
                columna.Item().Text("Bicicleteria La Veloz").Bold().FontSize(18).FontColor(ColorManoObra);
                columna.Item().Text("Panel financiero - Balance General").FontSize(11).SemiBold();
                columna.Item().Text($"Periodo: {Fecha(reporte.Desde)} al {Fecha(reporte.Hasta)}")
                    .FontColor(ColorMuted);
            });

            fila.ConstantItem(140).AlignRight().Column(columna =>
            {
                columna.Item().Text("Generado").FontSize(8).FontColor(ColorMuted);
                columna.Item().Text(generado.ToString("dd/MM/yyyy HH:mm", EsAr)).FontSize(9);
            });
        });
    }

    private static void ComposeKpis(IContainer container, ReporteBalanceDto reporte)
    {
        container.Row(fila =>
        {
            void Kpi(string titulo, string valor, string? detalle = null)
            {
                fila.RelativeItem().Padding(3).Border(1).BorderColor(ColorBorde)
                    .Background(ColorFondoSuave).Padding(7).Column(columna =>
                    {
                        columna.Item().Text(titulo).FontSize(7.5f).FontColor(ColorMuted);
                        columna.Item().Text(valor).Bold().FontSize(11);
                        if (!string.IsNullOrWhiteSpace(detalle))
                        {
                            columna.Item().Text(detalle).FontSize(7.5f).FontColor(ColorMuted);
                        }
                    });
            }

            Kpi("Ingresos operativos", Moneda(reporte.IngresosOperativos), "Ventas + OT entregadas");
            Kpi("Costo de repuestos", Moneda(reporte.CostoRepuestos), "COGS por costo historico");
            Kpi("Ganancia bruta", Moneda(reporte.GananciaBruta), $"Margen {PorcentajeTexto(reporte.MargenBrutoPorcentaje)}");
            Kpi("Egresos operativos", Moneda(reporte.EgresosOperativos), "Gastos y otros de caja");
            Kpi("Ganancia neta operativa", Moneda(reporte.GananciaNetaOperativa), "Antes de sueldos e impuestos");
        });
    }

    private static void ComposeChartCard(IContainer container, string titulo, Grafico grafico)
    {
        container.Border(1).BorderColor(ColorBorde).Padding(8).Column(columna =>
        {
            columna.Item().Text(titulo).SemiBold().FontSize(10);

            if (grafico.Svg is null)
            {
                columna.Item().PaddingTop(16).PaddingBottom(16).AlignCenter()
                    .Text("Sin datos en el periodo").FontColor(ColorMuted).FontSize(9);
                return;
            }

            columna.Item().PaddingTop(6).Row(fila =>
            {
                fila.ConstantItem(112).Height(112).Element(c => c.Svg(grafico.Svg).FitArea());
                fila.ConstantItem(10);
                fila.RelativeItem().Column(leyenda =>
                {
                    foreach (var componente in grafico.Componentes)
                    {
                        leyenda.Item().PaddingBottom(4).Row(renglon =>
                        {
                            renglon.ConstantItem(9).AlignMiddle().Height(9).Background(componente.Color);
                            renglon.RelativeItem().PaddingLeft(5).Text(texto =>
                            {
                                texto.Span(componente.Etiqueta).FontSize(8.5f);
                                texto.Span($"  {Moneda(componente.Valor)} ({PorcentajeTexto(componente.Porcentaje)})")
                                    .FontColor(ColorMuted)
                                    .FontSize(8.5f);
                            });
                        });
                    }

                    if (!string.IsNullOrWhiteSpace(grafico.Aviso))
                    {
                        leyenda.Item().PaddingTop(2).Text(grafico.Aviso)
                            .FontColor(ColorRojo)
                            .SemiBold()
                            .FontSize(8.5f);
                    }
                });
            });
        });
    }

    private static Grafico ConstruirGraficoOrigen(ReporteBalanceDto reporte)
    {
        var total = reporte.IngresosOperativos;
        var componentes = new List<ComponenteGrafico>
        {
            new("Mano de obra", reporte.IngresosTallerManoObra, Porcentaje(reporte.IngresosTallerManoObra, total), ColorManoObra),
            new("Repuestos taller", reporte.IngresosTallerRepuestos, Porcentaje(reporte.IngresosTallerRepuestos, total), ColorRepuestos),
            new("Ventas mostrador", reporte.IngresosMostrador, Porcentaje(reporte.IngresosMostrador, total), ColorMostrador)
        };

        return new Grafico(componentes, ConstruirSvg(componentes), null);
    }

    private static Grafico ConstruirGraficoMedios(ReporteBalanceDto reporte)
    {
        var colores = new[] { ColorManoObra, ColorRepuestos, ColorMostrador, ColorNeutro };
        var componentes = reporte.IngresosPorMedioPago
            .Select((fila, indice) => new ComponenteGrafico(
                fila.Etiqueta,
                fila.Importe,
                fila.Porcentaje,
                colores[indice % colores.Length]))
            .ToList();

        return new Grafico(componentes, ConstruirSvg(componentes), null);
    }

    private static Grafico ConstruirGraficoResultado(ReporteBalanceDto reporte)
    {
        if (reporte.GananciaNetaOperativa < 0)
        {
            var totalCostos = Math.Max(reporte.CostoRepuestos, 0m) + Math.Max(reporte.EgresosOperativos, 0m);
            var componentes = new List<ComponenteGrafico>();
            if (reporte.CostoRepuestos > 0)
            {
                componentes.Add(new ComponenteGrafico(
                    "Costo de repuestos",
                    reporte.CostoRepuestos,
                    Porcentaje(reporte.CostoRepuestos, totalCostos),
                    ColorRepuestos));
            }

            if (reporte.EgresosOperativos > 0)
            {
                componentes.Add(new ComponenteGrafico(
                    "Egresos operativos",
                    reporte.EgresosOperativos,
                    Porcentaje(reporte.EgresosOperativos, totalCostos),
                    ColorMostrador));
            }

            return new Grafico(
                componentes,
                ConstruirSvg(componentes),
                $"Resultado negativo: {Moneda(reporte.GananciaNetaOperativa)} (no se grafica como porcion)");
        }

        var total = reporte.IngresosOperativos > 0
            ? reporte.IngresosOperativos
            : reporte.CostoRepuestos + reporte.EgresosOperativos + Math.Max(reporte.GananciaNetaOperativa, 0m);

        var ganancia = Math.Max(reporte.GananciaNetaOperativa, 0m);
        var resultado = new List<ComponenteGrafico>
        {
            new("Costo de repuestos", reporte.CostoRepuestos, Porcentaje(reporte.CostoRepuestos, total), ColorRepuestos),
            new("Egresos operativos", reporte.EgresosOperativos, Porcentaje(reporte.EgresosOperativos, total), ColorMostrador),
            new("Ganancia neta final", ganancia, Porcentaje(ganancia, total), ColorManoObra)
        };

        return new Grafico(resultado, ConstruirSvg(resultado), null);
    }

    private static string? ConstruirSvg(IReadOnlyList<ComponenteGrafico> componentes)
    {
        var activos = componentes.Where(componente => componente.Valor > 0).ToList();
        var total = activos.Sum(componente => componente.Valor);
        if (activos.Count == 0 || total <= 0)
        {
            return null;
        }

        var svg = new StringBuilder();
        svg.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 120 120\" width=\"120\" height=\"120\">");

        if (activos.Count == 1)
        {
            svg.Append($"<circle cx=\"60\" cy=\"60\" r=\"54\" fill=\"{activos[0].Color}\" />");
        }
        else
        {
            var anguloInicio = -Math.PI / 2;
            foreach (var componente in activos)
            {
                var fraccion = (double)(componente.Valor / total);
                var anguloFin = anguloInicio + fraccion * Math.PI * 2;
                var x1 = 60 + 54 * Math.Cos(anguloInicio);
                var y1 = 60 + 54 * Math.Sin(anguloInicio);
                var x2 = 60 + 54 * Math.Cos(anguloFin);
                var y2 = 60 + 54 * Math.Sin(anguloFin);
                var arcoGrande = fraccion > 0.5 ? 1 : 0;

                svg.Append($"<path d=\"M 60 60 L {Numero(x1)} {Numero(y1)} A 54 54 0 {arcoGrande} 1 {Numero(x2)} {Numero(y2)} Z\"");
                svg.Append($" fill=\"{componente.Color}\" stroke=\"#FFFFFF\" stroke-width=\"1\" />");
                anguloInicio = anguloFin;
            }
        }

        svg.Append("</svg>");
        return svg.ToString();
    }

    private static decimal Porcentaje(decimal valor, decimal total)
    {
        return total > 0 ? Math.Round(valor / total * 100m, 1) : 0m;
    }

    private static string PorcentajeTexto(decimal valor)
    {
        return $"{valor.ToString("0.#", EsAr)}%";
    }

    private static string Moneda(decimal valor)
    {
        return valor.ToString("C0", EsAr);
    }

    private static string Fecha(DateOnly fecha)
    {
        return fecha.ToString("dd/MM/yyyy", EsAr);
    }

    private static string Numero(double valor)
    {
        return valor.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private sealed record ComponenteGrafico(
        string Etiqueta,
        decimal Valor,
        decimal Porcentaje,
        string Color);

    private sealed record Grafico(
        IReadOnlyList<ComponenteGrafico> Componentes,
        string? Svg,
        string? Aviso);
}
