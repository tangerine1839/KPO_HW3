using Contracts.Models;
using FileStorageService.Data;

namespace FileStorageService.Repositories;

public interface IFileRepository
{
    Task SaveAsync(FileMetadataEntity entity, CancellationToken cancellationToken);
    Task<FileMetadataEntity?> GetByIdAsync(Guid workId, CancellationToken cancellationToken);
    Task<List<FileMetadataDto>> GetByAssignmentAsync(string assignmentId, CancellationToken cancellationToken);
}