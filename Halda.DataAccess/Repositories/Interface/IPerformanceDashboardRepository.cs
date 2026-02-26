using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IPerformanceDashboardRepository : IRepository<AppraisalCycle, string>
    {
        Task<ChartDataResponse> GetAppraisalStatusDistribution(string appraisalCycleId, string companyId, CancellationToken token);
        Task<ChartDataResponse> GetModuleWiseScoreDistribution(string appraisalCycleId, string companyId, string employeeId, CancellationToken token);
        Task<ChartDataResponse> GetEmployeePerformanceComparison(string appraisalCycleId, string companyId, List<string> employeeIds, CancellationToken token);
        Task<ChartDataResponse> GetReviewerWiseScores(string appraisalCycleId, string employeeId, string companyId, CancellationToken token);
        Task<ChartDataResponse> GetPerformanceBoxDistribution(string appraisalCycleId, string companyId, CancellationToken token);
        Task<ChartDataResponse> GetAttendanceMetrics(string appraisalCycleId, string companyId, List<string> employeeIds, CancellationToken token);
        Task<ChartDataResponse> GetKPIAchievementRate(string appraisalCycleId, string companyId, string employeeId, CancellationToken token);
        Task<ChartDataResponse> GetSkillPerformanceRadar(string appraisalCycleId, string employeeId, string companyId, CancellationToken token);
        Task<List<DashboardSummaryCard>> GetDashboardSummaryCards(string appraisalCycleId, string companyId, CancellationToken token);
        Task<ChartDataResponse> GetKRAPerformance(string appraisalCycleId, string companyId, string employeeId, CancellationToken token);
        Task<ChartDataResponse> GetGoalsProgress(string appraisalCycleId, string companyId, string employeeId, CancellationToken token);
        Task<ChartDataResponse> GetCompetencyAnalysis(string appraisalCycleId, string companyId, string employeeId, CancellationToken token);
        Task<ChartDataResponse> GetProjectContributions(string appraisalCycleId, string companyId, string employeeId, CancellationToken token);
        Task<ChartDataResponse> GetProductionMetrics(string appraisalCycleId, string companyId, string employeeId, CancellationToken token);
        Task<ChartDataResponse> GetModuleScoreComparison(string appraisalCycleId, string companyId, CancellationToken token);
    }
}
