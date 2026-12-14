using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class PresupuestoItemConfiguration : IEntityTypeConfiguration<PresupuestoItem>
{
    public void Configure(EntityTypeBuilder<PresupuestoItem> builder)
    {
        builder.ToTable("presupuesto_item");
        builder.HasKey(item => item.Id);

        builder.Property(item => item.Descripcion).HasMaxLength(300).IsRequired();

        builder.HasOne(item => item.Presupuesto)
            .WithMany(presupuesto => presupuesto.Items)
            .HasForeignKey(item => item.PresupuestoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(item => item.Producto)
            .WithMany(producto => producto.PresupuestoItems)
            .HasForeignKey(item => item.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
