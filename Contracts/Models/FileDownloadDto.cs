namespace Contracts.Models;

public class FileDownloadDto : FileMetadataDto
{
    public byte[] Content { get; set; } = Array.Empty<byte>();
}