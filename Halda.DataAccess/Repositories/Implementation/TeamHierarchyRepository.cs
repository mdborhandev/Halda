using Halda.Core.Models.Hierarchy;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class TeamHierarchyRepository : BaseRepository<TeamHierarchy, string>, ITeamHierarchyRepository
    {
        public TeamHierarchyRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task DeleteByTeamAndProjectAsync(string teamName, string projectName, CancellationToken cancellationToken)
        {
            // Fetch all existing hierarchy entries for this team and project
            var entries = _dbContext.Set<TeamHierarchy>()
                .Where(t => t.team_name == teamName && t.project_name == projectName);

            // Remove in bulk
            _dbContext.Set<TeamHierarchy>().RemoveRange(entries);

            // Persist the deletion
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
