using Contracts.Models;

namespace FileAnalysisService.Clients;

public interface IFileStorageClient
{
    Task<FileMetadataDto?> GetByIdAsync(Guid workId, CancellationToken cancellationToken);
    Task<List<FileMetadataDto>> GetByAssignmentAsync(string assignmentId, CancellationToken cancellationToken);
}