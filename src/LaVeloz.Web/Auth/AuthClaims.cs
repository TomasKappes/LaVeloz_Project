using System.Security.Claims;
using LaVeloz.Application.Autenticacion;
using LaVeloz.Domain.Enums;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace LaVeloz.Web.Auth;

public static class AuthClaims
{
    public const string NombreCompleto = "NombreCompleto";
    public const string Iniciales = "Iniciales";
    public const string EtiquetaRol = "EtiquetaRol";

    public static ClaimsPrincipal CrearPrincipal(UsuarioSesionDto usuario)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.NombreUsuario),
            new(ClaimTypes.Role, usuario.Rol.ToString()),
            new(NombreCompleto, usuario.Nombre),
            new(Iniciales, usuario.Iniciales),
            new(EtiquetaRol, ObtenerEtiqueta(usuario.Rol))
        };

        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identidad);
    }

    public static string ObtenerEtiqueta(RolUsuario rol)
    {
        return rol switch
        {
            RolUsuario.Mecanico => "MECANICO / TALLER",
            RolUsuario.Vendedor => "VENDEDOR / CAJERO",
            RolUsuario.Compras => "COMPRAS Y STOCK",
            RolUsuario.Dueno => "DUENO / ADMINISTRADOR",
            _ => rol.ToString().ToUpperInvariant()
        };
    }
}
