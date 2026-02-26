using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISalaryComponentRepository : IRepository<SalaryComponent, string>
    {
        string[] GetUsedColumnNames(ComponentType componentType, string companyId);
        Task<List<GetComponentDto>> GetActiveSalaryComponentsByCompanyAsync(string companyId, string? componentType = null);
        Task<List<ShowEmployeeSalaryComponentsDto>> GetEmployeeSalaryComponentsAsync(
        string companyId,
        string searchTerm = "",
        Dictionary<string, FilterDTO.FilterField> filters = null,
        int page = 1,
        int size = 10,
        DateTime? startDate = null,
    DateTime? endDate = null);

        Task<int> GetSalaryComponentsCountAsync(
            string companyId,
            string searchTerm = "",
            Dictionary<string, FilterDTO.FilterField> filters = null,
            DateTime? startDate = null,
    DateTime? endDate = null);
        Task<ShowEmployeeSalaryComponentsDto> GetEmployeeSalaryComponentByIdAsync(string id, string companyId);
        Task AddEmployeeSalaryComponentAsync(EmployeeSalaryComponent employeeSalaryComponent);
        Task UpdateEmployeeSalaryComponent(EmployeeSalaryComponent updatedComponent);
        Task DeleteEmployeeSalaryComponent(ShowEmployeeSalaryComponentsDto dto);
        Task<List<SalaryComponent>> GetActiveComponents(string companyId);
        Task<SalaryComponent> GetFirstOrDefaultAsync(
       Expression<Func<SalaryComponent, bool>> predicate,
       CancellationToken token);
        Task<double> GetEmployeeSalaryComponentAmount(string employeeId, string componentId, int month, int year);
        Task<bool> IsDuplicateEmployeeSalaryComponentAsync(string employeeId, string salaryComponentId, DateTime inputDate, string companyId, string? excludeId = null);
    }
}

