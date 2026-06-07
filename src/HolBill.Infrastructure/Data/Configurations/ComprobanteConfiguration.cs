using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad Comprobante.
/// </summary>
public class ComprobanteConfiguration : IEntityTypeConfiguration<Comprobante>
{
    public void Configure(EntityTypeBuilder<Comprobante> builder)
    {
        builder.ToTable("Comprobantes");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.TipoComprobante)
            .IsRequired()
            .HasMaxLength(3)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<TipoComprobante>(v));

        builder.Property(e => e.NumeroComprobante);

        builder.Property(e => e.Fecha)
            .IsRequired();

        // Snapshot del cliente
        builder.Property(e => e.ClienteTipoDoc)
            .IsRequired()
            .HasMaxLength(4)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<TipoDocumento>(v));

        builder.Property(e => e.ClienteNumeroDoc)
            .IsRequired()
            .HasMaxLength(15);

        builder.Property(e => e.ClienteRazonSocial)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.ClienteCondicionIva)
            .IsRequired()
            .HasMaxLength(3)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<CondicionIva>(v));

        builder.Property(e => e.ClienteDomicilio)
            .HasMaxLength(200);

        // Moneda y tipo de cambio
        builder.Property(e => e.TipoCambio)
            .IsRequired()
            .HasPrecision(15, 6)
            .HasDefaultValue(1m);

        // Totales
        builder.Property(e => e.Subtotal)
            .IsRequired()
            .HasPrecision(15, 2);

        builder.Property(e => e.TotalIva)
            .IsRequired()
            .HasPrecision(15, 2)
            .HasDefaultValue(0m);

        builder.Property(e => e.Total)
            .IsRequired()
            .HasPrecision(15, 2);

        // CAE
        builder.Property(e => e.CAE)
            .HasMaxLength(20);

        builder.Property(e => e.CAEVencimiento);

        // Estado
        builder.Property(e => e.Estado)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue(EstadoComprobante.BORRADOR)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<EstadoComprobante>(v));

        builder.Property(e => e.ErrorMensaje)
            .HasColumnType("text");

        // Otros
        builder.Property(e => e.Observaciones)
            .HasColumnType("text");

        builder.Property(e => e.PdfUrl)
            .HasMaxLength(255);

        // Situación Fiscal
        builder.Property(e => e.SaldoPendiente)
            .IsRequired()
            .HasPrecision(15, 2)
            .HasDefaultValue(0m);

        builder.Property(e => e.IsArchivado)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt);

        builder.Property(e => e.CreatedBy);

        builder.Property(e => e.UpdatedBy);

        // Relaciones
        builder.HasOne(e => e.Tenant)
            .WithMany(t => t.Comprobantes)
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.PuntoVenta)
            .WithMany(pv => pv.Comprobantes)
            .HasForeignKey(e => e.PuntoVentaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Cliente)
            .WithMany(c => c.Comprobantes)
            .HasForeignKey(e => e.ClienteId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.Moneda)
            .WithMany(m => m.Comprobantes)
            .HasForeignKey(e => e.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ComprobanteRel)
            .WithMany(c => c.ComprobantesRelacionados)
            .HasForeignKey(e => e.ComprobanteRelId)
            .OnDelete(DeleteBehavior.SetNull);

        // Relación Remito -> Factura (un remito puede tener una factura asociada)
        builder.HasOne(e => e.Factura)
            .WithMany(c => c.RemitosFacturados)
            .HasForeignKey(e => e.FacturaId)
            .OnDelete(DeleteBehavior.SetNull);

        // Índices
        builder.HasIndex(e => new { e.PuntoVentaId, e.TipoComprobante, e.NumeroComprobante })
            .IsUnique()
            .HasDatabaseName("UK_Comprobantes_PV_Tipo_Num")
            .HasFilter("\"NumeroComprobante\" IS NOT NULL");

        builder.HasIndex(e => new { e.TenantId, e.Fecha })
            .HasDatabaseName("IX_Comprobantes_Tenant_Fecha")
            .IsDescending(false, true);

        builder.HasIndex(e => new { e.TenantId, e.ClienteId })
            .HasDatabaseName("IX_Comprobantes_Tenant_Cliente");

        builder.HasIndex(e => new { e.TenantId, e.Estado })
            .HasDatabaseName("IX_Comprobantes_Tenant_Estado");

        builder.HasIndex(e => e.MonedaId)
            .HasDatabaseName("IX_Comprobantes_MonedaId");

        builder.HasIndex(e => e.ComprobanteRelId)
            .HasDatabaseName("IX_Comprobantes_ComprobanteRelId")
            .HasFilter("\"ComprobanteRelId\" IS NOT NULL");

        // Índices para situación fiscal
        builder.HasIndex(e => new { e.TenantId, e.SaldoPendiente })
            .HasDatabaseName("IX_Comprobantes_SaldoPendiente");

        builder.HasIndex(e => new { e.TenantId, e.IsArchivado, e.Estado })
            .HasDatabaseName("IX_Comprobantes_IsArchivado");

        // Índice para remitos facturados
        builder.HasIndex(e => e.FacturaId)
            .HasDatabaseName("IX_Comprobantes_FacturaId")
            .HasFilter("\"FacturaId\" IS NOT NULL");

        // Índice para buscar remitos pendientes de facturar por cliente
        builder.HasIndex(e => new { e.TenantId, e.ClienteId, e.TipoComprobante, e.FacturaId })
            .HasDatabaseName("IX_Comprobantes_RemitosPendientes")
            .HasFilter("\"TipoComprobante\" = 'RX' AND \"FacturaId\" IS NULL");
    }
}
