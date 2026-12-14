using LaVeloz.Application.Autenticacion;
using LaVeloz.Domain.Entities;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Autenticacion;

public sealed class AutenticacionService : IAutenticacionService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly PasswordHasher<Usuario> _hasher = new();

    public AutenticacionService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<UsuarioSesionDto?> IniciarSesionAsync(
        string nombreUsuario,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
        var login = nombreUsuario.Trim().ToLowerInvariant();

        var usuario = await db.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(
                candidato => candidato.NombreUsuario.ToLower() == login && candidato.Activo,
                cancellationToken);

        if (usuario is null)
        {
            return null;
        }

        var verificacion = _hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, password);
        if (verificacion == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return Mapear(usuario);
    }

    public async Task<UsuarioSesionDto?> ObtenerUsuarioDemoAsync(
        RolUsuario rol,
        CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

        var usuario = await db.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(candidato => candidato.Rol == rol && candidato.Activo, cancellationToken);

        return usuario is null ? null : Mapear(usuario);
    }

    private static UsuarioSesionDto Mapear(Usuario usuario)
    {
        return new UsuarioSesionDto(
            usuario.Id,
            usuario.NombreUsuario,
            usuario.Nombre,
            usuario.Iniciales,
            usuario.Rol);
    }
}
