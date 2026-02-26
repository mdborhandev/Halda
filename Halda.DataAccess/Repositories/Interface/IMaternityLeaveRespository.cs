using Halda.Core.DTO;
using Halda.Core.DTO.Payroll;
using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Process;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IMaternityLeaveRepository : IBaseRepository<MaternityLeave, string>
    {
        Task<MaternityLeaveSettings> GetSettingsAsync(string companyId);
        Task SaveSettingsAsync(MaternityLeaveSettings settings);
        Task ProcessMaternityLeaveAsync(
                   string companyId,
                   string employeeId,
                   int processType,
                   int salaryPeriod,
                   SalaryType salaryType,
                   int leaveDays,
                   string dateRange,
                   string payment,
                   string paymentType,
                   int maternityProcessType = 1,
                   string eddDate = null);
        Task<List<MaternityLeaveDTO>> GetMaternityLeaveListAsync(
            string companyId,
            string filterType,
            int? month,
            string quarter,
            int? year);
        Task<List<EmpLeaveAvailDto>> GetMaternityLeaveApplicationsAsync(string companyId);
        Task<EmpLeaveAvailDto> GetMaternityLeaveApplicationDetailsAsync(string applicationId, string companyId);

    }
}