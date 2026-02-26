using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using static Halda.Core.DTO.Payroll.SalaryImportDTO;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpSalRepository : IRepository<Emp_Sal, string>
    {

        Task SaveEmployeeSalaryAsync(string employeeId, string templateId, double baseValue, List<ComponentValue> components, double final, string companyId);
        //Task<Emp_Sal> GetActiveSalaryWithTemplate(string employeeId, string companyId);
        Task<(Emp_Sal? EmpSal, List<SalaryTemplate>? Templates)> GetActiveSalaryWithTemplate(string employeeId, string companyId);

        Task<IEnumerable<EmployeeSalListDTO>> GetEmployeeListWithSalaryAsync(int month,
                int year, string searchQuery, string companyId, CancellationToken token, int page, int size, Dictionary<string, FilterDTO.FilterField> filters = null);

        Task<IEnumerable<EmployeeSalListDTO>> GetAllEmployeesWithZeroSalaryAsync(
    string searchQuery,
    string companyId,
    CancellationToken token,
    int page,
    int size, Dictionary<string, FilterDTO.FilterField> filters = null);

        Task<int> GetTotalRecordCountAsync(
            string searchQuery,
            string companyId,
            CancellationToken token,
            int month,
            int year,
            Dictionary<string, FilterDTO.FilterField> filters = null);

        Task<Emp_Sal?> GetCurrentSalaryRecord(string employeeId, string companyId);

        Task<List<EmployeeSalaryResult>> ProcessEmployeeSalaryBatchAsync(
       List<EmployeeSalaryData> employees,
       string companyId,
       string templateId,
       DateOnly effectiveDate,
       CancellationToken token = default);

        Task<SalaryImportResult> ProcessSalaryImportAsync(
    List<SalaryImportEmployee> employees,
    string companyId,
    string userId,
    DateOnly effectiveDate,
    bool updateExisting,
    CancellationToken token);
    }

}
