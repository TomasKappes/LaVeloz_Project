using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

/// <summary>
/// Venta simple de mostrador para la v1.0. No incluye senas, reservas,
/// devoluciones, cuenta corriente ni logica fiscal compleja.
/// </summary>
public class Venta
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public int VendedorId { get; set; }
    public Usuario Vendedor { get; set; } = null!;
    public MedioPago MedioPago { get; set; }
    public decimal Subtotal { get; private set; }
    public decimal Descuento { get; set; }
    public decimal Recargo { get; set; }
    public decimal Total { get; private set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    public ICollection<VentaItem> Items { get; set; } = new List<VentaItem>();

    public void RecalcularTotales()
    {
        Subtotal = Items.Sum(item => item.Cantidad * item.PrecioUnitario);
        Total = Subtotal - Descuento + Recargo;
    }
}
