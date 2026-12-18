using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Caja;

public sealed record MovimientoCajaDto(
    int Id,
    DateTime FechaHora,
    string Concepto,
    string? OrigenReferencia,
    TipoMovimientoCaja Tipo,
    OrigenMovimientoCaja OrigenTipo,
    MedioPago MedioPago,
    decimal Importe,
    string UsuarioNombre);
