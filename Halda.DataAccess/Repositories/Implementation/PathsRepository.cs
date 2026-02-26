using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class PathsRepository : BaseRepository<Paths, string>, IPathsRepository
    {
        public PathsRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Paths>> GetByPathsIdAsync(string careerPathId)
        {
            return await _dbContext.Paths
                                 .Where(p => p.CareerPathId == careerPathId)
                                 .ToListAsync();
        }

    }
}
