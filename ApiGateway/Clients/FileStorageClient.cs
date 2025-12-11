using Contracts;
using Contracts.Models;

namespace ApiGateway.Clients;

public sealed class FileStorageClient : IFileStorageClient
{
    private readonly HttpClient _httpClient;

    public FileStorageClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<SubmitWorkResponse> SaveAsync(StoreFileRequest request, CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsJsonAsync("api/files/store", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SubmitWorkResponse>(cancellationToken: cancellationToken);
        return result!;
    }

    public async Task<FileDownloadDto?> DownloadAsync(Guid id, CancellationToken cancellationToken)
    {
        try 
        {
            return await _httpClient.GetFromJsonAsync<FileDownloadDto>($"api/files/download?id={id}", cancellationToken);
        }
        catch 
        { 
            return null; 
        }
    }
}