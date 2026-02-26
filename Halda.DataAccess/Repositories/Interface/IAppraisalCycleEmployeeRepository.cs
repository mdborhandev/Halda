using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface.PerformanceInterface
{
    public interface IAppraisalCycleEmployeeRepository : IRepository<AppraisalCycleEmployee, string>
    {
        Task<List<AppraisalEmployeeListDTO>> GetEmployeesByCycleAsync(string appraisalCycleId, string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null, string statusFilter = null);
        Task<int> GetEmployeesByCycleTotalCountAsync(string appraisalCycleId, string searchTerm, string companyId, CancellationToken token, Dictionary<string, FilterDTO.FilterField> filters = null, string statusFilter = null);

        Task<List<AppraisalCyclesDto>> GetAppraisalCyclesByEmployeeIdAsync(
                string employeeId, string companyId, CancellationToken token, int page = 1, int size = 4, int? status = null, string searchquery = null);

        Task<int> GetTotalRecordCountByEmployeeIdAsync(
            string employeeId, string companyId, CancellationToken token, int? status = null, string searchquery = null);



    }
}
