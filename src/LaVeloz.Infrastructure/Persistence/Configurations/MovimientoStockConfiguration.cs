using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class MovimientoStockConfiguration : IEntityTypeConfiguration<MovimientoStock>
{
    public void Configure(EntityTypeBuilder<MovimientoStock> builder)
    {
        builder.ToTable("movimiento_stock");
        builder.HasKey(movimiento => movimiento.Id);

        builder.Property(movimiento => movimiento.OrigenReferencia).HasMaxLength(100);
        builder.Property(movimiento => movimiento.Justificacion).HasMaxLength(500);

        builder.HasOne(movimiento => movimiento.Producto)
            .WithMany(producto => producto.MovimientosStock)
            .HasForeignKey(movimiento => movimiento.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(movimiento => movimiento.Usuario)
            .WithMany()
            .HasForeignKey(movimiento => movimiento.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(movimiento => new { movimiento.ProductoId, movimiento.Fecha });
    }
}
