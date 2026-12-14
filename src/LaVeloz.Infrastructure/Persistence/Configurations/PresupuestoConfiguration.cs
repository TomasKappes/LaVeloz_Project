using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class PresupuestoConfiguration : IEntityTypeConfiguration<Presupuesto>
{
    public void Configure(EntityTypeBuilder<Presupuesto> builder)
    {
        builder.ToTable("presupuesto");
        builder.HasKey(presupuesto => presupuesto.Id);

        builder.Property(presupuesto => presupuesto.Justificacion).HasMaxLength(1000);

        builder.HasOne(presupuesto => presupuesto.OrdenTrabajo)
            .WithMany(orden => orden.Presupuestos)
            .HasForeignKey(presupuesto => presupuesto.OrdenTrabajoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(presupuesto => new { presupuesto.OrdenTrabajoId, presupuesto.Version })
            .IsUnique();
    }
}
