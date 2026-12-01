using Microsoft.AspNetCore.Http;
using School.Domain.Enums;

namespace School.Shared.DTOs.MediaDTOs
{
    public class UploadMediaDTO
    {
        public IFormFile File { get; set; } = default!;

        public MediaCategory Category { get; set; }

        public string? AltText { get; set; }
    }
}
