using HolBill.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad Moneda.
/// </summary>
public class MonedaConfiguration : IEntityTypeConfiguration<Moneda>
{
    public void Configure(EntityTypeBuilder<Moneda> builder)
    {
        builder.ToTable("Monedas");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.Codigo)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Simbolo)
            .IsRequired()
            .HasMaxLength(5);

        builder.Property(e => e.DecimalesStr)
            .IsRequired()
            .HasDefaultValue(2);

        builder.Property(e => e.CodigoArca)
            .HasMaxLength(3);

        builder.Property(e => e.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt);

        // Índices
        builder.HasIndex(e => e.Codigo)
            .IsUnique()
            .HasDatabaseName("UK_Monedas_Codigo");

        builder.HasIndex(e => e.IsDefault)
            .HasDatabaseName("IX_Monedas_IsDefault")
            .HasFilter("\"IsDefault\" = true");
    }
}
