namespace LaVeloz.Application.Common;

/// <summary>
/// Normalizacion de datos identificatorios para evitar duplicados
/// semanticos por formato o mayusculas.
/// </summary>
public static class Normalizador
{
    public static string? Dni(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;
        }

        var digitos = new string(valor.Where(caracter => caracter is >= '0' and <= '9').ToArray());
        return digitos.Length == 0 ? null : digitos;
    }

    public static string Codigo(string? valor)
    {
        return (valor ?? string.Empty).Trim().ToUpperInvariant();
    }
}
