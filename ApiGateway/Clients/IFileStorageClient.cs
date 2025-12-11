using Contracts;
using Contracts.Models;

namespace ApiGateway.Clients;

public interface IFileStorageClient
{
    Task<SubmitWorkResponse> SaveAsync(StoreFileRequest request, CancellationToken cancellationToken);
    Task<FileDownloadDto?> DownloadAsync(Guid id, CancellationToken cancellationToken);
}