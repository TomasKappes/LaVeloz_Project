using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Taller;

public sealed class RegistrarDiagnosticoRequest
{
    [Required(ErrorMessage = "El diagnostico es obligatorio.")]
    [StringLength(1000, ErrorMessage = "El diagnostico no puede superar los 1000 caracteres.")]
    public string Diagnostico { get; set; } = string.Empty;
}
