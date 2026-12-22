using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Clientes;

public sealed class GuardarClienteRequest
{
    [Required(ErrorMessage = "El nombre y apellido es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    // El DNI es opcional: si se carga se guarda y se valida que no este duplicado.
    [StringLength(20, ErrorMessage = "El DNI no puede superar los 20 caracteres.")]
    public string Dni { get; set; } = string.Empty;

    [Required(ErrorMessage = "El telefono es obligatorio.")]
    [StringLength(50, ErrorMessage = "El telefono no puede superar los 50 caracteres.")]
    public string Telefono { get; set; } = string.Empty;

    // El correo es opcional: su formato se valida en ClienteService solo
    // cuando viene cargado (un string vacio es valido para el formulario).
    [StringLength(200, ErrorMessage = "El correo no puede superar los 200 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "El domicilio no puede superar los 200 caracteres.")]
    public string Domicilio { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "La localidad no puede superar los 100 caracteres.")]
    public string Localidad { get; set; } = string.Empty;
}
