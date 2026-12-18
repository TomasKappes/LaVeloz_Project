using System.ComponentModel.DataAnnotations;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed class PresupuestoItemRequest
{
    [EnumDataType(typeof(TipoItemPresupuesto), ErrorMessage = "El tipo de item no es valido.")]
    public TipoItemPresupuesto Tipo { get; set; } = TipoItemPresupuesto.Repuesto;

    public int? ProductoId { get; set; }

    [Required(ErrorMessage = "La descripcion del item es obligatoria.")]
    [StringLength(300, ErrorMessage = "La descripcion no puede superar los 300 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; } = 1;

    public decimal PrecioUnitario { get; set; }
}
