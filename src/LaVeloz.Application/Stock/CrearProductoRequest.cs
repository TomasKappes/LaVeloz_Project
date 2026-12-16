using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Stock;

public sealed class CrearProductoRequest : ProductoRequestBase
{
    [Range(0, int.MaxValue, ErrorMessage = "El stock inicial no puede ser negativo.")]
    public int StockInicial { get; set; }
}
