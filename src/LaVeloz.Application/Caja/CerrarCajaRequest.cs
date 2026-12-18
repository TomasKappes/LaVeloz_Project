using System.ComponentModel.DataAnnotations;

namespace LaVeloz.Application.Caja;

public sealed class CerrarCajaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "La caja seleccionada no es valida.")]
    public int CajaId { get; set; }

    public decimal DeclaradoEfectivo { get; set; }

    public decimal DeclaradoTarjeta { get; set; }

    public decimal DeclaradoTransferencia { get; set; }
}
