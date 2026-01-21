using HolBill.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad DescuentoCantidad.
/// </summary>
public class DescuentoCantidadConfiguration : IEntityTypeConfiguration<DescuentoCantidad>
{
    public void Configure(EntityTypeBuilder<DescuentoCantidad> builder)
    {
        builder.ToTable("DescuentosCantidad");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.CantidadMinima)
            .IsRequired()
            .HasPrecision(15, 4);

        builder.Property(e => e.DescuentoPct)
            .IsRequired()
            .HasPrecision(5, 2);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt);

        // Relaciones
        builder.HasOne(e => e.Producto)
            .WithMany(p => p.DescuentosCantidad)
            .HasForeignKey(e => e.ProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(e => new { e.ProductoId, e.CantidadMinima })
            .IsUnique()
            .HasDatabaseName("UK_DescuentosCant_Prod_Cant");

        builder.HasIndex(e => e.ProductoId)
            .HasDatabaseName("IX_DescuentosCantidad_ProductoId");
    }
}
