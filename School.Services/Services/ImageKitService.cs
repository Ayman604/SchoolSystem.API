using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using School.Services.Abstraction;
using School.Shared.DTOs.MediaDTOs;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Serialization;

namespace School.Services.Services
{
    public sealed class ImageKitService : IImageKitService
    {
        private const long MaxImageSize = 25_000_000;
        private const long MaxVideoSize = 100_000_000;

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ImageKitService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<MediaUploadResultDTO> UploadAsync(
            IFormFile file,
            CancellationToken cancellationToken = default)
        {
            if (file is null || file.Length == 0)
                throw new InvalidOperationException("File is empty.");

            var isImage = file.ContentType.StartsWith(
                "image/",
                StringComparison.OrdinalIgnoreCase);

            var isVideo = file.ContentType.StartsWith(
                "video/",
                StringComparison.OrdinalIgnoreCase);

            if (!isImage && !isVideo)
                throw new InvalidOperationException(
                    "Only image and video files are allowed.");

            var maxSize = isImage
                ? MaxImageSize
                : MaxVideoSize;

            if (file.Length > maxSize)
                throw new InvalidOperationException(
                    isImage
                        ? "Image size cannot exceed 25 MB."
                        : "Video size cannot exceed 100 MB.");

            var privateKey = _configuration["ImageKit:PrivateKey"];

            if (string.IsNullOrWhiteSpace(privateKey))
                throw new InvalidOperationException(
                    "ImageKit private key is missing.");

            var authValue = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{privateKey}:"));

            using var form = new MultipartFormDataContent();

            await using var fileStream = file.OpenReadStream();

            using var fileContent = new StreamContent(fileStream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);

            var extension = Path.GetExtension(file.FileName);

            var generatedFileName =
                $"{Guid.NewGuid():N}{extension}";

            var folder = isImage
                ? "/school/images"
                : "/school/videos";

            form.Add(fileContent, "file", file.FileName);
            form.Add(
                new StringContent(generatedFileName),
                "fileName");
            form.Add(
                new StringContent(folder),
                "folder");

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://upload.imagekit.io/api/v1/files/upload");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Basic", authValue);

            request.Content = form;

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            var responseBody =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"ImageKit upload failed: {responseBody}");
            }

            var imageKitResult =
                System.Text.Json.JsonSerializer.Deserialize<ImageKitUploadResponse>(
                    responseBody,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (imageKitResult is null)
                throw new InvalidOperationException(
                    "Invalid ImageKit response.");

            return new MediaUploadResultDTO(
                0,
                imageKitResult.FileId,
                file.FileName,
                imageKitResult.Url,
                isImage ? 1 : 2,
                file.Length);
        }

        public async Task DeleteAsync(
            string fileId,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(fileId))
                return;

            var privateKey = _configuration["ImageKit:PrivateKey"];

            if (string.IsNullOrWhiteSpace(privateKey))
                throw new InvalidOperationException(
                    "ImageKit private key is missing.");

            var authValue = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{privateKey}:"));

            using var request = new HttpRequestMessage(
                HttpMethod.Delete,
                $"https://api.imagekit.io/v1/files/{fileId}");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Basic", authValue);

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(
                    cancellationToken);

                throw new InvalidOperationException(
                    $"ImageKit delete failed: {body}");
            }
        }

        private sealed record ImageKitUploadResponse(
            [property: JsonPropertyName("fileId")]
        string FileId,

            [property: JsonPropertyName("url")]
        string Url);
    }
}
