using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

/// <summary>
/// Registro inmutable de cada cambio de stock. Nunca se edita ni se borra:
/// las correcciones se hacen con un movimiento compensatorio (tipo Reversa).
/// </summary>
public class MovimientoStock
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public TipoMovimientoStock Tipo { get; set; }
    public MotivoAjuste? Motivo { get; set; }
    public string? OrigenReferencia { get; set; }
    public string? Justificacion { get; set; }
    public int Cantidad { get; set; }
    public int StockAntes { get; set; }
    public int StockDespues { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}
