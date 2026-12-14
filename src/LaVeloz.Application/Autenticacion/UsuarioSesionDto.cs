using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Autenticacion;

/// <summary>
/// Datos minimos del usuario autenticado que viajan a la capa Web.
/// Nunca incluye PasswordHash ni datos sensibles.
/// </summary>
public sealed record UsuarioSesionDto(
    int Id,
    string NombreUsuario,
    string Nombre,
    string Iniciales,
    RolUsuario Rol);
