using Contracts.Models;

namespace ApiGateway.Clients;
public sealed class FileAnalysisClient : IFileAnalysisClient
{
    private readonly HttpClient _httpClient;

    public FileAnalysisClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task TriggerAnalysisAsync(Guid workId, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/analysis/analysis?id={workId}", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"FileAnalysisService returned {(int)response.StatusCode}");
            }
        }
        catch (HttpRequestException ex)
        {
            throw new Exception("FileAnalysisService is unavailable", ex);
        }
    }

    public async Task<AnalysisReportDto?> GetReportAsync(Guid workId, CancellationToken cancellationToken)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<AnalysisReportDto>($"api/analysis/get?id={workId}", cancellationToken);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<List<AnalysisReportDto>> GetReportsByAssignmentAsync(string assignmentId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _httpClient
                .GetFromJsonAsync<List<AnalysisReportDto>>($"api/analysis/assignment/{assignmentId}", cancellationToken);
            return result ?? new List<AnalysisReportDto>();
        }
        catch (HttpRequestException)
        {
            return new List<AnalysisReportDto>();
        }
    }
}
