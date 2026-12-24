using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using DemoProject.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace DemoProject.Infrastructure.Services
{
    public class AzureBlobService : IAzureBlobService
    {
        private readonly BlobContainerClient _containerClient;

        public AzureBlobService(IConfiguration configuration)
        {
            var connectionString =
                configuration["AzurBlobStorage:ConnectionString"];

            var containerName =
                configuration["AzurBlobStorage:ContainerName"];

            var blobServiceClient =
                new BlobServiceClient(connectionString);

            _containerClient =
                blobServiceClient.GetBlobContainerClient(containerName);
        }

        public async Task<string> UploadFileAsync(
            IFormFile file)
        {
            await _containerClient.CreateIfNotExistsAsync();

            string fileName =
                $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

            BlobClient blobClient =
                _containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();

            await blobClient.UploadAsync(
                stream,
                new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = file.ContentType
                    }
                });

            return fileName;
        }

        public async Task<Stream> DownloadFileAsync(
            string fileName)
        {
            BlobClient blobClient =
                _containerClient.GetBlobClient(fileName);

            var response = await blobClient.DownloadStreamingAsync();

            return response.Value.Content;
        }

        public async Task DeleteFileAsync(string fileName)
        {
            BlobClient blobClient =
                _containerClient.GetBlobClient(fileName);

            await blobClient.DeleteIfExistsAsync();
        }

        public async Task<bool> FileExistsAsync(string fileName)
        {
            BlobClient blobClient =
                _containerClient.GetBlobClient(fileName);

            return await blobClient.ExistsAsync();
        }

        public async Task<string> GenerateTemporaryUrlAsync(string blobName, int expiryMinutes = 1)
        {
            if (blobName == null)
            {
                return "";
            }
            var blobClient =
                _containerClient.GetBlobClient(blobName);

            if (!await blobClient.ExistsAsync())
                throw new FileNotFoundException("Blob not found.");

            if (!blobClient.CanGenerateSasUri)
                throw new InvalidOperationException(
                    "Storage credentials cannot generate SAS.");

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = _containerClient.Name,
                BlobName = blobName,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(expiryMinutes)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            Uri sasUri = blobClient.GenerateSasUri(sasBuilder);

            return sasUri.ToString();
        }
    }
}
