using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad ComprobanteDetalle.
/// </summary>
public class ComprobanteDetalleConfiguration : IEntityTypeConfiguration<ComprobanteDetalle>
{
    public void Configure(EntityTypeBuilder<ComprobanteDetalle> builder)
    {
        builder.ToTable("ComprobanteDetalles");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.Orden)
            .IsRequired();

        builder.Property(e => e.Codigo)
            .HasMaxLength(30);

        builder.Property(e => e.Descripcion)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Cantidad)
            .IsRequired()
            .HasPrecision(15, 4);

        builder.Property(e => e.UnidadMedida)
            .IsRequired()
            .HasMaxLength(10)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<UnidadMedida>(v));

        builder.Property(e => e.PrecioUnitario)
            .IsRequired()
            .HasPrecision(15, 4);

        builder.Property(e => e.DescuentoPct)
            .IsRequired()
            .HasPrecision(5, 2)
            .HasDefaultValue(0m);

        builder.Property(e => e.DescuentoOrigen)
            .HasMaxLength(1)
            .HasConversion(
                v => v.HasValue ? v.ToString() : null,
                v => string.IsNullOrEmpty(v) ? null : Enum.Parse<OrigenDescuento>(v));

        builder.Property(e => e.Subtotal)
            .IsRequired()
            .HasPrecision(15, 2);

        builder.Property(e => e.AlicuotaIva)
            .IsRequired()
            .HasPrecision(5, 2);

        builder.Property(e => e.MontoIva)
            .IsRequired()
            .HasPrecision(15, 2)
            .HasDefaultValue(0m);

        builder.Property(e => e.Total)
            .IsRequired()
            .HasPrecision(15, 2);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        // Relaciones
        builder.HasOne(e => e.Comprobante)
            .WithMany(c => c.Detalles)
            .HasForeignKey(e => e.ComprobanteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Producto)
            .WithMany(p => p.ComprobanteDetalles)
            .HasForeignKey(e => e.ProductoId)
            .OnDelete(DeleteBehavior.SetNull);

        // Índices
        builder.HasIndex(e => e.ComprobanteId)
            .HasDatabaseName("IX_ComprobanteDetalles_ComprobanteId");

        builder.HasIndex(e => new { e.ComprobanteId, e.Orden })
            .HasDatabaseName("IX_ComprobanteDetalles_ComprobanteId_Orden");

        builder.HasIndex(e => e.ProductoId)
            .HasDatabaseName("IX_ComprobanteDetalles_ProductoId")
            .HasFilter("\"ProductoId\" IS NOT NULL");
    }
}
