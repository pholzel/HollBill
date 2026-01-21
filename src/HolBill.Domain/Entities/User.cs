using HolBill.Domain.Entities.Base;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Entities;

/// <summary>
/// Usuarios del sistema. Cada usuario pertenece a un tenant.
/// Plan gratuito permite 1 usuario.
/// </summary>
public class User : BaseEntity, IAuditableEntity, ITenantEntity
{
    /// <summary>
    /// FK → Tenants
    /// </summary>
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    /// <summary>
    /// Email (usado como login)
    /// </summary>
    public string Email { get; set; } = null!;

    /// <summary>
    /// Hash de contraseña (Argon2)
    /// </summary>
    public string PasswordHash { get; set; } = null!;

    /// <summary>
    /// Nombre completo del usuario
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Rol del usuario: OWNER, ADMIN, USER, READONLY
    /// </summary>
    public RolUsuario Rol { get; set; } = RolUsuario.USER;

    /// <summary>
    /// Email verificado
    /// </summary>
    public bool EmailVerificado { get; set; } = false;

    /// <summary>
    /// Token para verificar email
    /// </summary>
    public string? TokenVerificacion { get; set; }

    /// <summary>
    /// Token para recuperar contraseña
    /// </summary>
    public string? TokenRecuperacion { get; set; }

    /// <summary>
    /// Expiración del token
    /// </summary>
    public DateTime? TokenExpiracion { get; set; }

    /// <summary>
    /// Refresh token actual
    /// </summary>
    public string? RefreshToken { get; set; }

    /// <summary>
    /// Expiración del refresh token
    /// </summary>
    public DateTime? RefreshTokenExpiracion { get; set; }

    /// <summary>
    /// Fecha/hora último login
    /// </summary>
    public DateTime? UltimoLogin { get; set; }

    /// <summary>
    /// Usuario activo
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Soft delete
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    // Auditoría
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}
