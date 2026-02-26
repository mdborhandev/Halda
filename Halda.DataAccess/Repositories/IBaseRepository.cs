using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories
{
    public interface IBaseRepository<TEntity, TKey>
    {

        // void Add(TEntity entity);
        Task AddAsync(TEntity entity);
        // void Edit(TEntity entityToUpdate);
        Task EditAsync(TEntity entityToUpdate);
        IList<TEntity> GetAll();
        Task<IList<TEntity>> GetAllAsync(CancellationToken token);
        Task<IList<TEntity>> GetByConditionAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token);
        TEntity GetById(TKey id);
        Task<TEntity> GetByIdAsync(TKey id, CancellationToken token);
        Task<IQueryable<TEntity>> Where(Expression<Func<TEntity, bool>> predicate);
        TEntity FindWhere(Expression<Func<TEntity, bool>> predicate);
        int GetCount(Expression<Func<TEntity, bool>> filter = null);
        Task<int> GetCountAsync(Expression<Func<TEntity, bool>> filter = null);
        void Remove(Expression<Func<TEntity, bool>> filter);
        void Remove(TEntity entityToDelete);
        void Remove(TKey id);
        Task RemoveAsync(Expression<Func<TEntity, bool>> filter);
        Task RemoveAsync(TEntity entityToDelete);
        Task RemoveAsync(TKey id);
        Task<bool> Exists(Expression<Func<TEntity, bool>> predicate);
        int Save();
        Task<int> SaveAsync();
        Task<IEnumerable<TEntity>> Find(Expression<Func<TEntity, bool>> predicate);
        Task<TEntity> Single(Expression<Func<TEntity, bool>> predicate);

        Task AddRangeAsync(IEnumerable<TEntity> entities);
        Task RemoveRangeAsync(IEnumerable<TEntity> entities);
        void RemoveRange(IEnumerable<TEntity> entities);
        void AddRange(IEnumerable<TEntity> entities);
        Task RemoveRangeConditionalAsync(Func<TEntity, bool> predicate);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token = default);
        void SoftDelete(TKey id);
        void SoftDelete(TEntity entity);
        void SoftDelete(Expression<Func<TEntity, bool>> filter);
        Task SoftDeleteAsync(TKey id);
        Task SoftDeleteAsync(TEntity entity);
        Task SoftDeleteAsync(Expression<Func<TEntity, bool>> filter);

        Task<int> GetDistinctCountAsync<TProperty>(
            Expression<Func<TEntity, bool>> filter,
            Expression<Func<TEntity, TProperty>> selector,
            CancellationToken token = default);

        Task EditRangeAsync(IEnumerable<TEntity> entities);
    }
}
