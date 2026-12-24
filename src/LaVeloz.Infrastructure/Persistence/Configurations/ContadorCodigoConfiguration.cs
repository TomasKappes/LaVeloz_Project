using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class ContadorCodigoConfiguration : IEntityTypeConfiguration<ContadorCodigo>
{
    public void Configure(EntityTypeBuilder<ContadorCodigo> builder)
    {
        builder.ToTable("contador_codigo");
        builder.HasKey(contador => contador.Nombre);

        builder.Property(contador => contador.Nombre).HasMaxLength(50).IsRequired();
        builder.Property(contador => contador.Ultimo).IsRequired();
    }
}
