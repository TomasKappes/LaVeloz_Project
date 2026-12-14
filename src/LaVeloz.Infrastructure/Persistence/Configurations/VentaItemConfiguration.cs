using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class VentaItemConfiguration : IEntityTypeConfiguration<VentaItem>
{
    public void Configure(EntityTypeBuilder<VentaItem> builder)
    {
        builder.ToTable("venta_item");
        builder.HasKey(item => item.Id);

        builder.HasOne(item => item.Venta)
            .WithMany(venta => venta.Items)
            .HasForeignKey(item => item.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(item => item.Producto)
            .WithMany(producto => producto.VentaItems)
            .HasForeignKey(item => item.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
