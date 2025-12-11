using Contracts.Models;

namespace FileAnalysisService.Services;

public interface IPlagiarismService
{
    Task<AnalysisReportDto> AnalyzeAsync(Guid workId, CancellationToken cancellationToken);
}