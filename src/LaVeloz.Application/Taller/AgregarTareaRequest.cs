using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Taller;

public sealed class AgregarTareaRequest
{
    [Required(ErrorMessage = "La tarea es obligatoria.")]
    [StringLength(300, ErrorMessage = "La tarea no puede superar los 300 caracteres.")]
    public string Tarea { get; set; } = string.Empty;
}
