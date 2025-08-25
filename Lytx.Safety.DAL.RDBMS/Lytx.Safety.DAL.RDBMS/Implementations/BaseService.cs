using Lytx.Safety.DAL.RDBMS.Interfaces;
using Lytx.Safety.DAL.RDBMS.Interfaces.Lytx.Safety.DAL.RDBMS.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lytx.Safety.DAL.RDBMS.Implementations
{
    public class BaseService<T> : Repository<T>, IRepository<T>, IBaseService<T> where T : class, IEntity
    {
        public BaseService(DbContext context) : base(context)
        {
        }
    }
}
