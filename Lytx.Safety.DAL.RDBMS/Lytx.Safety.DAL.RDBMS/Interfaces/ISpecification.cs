using System.Linq.Expressions;

namespace Lytx.Safety.DAL.RDBMS.Interfaces
{
    /// <summary>
    /// Represents a specification pattern for querying entities.
    /// </summary>
    /// <typeparam name="IEntity">The type of the entity.</typeparam>
    public interface ISpecification<IEntity> where IEntity : class
    {
        /// <summary>
        /// Gets the criteria expression to filter entities.
        /// </summary>
        Expression<Func<IEntity, bool>>? Criteria { get; }

        /// <summary>
        /// Gets the list of include expressions for related entities.
        /// </summary>
        List<Expression<Func<IEntity, object>>> Includes { get; }

        /// <summary>
        /// Gets the expression to order entities in ascending order.
        /// </summary>
        Expression<Func<IEntity, object>>? OrderBy { get; }

        /// <summary>
        /// Gets the expression to order entities in descending order.
        /// </summary>
        Expression<Func<IEntity, object>>? OrderByDescending { get; }

        /// <summary>
        /// Gets the number of entities to take.
        /// </summary>
        int Take { get; }

        /// <summary>
        /// Gets the number of entities to skip.
        /// </summary>
        int Skip { get; }

        /// <summary>
        /// Gets a value indicating whether paging is enabled.
        /// </summary>
        bool IsPagingEnabled { get; }
    }
}
