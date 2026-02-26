using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpChecklistRepository : IRepository<EmployeeChecklist, string>
    {
        Task<EmployeeChecklistGroupedViewModel> GetEmployeeChecklistAsync(
      string employeeId,
      string comid,
      string userid,
      CancellationToken token);

        Task<EmployeeChecklistGroupedViewModel> ReassignEmployeeChecklistAsync(
             string employeeId,
             string newDesignationId,
             string comid,
             string userid,
             CancellationToken token);
    }
}
