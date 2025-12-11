using System.Security.Cryptography;

namespace FileStorageService.Hashing;

public sealed class Sha256FileHashCalculator : IFileHashCalculator
{
    public string CalculateHash(byte[] content)
    {
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(content);
        return Convert.ToBase64String(hash);
    }
}