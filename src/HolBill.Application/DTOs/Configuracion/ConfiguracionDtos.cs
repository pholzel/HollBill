namespace HolBill.Application.DTOs.Configuracion;

// ========== TENANT ==========

public record TenantDto
{
    public Guid Id { get; init; }
    public string Cuit { get; init; } = null!;
    public string RazonSocial { get; init; } = null!;
    public string? NombreFantasia { get; init; }
    public string CondicionIva { get; init; } = null!;
    public string Domicilio { get; init; } = null!;
    public string? Localidad { get; init; }
    public string? Provincia { get; init; }
    public string? CodigoPostal { get; init; }
    public string? Email { get; init; }
    public string? Telefono { get; init; }
    public DateOnly FechaInicioActividades { get; init; }
    public string? Logo { get; init; }
    public Guid? MonedaDefaultId { get; init; }
    public PlanInfoDto? Plan { get; set; }
}

public record UpdateTenantRequest(
    string? RazonSocial,
    string? NombreFantasia,
    string? Domicilio,
    string? Localidad,
    string? Provincia,
    string? CodigoPostal,
    string? Email,
    string? Telefono,
    DateOnly FechaInicioActividades,
    string? Logo,
    Guid? MonedaDefaultId
);

// ========== PLAN ==========

public record PlanInfoDto(
    Guid Id,
    string Codigo,
    string Nombre,
    int MaxClientes,
    int MaxProductos,
    int MaxFacturasMes,
    int MaxPuntosVenta,
    int MaxUsuarios,
    bool PermiteDescuentos,
    bool PermiteRemitos,
    bool PermiteImportacion,
    decimal Precio
);

public record LimitesPlanDto(
    int ClientesUsados,
    int ClientesMax,
    int ProductosUsados,
    int ProductosMax,
    int FacturasUsadas,
    int FacturasMax,
    int PuntosVentaUsados,
    int PuntosVentaMax,
    int UsuariosUsados,
    int UsuariosMax
);


// ========== PUNTO DE VENTA ==========

public record PuntoVentaDto(
    Guid Id,
    int Numero,
    string? Nombre,
    string? Domicilio,
    bool IsDefault,
    bool IsActive
);

public record CreatePuntoVentaRequest(
    int Numero,
    string? Nombre,
    string? Domicilio,
    bool IsDefault
);

public record UpdatePuntoVentaRequest(
    string? Nombre,
    string? Domicilio,
    bool? IsActive,
    bool IsDefault
);

// ========== USER PROFILE ==========

public record UserProfileDto(
    Guid Id,
    string Email,
    string Nombre,
    string Rol,
    bool EmailVerificado,
    DateTime? UltimoLogin
);

public record UpdateProfileRequest(
    string? Nombre
);

/// <summary>
/// DTO de perfil de usuario
/// </summary>
public record ProfileDto
{
    public Guid Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public string Apellido { get; init; } = string.Empty;
    public string Rol { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}

/// <summary>
/// DTO de configuración del tenant
/// </summary>
public record TenantConfigDto
{
    public Guid Id { get; init; }
    public string Cuit { get; init; } = string.Empty;
    public string RazonSocial { get; init; } = string.Empty;
    public string CondicionIva { get; init; } = string.Empty;
    public string? Domicilio { get; init; }
    public string? Localidad { get; init; }
    public string? Provincia { get; init; }
    public string? CodigoPostal { get; init; }
    public string? Email { get; init; }
    public string? Telefono { get; init; }
    public DateTime? InicioActividades { get; init; }
    public string? LogoUrl { get; init; }
    public bool CertificadoConfigurado { get; init; }
    public PlanInfoDto? Plan { get; init; }
    public bool IsActive { get; init; }
}

/// <summary>
/// DTO de usuario para listados
/// </summary>
public record UserDto(
    Guid Id,
    string Email,
    string Nombre,
    string Rol,
    bool IsActive,
    bool EmailVerificado,
    DateTime? UltimoLogin,
    DateTime CreatedAt
);

/// <summary>
/// Request para crear usuario
/// </summary>
public record CreateUserRequest(
    string Email,
    string Nombre,
    string Password,
    string Rol
);

/// <summary>
/// Request para actualizar usuario
/// </summary>
public record UpdateUserRequest(
    string? Nombre,
    string? Rol,
    bool? IsActive
);

public record TenantUsageDto(
    int ClientesUsados,
    int ClientesMax,
    int ProductosUsados,
    int ProductosMax,
    int FacturasMesUsadas,
    int FacturasMesMax,
    int PuntosVentaUsados,
    int PuntosVentaMax,
    int UsuariosUsados,
    int UsuariosMax
);

public record CertificadoArcaDto(
    bool Configurado,
    DateTime? Vencimiento,
    string Mensaje
);