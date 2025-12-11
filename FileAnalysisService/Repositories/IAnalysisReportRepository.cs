using Contracts.Models;
using FileAnalysisService.Data;

namespace FileAnalysisService.Repositories;

public interface IAnalysisReportRepository
{
    Task SaveAsync(AnalysisReportEntity entity, CancellationToken cancellationToken);
    Task<List<AnalysisReportDto>> GetByAssignmentAsync(string assignmentId, CancellationToken cancellationToken);
    Task<AnalysisReportDto?> GetByWorkIdAsync(Guid workId, CancellationToken cancellationToken);
}