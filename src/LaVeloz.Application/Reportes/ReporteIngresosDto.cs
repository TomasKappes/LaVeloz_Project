using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Reportes;

public sealed record IngresoReporteFilaDto(
    int Id,
    DateTime Fecha,
    string Concepto,
    string? OrigenReferencia,
    OrigenMovimientoCaja OrigenTipo,
    MedioPago MedioPago,
    decimal Importe,
    string UsuarioNombre);

public sealed record ReporteIngresosDto(
    DateOnly Desde,
    DateOnly Hasta,
    MedioPago? MedioPagoFiltro,
    decimal Total,
    decimal TotalEfectivo,
    decimal TotalTarjeta,
    decimal TotalTransferencia,
    List<IngresoReporteFilaDto> Filas);
