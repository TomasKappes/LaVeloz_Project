using LaVeloz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LaVeloz.Infrastructure.Persistence.Configurations;

public sealed class OrdenTrabajoTareaConfiguration : IEntityTypeConfiguration<OrdenTrabajoTarea>
{
    public void Configure(EntityTypeBuilder<OrdenTrabajoTarea> builder)
    {
        builder.ToTable("orden_trabajo_tarea");
        builder.HasKey(tarea => tarea.Id);

        builder.Property(tarea => tarea.Tarea).HasMaxLength(300).IsRequired();

        builder.HasOne(tarea => tarea.OrdenTrabajo)
            .WithMany(orden => orden.Tareas)
            .HasForeignKey(tarea => tarea.OrdenTrabajoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
