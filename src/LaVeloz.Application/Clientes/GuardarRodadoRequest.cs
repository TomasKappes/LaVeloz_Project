using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Clientes;

public sealed class GuardarRodadoRequest
{
    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(100, ErrorMessage = "La marca no puede superar los 100 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(100, ErrorMessage = "El modelo no puede superar los 100 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "El tipo no puede superar los 50 caracteres.")]
    public string Tipo { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "El color no puede superar los 50 caracteres.")]
    public string Color { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "El numero de cuadro no puede superar los 100 caracteres.")]
    public string NumeroCuadro { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
    public string Observaciones { get; set; } = string.Empty;
}
