namespace HolBill.Application.Interfaces;

/// <summary>
/// Servicio para hash y verificación de contraseñas.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Genera el hash de una contraseña.
    /// </summary>
    string Hash(string password);

    /// <summary>
    /// Verifica si una contraseña coincide con su hash.
    /// </summary>
    bool Verify(string password, string hash);
}
