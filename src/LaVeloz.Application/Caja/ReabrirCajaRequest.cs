using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Caja;

public sealed class ReabrirCajaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "La caja seleccionada no es valida.")]
    public int CajaId { get; set; }
}
