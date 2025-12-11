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

    public async Task<SubmitWorkResponse> SubmitAsync(
        StoreFileRequest request,
        CancellationToken cancellationToken)
    {
        SubmitWorkResponse saved;
        try
        {
            saved = await _storageClient.SaveAsync(request, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to save work in FileStorageService", ex);
        }

        try
        {
            await _analysisClient.TriggerAnalysisAsync(saved.WorkId, cancellationToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to trigger analysis for work {saved.WorkId}: {ex.Message}");
        }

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