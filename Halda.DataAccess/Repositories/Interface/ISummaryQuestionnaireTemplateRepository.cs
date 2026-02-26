using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISummaryQuestionnaireTemplateRepository : IBaseRepository<SummaryQuestionnaireTemplate, string>
    {
        Task<List<SummaryViewModel>> GetSummaryTemplatesAsync(string appraisalCycleId, CancellationToken token);
        Task<List<AppraisalCycleSummaryTemplateViewModel>> GetSummaryTemplatesByAppraisalCycleAsync(string searchTerm, string companyId, CancellationToken token, int page, int size);
        Task<int> GetTotalSummaryRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<IEnumerable<SummaryQuestionnaireTemplate>> GetSummaryTemplatesByAppraisalCycleIdAsync(string appraisalCycleId, CancellationToken token);
        Task<IReadOnlyList<TemplateQuestionDto>> GetEmployeeTemplateQuestionsAsync(
    string appraisalCycleId, string companyId, CancellationToken token);

        Task<IReadOnlyList<TemplateQuestionDto>> GetViewerTemplateQuestionsAsync(
    string appraisalCycleId, string companyId, CancellationToken token);


        Task<(IReadOnlyList<EmployeeSummaryDto> Summaries,
                   EmployeeOverallFeedbackDto? OverallFeedback)>
    GetEmployeeSummaryAndOverallAsync(
        string appraisalCycleId,
        string employeeId,
        string companyId,
        CancellationToken token);
    }
}

