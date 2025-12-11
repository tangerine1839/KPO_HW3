using Contracts;
using Contracts.Models;

namespace ApiGateway.Services;

public interface IWorksService
{
    Task<SubmitWorkResponse> SubmitAsync(StoreFileRequest request, CancellationToken cancellationToken);
    Task<FileDownloadDto?> GetFileAsync(Guid id, CancellationToken cancellationToken);
    Task<AnalysisReportDto?> GetReportByWorkIdAsync(Guid id, CancellationToken cancellationToken);
    
    Task<List<AnalysisReportDto>> GetReportsByAssignmentAsync(string assignmentId, CancellationToken cancellationToken);
}