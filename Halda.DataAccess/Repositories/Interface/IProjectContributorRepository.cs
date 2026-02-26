using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Halda.Core.Models.Performance.ProjectAppraisal;

namespace Halda.DataAccess.Repositories.Interface
{ 
    public interface IProjectContributorRepository : IRepository<ProjectContributor, string>
    {
        Task<List<ProjectAppraisalDto>> GetProjectsByAppraisalCycleAndContributorAsync(
             string appraisalCycleId,
             string contributorId,
             string companyId,
             CancellationToken token);

    }
}
