using Lytx.Safety.DAL.RDBMS.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Lytx.Safety.DAL.RDBMS.Interceptors
{
    public class AuditingInterceptor : SaveChangesInterceptor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AuditingInterceptor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            var dbContext = eventData.Context;

            if (dbContext != null)
            {
                string? _userName = _httpContextAccessor.HttpContext?.User.Identity?.Name;

                foreach (var entry in dbContext.ChangeTracker.Entries().Where(e => e.State == EntityState.Added || e.State == EntityState.Modified))
                {
                    if (entry.Entity is IEntity auditable)
                    {
                        if (entry.State == EntityState.Added)
                        {
                            if (auditable.CreatedDate == DateTime.MinValue)
                            {
                                auditable.CreatedDate = DateTime.Now;
                            }
                            auditable.CreatedBy = _userName ?? "Unknown";
                            auditable.IsDeleted = false;
                        }
                        else if (entry.State == EntityState.Modified)
                        {
                            auditable.ModifiedDate = DateTime.Now;
                            auditable.ModifiedBy = _userName ?? "Unknown";
                        }
                    }
                }
            }
            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
