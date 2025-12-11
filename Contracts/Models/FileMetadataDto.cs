namespace Contracts.Models;

public class FileMetadataDto
{
    public Guid WorkId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string AssignmentId { get; set; } = string.Empty;
    public DateTime SubmittedAtUtc { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentHash { get; set; } = string.Empty;
}