using System.Security.Claims;

namespace LaVeloz.Web.Auth;

public static class ClaimsPrincipalExtensions
{
    public static string ObtenerNombreCompleto(this ClaimsPrincipal usuario)
    {
        return usuario.FindFirst(AuthClaims.NombreCompleto)?.Value
            ?? usuario.Identity?.Name
            ?? "Usuario";
    }

    public static string ObtenerIniciales(this ClaimsPrincipal usuario)
    {
        return usuario.FindFirst(AuthClaims.Iniciales)?.Value ?? "?";
    }

    public static string ObtenerEtiquetaRol(this ClaimsPrincipal usuario)
    {
        return usuario.FindFirst(AuthClaims.EtiquetaRol)?.Value
            ?? usuario.FindFirst(ClaimTypes.Role)?.Value
            ?? string.Empty;
    }

    public static int ObtenerUsuarioId(this ClaimsPrincipal usuario)
    {
        var valor = usuario.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(valor, out var id) ? id : 0;
    }
}
