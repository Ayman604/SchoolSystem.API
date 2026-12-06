using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Services.Abstraction;
using School.Shared.DTOs.PostDTOs;

namespace School.Presentation.Controllers
{
    public class OurTeamController : ApiBaseController
    {
        private readonly IOurTeamService _ourTeamService;

        public OurTeamController(IOurTeamService ourTeamService)
        {
            _ourTeamService = ourTeamService;
        }

        // GET: api/OurTeam
        [HttpGet]
        public async Task<ActionResult<PostPaginatedResultDTO>> GetAll(
            [FromQuery] PostQueryParams queryParams)
        {
            var result = await _ourTeamService.GetAllAsync(queryParams);

            return HandleResult<PostPaginatedResultDTO>(result);
        }

        // GET: api/OurTeam/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PostDTO>> GetById(int id)
        {
            var result = await _ourTeamService.GetByIdAsync(id);

            return HandleResult<PostDTO>(result);
        }

        // GET: api/OurTeam/admin
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("admin")]
        public async Task<ActionResult<PostPaginatedResultDTO>> GetAllForAdmin(
            [FromQuery] PostQueryParams queryParams)
        {
            var result =
                await _ourTeamService.GetAllForAdminAsync(queryParams);

            return HandleResult<PostPaginatedResultDTO>(result);
        }

        // POST: api/OurTeam
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<ActionResult<PostDTO>> Add(CreatePostDTO dto)
        {
            var result = await _ourTeamService.AddAsync(dto);

            return HandleResult<PostDTO>(result);
        }

        // PUT: api/OurTeam/5
        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PostDTO>> Update(
            int id,
            UpdatePostDTO dto)
        {
            var result = await _ourTeamService.UpdateAsync(id, dto);

            return HandleResult<PostDTO>(result);
        }

        // DELETE: api/OurTeam/5
        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _ourTeamService.DeleteAsync(id);

            return HandleResult(result);
        }

        // DELETE: api/OurTeam/5/hide
        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}/hide")]
        public async Task<IActionResult> Hide(int id)
        {
            var result = await _ourTeamService.HideAsync(id);

            return HandleResult(result);
        }

        // PUT: api/OurTeam/5/restore
        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            var result = await _ourTeamService.RestoreAsync(id);

            return HandleResult(result);
        }

        // DELETE: api/OurTeam/5/permanent
        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id:int}/permanent")]
        public async Task<IActionResult> PermanentDelete(int id)
        {
            var result = await _ourTeamService.PermanentDeleteAsync(id);

            return HandleResult(result);
        }
    }
}
