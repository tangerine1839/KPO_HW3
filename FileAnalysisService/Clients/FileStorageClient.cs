using Contracts.Models;

namespace FileAnalysisService.Clients;

public sealed class FileStorageClient : IFileStorageClient
{
    private readonly HttpClient _httpClient;

    public FileStorageClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FileMetadataDto?> GetByIdAsync(Guid workId, CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<FileMetadataDto>($"api/files/{workId}", cancellationToken);
    }

    public async Task<List<FileMetadataDto>> GetByAssignmentAsync(string assignmentId, CancellationToken cancellationToken)
    {
        var result = await _httpClient.GetFromJsonAsync<List<FileMetadataDto>>($"api/files/assignment/{assignmentId}", cancellationToken);
        return result ?? new List<FileMetadataDto>();
    }
}