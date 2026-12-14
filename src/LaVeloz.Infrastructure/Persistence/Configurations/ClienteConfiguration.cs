using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("cliente");
        builder.HasKey(cliente => cliente.Id);

        builder.Property(cliente => cliente.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(cliente => cliente.Dni).HasMaxLength(20).IsRequired();
        builder.HasIndex(cliente => cliente.Dni).IsUnique();

        builder.Property(cliente => cliente.Telefono).HasMaxLength(50).IsRequired();
        builder.Property(cliente => cliente.Email).HasMaxLength(200);
        builder.Property(cliente => cliente.Domicilio).HasMaxLength(200);
        builder.Property(cliente => cliente.Localidad).HasMaxLength(100);
        builder.Property(cliente => cliente.Activo).HasDefaultValue(true);
    }
}
