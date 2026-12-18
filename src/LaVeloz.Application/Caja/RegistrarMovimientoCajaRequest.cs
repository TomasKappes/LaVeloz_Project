using System.ComponentModel.DataAnnotations;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Caja;

public sealed class RegistrarMovimientoCajaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "La caja seleccionada no es valida.")]
    public int CajaId { get; set; }

    [EnumDataType(typeof(TipoMovimientoCaja), ErrorMessage = "El tipo de movimiento no es valido.")]
    public TipoMovimientoCaja Tipo { get; set; } = TipoMovimientoCaja.Egreso;

    [EnumDataType(typeof(OrigenMovimientoCaja), ErrorMessage = "El origen del movimiento no es valido.")]
    public OrigenMovimientoCaja OrigenTipo { get; set; } = OrigenMovimientoCaja.Gasto;

    [EnumDataType(typeof(MedioPago), ErrorMessage = "El medio de pago no es valido.")]
    public MedioPago MedioPago { get; set; } = MedioPago.Efectivo;

    [Required(ErrorMessage = "El concepto es obligatorio.")]
    [StringLength(200, ErrorMessage = "El concepto no puede superar los 200 caracteres.")]
    public string Concepto { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "La referencia no puede superar los 100 caracteres.")]
    public string OrigenReferencia { get; set; } = string.Empty;

    public decimal Importe { get; set; }
}
