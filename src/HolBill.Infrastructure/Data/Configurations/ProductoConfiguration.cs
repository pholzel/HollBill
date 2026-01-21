using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad Producto.
/// </summary>
public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.Codigo)
            .HasMaxLength(30);

        builder.Property(e => e.Descripcion)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Tipo)
            .IsRequired()
            .HasMaxLength(1)
            .HasDefaultValue(TipoProducto.P)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<TipoProducto>(v));

        builder.Property(e => e.PrecioUnitario)
            .IsRequired()
            .HasPrecision(15, 4);

        builder.Property(e => e.UnidadMedida)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue(UnidadMedida.UN)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<UnidadMedida>(v));

        builder.Property(e => e.AlicuotaIva)
            .IsRequired()
            .HasPrecision(5, 2)
            .HasDefaultValue(21.00m);

        builder.Property(e => e.DescuentoPct)
            .HasPrecision(5, 2);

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
            .WithMany(t => t.Productos)
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Moneda)
            .WithMany(m => m.Productos)
            .HasForeignKey(e => e.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índices
        builder.HasIndex(e => new { e.TenantId, e.Codigo })
            .IsUnique()
            .HasDatabaseName("UK_Productos_Tenant_Codigo")
            .HasFilter("\"Codigo\" IS NOT NULL");

        builder.HasIndex(e => e.TenantId)
            .HasDatabaseName("IX_Productos_TenantId");

        builder.HasIndex(e => new { e.TenantId, e.Descripcion })
            .HasDatabaseName("IX_Productos_TenantId_Descripcion");

        builder.HasIndex(e => e.MonedaId)
            .HasDatabaseName("IX_Productos_MonedaId");
    }
}
