using Contracts.Models;
using FileStorageService.Data;
using Microsoft.EntityFrameworkCore;

namespace FileStorageService.Repositories;

public sealed class PostgresFileRepository : IFileRepository
{
    private readonly StorageDbContext _context;

    public PostgresFileRepository(StorageDbContext context)
    {
        _context = context;
    }

    public async Task SaveAsync(FileMetadataEntity entity, CancellationToken cancellationToken)
    {
        _context.Files.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<FileMetadataEntity?> GetByIdAsync(Guid workId, CancellationToken cancellationToken)
    {
        return await _context.Files
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.WorkId == workId, cancellationToken);
    }

    public async Task<List<FileMetadataDto>> GetByAssignmentAsync(string assignmentId, CancellationToken cancellationToken)
    {
        return await _context.Files
            .AsNoTracking()
            .Where(f => f.AssignmentId == assignmentId)
            .OrderBy(f => f.SubmittedAtUtc)
            .Select(f => new FileMetadataDto
            {
                WorkId = f.WorkId,
                StudentId = f.StudentId,
                AssignmentId = f.AssignmentId,
                SubmittedAtUtc = f.SubmittedAtUtc,
                FileName = f.FileName,
                ContentHash = f.ContentHash
            })
            .ToListAsync(cancellationToken);
    }
}