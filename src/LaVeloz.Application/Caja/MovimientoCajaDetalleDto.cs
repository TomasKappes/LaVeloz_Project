using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Caja;

public sealed record MovimientoCajaDetalleDto(
    int Id,
    DateTime FechaHora,
    string Concepto,
    string? OrigenReferencia,
    TipoMovimientoCaja Tipo,
    OrigenMovimientoCaja OrigenTipo,
    MedioPago MedioPago,
    decimal Importe,
    string UsuarioNombre,
    string? ClienteNombre,
    string? RodadoDescripcion,
    List<MovimientoCajaDetalleItemDto> Items,
    List<MovimientoCajaDetalleItemDto> ManoObra,
    string? Observacion);
