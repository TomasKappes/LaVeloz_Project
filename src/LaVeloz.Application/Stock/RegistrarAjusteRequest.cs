using System.ComponentModel.DataAnnotations;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Stock;

public sealed class RegistrarAjusteRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un producto valido.")]
    public int ProductoId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El conteo fisico no puede ser negativo.")]
    public int ConteoFisico { get; set; }

    [EnumDataType(typeof(MotivoAjuste), ErrorMessage = "Selecciona un motivo de ajuste.")]
    public MotivoAjuste Motivo { get; set; }

    [Required(ErrorMessage = "La justificacion es obligatoria.")]
    [StringLength(500, ErrorMessage = "La justificacion no puede superar los 500 caracteres.")]
    public string Justificacion { get; set; } = string.Empty;
}
