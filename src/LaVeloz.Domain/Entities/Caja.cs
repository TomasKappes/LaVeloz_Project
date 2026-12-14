using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

public class Caja
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public decimal MontoInicial { get; set; }
    public EstadoCaja Estado { get; private set; } = EstadoCaja.Abierta;
    public decimal? DeclaradoEfectivo { get; private set; }
    public decimal? DeclaradoTarjeta { get; private set; }
    public decimal? DeclaradoTransferencia { get; private set; }
    public DateTime? FechaCierre { get; private set; }

    public ICollection<MovimientoCaja> Movimientos { get; set; } = new List<MovimientoCaja>();

    public void Cerrar(
        decimal declaradoEfectivo,
        decimal declaradoTarjeta,
        decimal declaradoTransferencia,
        DateTime? fecha = null)
    {
        if (Estado != EstadoCaja.Abierta)
        {
            throw new InvalidOperationException("La caja ya esta cerrada.");
        }

        if (declaradoEfectivo < 0 || declaradoTarjeta < 0 || declaradoTransferencia < 0)
        {
            throw new ArgumentException("Los montos declarados no pueden ser negativos.");
        }

        DeclaradoEfectivo = declaradoEfectivo;
        DeclaradoTarjeta = declaradoTarjeta;
        DeclaradoTransferencia = declaradoTransferencia;
        FechaCierre = fecha ?? DateTime.UtcNow;
        Estado = EstadoCaja.Cerrada;
    }
}
