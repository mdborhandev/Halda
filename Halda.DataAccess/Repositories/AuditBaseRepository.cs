using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories
{
    public abstract class AuditBaseRepository<TEntity, TKey> : IAuditRepository<TEntity, TKey>
        where TEntity : BaseModel
    {
        protected readonly AuditLogDbContext _dbContext;
        private readonly DbSet<TEntity> _dbSet;

        public AuditBaseRepository(AuditLogDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<TEntity>();
        }

        public virtual void Add(TEntity entityToAdd)
        {
            _dbSet.Add(entityToAdd);
        }

        public virtual async Task AddAsync(TEntity entityToAdd)
        {
            await _dbSet.AddAsync(entityToAdd);
        }

        public virtual int Save()
        {
            return _dbContext.SaveChanges();
        }

        public virtual async Task<int> SaveAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public virtual async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken token = default)
        {
            return await _dbSet.FirstOrDefaultAsync(x => !x.IsDelete && EF.Property<TKey>(x, "Id")!.Equals(id), token);
        }

        public virtual async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token = default)
        {
            return await _dbSet.AnyAsync(predicate, token);
        }
    }
}
