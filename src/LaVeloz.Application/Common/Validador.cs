using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Common;

internal static class Validador
{
    public static string? Validar(object modelo)
    {
        var resultados = new List<ValidationResult>();
        var contexto = new ValidationContext(modelo);

        if (Validator.TryValidateObject(modelo, contexto, resultados, validateAllProperties: true))
        {
            return null;
        }

        return resultados.FirstOrDefault()?.ErrorMessage ?? "Los datos ingresados no son validos.";
    }
}
