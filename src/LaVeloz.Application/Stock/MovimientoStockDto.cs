using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Stock;

public sealed record MovimientoStockDto(
    int Id,
    DateTime Fecha,
    int ProductoId,
    string ProductoCodigo,
    string ProductoDescripcion,
    TipoMovimientoStock Tipo,
    MotivoAjuste? Motivo,
    string? OrigenReferencia,
    string? Justificacion,
    int Cantidad,
    int StockAntes,
    int StockDespues,
    int UsuarioId,
    string UsuarioNombre);
