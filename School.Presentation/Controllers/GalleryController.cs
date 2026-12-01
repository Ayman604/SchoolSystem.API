using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Services.Abstraction;
using School.Shared;
using School.Shared.DTOs.GalleryDTOs;

namespace School.Presentation.Controllers
{
    public class GalleryController : ApiBaseController
    {
        private readonly IGalleryService _galleryService;

        public GalleryController(IGalleryService galleryService)
        {
            _galleryService = galleryService;
        }

        // GET: api/Gallery
        [HttpGet]
        public async Task<ActionResult<GalleryPaginatedResultDTO>>
            GetAllGalleryMedia(
                [FromQuery] GalleryQueryParams queryParams)
        {
            var result = await _galleryService
                .GetAllGalleryMediaAsync(queryParams);

            return HandleResult<GalleryPaginatedResultDTO>(result);
        }

        // GET: api/Gallery/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GalleryMediaDTO>>
            GetGalleryMediaById(int id)
        {
            var result = await _galleryService
                .GetGalleryMediaByIdAsync(id);

            return HandleResult<GalleryMediaDTO>(result);
        }

        // GET: api/Gallery/admin
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("admin")]
        public async Task<ActionResult<GalleryPaginatedResultDTO>>
    GetAllGalleryMediaForAdmin(
        [FromQuery] GalleryQueryParams queryParams)
        {
            var result =
                await _galleryService
                    .GetAllGalleryMediaForAdminAsync(queryParams);

            return HandleResult<GalleryPaginatedResultDTO>(result);
        }

        // POST: api/Gallery
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<ActionResult<GalleryMediaDTO>>
            AddToGallery(CreateGalleryMediaDTO dto)
        {
            var result = await _galleryService
                .AddToGalleryAsync(dto);

            return HandleResult<GalleryMediaDTO>(result);
        }

        // DELETE: api/Gallery/5
        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> DeleteFromGallery(int id)
        {
            var result = await _galleryService
                .DeleteFromGalleryAsync(id);

            return HandleResult<bool>(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}/hide")]
        public async Task<ActionResult<bool>> Hide(int id)
        {
            var result = await _galleryService.HideAsync(id);

            return HandleResult(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id:int}/restore")]
        public async Task<ActionResult<bool>> Restore(int id)
        {
            var result = await _galleryService.RestoreAsync(id);

            return HandleResult(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}/permanent")]
        public async Task<ActionResult<bool>> PermanentDelete(int id)
        {
            var result = await _galleryService.PermanentDeleteAsync(id);

            return HandleResult(result);
        }
    }
}
