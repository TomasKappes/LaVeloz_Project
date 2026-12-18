using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Taller;

public sealed class AsignarRepuestoRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un repuesto valido.")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; } = 1;
}
