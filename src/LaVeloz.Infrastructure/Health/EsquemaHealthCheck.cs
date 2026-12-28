using LaVeloz.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace LaVeloz.Infrastructure.Health;

/// <summary>
/// Verifica que la base PostgreSQL tenga todas las migraciones aplicadas.
/// Si falta alguna migracion (o la base no existe), readiness queda en 503.
/// </summary>
public sealed class EsquemaHealthCheck : IHealthCheck
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public EsquemaHealthCheck(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);
            var pendientes = (await db.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();

            return pendientes.Count > 0
                ? HealthCheckResult.Unhealthy($"Hay {pendientes.Count} migracion(es) pendiente(s).")
                : HealthCheckResult.Healthy("Esquema de base de datos al dia.");
        }
        catch (Exception)
        {
            return HealthCheckResult.Unhealthy("No se pudo verificar el esquema de la base de datos.");
        }
    }
}
