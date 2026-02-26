using Halda.Core.Models.Attendance;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Setting_Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IOvertimeSettingsRepository: IRepository<OvertimeSettings, string>
    {
        Task<OvertimeSettings?> GetOvertimeSettingsAsync(string companyId);
        Task<EmpOvertime> GetEmpOvertimeByEmployeeIdAsync(string employeeId);
        Task<List<EmpOvertime>> GetEmpOvertimeListAsync(string companyId);
        Task<EmpOvertime> CreateEmpOvertimeAsync(EmpOvertime empOvertime);
        Task<EmpOvertime> UpdateEmpOvertimeAsync(EmpOvertime empOvertime);
       

    }
}
