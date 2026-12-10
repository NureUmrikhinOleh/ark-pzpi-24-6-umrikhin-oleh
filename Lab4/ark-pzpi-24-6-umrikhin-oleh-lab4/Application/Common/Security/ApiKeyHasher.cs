using System.Security.Cryptography;
using System.Text;

namespace HealthGear.Application.Common.Security;

public static class ApiKeyHasher
{
    private const int KeySizeInBytes = 32;

    /// <summary>
    /// Генерує новий криптографічно стійкий ключ доступу.
    /// </summary>
    public static string GenerateKey()
    {
        var bytes = RandomNumberGenerator.GetBytes(KeySizeInBytes);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    /// <summary>
    /// Обчислює хеш SHA-256 ключа у вигляді шістнадцяткового рядка.
    /// </summary>
    /// <remarks>
    /// Для ключа зі 256 бітами випадковості сіль і повільний алгоритм не потрібні,
    /// а детермінований хеш дає змогу знайти пристрій за індексом.
    /// </remarks>
    public static string Hash(string apiKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(apiKey));
        return Convert.ToHexString(hash);
    }
}
