using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class MovimientoCajaConfiguration : IEntityTypeConfiguration<MovimientoCaja>
{
    public void Configure(EntityTypeBuilder<MovimientoCaja> builder)
    {
        builder.ToTable("movimiento_caja");
        builder.HasKey(movimiento => movimiento.Id);

        builder.Property(movimiento => movimiento.Concepto).HasMaxLength(200).IsRequired();
        builder.Property(movimiento => movimiento.OrigenReferencia).HasMaxLength(100);

        builder.HasOne(movimiento => movimiento.Caja)
            .WithMany(caja => caja.Movimientos)
            .HasForeignKey(movimiento => movimiento.CajaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(movimiento => movimiento.Usuario)
            .WithMany()
            .HasForeignKey(movimiento => movimiento.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(movimiento => new { movimiento.CajaId, movimiento.FechaHora });
    }
}
