using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories
{
    public abstract class BaseRepository<TEntity, TKey> : IRepository<TEntity, TKey>
        where TEntity : BaseModel                                  
    {
        protected readonly HaldaDbContext _dbContext;
        private readonly DbSet<TEntity> _dbSet;
        protected int CommandTimeout { get; set; }

        public BaseRepository(HaldaDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<TEntity>();

            CommandTimeout = 300;
        }
        public virtual void Add(TEntity entityToAdd)
        {
            _dbSet.Add(entityToAdd);
        }

        public virtual async Task AddAsync(TEntity entityToAdd)
        {
            await _dbSet.AddAsync(entityToAdd);
        }

        public virtual void Edit(TEntity entityToEdit)
        {
            _dbSet.Attach(entityToEdit);
            _dbContext.Entry(entityToEdit).State = EntityState.Modified;
        }

        public virtual async Task<IQueryable<TEntity>> Where(Expression<Func<TEntity, bool>> predicate)
        {
            return await Task.FromResult(_dbSet.Where(predicate).AsQueryable());

        }

        public virtual async Task EditAsync(TEntity entityToEdit)
        {
            await Task.Run(() =>
            {
                _dbSet.Attach(entityToEdit);
                _dbContext.Entry(entityToEdit).State = EntityState.Modified;
            });
        }
        public async Task<bool> Exists(Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }
        public virtual IList<TEntity> Get(Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool isTrakingOff = false)
        {
            IQueryable<TEntity> query = _dbSet.Where(x => !x.IsDelete);
            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (include != null)
            {
                query = include(query);
            }

            if (orderBy != null)
            {
                var result = orderBy(query);

                if (isTrakingOff)
                    return result.AsNoTracking().ToList();
                else
                    return result.ToList();
            }
            else
            {
                if (isTrakingOff)
                    return query.AsNoTracking().ToList();
                else
                    return query.ToList();
            }

        }

        public virtual IList<TEntity> Get(Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null)
        {
            IQueryable<TEntity> query = _dbSet.Where(x => !x.IsDelete);

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (include != null)
            {
                query = include(query);
            }

            return query.AsTracking().ToList();
        }

        public virtual (IList<TEntity> data, int total, int totalDisplay) Get(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            int pageIndex = 1, int pageSize = 10, bool isTrackingOff = false)
        {
            IQueryable<TEntity> query = _dbSet.Where(x=>!x.IsDelete);
            var total = query.Count();
            var totalDisplay = query.Count();

            if (filter != null)
            {
                query = query.Where(filter);
                totalDisplay = query.Count();
            }

            if (include != null)
                query = include(query);

            if (orderBy != null)
            {
                var result = orderBy(query).Skip((pageIndex - 1) * pageSize).Take(pageSize);
                if (isTrackingOff)
                    return (result.AsNoTracking().ToList(), total, totalDisplay);
                else
                    return (result.ToList(), total, totalDisplay);
            }
            else
            {
                var result = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);
                if (isTrackingOff)
                    return (result.AsNoTracking().ToList(), total, totalDisplay);
                else
                    return (result.ToList(), total, totalDisplay);
            }
        }

        public virtual IList<TEntity> GetAll()
        {
            IQueryable<TEntity> query = _dbSet.Where(x => !x.IsDelete);
            return query.ToList();
        }

        public virtual async Task<IList<TEntity>> GetAllAsync(CancellationToken token)
        {
            IQueryable<TEntity> query = _dbSet.Where(x => !x.IsDelete);
            return await query.ToListAsync(token);
        }

        public virtual async Task<IList<TEntity>> GetByConditionAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token)
        {
            IQueryable<TEntity> query = _dbSet
                .Where(x => !x.IsDelete)
                .Where(predicate);
            return await query.ToListAsync(token);
        }


        public virtual async Task<IList<TEntity>> GetAsync(
            Expression<Func<TEntity, bool>>? filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
            bool isTrackingOff = false)
        {
            IQueryable<TEntity> query = _dbSet.Where(x => !x.IsDelete);

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (include != null)
            {
                query = include(query);
            }

            if (orderBy != null)
            {
                var result = orderBy(query);

                if (isTrackingOff)
                    return await result.AsNoTracking().ToListAsync();
                else
                    return await result.ToListAsync();
            }
            else
            {
                if (isTrackingOff)
                    return await query.AsNoTracking().ToListAsync();
                else
                    return await query.ToListAsync();
            }
        }


        public virtual async Task<IList<TEntity>> GetAsync(
            CancellationToken token,
            Expression<Func<TEntity, bool>>? filter = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null)
        {
            IQueryable<TEntity> query = _dbSet.Where(x => !x.IsDelete);

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (include != null)
            {
                query = include(query);
            }

            return await query.ToListAsync(token);
        }


        public virtual async Task<(IList<TEntity> data, int total, int totalDisplay)> GetAsync(
     Expression<Func<TEntity, bool>>? filter = null,
     Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
     Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
     int pageIndex = 1,
     int pageSize = 10,
     bool isTrackingOff = false)
        {
            // Apply IsDelete == false globally
            IQueryable<TEntity> query = _dbSet.Where(x => !x.IsDelete);

            // Capture total count after IsDelete == false
            var total = await query.CountAsync();

            // Apply additional filtering
            if (filter != null)
            {
                query = query.Where(filter);
            }

            // totalDisplay after custom filter
            var totalDisplay = await query.CountAsync();

            // Apply includes
            if (include != null)
            {
                query = include(query);
            }

            // Apply pagination and sorting
            if (orderBy != null)
            {
                query = orderBy(query);
            }

            query = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);

            if (isTrackingOff)
            {
                query = query.AsNoTracking();
            }

            var data = await query.ToListAsync();

            return (data, total, totalDisplay);
        }


        public virtual TEntity? GetById(TKey id)
        {
            return _dbSet.FirstOrDefault(x =>
                !x.IsDelete &&
                EF.Property<TKey>(x, "Id")!.Equals(id));
        }
        public virtual async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken token)
        {
            return await _dbSet.FirstOrDefaultAsync(x =>
               !x.IsDelete &&
                EF.Property<TKey>(x, "Id")!.Equals(id), token);
        }
        public virtual int GetCount(Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbSet.Where(x => !x.IsDelete);

            return filter != null
                ? query.Count(filter)
                : query.Count();
        }
        public virtual async Task<int> GetCountAsync(Expression<Func<TEntity, bool>>? filter = null)
        {
            IQueryable<TEntity> query = _dbSet.Where(x => !x.IsDelete);

            return filter != null
                ? await query.CountAsync(filter)
                : await query.CountAsync();
        }

        


       
       
        public virtual void Remove(TKey id)
        {
            var entityToDelete = _dbSet.Find(id);
            Remove(entityToDelete);
        }

        public virtual void Remove(TEntity entityToRemove)
        {
            if (_dbContext.Entry(entityToRemove).State == EntityState.Detached)
            {
                _dbSet.Attach(entityToRemove);
            }

            _dbSet.Remove(entityToRemove);
        }

        public virtual void Remove(Expression<Func<TEntity, bool>> filter)
        {
            _dbSet.RemoveRange(_dbSet.Where(filter));
        }

        public virtual async Task RemoveAsync(TKey id)
        {

            var entityToRemove = _dbSet.Find(id);
            await RemoveAsync(entityToRemove);

        }

        public virtual async Task RemoveAsync(TEntity entityToRemove)
        {
            await Task.Run(() =>
            {
                if (_dbContext.Entry(entityToRemove).State == EntityState.Detached)
                {
                    _dbSet.Attach(entityToRemove);
                }

                _dbSet.Remove(entityToRemove);
            });
        }

        public virtual async Task RemoveAsync(Expression<Func<TEntity, bool>> filter)
        {
            await Task.Run(() =>
            {
                _dbSet.RemoveRange(_dbSet.Where(filter));
            });
        }

        public virtual async Task<TResult> SingleOrDefaultAsync<TResult>(
            Expression<Func<TEntity, TResult>> selector,
            CancellationToken token,
            Expression<Func<TEntity, bool>>? predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
            bool disableTracking = true)
        {
            IQueryable<TEntity> query = _dbSet;

            // Exclude soft deleted entities
            query = query.Where(x => !EF.Property<bool>(x, "IsDelete"));

            if (disableTracking)
                query = query.AsNoTracking();

            if (include is not null)
                query = include(query);

            if (predicate is not null)
                query = query.Where(predicate);

            if (orderBy is not null)
                query = orderBy(query);

            return await query.Select(selector).FirstOrDefaultAsync(token);
        }

        public virtual async Task<IEnumerable<TResult>> GetAsync<TResult>(
            Expression<Func<TEntity, TResult>> selector,
            Expression<Func<TEntity, bool>>? predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
            bool disableTracking = true,
            CancellationToken cancellationToken = default) where TResult : class
        {
            IQueryable<TEntity> query = _dbSet;

            // Exclude soft deleted
            query = query.Where(x => !EF.Property<bool>(x, "IsDelete"));

            if (disableTracking)
                query = query.AsNoTracking();

            if (include is not null)
                query = include(query);

            if (predicate is not null)
                query = query.Where(predicate);

            if (orderBy is not null)
                query = orderBy(query);

            return await query.Select(selector).ToListAsync(cancellationToken);
        }



    

        private SqlDbType GetDbTypeFromType(Type type)
        {
            if (type == typeof(int) ||
                type == typeof(uint) ||
                type == typeof(short) ||
                type == typeof(ushort))
                return SqlDbType.Int;
            else if (type == typeof(long) || type == typeof(ulong))
                return SqlDbType.BigInt;
            else if (type == typeof(double) || type == typeof(decimal))
                return SqlDbType.Decimal;
            else if (type == typeof(string))
                return SqlDbType.NVarChar;
            else if (type == typeof(DateTime))
                return SqlDbType.DateTime;
            else if (type == typeof(bool))
                return SqlDbType.Bit;
            else if (type == typeof(string))
                return SqlDbType.UniqueIdentifier;
            else if (type == typeof(char))
                return SqlDbType.NVarChar;
            else
                return SqlDbType.NVarChar;
        }

        private object ChangeType(Type propertyType, object itemValue)
        {
            if (itemValue is DBNull)
                return null;

            return itemValue is decimal && propertyType == typeof(double) ?
                Convert.ToDouble(itemValue) : itemValue;
        }

        private object CorrectSqlDateTime(object parameterValue)
        {
            if (parameterValue != null && parameterValue.GetType().Name == "DateTime")
            {
                if (Convert.ToDateTime(parameterValue) < SqlDateTime.MinValue.Value)
                    return SqlDateTime.MinValue.Value;
                else
                    return parameterValue;
            }
            else
                return parameterValue;
        }

        private async Task<IList<TReturn>> ExecuteQueryAsync<TReturn>(DbCommand command)
        {
            var reader = await command.ExecuteReaderAsync();
            var result = new List<TReturn>();

            while (await reader.ReadAsync())
            {
                var type = typeof(TReturn);
                var constructor = type.GetConstructor(new Type[] { });
                if (constructor == null)
                    throw new InvalidOperationException("An empty contructor is required for the return type");

                var instance = constructor.Invoke(new object[] { });

                for (var i = 0; i < reader.FieldCount; i++)
                {
                    var property = type.GetProperty(reader.GetName(i));
                    property?.SetValue(instance, ChangeType(property.PropertyType, reader.GetValue(i)));
                }

                result.Add((TReturn)instance);
            }

            return result;
        }

        private async Task<TReturn> ExecuteScalarAsync<TReturn>(DbCommand command)
        {
            command = ConvertNullToDbNull(command);

            if (command.Connection.State != ConnectionState.Open)
                command.Connection.Open();

            var result = await command.ExecuteScalarAsync();

            if (result == DBNull.Value)
                return default;
            else
                return (TReturn)result;
        }

        private DbCommand ConvertNullToDbNull(DbCommand command)
        {
            for (int i = 0; i < command.Parameters.Count; i++)
            {
                if (command.Parameters[i].Value == null)
                    command.Parameters[i].Value = DBNull.Value;
            }

            return command;
        }

        private IDictionary<string, object> CopyOutParams(DbCommand command,
            IDictionary<string, Type> outParameters)
        {
            Dictionary<string, object> result = null;
            if (outParameters != null)
            {
                result = new Dictionary<string, object>();
                foreach (var item in outParameters)
                {
                    result.Add(item.Key, command.Parameters[item.Key].Value);
                }
            }

            return result;
        }

        public TEntity FindWhere(Expression<Func<TEntity, bool>> predicate)
        {
            return _dbSet.Where(x=>!x.IsDelete).Where(predicate).AsNoTracking().FirstOrDefault();
        }

        public virtual int Save()
        {
            return _dbContext.SaveChanges();
        }

        public virtual async Task<int> SaveAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
        public async Task<IEnumerable<TEntity>> Find(Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }
        public async Task<TEntity> Single(Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbSet.SingleOrDefaultAsync(predicate);
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entities)
        {
            await _dbSet.AddRangeAsync(entities);
            //await _dbContext.SaveChangesAsync();
        }


        public async Task RemoveRangeAsync(IEnumerable<TEntity> entities)
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            _dbSet.RemoveRange(entities);
            // await _dbContext.SaveChangesAsync();
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            _dbSet.RemoveRange(entities);
            // _dbContext.SaveChanges();
        }

        public void AddRange(IEnumerable<TEntity> entities)
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            _dbSet.AddRange(entities);
            // _dbContext.SaveChanges();
        }

        public async Task RemoveRangeConditionalAsync(Func<TEntity, bool> predicate)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            var entities = _dbSet.Where(predicate).ToList(); // Filter entities based on the predicate
            if (entities == null || !entities.Any())
                throw new InvalidOperationException("No entities found to remove.");

            _dbSet.RemoveRange(entities);
            // await _dbContext.SaveChangesAsync(); // Uncomment if changes should be saved within this method
        }

        public virtual async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token = default)
        {
            return await _dbSet.AnyAsync(predicate, token);          
        }


        public virtual void SoftDelete(TKey id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null)
            {
                entity.IsDelete = true;
                entity.DateDeleted = DateTime.UtcNow;
                _dbContext.Entry(entity).State = EntityState.Modified;
            }
        }

        public virtual void SoftDelete(TEntity entity)
        {
            entity.IsDelete = true;
            entity.DateDeleted = DateTime.UtcNow;
            _dbContext.Entry(entity).State = EntityState.Modified;
        }

        public virtual void SoftDelete(Expression<Func<TEntity, bool>> filter)
        {
            var entities = _dbSet.Where(filter).ToList();
            foreach (var entity in entities)
            {
                entity.IsDelete = true;
                entity.DateDeleted = DateTime.UtcNow;
                _dbContext.Entry(entity).State = EntityState.Modified;
            }
        }

        public virtual async Task SoftDeleteAsync(TKey id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                entity.IsDelete = true;
                entity.DateDeleted = DateTime.UtcNow;
                _dbContext.Entry(entity).State = EntityState.Modified;
            }
        }

        public virtual async Task SoftDeleteAsync(TEntity entity)
        {
            await Task.Run(() =>
            {
                entity.IsDelete = true;
                entity.DateDeleted = DateTime.UtcNow;
                _dbContext.Entry(entity).State = EntityState.Modified;
            });
        }

        public virtual async Task SoftDeleteAsync(Expression<Func<TEntity, bool>> filter)
        {
            var query = _dbSet.Where(filter);

            await query.ExecuteUpdateAsync(setters => setters
                .SetProperty(e => e.IsDelete, true)
                .SetProperty(e => e.DateDeleted, _ => DateTime.UtcNow));
        }

        public async Task<int> GetDistinctCountAsync<TProperty>(
    Expression<Func<TEntity, bool>> filter,
    Expression<Func<TEntity, TProperty>> selector,
    CancellationToken token = default)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return await query
                .Select(selector)
                .Distinct()
                .CountAsync(token);
        }

        public async Task EditRangeAsync(IEnumerable<TEntity> entities)
        {
            if (entities == null || !entities.Any())
                return;

            foreach (var entity in entities)
            {
                _dbSet.Update(entity); // Mark each entity as modified
            }

            // Note: SaveChangesAsync is not called here; it should be handled by the unit of work
        }

    }
}
