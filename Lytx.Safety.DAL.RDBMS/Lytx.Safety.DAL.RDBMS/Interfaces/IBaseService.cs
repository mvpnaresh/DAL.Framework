using Lytx.Safety.DAL.RDBMS.Interfaces.Lytx.Safety.DAL.RDBMS.Interfaces;

namespace Lytx.Safety.DAL.RDBMS.Interfaces
{
    public interface IBaseService<T> : IRepository<T> where T : class, IEntity
    {

    }
}
