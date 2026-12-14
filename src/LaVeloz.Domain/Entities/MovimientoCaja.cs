using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

public class MovimientoCaja
{
    public int Id { get; set; }
    public int CajaId { get; set; }
    public Caja Caja { get; set; } = null!;
    public DateTime FechaHora { get; set; } = DateTime.UtcNow;
    public string Concepto { get; set; } = string.Empty;
    public string? OrigenReferencia { get; set; }
    public MedioPago MedioPago { get; set; }
    public TipoMovimientoCaja Tipo { get; set; }
    public OrigenMovimientoCaja OrigenTipo { get; set; }
    public decimal Importe { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}
