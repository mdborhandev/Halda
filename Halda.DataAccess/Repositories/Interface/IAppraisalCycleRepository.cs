using Halda.Core.DTO;
using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface.PerformanceInterface
{
    public interface IAppraisalCycleRepository : IRepository<AppraisalCycle, string>
    {
        Task<List<SelectListdto>> GetAllAppraisalCycle(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
        Task UpdateAppraisalCycleStatusAsync(string companyId, CancellationToken token);
        Task<List<AppraisalCyclesDto>> GetAppraisalCycleListAsync(
                   string searchTerm,
                   string companyId,
                   CancellationToken token,
                   int page = 1,
                   int size = 4,
                   int? status = 2); // Default to Active;

        Task<int> GetTotalRecordCountAsync(
                    string searchTerm,
                    string companyId,
                    CancellationToken token,
                    int? status = null); // Changed default to null
        Task<AppraisalCycleDto?> GetAppraisalCycleByIdAsync(string id, string companyId, CancellationToken token);
        Task<bool> IsCycleCodeExistsForOtherCycleAsync(string cycleCode, string companyId, string excludedCycleId = null, CancellationToken cancellationToken = default);
        Task<List<EmployeeReportingBossDto>> GetReportingBossesAsync(List<string> employeeIds);

        Task<List<SelectListdto>> GetEmployeesByAppraisalCycleAsync(
            string appraisalCycleId,
            string companyId,
            string searchTerm,
            CancellationToken token);
    }
}
