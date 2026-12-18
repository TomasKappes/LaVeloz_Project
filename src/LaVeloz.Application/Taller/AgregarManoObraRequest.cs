using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Taller;

public sealed class AgregarManoObraRequest
{
    [Required(ErrorMessage = "La descripcion es obligatoria.")]
    [StringLength(300, ErrorMessage = "La descripcion no puede superar los 300 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; } = 1;

    public decimal PrecioUnitario { get; set; }
}
