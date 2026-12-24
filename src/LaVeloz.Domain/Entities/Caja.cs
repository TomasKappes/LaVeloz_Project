using LaVeloz.Domain.Enums;

namespace LaVeloz.Domain.Entities;

public class Caja
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public DateOnly FechaOperativa { get; set; }
    public decimal MontoInicial { get; set; }
    public EstadoCaja Estado { get; private set; } = EstadoCaja.Abierta;
    public decimal? DeclaradoEfectivo { get; private set; }
    public decimal? DeclaradoTarjeta { get; private set; }
    public decimal? DeclaradoTransferencia { get; private set; }
    public DateTime? FechaCierre { get; private set; }
    public DateTime? FechaReapertura { get; private set; }
    public int? UsuarioReaperturaId { get; private set; }

    public Usuario? UsuarioReapertura { get; set; }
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

    public void Reabrir(int usuarioId, DateTime fechaReapertura, DateOnly fechaActual)
    {
        if (Estado != EstadoCaja.Cerrada)
        {
            throw new InvalidOperationException("La caja ya esta abierta.");
        }

        if (FechaReapertura.HasValue)
        {
            throw new InvalidOperationException("La caja ya fue reabierta una vez; no se puede reabrir nuevamente.");
        }

        if (usuarioId <= 0)
        {
            throw new ArgumentException("El usuario de reapertura no es valido.");
        }

        if (FechaOperativa != fechaActual)
        {
            throw new InvalidOperationException("Solo se puede reabrir una caja del dia actual.");
        }

        // No se tocan movimientos, monto inicial ni el ultimo arqueo declarado:
        // la caja vuelve a estar operativa conservando toda su trazabilidad.
        FechaReapertura = fechaReapertura;
        UsuarioReaperturaId = usuarioId;
        Estado = EstadoCaja.Abierta;
    }
}
