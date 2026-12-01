using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Services.Abstraction;
using School.Shared.DTOs.PostDTOs;

namespace School.Presentation.Controllers
{
    public class NewsController : ApiBaseController
    {
        private readonly INewsService _newsService;

        public NewsController(INewsService newsService)
        {
            _newsService = newsService;
        }

        // GET: api/News
        [HttpGet]
        public async Task<ActionResult<PostPaginatedResultDTO>>
            GetAll([FromQuery] PostQueryParams queryParams)
        {
            var result = await _newsService.GetAllAsync(queryParams);

            return HandleResult<PostPaginatedResultDTO>(result);
        }

        // GET: api/News/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PostDTO>> GetById(int id)
        {
            var result = await _newsService.GetByIdAsync(id);

            return HandleResult<PostDTO>(result);
        }

        // GET: api/News/admin
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("admin")]
        public async Task<ActionResult<PostPaginatedResultDTO>>
    GetAllForAdmin(
        [FromQuery] PostQueryParams queryParams)
        {
            var result =
                await _newsService.GetAllForAdminAsync(queryParams);

            return HandleResult<PostPaginatedResultDTO>(result);
        }

        // POST: api/News
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<ActionResult<PostDTO>> Add(
            CreatePostDTO dto)
        {
            var result = await _newsService.AddAsync(dto);

            return HandleResult<PostDTO>(result);
        }

        // PUT: api/News/5
        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PostDTO>> Update(
            int id,
            UpdatePostDTO dto)
        {
            var result = await _newsService.UpdateAsync(id, dto);

            return HandleResult<PostDTO>(result);
        }

        // DELETE: api/News/5
        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _newsService.DeleteAsync(id);

            return HandleResult(result);
        }


        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}/hide")]
        public async Task<IActionResult> Hide(int id)
        {
            var result = await _newsService.HideAsync(id);

            return HandleResult(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            var result = await _newsService.RestoreAsync(id);

            return HandleResult(result);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}/permanent")]
        public async Task<IActionResult> PermanentDelete(int id)
        {
            var result = await _newsService.PermanentDeleteAsync(id);

            return HandleResult(result);
        }
    }
}
