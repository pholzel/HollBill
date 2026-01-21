// ============================================
// ARCHIVO: HolBill.Infrastructure/Persistence/Configurations/ClienteConfiguration.cs
// Configuración completa de la entidad Cliente
// ============================================

using HolBill.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        // Tabla
        builder.ToTable("Clientes");

        // Clave primaria
        builder.HasKey(c => c.Id);

        // Propiedades con longitudes explícitas
        builder.Property(c => c.Id)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.TipoDocumento)
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion<string>();

        builder.Property(c => c.NumeroDocumento)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.RazonSocial)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.NombreFantasia)
            .HasMaxLength(200);

        builder.Property(c => c.CondicionIva)
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion<string>();

        builder.Property(c => c.Domicilio)
            .HasMaxLength(300);

        builder.Property(c => c.Localidad)
            .HasMaxLength(100);

        builder.Property(c => c.Provincia)
            .HasMaxLength(100);

        builder.Property(c => c.CodigoPostal)
            .HasMaxLength(20);

        builder.Property(c => c.Email)
            .HasMaxLength(150);

        builder.Property(c => c.Telefono)
            .HasMaxLength(50);

        builder.Property(c => c.DescuentoPct)
            .HasColumnType("decimal(5,2)"); // 0.00 a 100.00

        builder.Property(c => c.Notas)
            .HasMaxLength(1000);

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.TenantId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("NOW()");

        builder.Property(c => c.UpdatedAt);

        builder.Property(c => c.CreatedBy)
            .HasMaxLength(50);

        builder.Property(c => c.UpdatedBy)
            .HasMaxLength(50);

        // Índices
        builder.HasIndex(c => c.TenantId)
            .HasDatabaseName("IX_Clientes_TenantId");

        builder.HasIndex(c => new { c.TenantId, c.NumeroDocumento })
            .IsUnique()
            .HasDatabaseName("IX_Clientes_TenantId_NumeroDocumento");

        builder.HasIndex(c => c.RazonSocial)
            .HasDatabaseName("IX_Clientes_RazonSocial");

        builder.HasIndex(c => c.IsActive)
            .HasDatabaseName("IX_Clientes_IsActive");

        // Relación con Tenant (si existe)
        builder.HasOne(c => c.Tenant)
            .WithMany()
            .HasForeignKey(c => c.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Query Filter para Multi-tenancy
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}
