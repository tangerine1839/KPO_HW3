namespace FileStorageService.Hashing;

public interface IFileHashCalculator
{
    string CalculateHash(byte[] content);
}