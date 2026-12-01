using School.Domain.Entities.ContentAndMedia;
using School.Domain.Enums;

namespace School.Services.Specifications.PostSpecifications
{
    public class MediaByIdsSpecifications : BaseSpecifications<Media, int>
    {
        public MediaByIdsSpecifications(
       List<int> mediaIds,
       MediaCategory category)
       : base(media =>
           mediaIds.Contains(media.Id) &&
           media.Category == category &&
           !media.IsDeleted)
        {
        }
    }
}
