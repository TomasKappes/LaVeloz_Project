namespace LaVeloz.Application.Clientes;

public sealed record RodadoDto(
    int Id,
    int ClienteId,
    string Marca,
    string Modelo,
    string? Tipo,
    string? Color,
    string? NumeroCuadro,
    string? Observaciones);
