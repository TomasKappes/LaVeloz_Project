using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Reportes;

public sealed record EgresoReporteFilaDto(
    int Id,
    DateTime Fecha,
    string Concepto,
    string? OrigenReferencia,
    OrigenMovimientoCaja OrigenTipo,
    MedioPago MedioPago,
    decimal Importe,
    string UsuarioNombre);

public sealed record SubtotalEgresoDto(OrigenMovimientoCaja OrigenTipo, decimal Total);

public sealed record ReporteEgresosDto(
    DateOnly Desde,
    DateOnly Hasta,
    OrigenMovimientoCaja? OrigenFiltro,
    decimal Total,
    List<SubtotalEgresoDto> SubtotalesPorOrigen,
    List<EgresoReporteFilaDto> Filas);
