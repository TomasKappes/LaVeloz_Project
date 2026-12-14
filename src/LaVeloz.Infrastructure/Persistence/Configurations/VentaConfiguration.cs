using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("venta");
        builder.HasKey(venta => venta.Id);

        builder.Property(venta => venta.Codigo).HasMaxLength(50).IsRequired();
        builder.HasIndex(venta => venta.Codigo).IsUnique();

        builder.HasOne(venta => venta.Cliente)
            .WithMany(cliente => cliente.Ventas)
            .HasForeignKey(venta => venta.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(venta => venta.Vendedor)
            .WithMany(usuario => usuario.Ventas)
            .HasForeignKey(venta => venta.VendedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(venta => venta.Fecha);
    }
}
