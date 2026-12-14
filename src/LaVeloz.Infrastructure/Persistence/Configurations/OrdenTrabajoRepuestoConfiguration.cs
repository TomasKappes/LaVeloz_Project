using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class OrdenTrabajoRepuestoConfiguration : IEntityTypeConfiguration<OrdenTrabajoRepuesto>
{
    public void Configure(EntityTypeBuilder<OrdenTrabajoRepuesto> builder)
    {
        builder.ToTable("orden_trabajo_repuesto");
        builder.HasKey(repuesto => repuesto.Id);

        builder.HasOne(repuesto => repuesto.OrdenTrabajo)
            .WithMany(orden => orden.Repuestos)
            .HasForeignKey(repuesto => repuesto.OrdenTrabajoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(repuesto => repuesto.Producto)
            .WithMany(producto => producto.OrdenesTrabajoRepuestos)
            .HasForeignKey(repuesto => repuesto.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(repuesto => new { repuesto.OrdenTrabajoId, repuesto.ProductoId })
            .IsUnique();
    }
}
