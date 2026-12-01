using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Services.Abstraction;
using School.Shared.DTOs.MediaDTOs;

namespace School.Presentation.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MediaController : ApiBaseController
    {
        private readonly IMediaService _mediaService;

        public MediaController(IMediaService mediaService)
        {
            _mediaService = mediaService;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(100_000_000)]
        public async Task<ActionResult<MediaUploadResultDTO>> Upload(
            [FromForm] UploadMediaDTO dto,
            CancellationToken cancellationToken)
        {
            var result = await _mediaService.UploadAsync(
                dto,
                cancellationToken);

            return HandleResult(result);
        }

        [HttpDelete("{id:int}/permanent")]
        public async Task<ActionResult<bool>> PermanentDelete(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _mediaService.PermanentDeleteAsync(
                id,
                cancellationToken);

            return HandleResult(result);
        }
    }
}
