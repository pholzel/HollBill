using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad Cliente.
/// </summary>
public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        // Primary Key
        builder.HasKey(e => e.Id);

        builder.Property(c => c.Id)
            .IsRequired()
            .HasMaxLength(50);

        // Propiedades
        builder.Property(e => e.TipoDocumento)
            .IsRequired()
            .HasMaxLength(4)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<TipoDocumento>(v));

        builder.Property(e => e.NumeroDocumento)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.RazonSocial)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.NombreFantasia)
            .HasMaxLength(200);            

        builder.Property(e => e.CondicionIva)
            .IsRequired()
            .HasMaxLength(3)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<CondicionIva>(v));

        builder.Property(e => e.Domicilio)
            .HasMaxLength(300);

        builder.Property(e => e.Localidad)
            .HasMaxLength(100);

        builder.Property(e => e.Provincia)
            .HasMaxLength(100);

        builder.Property(e => e.CodigoPostal)
            .HasMaxLength(20);

        builder.Property(e => e.Email)
            .HasMaxLength(150);

        builder.Property(e => e.Telefono)
            .HasMaxLength(50);

        builder.Property(e => e.DescuentoPct)
            .HasColumnType("decimal(5,2)"); // 0.00 a 100.00
//            .HasPrecision(5, 2);

        builder.Property(e => e.Notas)
            .HasColumnType("text")
            .HasMaxLength(1000);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("NOW()");
            
        builder.Property(e => e.UpdatedAt);

        builder.Property(c => c.CreatedBy)
            .HasMaxLength(50);

        builder.Property(c => c.UpdatedBy)
            .HasMaxLength(50);
            
        // Relaciones
        builder.HasOne(e => e.Tenant)
            .WithMany(t => t.Clientes)
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(e => new { e.TenantId, e.TipoDocumento, e.NumeroDocumento })
            .IsUnique()
            .HasDatabaseName("UK_Clientes_Tenant_Documento");

        builder.HasIndex(e => e.TenantId)
            .HasDatabaseName("IX_Clientes_TenantId");

        builder.HasIndex(e => new { e.TenantId, e.RazonSocial })
            .HasDatabaseName("IX_Clientes_TenantId_RazonSocial");

        builder.HasIndex(e => new { e.TenantId, e.IsActive })
            .HasDatabaseName("IX_Clientes_TenantId_IsActive");

        // Query Filter para Multi-tenancy
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}
