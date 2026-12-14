using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class RodadoConfiguration : IEntityTypeConfiguration<Rodado>
{
    public void Configure(EntityTypeBuilder<Rodado> builder)
    {
        builder.ToTable("rodado");
        builder.HasKey(rodado => rodado.Id);

        builder.Property(rodado => rodado.Marca).HasMaxLength(100).IsRequired();
        builder.Property(rodado => rodado.Modelo).HasMaxLength(100).IsRequired();
        builder.Property(rodado => rodado.Tipo).HasMaxLength(50);
        builder.Property(rodado => rodado.Color).HasMaxLength(50);
        builder.Property(rodado => rodado.NumeroCuadro).HasMaxLength(100);
        builder.Property(rodado => rodado.Observaciones).HasMaxLength(500);

        builder.HasOne(rodado => rodado.Cliente)
            .WithMany(cliente => cliente.Rodados)
            .HasForeignKey(rodado => rodado.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Un cliente no puede repetir el mismo numero de cuadro, pero puede
        // tener varios rodados sin numero de cuadro cargado.
        builder.HasIndex(rodado => new { rodado.ClienteId, rodado.NumeroCuadro })
            .IsUnique()
            .HasFilter("\"numero_cuadro\" IS NOT NULL");
    }
}
