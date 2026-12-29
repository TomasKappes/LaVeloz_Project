using System.Globalization;
using LaVeloz.Application.Exportacion;
using LaVeloz.Application.Reportes;
using LaVeloz.Domain.Common;
using LaVeloz.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace LaVeloz.Web.Exportacion;

public static class ExportEndpoints
{
    public static IEndpointRouteBuilder MapExportEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/export/informes/ingresos.csv", async (
            IExportacionService exportacion,
            string? desde,
            string? hasta,
            string? medio,
            CancellationToken cancellationToken) =>
        {
            if (!TryParseRango(desde, hasta, out var desdeFecha, out var hastaFecha, out var error))
            {
                return Results.BadRequest(error);
            }

            MedioPago? medioPago = null;
            if (!string.IsNullOrWhiteSpace(medio))
            {
                if (!Enum.TryParse<MedioPago>(medio, ignoreCase: true, out var parseado))
                {
                    return Results.BadRequest("El medio de pago no es valido.");
                }

                medioPago = parseado;
            }

            var archivo = await exportacion.ExportarIngresosAsync(desdeFecha, hastaFecha, medioPago, cancellationToken);
            return Results.File(archivo.Contenido, archivo.ContentType, archivo.NombreArchivo);
        }).RequireAuthorization(politica => politica.RequireRole("Dueno"));

        endpoints.MapGet("/export/informes/egresos.csv", async (
            IExportacionService exportacion,
            string? desde,
            string? hasta,
            string? origen,
            CancellationToken cancellationToken) =>
        {
            if (!TryParseRango(desde, hasta, out var desdeFecha, out var hastaFecha, out var error))
            {
                return Results.BadRequest(error);
            }

            OrigenMovimientoCaja? origenTipo = null;
            if (!string.IsNullOrWhiteSpace(origen))
            {
                if (!Enum.TryParse<OrigenMovimientoCaja>(origen, ignoreCase: true, out var parseado))
                {
                    return Results.BadRequest("La categoria de egreso no es valida.");
                }

                origenTipo = parseado;
            }

            var archivo = await exportacion.ExportarEgresosAsync(desdeFecha, hastaFecha, origenTipo, cancellationToken);
            return Results.File(archivo.Contenido, archivo.ContentType, archivo.NombreArchivo);
        }).RequireAuthorization(politica => politica.RequireRole("Dueno"));

        endpoints.MapGet("/export/informes/por-sector.csv", async (
            IExportacionService exportacion,
            string? desde,
            string? hasta,
            CancellationToken cancellationToken) =>
        {
            if (!TryParseRango(desde, hasta, out var desdeFecha, out var hastaFecha, out var error))
            {
                return Results.BadRequest(error);
            }

            var archivo = await exportacion.ExportarPorSectorAsync(desdeFecha, hastaFecha, cancellationToken);
            return Results.File(archivo.Contenido, archivo.ContentType, archivo.NombreArchivo);
        }).RequireAuthorization(politica => politica.RequireRole("Dueno"));

        endpoints.MapGet("/export/informes/balance-panel.pdf", async (
            IBalancePanelPdfService panelPdf,
            string? desde,
            string? hasta,
            CancellationToken cancellationToken) =>
        {
            if (!TryParseRango(desde, hasta, out var desdeFecha, out var hastaFecha, out var error))
            {
                return Results.BadRequest(error);
            }

            var archivo = await panelPdf.GenerarAsync(desdeFecha, hastaFecha, cancellationToken);
            return Results.File(archivo.Contenido, archivo.ContentType, archivo.NombreArchivo);
        }).RequireAuthorization(politica => politica.RequireRole("Dueno"));

        endpoints.MapGet("/export/informes/balance.csv", async (
            IExportacionService exportacion,
            string? desde,
            string? hasta,
            CancellationToken cancellationToken) =>
        {
            if (!TryParseRango(desde, hasta, out var desdeFecha, out var hastaFecha, out var error))
            {
                return Results.BadRequest(error);
            }

            var archivo = await exportacion.ExportarBalanceAsync(desdeFecha, hastaFecha, cancellationToken);
            return Results.File(archivo.Contenido, archivo.ContentType, archivo.NombreArchivo);
        }).RequireAuthorization(politica => politica.RequireRole("Dueno"));

        endpoints.MapGet("/export/informes/rotacion.csv", async (
            IExportacionService exportacion,
            string? desde,
            string? hasta,
            string? categoria,
            CancellationToken cancellationToken) =>
        {
            if (!TryParseRango(desde, hasta, out var desdeFecha, out var hastaFecha, out var error))
            {
                return Results.BadRequest(error);
            }

            var archivo = await exportacion.ExportarRotacionAsync(desdeFecha, hastaFecha, categoria, cancellationToken);
            return Results.File(archivo.Contenido, archivo.ContentType, archivo.NombreArchivo);
        }).RequireAuthorization(politica => politica.RequireRole("Compras", "Dueno"));

        endpoints.MapGet("/export/caja.csv", async (
            IExportacionService exportacion,
            CancellationToken cancellationToken) =>
        {
            var archivo = await exportacion.ExportarCajaActualAsync(cancellationToken);
            return archivo is null
                ? Results.NotFound("No hay una caja para exportar.")
                : Results.File(archivo.Contenido, archivo.ContentType, archivo.NombreArchivo);
        }).RequireAuthorization(politica => politica.RequireRole("Vendedor", "Dueno"));

        return endpoints;
    }

    private static bool TryParseRango(
        string? desdeTexto,
        string? hastaTexto,
        out DateOnly desde,
        out DateOnly hasta,
        out string? error)
    {
        var hoy = FechaNegocio.Hoy;
        error = null;

        if (string.IsNullOrWhiteSpace(desdeTexto))
        {
            desde = new DateOnly(hoy.Year, hoy.Month, 1);
        }
        else if (!DateOnly.TryParseExact(desdeTexto, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out desde))
        {
            hasta = hoy;
            error = "La fecha Desde no es valida.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(hastaTexto))
        {
            hasta = hoy;
        }
        else if (!DateOnly.TryParseExact(hastaTexto, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out hasta))
        {
            error = "La fecha Hasta no es valida.";
            return false;
        }

        if (desde > hasta)
        {
            error = "La fecha Desde no puede ser posterior a la fecha Hasta.";
            return false;
        }

        return true;
    }
}
