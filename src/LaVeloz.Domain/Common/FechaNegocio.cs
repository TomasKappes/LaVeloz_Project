using System.Globalization;

namespace LaVeloz.Domain.Common;

/// <summary>
/// Centraliza las reglas de fecha/hora del negocio. La base guarda timestamps
/// en UTC, pero la jornada operativa se define en la zona horaria de Sunchales.
/// </summary>
public static class FechaNegocio
{
    public const string ZonaHorariaId = "America/Argentina/Buenos_Aires";

    private static readonly TimeZoneInfo Zona = TimeZoneInfo.FindSystemTimeZoneById(ZonaHorariaId);

    public static DateOnly Hoy => FechaOperativa(DateTime.UtcNow);

    public static DateOnly FechaOperativa(DateTime utc)
    {
        var local = AHoraLocal(utc);
        return DateOnly.FromDateTime(local);
    }

    public static DateTime AHoraLocal(DateTime utc)
    {
        var utcNormalizado = NormalizarUtc(utc);
        return TimeZoneInfo.ConvertTimeFromUtc(utcNormalizado, Zona);
    }

    public static DateTime InicioDiaUtc(DateOnly fecha)
    {
        var local = fecha.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(local, Zona);
    }

    public static (DateTime DesdeUtc, DateTime HastaExclusivaUtc) RangoUtc(DateOnly desde, DateOnly hasta)
    {
        var inicio = InicioDiaUtc(desde);
        var finExclusivo = InicioDiaUtc(hasta.AddDays(1));
        return (inicio, finExclusivo);
    }

    public static string Formatear(DateTime utc, string formato)
    {
        return AHoraLocal(utc).ToString(formato, CultureInfo.GetCultureInfo("es-AR"));
    }

    private static DateTime NormalizarUtc(DateTime valor)
    {
        return valor.Kind switch
        {
            DateTimeKind.Utc => valor,
            DateTimeKind.Local => valor.ToUniversalTime(),
            _ => DateTime.SpecifyKind(valor, DateTimeKind.Utc)
        };
    }
}
