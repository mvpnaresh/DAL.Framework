namespace Lytx.Safety.DAL.RDBMS.Interfaces
{
    namespace Lytx.Safety.DAL.RDBMS.Interfaces
    {
        public interface IRepository<T> where T : class, IEntity
        {
            /// <summary>
            /// Gets an entity by its integer ID.
            /// </summary>
            /// <param name="id">The integer ID of the entity.</param>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation. The task result contains the entity.</returns>
            Task<T?> GetByIdAsync(int id, CancellationToken token);

            /// <summary>
            /// Lists all entities.
            /// </summary>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation. The task result contains a collection of entities.</returns>
            Task<IEnumerable<T>> ListAllAsync(CancellationToken token);

            /// <summary>
            /// Lists entities based on a specification.
            /// </summary>
            /// <param name="spec">The specification to filter entities.</param>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation. The task result contains a collection of entities.</returns>
            Task<IEnumerable<T>> ListAsync(ISpecification<T> spec, CancellationToken token);

            /// <summary>
            /// Adds a new entity.
            /// </summary>
            /// <param name="entity">The entity to add.</param>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation. The task result contains the added entity.</returns>
            Task<T> AddAsync(T entity, CancellationToken token);

            /// <summary>
            /// Adds a range of new entities.
            /// </summary>
            /// <param name="entities">The entities to add.</param>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation. The task result contains the added entities.</returns>
            Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities, CancellationToken token);

            /// <summary>
            /// Updates an existing entity.
            /// </summary>
            /// <param name="entity">The entity to update.</param>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation.</returns>
            Task UpdateAsync(T entity, CancellationToken token);

            /// <summary>
            /// Updates a range of existing entities.
            /// </summary>
            /// <param name="entities">The entities to update.</param>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation.</returns>
            Task UpdateRangeAsync(IEnumerable<T> entities, CancellationToken token);

            /// <summary>
            /// Deletes an existing entity.
            /// </summary>
            /// <param name="entity">The entity to delete.</param>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation.</returns>
            Task DeleteAsync(T entity, CancellationToken token);

            /// <summary>
            /// Counts the number of entities that match a specification.
            /// </summary>
            /// <param name="spec">The specification to filter entities.</param>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation. The task result contains the count of entities.</returns>
            Task<int> CountAsync(ISpecification<T> spec, CancellationToken token);

            /// <summary>
            /// Gets an entity by its GUID.
            /// </summary>
            /// <param name="id">The GUID of the entity.</param>
            /// <param name="token">A cancellation token.</param>
            /// <returns>A task that represents the asynchronous operation. The task result contains the entity.</returns>
            Task<T?> GetByIdAsync(Guid id, CancellationToken token);
        }
    }

}
