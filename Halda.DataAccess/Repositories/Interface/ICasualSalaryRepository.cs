using Halda.Core.DTO.Process;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Process;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICasualSalaryRepository : IBaseRepository<CasualSalarySetting, string>
    {
        Task AddAsync(CasualSalarySetting model, CancellationToken cancellationToken = default);
        Task EditAsync(CasualSalarySetting model, CancellationToken cancellationToken = default);
        Task SoftDeleteAsync(CasualSalarySetting model, CancellationToken cancellationToken = default);
        Task<IQueryable<CasualSalarySetting>> GetByConditionAsync(
            Expression<Func<CasualSalarySetting, bool>> predicate,
            CancellationToken cancellationToken = default);
        Task<IQueryable<SalaryComponent>> GetSalaryComponentsByTypeAndCompany(
            string companyId, int componentType, CancellationToken cancellationToken = default);
        Task<IQueryable<SalaryComponent>> GetSalaryComponentsByCompany(
            string companyId, CancellationToken cancellationToken = default);
        Task ProcessCasualSalaryAsync(
            string companyId,
            DateTime fromDate,
            DateTime toDate,
            string includedColumns,
            string salaryType,
            List<string> employeeIds,
            CancellationToken cancellationToken = default);
        //IQueryable<CasualSalaryViewDTO> GetCasualSalaryData(string companyId);
        Task<CasualSalaryViewDTO> GetCasualSalaryById(string id, string companyId);
        Task<List<CasualSalaryViewDTO>> GetCasualSalaryData(string companyId);
        Task<object> GetCasualSalarySheet(string companyId, int? month, int? year, string quarter, string filterType = "monthly");

    }
}