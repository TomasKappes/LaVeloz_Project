using System.Globalization;
using LaVeloz.Application.Stock;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Web;

public static class Formato
{
    private static readonly CultureInfo EsAr = CultureInfo.GetCultureInfo("es-AR");

    public static string Moneda(decimal valor)
    {
        return valor.ToString("C0", EsAr);
    }

    public static string Disponibilidad(DisponibilidadProducto disponibilidad)
    {
        return disponibilidad switch
        {
            DisponibilidadProducto.Venta => "Venta",
            DisponibilidadProducto.Taller => "Taller",
            DisponibilidadProducto.VentaYTaller => "Venta y taller",
            _ => disponibilidad.ToString()
        };
    }

    public static string NivelStockTexto(NivelStock nivel)
    {
        return nivel switch
        {
            NivelStock.Agotado => "Agotado",
            NivelStock.Critico => "Crítico",
            NivelStock.EnElLimite => "En el límite",
            _ => "Disponible"
        };
    }
}
