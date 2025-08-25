using Lytx.Safety.DAL.RDBMS.Helpers;
using Lytx.Safety.DAL.RDBMS.Interfaces;
using Lytx.Safety.DAL.RDBMS.Interfaces.Lytx.Safety.DAL.RDBMS.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lytx.Safety.DAL.RDBMS.Implementations
{
    public class Repository<T> : IRepository<T> where T : class, IEntity
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(DbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(int id, CancellationToken token)
        {
            return await _dbSet.FindAsync(new object?[] { id }, cancellationToken: token);
        }

        public virtual async Task<IEnumerable<T>> ListAllAsync(CancellationToken token)
        {
            return await _dbSet.ToListAsync(token);
        }

        public virtual async Task<IEnumerable<T>> ListAsync(ISpecification<T> spec, CancellationToken token)
        {
            return await ApplySpecification(spec).ToListAsync(token);
        }

        public virtual async Task<T> AddAsync(T entity, CancellationToken token)
        {
            await _dbSet.AddAsync((T)entity, token);
            await _context.SaveChangesAsync(token);
            return entity;
        }

        public virtual async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities, CancellationToken token)
        {
            await _dbSet.AddRangeAsync(entities.Cast<T>(), token);
            await _context.SaveChangesAsync(token);
            return entities;
        }

        public virtual async Task UpdateAsync(T entity, CancellationToken token)
        {
            _dbSet.Attach((T)entity);
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync(token);
        }

        public virtual async Task UpdateRangeAsync(IEnumerable<T> entities, CancellationToken token)
        {
            _dbSet.UpdateRange(entities.Cast<T>());
            await _context.SaveChangesAsync(token);
        }

        public virtual async Task DeleteAsync(T entity, CancellationToken token)
        {
            _dbSet.Remove((T)entity);
            await _context.SaveChangesAsync(token);
        }

        public virtual async Task<int> CountAsync(ISpecification<T> spec, CancellationToken token)
        {
            return await ApplySpecification(spec).CountAsync(token);
        }

        private IQueryable<T> ApplySpecification(ISpecification<T> spec)
        {
            return SpecificationEvaluator<T>.GetQuery(_dbSet.AsQueryable(), spec);
        }

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken token)
        {
            return await _dbSet.FindAsync(id, token);
        }
    }
}
