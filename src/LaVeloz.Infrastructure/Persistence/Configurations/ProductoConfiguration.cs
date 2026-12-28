using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("producto");
        builder.HasKey(producto => producto.Id);

        builder.Property(producto => producto.Codigo).HasMaxLength(50).IsRequired();
        builder.HasIndex(producto => producto.Codigo).IsUnique();

        builder.Property(producto => producto.Descripcion).HasMaxLength(200).IsRequired();
        builder.Property(producto => producto.Categoria).HasMaxLength(100).IsRequired();
        builder.Property(producto => producto.Marca).HasMaxLength(100);
        builder.Property(producto => producto.Unidad).HasMaxLength(30).IsRequired();
        builder.Property(producto => producto.Activo).HasDefaultValue(true);

        builder.HasIndex(producto => producto.Categoria);

        // Propiedades calculadas en C#: no se guardan como columnas.
        builder.Ignore(producto => producto.TieneStockBajo);
        builder.Ignore(producto => producto.DisponibleParaVenta);
        builder.Ignore(producto => producto.DisponibleParaTaller);
    }
}
