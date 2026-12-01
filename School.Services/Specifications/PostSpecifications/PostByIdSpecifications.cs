using School.Domain.Entities.ContentAndMedia;
using School.Domain.Enums;

namespace School.Services.Specifications.PostSpecifications
{
    public class PostByIdSpecifications : BaseSpecifications<Post, int>
    {
        public PostByIdSpecifications(
            int id,
            PostType type,
            bool includeDeleted = false)
            : base(post =>
                post.Id == id &&
                post.Type == type &&
                (includeDeleted || !post.IsDeleted))
        {
            AddInclude("MediaAttachments.Media");
        }
    }
}
