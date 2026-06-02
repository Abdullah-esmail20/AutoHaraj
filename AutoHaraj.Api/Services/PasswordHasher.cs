using System.Security.Cryptography;
using System.Text;

namespace AutoHaraj.Api.Services;

public static class PasswordHasher
{
    private const int SaltSize = 16;

    // Hash boyutu
    private const int KeySize = 32;

    private const int Iterations = 100_000;

    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);

        // PBKDF2 ile hash hesapla
        var key = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            Algorithm,
            KeySize);

        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public static bool Verify(string password, string hashed)
    {
        // "salt.hash" formatını ayır
        var parts = hashed.Split('.', 2);
        if (parts.Length != 2) return false;

        var salt = Convert.FromBase64String(parts[0]);
        var key = Convert.FromBase64String(parts[1]);

        // Aynı salt ve algoritma ile yeniden hash hesapla
        var calculated = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            Algorithm,
            KeySize);

        // Sabit zamanlı karşılaştırma (timing attack'lara karşı güvenli)
        return CryptographicOperations.FixedTimeEquals(calculated, key);
    }
}