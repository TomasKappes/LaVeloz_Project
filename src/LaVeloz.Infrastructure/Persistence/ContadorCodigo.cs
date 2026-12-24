namespace LaVeloz.Infrastructure.Persistence;

/// <summary>
/// Contadores transaccionales para codigos correlativos visibles
/// (V-XXXX, OT-XXXX). Se actualizan dentro de la misma transaccion que crea
/// el comprobante para evitar colisiones y huecos por rollback.
/// </summary>
public sealed class ContadorCodigo
{
    public string Nombre { get; set; } = string.Empty;
    public int Ultimo { get; set; }
}
