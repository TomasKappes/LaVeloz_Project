using System.ComponentModel.DataAnnotations;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Ventas;

public sealed class RegistrarVentaRequest
{
    public int? ClienteId { get; set; }

    [EnumDataType(typeof(MedioPago), ErrorMessage = "Selecciona un medio de pago valido.")]
    public MedioPago MedioPago { get; set; } = MedioPago.Efectivo;

    public List<VentaItemSolicitado> Items { get; set; } = [];
}
