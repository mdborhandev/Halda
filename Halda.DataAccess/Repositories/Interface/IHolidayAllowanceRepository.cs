using Halda.Core.DTO;
using Halda.Core.Models;
using Halda.Core.Models.Process;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IHolidayAllowanceRepository
    {
        Task<List<VariableData>> GetEmployeeTypesAsync(string companyId);
        Task<bool> SaveHolidayAllowanceConfigAsync(List<HolidayAllowanceSetup> configurations);
        Task<List<HolidayAllowanceSetup>> GetExistingConfigurationsAsync(string companyId);
        Task DeleteExistingConfigurationsAsync(string companyId);
        Task<List<HolidayAllowanceSetup>> GetHolidayAllowanceConfigAsync(string companyId);
        Task<bool> ProcessHolidayAllowanceAsync(List<string> employeeIds, string companyId, string userId, bool withSalary, string period, List<HolidayTypeConfigDto> configurations);
        //Task<bool> ProcessHolidayAllowanceWithSpAsync(List<string> employeeIds, string companyId, string userId);
        Task<(bool success, string message)> ProcessHolidayAllowanceWithSpAsync(List<string> employeeIds, string companyId, string userId);
        Task<decimal> GetEmployeeGrossSalaryAsync(string employeeId);
        Task<decimal> GetEmployeeBasicSalaryAsync(string employeeId);
        Task<List<HolidayAllowanceSetup>> GetHolidayAllowanceConfigByEmployeeTypeAsync(string employeeTypeId, string companyId);
        Task<List<EmployeeHolidayAllowanceDto>> GetEmployeeHolidayAllowancesAsync(string companyId, HolidayAllowanceFilterDto filter = null);
        Task<bool> SoftDeleteEmployeeHolidayAllowanceAsync(string id, string companyId);
    }
}