using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuario");
        builder.HasKey(usuario => usuario.Id);

        builder.Property(usuario => usuario.NombreUsuario).HasMaxLength(50).IsRequired();
        builder.HasIndex(usuario => usuario.NombreUsuario).IsUnique();

        builder.Property(usuario => usuario.Nombre).HasMaxLength(120).IsRequired();
        builder.Property(usuario => usuario.Iniciales).HasMaxLength(4).IsRequired();
        builder.Property(usuario => usuario.PasswordHash).HasMaxLength(255).IsRequired();
        builder.Property(usuario => usuario.Activo).HasDefaultValue(true);
    }
}
