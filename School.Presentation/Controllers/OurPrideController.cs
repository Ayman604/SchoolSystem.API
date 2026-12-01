using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Services.Abstraction;
using School.Shared.DTOs.PostDTOs;

namespace School.Presentation.Controllers
{
    public class OurPrideController : ApiBaseController
    {
        private readonly IOurPrideService _ourPrideService;

        public OurPrideController(IOurPrideService ourPrideService)
        {
            _ourPrideService = ourPrideService;
        }

        // GET: api/OurPride
        [HttpGet]
        public async Task<ActionResult<PostPaginatedResultDTO>>
            GetAll([FromQuery] PostQueryParams queryParams)
        {
            var result = await _ourPrideService.GetAllAsync(queryParams);

            return HandleResult<PostPaginatedResultDTO>(result);
        }

        // GET: api/OurPride/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PostDTO>> GetById(int id)
        {
            var result = await _ourPrideService.GetByIdAsync(id);

            return HandleResult<PostDTO>(result);
        }

        // GET: api/OurPride/admin
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("admin")]
        public async Task<ActionResult<PostPaginatedResultDTO>>
    GetAllForAdmin(
        [FromQuery] PostQueryParams queryParams)
        {
            var result =
                await _ourPrideService.GetAllForAdminAsync(queryParams);

            return HandleResult<PostPaginatedResultDTO>(result);
        }

        // POST: api/OurPride
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<ActionResult<PostDTO>> Add(
            CreatePostDTO dto)
        {
            var result = await _ourPrideService.AddAsync(dto);

            return HandleResult<PostDTO>(result);
        }

        // PUT: api/OurPride/5
        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PostDTO>> Update(
            int id,
            UpdatePostDTO dto)
        {
            var result = await _ourPrideService.UpdateAsync(id, dto);

            return HandleResult<PostDTO>(result);
        }

        // DELETE: api/OurPride/5
        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _ourPrideService.DeleteAsync(id);

            return HandleResult(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}/hide")]
        public async Task<IActionResult> Hide(int id)
        {
            var result = await _ourPrideService.HideAsync(id);

            return HandleResult(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            var result = await _ourPrideService.RestoreAsync(id);

            return HandleResult(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}/permanent")]
        public async Task<IActionResult> PermanentDelete(int id)
        {
            var result = await _ourPrideService.PermanentDeleteAsync(id);

            return HandleResult(result);
        }
    }
}
