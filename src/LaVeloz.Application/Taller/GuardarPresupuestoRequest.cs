using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Taller;

public sealed class GuardarPresupuestoRequest
{
    [StringLength(1000, ErrorMessage = "La justificacion no puede superar los 1000 caracteres.")]
    public string Justificacion { get; set; } = string.Empty;

    public List<PresupuestoItemRequest> Items { get; set; } = [];
}
