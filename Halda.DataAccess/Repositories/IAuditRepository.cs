using Halda.Core.Models;
using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories
{
    public interface IAuditRepository<TEntity, TKey> where TEntity : BaseModel
    {
        void Add(TEntity entityToAdd);
        Task AddAsync(TEntity entityToAdd);
        int Save();
        Task<int> SaveAsync();
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken token = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token = default);
    }
}
