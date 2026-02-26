using Halda.Core.Models.Learning;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ITrainingRepository : IBaseRepository<Training, string>
    {
        Task AddAsync(Training entity, CancellationToken cancellationToken);
        void Update(Training entity);

        IQueryable<Training> Query();
        Task UpdateAsync(Training entity);
        Task<Training> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<Training> GetByGuidIdAsync(Guid id, CancellationToken cancellationToken);
        Task<List<string>> GetTrainingIdsByCompanyAsync(string companyId);
        Task<IEnumerable<Training>> GetTrainingsByCompanyIdAsync(string companyId);

    }
}
