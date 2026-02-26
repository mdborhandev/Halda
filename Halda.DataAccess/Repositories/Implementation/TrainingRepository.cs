using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class TrainingRepository : BaseRepository<Training, string>, ITrainingRepository
    {
        public TrainingRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
        public async Task AddAsync(Training entity)
        {
            await _dbContext.Training.AddAsync(entity);
        }
        public async Task UpdateAsync(Training entity)
        {
            _dbContext.Training.Update(entity);
            await Task.CompletedTask;
        }
        public async Task AddAsync(Training entity, CancellationToken cancellationToken)
        {
            await _dbContext.Set<Training>().AddAsync(entity, cancellationToken);
        }

        public void Update(Training entity)
        {
            _dbContext.Set<Training>().Update(entity);
        }

        public IQueryable<Training> Query()
        {
            return _dbContext.Set<Training>();
        }
        public async Task<Training> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            string idAsString = id.ToString();
            return await _dbContext.Training
                .FirstOrDefaultAsync(t => t.Id == idAsString, cancellationToken);
        }

        public async Task<Training> GetByGuidIdAsync(Guid id, CancellationToken cancellationToken)
        {
            string idAsString = id.ToString();
            return await GetByIdAsync(idAsString, cancellationToken);
        }

        public async Task<List<string>> GetTrainingIdsByCompanyAsync(string companyId)
        {
            return await _dbContext.Set<Training>()
                .Where(t => t.CompanyId == companyId && !t.IsDelete)
                .Select(t => t.Id)
                .ToListAsync();
        }



        public async Task<IEnumerable<Training>> GetTrainingsByCompanyIdAsync(string companyId)
        {
            return await _dbContext.Training
                .Where(c => c.CompanyId == companyId)
                .ToListAsync();
        }



    }
}
