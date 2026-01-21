using System.Security.Cryptography;
using System.Text;
using HolBill.Application.Interfaces;
using Konscious.Security.Cryptography;

namespace HolBill.Infrastructure.Identity;

/// <summary>
/// Implementación del hasher de contraseñas usando Argon2id.
/// </summary>
public class PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int DegreeOfParallelism = 4;
    private const int MemorySize = 65536; // 64 MB
    private const int Iterations = 3;

    /// <inheritdoc />
    public string Hash(string password)
    {
        // Generar salt aleatorio
        var salt = new byte[SaltSize];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        // Calcular hash con Argon2id
        var hash = ComputeHash(password, salt);

        // Combinar salt + hash y codificar en Base64
        var combined = new byte[SaltSize + HashSize];
        Buffer.BlockCopy(salt, 0, combined, 0, SaltSize);
        Buffer.BlockCopy(hash, 0, combined, SaltSize, HashSize);

        return Convert.ToBase64String(combined);
    }

    /// <inheritdoc />
    public bool Verify(string password, string hashedPassword)
    {
        try
        {
            // Decodificar el hash almacenado
            var combined = Convert.FromBase64String(hashedPassword);
            
            if (combined.Length != SaltSize + HashSize)
            {
                return false;
            }

            // Extraer salt y hash
            var salt = new byte[SaltSize];
            var storedHash = new byte[HashSize];
            Buffer.BlockCopy(combined, 0, salt, 0, SaltSize);
            Buffer.BlockCopy(combined, SaltSize, storedHash, 0, HashSize);

            // Calcular hash de la contraseña proporcionada
            var computedHash = ComputeHash(password, salt);

            // Comparar de forma segura (tiempo constante)
            return CryptographicOperations.FixedTimeEquals(storedHash, computedHash);
        }
        catch
        {
            return false;
        }
    }

    private static byte[] ComputeHash(string password, byte[] salt)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = DegreeOfParallelism,
            MemorySize = MemorySize,
            Iterations = Iterations
        };

        return argon2.GetBytes(HashSize);
    }
}
