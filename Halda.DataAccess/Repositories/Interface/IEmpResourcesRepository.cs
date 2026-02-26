using Halda.Core.Models.Learning;
using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpResourcesRepository : IBaseRepository<EmpResource, string>
    {
        Task<List<EmpResource>> GetEmployeeResourcesAsync(string employeeId, string designationId, string companyId, string userId, CancellationToken token);
        Task AddOrUpdateRangeAsync(List<EmpResourceDto> models, string companyId, string userId, CancellationToken token);
        Task<List<EmployeeResourceViewModel>> ReassignEmployeeResourcesAsync(string employeeId, string newDesignationId, string companyId, string userId, CancellationToken token);
    }
}
