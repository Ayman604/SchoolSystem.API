using School.Shared.CommonResponses;
using School.Shared.DTOs.MediaDTOs;

namespace School.Services.Abstraction
{
    public interface IMediaService
    {
        Task<Result<MediaUploadResultDTO>> UploadAsync(
            UploadMediaDTO dto,
            CancellationToken cancellationToken = default);

        Task<Result<bool>> PermanentDeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
