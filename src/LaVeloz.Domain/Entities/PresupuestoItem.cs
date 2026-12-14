using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

public class PresupuestoItem
{
    public int Id { get; set; }
    public int PresupuestoId { get; set; }
    public Presupuesto Presupuesto { get; set; } = null!;
    public TipoItemPresupuesto Tipo { get; set; }
    public int? ProductoId { get; set; }
    public Producto? Producto { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; private set; }

    public void RecalcularSubtotal()
    {
        Subtotal = Cantidad * PrecioUnitario;
    }
}
