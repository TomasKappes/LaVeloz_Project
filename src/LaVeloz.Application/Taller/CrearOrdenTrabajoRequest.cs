using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Taller;

public sealed class CrearOrdenTrabajoRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un cliente valido.")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una bicicleta valida.")]
    public int RodadoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un mecanico valido.")]
    public int MecanicoId { get; set; }

    [Required(ErrorMessage = "La falla declarada es obligatoria.")]
    [StringLength(1000, ErrorMessage = "La falla declarada no puede superar los 1000 caracteres.")]
    public string FallaDeclarada { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Los trabajos solicitados no pueden superar los 1000 caracteres.")]
    public string TrabajosSolicitados { get; set; } = string.Empty;

    // Desmarcado (false) = el cliente no pide presupuesto previo:
    // la OT se crea directamente en EnReparacion.
    public bool RequierePresupuesto { get; set; }
}
