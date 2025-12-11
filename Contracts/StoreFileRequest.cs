namespace Contracts;

public sealed class StoreFileRequest
{
    public string StudentId { get; set; } = string.Empty;
    public string AssignmentId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public byte[] Content { get; set; } = Array.Empty<byte>();
}