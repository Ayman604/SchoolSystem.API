using School.Domain.Entities.ContentAndMedia;
using School.Domain.Enums;
using School.Shared.DTOs.PostDTOs;
using System.Linq.Expressions;

namespace School.Services.Specifications.PostSpecifications
{
    internal static class PostSpecificationsHelper
    {
        public static Expression<Func<Post, bool>> GetCriteria(
            PostType type,
            PostQueryParams queryParams,
            bool includeDeleted = false)
        {
            return post =>
                post.Type == type &&
                (includeDeleted || !post.IsDeleted) &&
                (queryParams.IsPublished == null ||
                 post.IsPublished == queryParams.IsPublished) &&
                (string.IsNullOrWhiteSpace(queryParams.Search) ||
                 post.Title.Contains(queryParams.Search) ||
                 post.Content.Contains(queryParams.Search));
        }
    }

    public class PostSpecifications : BaseSpecifications<Post, int>
    {
        public PostSpecifications(
            PostType type,
            PostQueryParams queryParams,
            bool includeDeleted = false)
            : base(PostSpecificationsHelper.GetCriteria(
                type,
                queryParams,
                includeDeleted))
        {
            AddInclude("MediaAttachments.Media");

            if (queryParams.SortBy == PostSortBy.Title)
            {
                if (queryParams.SortDirection == SortDirection.Asc)
                {
                    AddOrderBy(p => p.Title);
                }
                else
                {
                    AddOrderByDescending(p => p.Title);
                }
            }
            else
            {
                if (queryParams.SortDirection == SortDirection.Asc)
                {
                    AddOrderBy(p => p.UpdatedAtUtc);
                }
                else
                {
                    AddOrderByDescending(p => p.UpdatedAtUtc);
                }
            }

            ApplyPagination(
                queryParams.PageSize,
                queryParams.PageNumber);
        }
    }

}

