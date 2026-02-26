using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpAllowanceRepository : IRepository<EmpAllowance, string>
    {
        Task<bool> CheckIfEmployeeHasAnyAllowance(string employeeId, string comid, CancellationToken token);
        Task DeletePreviousAndSetNewTemplate(string employeeId, string templateName, string comid, string userid, CancellationToken token);

        Task<List<AllowancetemplateDTO>> GetAllowancelistAsync(string employeeId, string templateName, string comid, string userid, CancellationToken token);
        Task<List<EmployeeAllowanceDTO>> GetActiveAllowancesAsync(string employeeId, string comid, CancellationToken token);
    }
}
