using Halda.Core.Models.Hierarchy;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ProjectHierarchyRepository : BaseRepository<ProjectHierarchy, string>, IProjectHierarchyRepository
    {
        public ProjectHierarchyRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task DeleteByProjectNameAsync(string projectName, string companyId, CancellationToken cancellationToken)
        {
            var items = await _dbContext.Set<ProjectHierarchy>()
                .Where(p => p.projectname == projectName && p.CompanyId == companyId)
                .ToListAsync(cancellationToken);
            _dbContext.Set<ProjectHierarchy>().RemoveRange(items);
        }
    }
}
