using ApiGateway.Clients;
using Contracts;
using Contracts.Models;

namespace ApiGateway.Services;

public sealed class WorksService : IWorksService
{
    private readonly IFileStorageClient _storageClient;
    private readonly IFileAnalysisClient _analysisClient;

    public WorksService(IFileStorageClient storageClient, IFileAnalysisClient analysisClient)
    {
        _storageClient = storageClient;
        _analysisClient = analysisClient;
    }

    public async Task<SubmitWorkResponse> SubmitAsync(StoreFileRequest request, CancellationToken cancellationToken)
    {
        var saved = await _storageClient.SaveAsync(request, cancellationToken);
        await _analysisClient.TriggerAnalysisAsync(saved.WorkId, cancellationToken);
        return saved;
    }

    public async Task<FileDownloadDto?> GetFileAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _storageClient.DownloadAsync(id, cancellationToken);
    }

    public async Task<AnalysisReportDto?> GetReportByWorkIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _analysisClient.GetReportAsync(id, cancellationToken);
    }

    
    public async Task<List<AnalysisReportDto>> GetReportsByAssignmentAsync(string assignmentId, CancellationToken cancellationToken)
    {
        return await _analysisClient.GetReportsByAssignmentAsync(assignmentId, cancellationToken);
    }
}