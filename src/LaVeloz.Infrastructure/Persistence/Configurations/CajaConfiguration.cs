using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class CajaConfiguration : IEntityTypeConfiguration<Caja>
{
    public void Configure(EntityTypeBuilder<Caja> builder)
    {
        builder.ToTable("caja");
        builder.HasKey(caja => caja.Id);

        // Regla de negocio: una caja por dia operativo (zona horaria Argentina).
        builder.HasIndex(caja => caja.FechaOperativa).IsUnique();

        // Solo puede existir una caja abierta a la vez.
        builder.HasIndex(caja => caja.Estado)
            .IsUnique()
            .HasFilter("\"estado\" = 'Abierta'")
            .HasDatabaseName("ix_caja_una_abierta");

        // Auditoria de la unica reapertura manual posible por caja.
        builder.HasOne(caja => caja.UsuarioReapertura)
            .WithMany()
            .HasForeignKey(caja => caja.UsuarioReaperturaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
