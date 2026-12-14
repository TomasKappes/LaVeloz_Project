using LaVeloz.Domain.Enums;

namespace LaVeloz.Application.Autenticacion;

public interface IAutenticacionService
{
    Task<UsuarioSesionDto?> IniciarSesionAsync(
        string nombreUsuario,
        string password,
        CancellationToken cancellationToken = default);

    Task<UsuarioSesionDto?> ObtenerUsuarioDemoAsync(
        RolUsuario rol,
        CancellationToken cancellationToken = default);
}
