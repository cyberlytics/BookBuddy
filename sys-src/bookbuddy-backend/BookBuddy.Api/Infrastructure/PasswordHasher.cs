using System.Security.Cryptography;

namespace BookBuddy.Api.Infrastructure;

/// <summary>
/// PBKDF2 password hashing. Output layout = salt (16 bytes) + hash (32 bytes),
/// stored together in Users.PasswordHash (VARBINARY(256)). No separate salt column.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public static byte[] Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

        var result = new byte[SaltSize + HashSize];
        Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
        Buffer.BlockCopy(hash, 0, result, SaltSize, HashSize);
        return result;
    }

    public static bool Verify(string password, byte[] stored)
    {
        if (stored.Length != SaltSize + HashSize) return false;

        var salt = stored[..SaltSize];
        var expected = stored[SaltSize..];
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
