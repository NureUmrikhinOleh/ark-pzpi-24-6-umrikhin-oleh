using System.Security.Cryptography;

namespace HealthGear.Application.Common.Security;

/// <summary>
/// Хешування паролів алгоритмом PBKDF2 (HMAC-SHA256) з випадковою сіллю.
/// </summary>
/// <remarks>
/// Формат збереженого значення: <c>PBKDF2-SHA256$ітерації$сіль(Base64)$хеш(Base64)</c>.
/// Кількість ітерацій зберігається разом із хешем, тому її можна збільшити без втрати старих паролів.
/// </remarks>
public static class PasswordHasher
{
    private const string Algorithm = "PBKDF2-SHA256";
    private const int SaltSizeInBytes = 16;
    private const int HashSizeInBytes = 32;
    private const int Iterations = 100_000;
    private const char Separator = '$';

    public static string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        var salt = RandomNumberGenerator.GetBytes(SaltSizeInBytes);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSizeInBytes);

        return string.Join(Separator, Algorithm, Iterations, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
    }

    public static bool Verify(string password, string storedHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
        {
            return false;
        }

        var parts = storedHash.Split(Separator);
        if (parts.Length != 4 || parts[0] != Algorithm || !int.TryParse(parts[1], out var iterations))
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expectedHash = Convert.FromBase64String(parts[3]);
            var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);

            // Порівняння за сталий час не дає підбирати хеш за часом відповіді.
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
