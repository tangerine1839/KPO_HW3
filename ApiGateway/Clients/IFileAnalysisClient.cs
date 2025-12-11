using Contracts.Models;

namespace ApiGateway.Clients;

public interface IFileAnalysisClient
{
    Task TriggerAnalysisAsync(Guid workId, CancellationToken cancellationToken);
    Task<AnalysisReportDto?> GetReportAsync(Guid workId, CancellationToken cancellationToken);
    
    Task<List<AnalysisReportDto>> GetReportsByAssignmentAsync(string assignmentId, CancellationToken cancellationToken);
}