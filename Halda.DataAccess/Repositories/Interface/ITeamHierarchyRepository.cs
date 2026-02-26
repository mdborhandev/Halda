using Halda.Core.Models.Hierarchy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ITeamHierarchyRepository : IBaseRepository<TeamHierarchy, string>
    {
        Task DeleteByTeamAndProjectAsync(string teamName, string projectName, CancellationToken cancellationToken);
    }
}
