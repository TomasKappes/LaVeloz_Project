using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LaVeloz.Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core del sistema. Las entidades viven en Domain; este
/// contexto solo define como se persisten en PostgreSQL.
/// </summary>
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Rodado> Rodados => Set<Rodado>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<MovimientoStock> MovimientosStock => Set<MovimientoStock>();
    public DbSet<OrdenTrabajo> OrdenesTrabajo => Set<OrdenTrabajo>();
    public DbSet<Presupuesto> Presupuestos => Set<Presupuesto>();
    public DbSet<PresupuestoItem> PresupuestosItems => Set<PresupuestoItem>();
    public DbSet<OrdenTrabajoRepuesto> OrdenesTrabajoRepuestos => Set<OrdenTrabajoRepuesto>();
    public DbSet<OrdenTrabajoTarea> OrdenesTrabajoTareas => Set<OrdenTrabajoTarea>();
    public DbSet<Caja> Cajas => Set<Caja>();
    public DbSet<MovimientoCaja> MovimientosCaja => Set<MovimientoCaja>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<VentaItem> VentasItems => Set<VentaItem>();
    public DbSet<ContadorCodigo> ContadoresCodigo => Set<ContadorCodigo>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Reglas globales para no repetirlas en cada entidad.
        configurationBuilder.Properties<decimal>().HavePrecision(12, 2);
        configurationBuilder.Properties<string>().HaveMaxLength(200);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Guardamos los enums como texto: la BD queda legible y no depende
        // del orden numerico del enum en C#.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                // Considera tanto enums como enums nullable (ej. MotivoAjuste?).
                var tipoBase = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (!tipoBase.IsEnum)
                {
                    continue;
                }

                modelBuilder.Entity(entityType.ClrType)
                    .Property(property.Name)
                    .HasConversion<string>()
                    .HasMaxLength(30);
            }
        }

        base.OnModelCreating(modelBuilder);
    }
}
