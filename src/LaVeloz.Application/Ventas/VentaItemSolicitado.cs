using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Ventas;

public sealed class VentaItemSolicitado
{
    [Range(1, int.MaxValue, ErrorMessage = "El producto seleccionado no es valido.")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; } = 1;
}
