using System.ComponentModel.DataAnnotations;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Stock;

public abstract class ProductoRequestBase
{
    [Required(ErrorMessage = "El codigo es obligatorio.")]
    [StringLength(50, ErrorMessage = "El codigo no puede superar los 50 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripcion es obligatoria.")]
    [StringLength(200, ErrorMessage = "La descripcion no puede superar los 200 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoria es obligatoria.")]
    [StringLength(100, ErrorMessage = "La categoria no puede superar los 100 caracteres.")]
    public string Categoria { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "La marca no puede superar los 100 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    public decimal PrecioCosto { get; set; }

    public decimal PrecioVenta { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock minimo no puede ser negativo.")]
    public int StockMinimo { get; set; }

    [Required(ErrorMessage = "La unidad es obligatoria.")]
    [StringLength(30, ErrorMessage = "La unidad no puede superar los 30 caracteres.")]
    public string Unidad { get; set; } = "Unidad";

    [EnumDataType(typeof(DisponibilidadProducto), ErrorMessage = "La disponibilidad seleccionada no es valida.")]
    public DisponibilidadProducto Disponibilidad { get; set; } = DisponibilidadProducto.VentaYTaller;
}
