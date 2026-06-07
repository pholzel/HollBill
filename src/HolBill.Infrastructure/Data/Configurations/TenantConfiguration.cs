using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad Tenant.
/// </summary>
public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades

        // Id
        builder.Property(t => t.Id)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Cuit)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.RazonSocial)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.NombreFantasia)
            .HasMaxLength(200);

        builder.Property(e => e.CondicionIva)
            .IsRequired()
            .HasMaxLength(3)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<CondicionIva>(v));

        builder.Property(e => e.Domicilio)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(e => e.Localidad)
            .HasMaxLength(100);

        builder.Property(e => e.Provincia)
            .HasMaxLength(100);

        builder.Property(e => e.CodigoPostal)
            .HasMaxLength(20);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.Telefono)
            .HasMaxLength(50);

        builder.Property(e => e.FechaInicioActividades)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(e => e.Logo)
            .HasMaxLength(255);

        builder.Property(e => e.ArcaConfigurado)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.ArcaCertificadoPath)
            .HasMaxLength(500);

        builder.Property(e => e.ArcaCertificadoPasswordEncriptado)
            .HasMaxLength(1000);

        builder.Property(e => e.ArcaCertificadoVencimiento)
            .HasColumnType("timestamp");

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("NOW()");

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp");

        builder.Property(e => e.CreatedBy)
            .HasMaxLength(50);

        builder.Property(e => e.UpdatedBy)
            .HasMaxLength(50);

        // Relaciones
        builder.HasOne(e => e.Plan)
            .WithMany(p => p.Tenants)
            .HasForeignKey(e => e.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.MonedaDefault)
            .WithMany()
            .HasForeignKey(e => e.MonedaDefaultId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índices
        builder.HasIndex(e => e.Cuit)
            .IsUnique()
            .HasDatabaseName("UK_Tenants_Cuit");

        // Índice en Email
        builder.HasIndex(t => t.Email)
            .HasDatabaseName("IX_Tenants_Email");            

        builder.HasIndex(e => e.PlanId)
            .HasDatabaseName("IX_Tenants_PlanId");

        // Índice en IsActive
        builder.HasIndex(t => t.IsActive)
            .HasDatabaseName("IX_Tenants_IsActive");

        // Query Filter para Soft Delete
        builder.HasQueryFilter(t => !t.IsDeleted);                        
    }
}
