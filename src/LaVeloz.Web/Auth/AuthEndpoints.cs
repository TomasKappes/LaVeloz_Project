using LaVeloz.Application.Autenticacion;
using LaVeloz.Domain.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace LaVeloz.Web.Auth;

/// <summary>
/// Endpoints minimos para iniciar y cerrar sesion. Se usan desde formularios
/// HTML normales (POST) porque la cookie solo puede emitirse en una peticion
/// HTTP del servidor, no dentro de un componente interactivo.
/// </summary>
public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/auth/login", async (
            [FromForm] string? usuario,
            [FromForm] string? password,
            IAutenticacionService autenticacion,
            HttpContext http) =>
        {
            var sesion = await autenticacion.IniciarSesionAsync(
                usuario ?? string.Empty,
                password ?? string.Empty);

            if (sesion is null)
            {
                return Results.Redirect("/login?error=1");
            }

            await IniciarSesionAsync(http, sesion);
            return Results.Redirect("/");
        });

        endpoints.MapPost("/auth/demo", async (
            [FromForm] string? rol,
            IAutenticacionService autenticacion,
            HttpContext http) =>
        {
            if (!Enum.TryParse<RolUsuario>(rol, ignoreCase: true, out var rolUsuario))
            {
                return Results.Redirect("/login?error=1");
            }

            var sesion = await autenticacion.ObtenerUsuarioDemoAsync(rolUsuario);
            if (sesion is null)
            {
                return Results.Redirect("/login?error=1");
            }

            await IniciarSesionAsync(http, sesion);
            return Results.Redirect("/");
        });

        endpoints.MapPost("/auth/logout", async (
            [FromForm] string? confirm,
            HttpContext http) =>
        {
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/login");
        });

        return endpoints;
    }

    private static async Task IniciarSesionAsync(HttpContext http, UsuarioSesionDto usuario)
    {
        var principal = AuthClaims.CrearPrincipal(usuario);
        await http.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
    }
}
