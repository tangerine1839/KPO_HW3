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
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/files/store", request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"FileStorageService returned {(int)response.StatusCode}");
            }

            var result = await response.Content.ReadFromJsonAsync<SubmitWorkResponse>(cancellationToken: cancellationToken);
            return result ?? throw new Exception("FileStorageService returned empty response");
        }
        catch (HttpRequestException ex)
        {
            throw new Exception("FileStorageService is unavailable", ex);
        }
    }

    public async Task<FileDownloadDto?> DownloadAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<FileDownloadDto>($"api/files/download?id={id}", cancellationToken);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}
