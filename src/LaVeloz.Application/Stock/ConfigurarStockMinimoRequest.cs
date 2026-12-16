using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Stock;

public sealed class ConfigurarStockMinimoRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un producto valido.")]
    public int ProductoId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock minimo no puede ser negativo.")]
    public int NuevoStockMinimo { get; set; }
}
