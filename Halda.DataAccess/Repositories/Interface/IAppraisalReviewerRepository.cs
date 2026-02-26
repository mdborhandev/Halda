using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface.PerformanceInterface
{
    public interface IAppraisalReviewerRepository : IRepository<AppraisalReviewer, string>
    {
        Task<List<SubmittedAppraisalDto>> GetSubmittedEmployeeAppraisalsAsync(
                    string reviewerEmployeeId,
                    string companyId,
                    string searchTerm,
                    int filter,                     // 0 = Submitted, 1 = Pending, 2 = Finalized
                    CancellationToken token,
                    int page = 1,
                    int size = 8);
        Task<int> GetSubmittedAppraisalsCountAsync(
            string reviewerEmployeeId,
            string companyId,
            string searchTerm,
            int filter,
            CancellationToken token);


        Task<EmployeeAppraisalDto> GetEmployeeAppraisalByCycleAsync(
           string reviewerEmployeeId,
           string appraisalCycleId,
           string employeeId,
           string companyId,
           CancellationToken token);

        Task<EmployeeAppraisalSummaryDto> GetEmployeeAppraisalSummaryAsync(
            string appraisalCycleId,
            string employeeId,
            string companyId,
            CancellationToken token);


        Task<EmployeeOwnAppraisalDto> GetEmployeeOwnAppraisalByCycleAsync(
    string appraisalCycleId,
    string employeeId,
    string companyId,
    CancellationToken token);

        Task<EmployeeOwnAppraisalDto> LoadSummaryAndFeedbackForAllAsync(
                    string appraisalCycleId,
                    string employeeId,
                    string companyId,
                    CancellationToken token);
    }
}
