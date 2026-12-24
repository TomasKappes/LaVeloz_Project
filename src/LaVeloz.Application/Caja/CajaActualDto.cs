using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Caja;

public sealed record CajaActualDto(
    int Id,
    DateTime Fecha,
    DateOnly FechaOperativa,
    decimal MontoInicial,
    EstadoCaja Estado,
    DateTime? FechaCierre,
    decimal? DeclaradoEfectivo,
    decimal? DeclaradoTarjeta,
    decimal? DeclaradoTransferencia,
    decimal TotalIngresos,
    decimal TotalEgresos,
    decimal SaldoEsperado,
    decimal EfectivoRegistrado,
    decimal TarjetaRegistrado,
    decimal TransferenciaRegistrado,
    List<MovimientoCajaDto> Movimientos,
    DateTime? FechaReapertura);
