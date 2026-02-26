using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface.PerformanceInterface
{
    public interface IGoalEmpRepository : IRepository<GoalEmp, string>
    {
        Task AddOrUpdateRangeAsync(List<GoalEmpDto> models, string companyId, string userId, CancellationToken token);
        Task<List<GoalEmpDto>> GetGoalsByAppraisalCycleAndEmpAsync(
                string appraisalCycleId,
                string empId,
                string companyId,
                CancellationToken token);
    }
}
