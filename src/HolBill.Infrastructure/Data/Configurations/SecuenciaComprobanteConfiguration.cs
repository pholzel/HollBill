using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad SecuenciaComprobante.
/// </summary>
public class SecuenciaComprobanteConfiguration : IEntityTypeConfiguration<SecuenciaComprobante>
{
    public void Configure(EntityTypeBuilder<SecuenciaComprobante> builder)
    {
        builder.ToTable("SecuenciasComprobante");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.TipoComprobante)
            .IsRequired()
            .HasMaxLength(3)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<TipoComprobante>(v));

        builder.Property(e => e.UltimoNumero)
            .IsRequired()
            .HasDefaultValue(0L);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt);

        // Relaciones
        builder.HasOne(e => e.PuntoVenta)
            .WithMany(pv => pv.Secuencias)
            .HasForeignKey(e => e.PuntoVentaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(e => new { e.PuntoVentaId, e.TipoComprobante })
            .IsUnique()
            .HasDatabaseName("UK_Secuencias_PV_Tipo");

        builder.HasIndex(e => e.PuntoVentaId)
            .HasDatabaseName("IX_SecuenciasComprobante_PuntoVentaId");
    }
}
