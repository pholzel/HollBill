using HolBill.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad PlanLimit.
/// </summary>
public class PlanLimitConfiguration : IEntityTypeConfiguration<PlanLimit>
{
    public void Configure(EntityTypeBuilder<PlanLimit> builder)
    {
        builder.ToTable("PlanLimits");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Codigo)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.MaxClientes)
            .IsRequired();

        builder.Property(e => e.MaxProductos)
            .IsRequired();

        builder.Property(e => e.MaxFacturasMes)
            .IsRequired();

        builder.Property(e => e.MaxPuntosVenta)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(e => e.MaxUsuarios)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(e => e.PermiteDescuentos)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.PermiteRemitos)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.PermiteImportacion)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.Precio)
            .IsRequired()
            .HasPrecision(10, 2)
            .HasDefaultValue(0m);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt);

        // Índices
        builder.HasIndex(e => e.Codigo)
            .IsUnique()
            .HasDatabaseName("UK_PlanLimits_Codigo");
    }
}
