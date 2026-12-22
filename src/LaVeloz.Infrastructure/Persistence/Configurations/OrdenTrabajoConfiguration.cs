using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class OrdenTrabajoConfiguration : IEntityTypeConfiguration<OrdenTrabajo>
{
    public void Configure(EntityTypeBuilder<OrdenTrabajo> builder)
    {
        builder.ToTable("orden_trabajo");
        builder.HasKey(orden => orden.Id);

        builder.Property(orden => orden.Codigo).HasMaxLength(50).IsRequired();
        builder.HasIndex(orden => orden.Codigo).IsUnique();

        builder.Property(orden => orden.FallaDeclarada).HasMaxLength(1000).IsRequired();
        builder.Property(orden => orden.TrabajosSolicitados).HasMaxLength(1000);
        builder.Property(orden => orden.Diagnostico).HasMaxLength(1000);
        builder.Property(orden => orden.RequierePresupuesto).HasDefaultValue(true);

        builder.HasOne(orden => orden.Cliente)
            .WithMany(cliente => cliente.OrdenesTrabajo)
            .HasForeignKey(orden => orden.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(orden => orden.Rodado)
            .WithMany(rodado => rodado.OrdenesTrabajo)
            .HasForeignKey(orden => orden.RodadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(orden => orden.Mecanico)
            .WithMany(usuario => usuario.OrdenesTrabajoAsignadas)
            .HasForeignKey(orden => orden.MecanicoId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(orden => orden.Estado);
    }
}
