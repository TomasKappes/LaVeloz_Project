using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

public class Producto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string? Marca { get; set; }
    public decimal PrecioCosto { get; set; }
    public decimal PrecioVenta { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public string Unidad { get; set; } = "Unidad";
    public DisponibilidadProducto Disponibilidad { get; set; } = DisponibilidadProducto.VentaYTaller;
    public bool Activo { get; set; } = true;

    // Regla de HU2.3: la alerta se deriva del stock, no se guarda como estado.
    public bool TieneStockBajo => StockActual <= StockMinimo;

    // Reglas de disponibilidad centralizadas: cualquier flujo que venda o
    // asigne repuestos debe consultar estas propiedades, no el enum directo.
    public bool DisponibleParaVenta =>
        Activo && Disponibilidad != DisponibilidadProducto.Taller;

    public bool DisponibleParaTaller =>
        Activo && Disponibilidad != DisponibilidadProducto.Venta;

    public ICollection<MovimientoStock> MovimientosStock { get; set; } = new List<MovimientoStock>();
    public ICollection<PresupuestoItem> PresupuestoItems { get; set; } = new List<PresupuestoItem>();
    public ICollection<OrdenTrabajoRepuesto> OrdenesTrabajoRepuestos { get; set; } = new List<OrdenTrabajoRepuesto>();
    public ICollection<VentaItem> VentaItems { get; set; } = new List<VentaItem>();
}
