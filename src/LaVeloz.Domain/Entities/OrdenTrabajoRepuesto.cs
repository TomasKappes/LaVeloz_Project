namespace LaVeloz.Domain.Entities;

public class OrdenTrabajoRepuesto
{
    public int Id { get; set; }
    public int OrdenTrabajoId { get; set; }
    public OrdenTrabajo OrdenTrabajo { get; set; } = null!;
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public int Cantidad { get; set; }

    // Snapshot del precio al momento de asignar el repuesto: si el producto
    // cambia de precio despues, la liquidacion de la OT no se altera.
    public decimal PrecioUnitario { get; set; }

    // Snapshot del costo al momento de asignar el repuesto. Mantiene estable
    // el costo historico (COGS) aunque luego se edite Producto.PrecioCosto.
    public decimal PrecioCostoUnitario { get; set; }
}
