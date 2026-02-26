using Halda.Core.Models.Learning;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IPathsRepository : IBaseRepository<Paths, string>
    {
        Task<List<Paths>> GetByPathsIdAsync(string careerPathId);
    }
}
