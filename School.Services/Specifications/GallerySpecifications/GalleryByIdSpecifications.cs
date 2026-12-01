using School.Domain.Entities.ContentAndMedia;
using School.Domain.Enums;

namespace School.Services.Specifications.GallerySpecifications
{
    public class GalleryByIdSpecifications
    : BaseSpecifications<Media, int>
    {
        public GalleryByIdSpecifications(
            int id,
            bool includeDeleted = false)
            : base(media =>
                media.Id == id &&
                media.Category == MediaCategory.Gallery &&
                (includeDeleted || !media.IsDeleted))
        {
        }
    }
}
