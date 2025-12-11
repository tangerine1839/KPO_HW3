using Contracts;
using Contracts.Models;
using FileAnalysisService.Clients;
using FileAnalysisService.Data;
using FileAnalysisService.Repositories;

namespace FileAnalysisService.Services;

public sealed class PlagiarismService : IPlagiarismService
{
    private readonly IFileStorageClient _storageClient;
    private readonly IAnalysisReportRepository _repository;

    public PlagiarismService(IFileStorageClient storageClient, IAnalysisReportRepository repository)
    {
        _storageClient = storageClient;
        _repository = repository;
    }

    public async Task<AnalysisReportDto> AnalyzeAsync(Guid workId, CancellationToken cancellationToken)
    {
        var currentWork = await _storageClient.GetByIdAsync(workId, cancellationToken);
        if (currentWork == null)
        {
            return await SaveAndReturnAsync(workId, "", WorkStatus.Failed, false, "Work not found", cancellationToken);
        }

        var allWorks = await _storageClient.GetByAssignmentAsync(currentWork.AssignmentId, cancellationToken);
        var orderedWorks = allWorks.OrderBy(x => x.SubmittedAtUtc).ToList();
        
        var currentIndex = orderedWorks.FindIndex(x => x.WorkId == workId);
        if (currentIndex < 0)
        {
             return await SaveAndReturnAsync(workId, currentWork.AssignmentId, WorkStatus.Failed, false, "Work error", cancellationToken);
        }

        var isPlagiarism = orderedWorks.Take(currentIndex)
            .Any(x => x.ContentHash == currentWork.ContentHash && x.StudentId != currentWork.StudentId);

        var message = isPlagiarism ? "Plagiarism detected" : "Clean";

        return await SaveAndReturnAsync(workId, currentWork.AssignmentId, WorkStatus.Analyzed, isPlagiarism, message, cancellationToken);
    }

    private async Task<AnalysisReportDto> SaveAndReturnAsync(Guid workId, string assignmentId, WorkStatus status, bool isPlag, string msg, CancellationToken ct)
    {
        var entity = new AnalysisReportEntity
        {
            ReportId = Guid.NewGuid(),
            WorkId = workId,
            AssignmentId = assignmentId,
            Status = status,
            IsPlagiarism = isPlag,
            Message = msg
        };

        await _repository.SaveAsync(entity, ct);

        return new AnalysisReportDto
        {
            ReportId = entity.ReportId,
            WorkId = entity.WorkId,
            AssignmentId = entity.AssignmentId,
            Status = entity.Status,
            IsPlagiarism = entity.IsPlagiarism,
            Message = entity.Message
        };
    }
}
