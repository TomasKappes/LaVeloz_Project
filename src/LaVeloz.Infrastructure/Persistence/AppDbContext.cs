using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core del sistema. En el Paso 0 queda vacio: todavia no hay
/// entidades de negocio. En el Sprint 1 se agregaran los DbSet del MVP.
/// </summary>
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
