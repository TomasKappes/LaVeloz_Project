namespace LaVeloz.Application.Clientes;

public sealed record ClienteDto(
    int Id,
    string Nombre,
    string? Dni,
    string Telefono,
    string? Email,
    string? Domicilio,
    string? Localidad,
    bool Activo,
    int CantidadRodados);
