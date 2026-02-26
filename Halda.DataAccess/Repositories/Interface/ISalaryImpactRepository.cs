using Halda.Core.Models.Learning;
using Halda.Core.Models.Performance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Halda.DataAccess.Repositories.Implementation.SalaryImpactRepository;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISalaryImpactRepository : IBaseRepository<SalaryImpact, string>
    {
        Task<List<EmployeeSalaryImpactDto>> GetEmployeesByCycleAsync(
                    string cycleId,
                    string companyId,
                    string statusFilter,
                    string searchTerm,
                    CancellationToken token,
                    int page = 1,
                    int size = 10);
        Task<int> GetTotalEmployeeCountByCycleAsync(
            string cycleId,
            string companyId,
            string statusFilter,
            string searchTerm,
            CancellationToken token);

        Task<ProcessResult> ProcessSalaryImpactsAsync(
                string cycleId,
                string companyId,
                List<EmployeeSalaryImpact> employees,
                CancellationToken token);
        Task<WithdrawResult> WithdrawSalaryImpactsAsync(
    string cycleId,
    string companyId,
    List<string> employeeIds,
    CancellationToken token);

    }
}
