namespace LaVeloz.Domain.Entities;

public class VentaItem
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public Venta Venta { get; set; } = null!;
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    // Snapshot del costo del producto al momento de la venta. Se guarda aparte
    // de Producto.PrecioCosto para que el COGS historico no cambie si luego se
    // actualiza el costo del producto en el catalogo.
    public decimal PrecioCostoUnitario { get; set; }

    public decimal Subtotal { get; private set; }

    public void RecalcularSubtotal()
    {
        Subtotal = Cantidad * PrecioUnitario;
    }
}
