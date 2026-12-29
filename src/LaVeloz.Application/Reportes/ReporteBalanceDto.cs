using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Reportes;

public sealed record BalanceDetalleCostoDto(
    int ProductoId,
    string Codigo,
    string Descripcion,
    OrigenCostoRepuesto Origen,
    int Cantidad,
    decimal CostoUnitario,
    decimal CostoTotal);

public sealed record BalanceMedioPagoDto(
    string Etiqueta,
    MedioPago? MedioPago,
    decimal Importe,
    decimal Porcentaje);

public sealed record BalanceSerieDto(
    string Etiqueta,
    decimal ManoObra,
    decimal Repuestos,
    decimal Mostrador)
{
    public decimal Total => ManoObra + Repuestos + Mostrador;
}

public sealed record ReporteBalanceDto(
    DateOnly Desde,
    DateOnly Hasta,
    string Agrupacion,
    decimal IngresosMostrador,
    decimal IngresosTallerRepuestos,
    decimal IngresosTallerManoObra,
    decimal IngresosOperativos,
    decimal CostoRepuestosMostrador,
    decimal CostoRepuestosTaller,
    decimal CostoRepuestos,
    decimal GananciaBruta,
    decimal EgresosOperativos,
    decimal Retiros,
    decimal GananciaNetaOperativa,
    List<BalanceMedioPagoDto> IngresosPorMedioPago,
    List<BalanceDetalleCostoDto> DetalleCostos,
    List<BalanceSerieDto> Serie)
{
    public decimal MargenBrutoPorcentaje =>
        IngresosOperativos > 0 ? Math.Round(GananciaBruta / IngresosOperativos * 100, 1) : 0m;
}
