using School.Domain;
using School.Domain.Contracts;
using System.Linq.Expressions;

namespace School.Services.Specifications
{
    public abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {

        protected BaseSpecifications(Expression<Func<TEntity, bool>> criteriaExp)
        {
            Criteria = criteriaExp;
        }

        #region Filteration 
        public Expression<Func<TEntity, bool>> Criteria { get; }
        #endregion

        #region Pagination 
        public int Skip { private set; get; }

        public int Take { private set; get; }

        public bool IsPaginated { private set; get; }

        protected void ApplyPagination(int pageSize, int pageIndex)
        {
            IsPaginated = true;
            Skip = (pageIndex - 1) * pageSize;
            Take = pageSize;
        }
        #endregion

        #region Including 
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];
        protected void AddInclude(Expression<Func<TEntity, object>> includeExp)
        {
            IncludeExpressions.Add(includeExp);
        }
        // Nested Includes
        public ICollection<string> IncludeStrings { get; } = [];

        protected void AddInclude(string includeExpression)
        {
            IncludeStrings.Add(includeExpression);
        }
        #endregion

        #region Ordering
        public Expression<Func<TEntity, object>>? OrderBy { private set; get; }

        public Expression<Func<TEntity, object>>? OrderByDescending { private set; get; }

        protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExp)
        {
            OrderBy = orderByExp;
        }

        protected void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDescExp)
        {
            OrderByDescending = orderByDescExp;
        }
        #endregion



    }
}
