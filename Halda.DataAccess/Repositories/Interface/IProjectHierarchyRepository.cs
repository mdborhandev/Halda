using Halda.Core.Models.Hierarchy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IProjectHierarchyRepository : IBaseRepository<ProjectHierarchy, string>
    {
        Task DeleteByProjectNameAsync(string projectName, string companyId, CancellationToken cancellationToken);
    }
}
