using Lytx.Safety.DAL.RDBMS.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lytx.Safety.DAL.RDBMS.Helpers
{
    public class SpecificationEvaluator<T> where T : class, IEntity
    {
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> spec)
        {
            var query = inputQuery;
         
            if (spec != null)
            {
                if (spec.Criteria != null)
                {
                    query = query.Where(spec.Criteria);
                }

                if (spec.OrderBy != null)
                {
                    query = query.OrderBy(spec.OrderBy);
                }

                if (spec.OrderByDescending != null)
                {
                    query = query.OrderByDescending(spec.OrderByDescending);
                }

                if (spec.IsPagingEnabled)
                {
                    query = query.Skip(spec.Skip).Take(spec.Take);
                }

                query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));
            }

            return query;
        }
    }
}
