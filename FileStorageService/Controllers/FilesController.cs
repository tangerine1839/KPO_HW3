using Contracts;
using Contracts.Models;
using FileStorageService.Data;
using FileStorageService.Hashing;
using FileStorageService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FileStorageService.Controllers;

[ApiController]
[Route("api/files")]
public sealed class FilesController : ControllerBase
{
    private readonly IFileRepository _repository;
    private readonly IFileHashCalculator _hashCalculator;

    public FilesController(IFileRepository repository, IFileHashCalculator hashCalculator)
    {
        _repository = repository;
        _hashCalculator = hashCalculator;
    }

    [HttpPost("store")]
    public async Task<ActionResult<SubmitWorkResponse>> Store([FromBody] StoreFileRequest request, CancellationToken cancellationToken)
    {
        var hash = _hashCalculator.CalculateHash(request.Content);
        var entity = new FileMetadataEntity
        {
            WorkId = Guid.NewGuid(),
            StudentId = request.StudentId,
            AssignmentId = request.AssignmentId,
            SubmittedAtUtc = DateTime.UtcNow,
            FileName = request.FileName,
            ContentHash = hash,
            Content = request.Content
        };

        await _repository.SaveAsync(entity, cancellationToken);
        return Ok(new SubmitWorkResponse { WorkId = entity.WorkId });
    }

    [HttpGet("download")]
    public async Task<IActionResult> Download([FromQuery] Guid id, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null) return NotFound();

        return Ok(new FileDownloadDto 
        { 
            WorkId = entity.WorkId,
            FileName = entity.FileName,
            Content = entity.Content,
            ContentHash = entity.ContentHash,
            StudentId = entity.StudentId,
            AssignmentId = entity.AssignmentId,
            SubmittedAtUtc = entity.SubmittedAtUtc
        });
    }

    [HttpGet("{workId}")]
    public async Task<ActionResult<FileMetadataDto>> GetMeta(Guid workId, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(workId, cancellationToken);
        if(entity == null) return NotFound();
        return Ok(new FileMetadataDto 
        { 
            WorkId = entity.WorkId, 
            StudentId = entity.StudentId,
            AssignmentId = entity.AssignmentId,
            ContentHash = entity.ContentHash,
            SubmittedAtUtc = entity.SubmittedAtUtc
        }); 
    }
    
    [HttpGet("assignment/{assignmentId}")]
    public async Task<ActionResult<List<FileMetadataDto>>> GetByAssignment(string assignmentId, CancellationToken cancellationToken)
    {
        return Ok(await _repository.GetByAssignmentAsync(assignmentId, cancellationToken));
    }
}
