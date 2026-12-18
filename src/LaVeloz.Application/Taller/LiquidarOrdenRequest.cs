using System.ComponentModel.DataAnnotations;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Taller;

public sealed class LiquidarOrdenRequest
{
    [EnumDataType(typeof(MedioPago), ErrorMessage = "Selecciona un medio de pago valido.")]
    public MedioPago MedioPago { get; set; } = MedioPago.Efectivo;
}
