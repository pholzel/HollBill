using HolBill.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad PuntoVenta.
/// </summary>
public class PuntoVentaConfiguration : IEntityTypeConfiguration<PuntoVenta>
{
    public void Configure(EntityTypeBuilder<PuntoVenta> builder)
    {
        builder.ToTable("PuntosVenta");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.Numero)
            .IsRequired();

        builder.Property(e => e.Nombre)
            .HasMaxLength(50);

        builder.Property(e => e.Domicilio)
            .HasMaxLength(200);

        builder.Property(e => e.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt);

        builder.Property(e => e.CreatedBy);

        builder.Property(e => e.UpdatedBy);

        // Relaciones
        builder.HasOne(e => e.Tenant)
            .WithMany(t => t.PuntosVenta)
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(e => new { e.TenantId, e.Numero })
            .IsUnique()
            .HasDatabaseName("UK_PuntosVenta_Tenant_Numero");

        builder.HasIndex(e => e.TenantId)
            .HasDatabaseName("IX_PuntosVenta_TenantId");

        builder.HasIndex(e => new { e.TenantId, e.IsDefault })
            .HasDatabaseName("IX_PuntosVenta_TenantId_IsDefault")
            .HasFilter("\"IsDefault\" = true");
    }
}
