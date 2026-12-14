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

        // Regla de negocio: una caja por dia.
        builder.HasIndex(caja => caja.Fecha).IsUnique();
    }
}
