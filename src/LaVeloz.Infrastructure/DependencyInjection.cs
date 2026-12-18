using LaVeloz.Application.Autenticacion;
using LaVeloz.Application.Caja;
using LaVeloz.Application.Clientes;
using LaVeloz.Application.Reportes;
using LaVeloz.Application.Stock;
using LaVeloz.Application.Taller;
using LaVeloz.Application.Ventas;
using LaVeloz.Infrastructure.Autenticacion;
using LaVeloz.Infrastructure.Persistence;
using LaVeloz.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LaVeloz.Infrastructure;

/// <summary>
/// Punto de registro de la capa de infraestructura. La Web solo llama a
/// AddInfrastructure y no conoce detalles de EF Core ni de Npgsql.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        // Registramos un FACTORY y no un DbContext scoped: en Blazor Server el
        // circuit vive toda la sesion del usuario y DbContext no es thread-safe.
        // Cada operacion pedira un contexto de vida corta al factory.
        services.AddDbContextFactory<AppDbContext>(options =>
            options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

        // Healthcheck real: ejecuta una consulta contra PostgreSQL.
        // Si la BD no responde, /health devuelve 503 en lugar de un texto fijo.
        services.AddHealthChecks()
            .AddNpgSql(connectionString, name: "postgres", tags: ["ready"]);

        // Implementaciones de puertos definidos por Application.
        services.AddScoped<IAutenticacionService, AutenticacionService>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IRodadoRepository, RodadoRepository>();
        services.AddScoped<IInventarioRepository, InventarioRepository>();
        services.AddScoped<ITallerRepository, TallerRepository>();
        services.AddScoped<ICajaRepository, CajaRepository>();
        services.AddScoped<IVentaRepository, VentaRepository>();
        services.AddScoped<IReporteRepository, ReporteRepository>();

        return services;
    }
}
