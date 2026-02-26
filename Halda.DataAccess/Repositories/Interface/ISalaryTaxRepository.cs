using Halda.Core.Models;
using Halda.Core.Models.Process;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISalaryTaxRepository
    {
        Task<bool> SaveSalaryTaxConfigurationAsync(List<SalaryTaxConfiguration> configurations, CancellationToken cancellationToken = default);

        Task<bool> UpdateSalaryTaxConfigurationAsync(string companyId, List<SalaryTaxConfiguration> configurations, CancellationToken cancellationToken = default);

        Task<List<SalaryTaxConfiguration>> GetSalaryTaxConfigurationsAsync(string companyId, CancellationToken cancellationToken = default);

        Task<bool> HasExistingConfigurationAsync(string companyId, CancellationToken cancellationToken = default);
        Task<List<VariableData>> GetGenderTypesAsync(string companyId, CancellationToken cancellationToken = default);

        Task<bool> ProcessSalaryTaxAsync(string companyId, List<string> employeeIds, string userId, CancellationToken cancellationToken = default);
        Task<List<EmployeeSalaryTaxDto>> GetEmployeeSalaryTaxDataAsync(
    string companyId,
    string filterType,
    int? month,
    string quarter,
    int? year,
    CancellationToken cancellationToken);

        Task<bool> DeleteEmployeeSalaryTaxAsync(string companyId, string id, CancellationToken cancellationToken);


    }
}