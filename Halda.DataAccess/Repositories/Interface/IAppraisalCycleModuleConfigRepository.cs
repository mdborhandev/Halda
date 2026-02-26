using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface.PerformanceInterface
{
    public interface IAppraisalCycleModuleConfigRepository : IRepository<AppraisalCycleModuleConfig, string>
    {
        Task<List<AppraisalCycleModuleDto>> GetModuleConfigsByAppraisalCycleIdAsync(
            string appraisalCycleId,
            string companyId,
            CancellationToken token);
    }
}
