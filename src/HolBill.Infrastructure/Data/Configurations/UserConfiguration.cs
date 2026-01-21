using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolBill.Infrastructure.Data.Configurations;

/// <summary>
/// Configuración de Entity Framework Core para la entidad User.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        // Primary Key
        builder.HasKey(e => e.Id);

        // Propiedades
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Rol)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue(RolUsuario.USER)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<RolUsuario>(v));

        builder.Property(e => e.EmailVerificado)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.TokenVerificacion)
            .HasMaxLength(100);

        builder.Property(e => e.TokenRecuperacion)
            .HasMaxLength(100);

        builder.Property(e => e.TokenExpiracion);

        builder.Property(e => e.RefreshToken)
            .HasMaxLength(255);

        builder.Property(e => e.RefreshTokenExpiracion);

        builder.Property(e => e.UltimoLogin);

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
            .WithMany(t => t.Users)
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índices
        builder.HasIndex(e => e.Email)
            .IsUnique()
            .HasDatabaseName("UK_Users_Email");

        builder.HasIndex(e => e.TenantId)
            .HasDatabaseName("IX_Users_TenantId");

        builder.HasIndex(e => e.TokenVerificacion)
            .HasDatabaseName("IX_Users_TokenVerificacion")
            .HasFilter("\"TokenVerificacion\" IS NOT NULL");

        builder.HasIndex(e => e.TokenRecuperacion)
            .HasDatabaseName("IX_Users_TokenRecuperacion")
            .HasFilter("\"TokenRecuperacion\" IS NOT NULL");

        builder.HasIndex(e => e.RefreshToken)
            .HasDatabaseName("IX_Users_RefreshToken")
            .HasFilter("\"RefreshToken\" IS NOT NULL");
    }
}
