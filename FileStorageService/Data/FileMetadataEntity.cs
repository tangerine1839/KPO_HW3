using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FileStorageService.Data;

[Table("Files")]
public class FileMetadataEntity
{
    [Key]
    public Guid WorkId { get; set; }
    
    [Required]
    public string StudentId { get; set; } = string.Empty;
    
    [Required]
    public string AssignmentId { get; set; } = string.Empty;
    
    public DateTime SubmittedAtUtc { get; set; }
    
    [Required]
    public string FileName { get; set; } = string.Empty;
    
    [Required]
    public string ContentHash { get; set; } = string.Empty;
    
    public byte[] Content { get; set; } = Array.Empty<byte>();
}