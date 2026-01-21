using System.ComponentModel;

namespace HolBill.Domain.Enums;

/// <summary>
/// Roles de usuario en el sistema con sus permisos asociados.
/// </summary>
public enum RolUsuario
{
    [Description("Dueño de cuenta - Todos los permisos")]
    OWNER,

    [Description("Administrador - Todo excepto gestionar usuarios y datos fiscales")]
    ADMIN,

    [Description("Usuario estándar - Emitir comprobantes, ABM clientes/productos")]
    USER,

    [Description("Solo lectura - Ver historial y reportes")]
    READONLY
}
