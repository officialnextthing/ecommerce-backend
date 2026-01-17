using System.Security.Cryptography;
using System.Text;

namespace Ecommerce.Api.Utilities;

/// <summary>
/// Utility class for cryptographic operations
/// </summary>
public static class CryptographyUtils
{
    /// <summary>
    /// Generates a SHA256 hash of the input string
    /// </summary>
    public static string ComputeSha256Hash(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < bytes.Length; i++)
        {
            builder.Append(bytes[i].ToString("x2"));
        }
        return builder.ToString();
    }

    /// <summary>
    /// Generates a cryptographically secure random string
    /// </summary>
    public static string GenerateSecureRandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        byte[] data = RandomNumberGenerator.GetBytes(length);
        StringBuilder result = new StringBuilder(length);

        foreach (byte b in data)
        {
            result.Append(chars[b % chars.Length]);
        }

        return result.ToString();
    }

    /// <summary>
    /// Generates a secure API key
    /// </summary>
    public static string GenerateApiKey()
    {
        return GenerateSecureRandomString(32);
    }

    /// <summary>
    /// Computes HMAC-SHA256 for webhook signature verification
    /// </summary>
    public static string ComputeHmacSha256(string data, string key)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        byte[] dataBytes = Encoding.UTF8.GetBytes(data);

        using HMACSHA256 hmac = new HMACSHA256(keyBytes);
        byte[] hash = hmac.ComputeHash(dataBytes);
        return Convert.ToBase64String(hash);
    }

    /// <summary>
    /// Verifies a webhook signature
    /// </summary>
    public static bool VerifyHmacSignature(string data, string signature, string key)
    {
        string computedSignature = ComputeHmacSha256(data, key);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computedSignature),
            Encoding.UTF8.GetBytes(signature));
    }
}
