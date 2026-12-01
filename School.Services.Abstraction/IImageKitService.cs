using Microsoft.AspNetCore.Http;
using School.Shared.DTOs.MediaDTOs;

namespace School.Services.Abstraction
{
    public interface IImageKitService
    {
        Task<MediaUploadResultDTO> UploadAsync(
            IFormFile file,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            string fileId,
            CancellationToken cancellationToken = default);
    }


}
