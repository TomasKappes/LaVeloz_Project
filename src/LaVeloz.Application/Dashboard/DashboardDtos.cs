using LaVeloz.Application.Stock;
using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Dashboard;

public sealed record VentaResumenDto(
    int Id,
    string Codigo,
    string ClienteNombre,
    decimal Total,
    MedioPago MedioPago,
    DateTime Fecha);

public sealed record CajaResumenDto(
    EstadoCaja Estado,
    decimal MontoInicial,
    decimal SaldoEsperado,
    DateTime Fecha);

public sealed record DashboardVentasDto(
    DateOnly FechaOperativa,
    decimal TotalCobrosDia,
    int CantidadCobrosDia,
    CajaResumenDto? Caja,
    int EntregasPendientes,
    List<VentaResumenDto> UltimasVentas);

public sealed record ReposicionResumenDto(
    int ProductoId,
    string Codigo,
    string Descripcion,
    int StockActual,
    int StockMinimo,
    NivelStock Nivel);

public sealed record DashboardStockDto(
    int ProductosActivos,
    int Categorias,
    int StockCritico,
    List<ReposicionResumenDto> ReposicionSugerida);

public sealed record FacturacionMensualDto(
    string Etiqueta,
    decimal Taller,
    decimal Mostrador);

public sealed record DashboardDireccionDto(
    DateOnly Desde,
    DateOnly Hasta,
    decimal TotalFacturado,
    int Operaciones,
    decimal TotalTaller,
    decimal TotalMostrador,
    decimal PorcentajeTaller,
    decimal PorcentajeMostrador,
    List<FacturacionMensualDto> FacturacionMensual);
