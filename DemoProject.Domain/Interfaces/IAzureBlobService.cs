using Microsoft.AspNetCore.Http;

namespace DemoProject.Domain.Interfaces
{
    public interface IAzureBlobService
    {
        Task<string> UploadFileAsync(IFormFile file);

        Task<Stream> DownloadFileAsync(string fileName);

        Task DeleteFileAsync(string fileName);

        Task<bool> FileExistsAsync(string fileName);
        Task<string> GenerateTemporaryUrlAsync(string blobName, int expiryMinutes = 15);
    }
}
