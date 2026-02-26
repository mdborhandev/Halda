using Halda.Core.DTO;
using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IPmsQuestionnaireTemplateRepository : IRepository<PmsQuestionnaireTemplate, string>
    {
        Task<List<PmsQuestionnaireTemplateListDto>> GetAllTemplatesAsync(
             string searchQuery,
             string companyId,
             int page,
             int size,
             CancellationToken token);

        Task<int> GetTotalTemplateCountAsync(
            string searchQuery,
            string companyId,
            CancellationToken token);

        Task<PmsQuestionnaireTemplateDetailDto?> GetTemplateByIdAsync(
            string templateId,
            string companyId,
            CancellationToken token);

        Task<string> SaveTemplateAsync(
            SavePmsQuestionnaireTemplateDto dto,
            string companyId,
            string userId,
            CancellationToken token);
        Task<bool> IsCycleAssignedToAnotherTemplateAsync(
            string appraisalCycleId,
            string currentTemplateId,
            string companyId,
            CancellationToken token);

        Task DeleteTemplateAsync(
            string templateId,
            string companyId,
            CancellationToken token);

        Task<List<PmsQuestionnaireTemplateAssignmentListDto>> GetAllAssignmentsAsync(
            string companyId,
            string templateId,
            string searchTerm,
            int page,
            int size,
            CancellationToken token);

        Task<int> GetTotalAssignmentCountAsync(
            string companyId,
            string templateId,
            string searchTerm,
            CancellationToken token);

        Task<string> AssignTemplateAsync(
            SavePmsQuestionnaireTemplateAssignmentDto dto,
            string companyId,
            string userId,
            CancellationToken token);

        Task DeleteAssignmentAsync(
            string assignmentId,
            string companyId,
            CancellationToken token);

        Task<bool> IsTemplateCodeExistsAsync(
            string code,
            string companyId,
            string? excludedTemplateId,
            CancellationToken token);

        Task<bool> IsTemplateNameExistsAsync(
            string name,
            string companyId,
            string? excludedTemplateId,
            CancellationToken token);

        Task<bool> HasDefaultTemplateAsync(
            string companyId,
            string? excludedTemplateId,
            CancellationToken token);

        Task<bool> IsDuplicateAssignmentAsync(
            string templateId,
            string appraisalCycleId,
            string companyId,
            CancellationToken token);

        Task<bool> HasActiveAssignmentsAsync(
            string templateId,
            CancellationToken token);

        Task<List<SelectListdto>> GetAllQuestionnaireTemplatesAsync(
            string searchTerm,
            string companyId,
            string selectedValue,
            CancellationToken token);
        Task<IReadOnlyList<TemplateQuestionDto>> GetEmployeeTemplateQuestionsAsync(
            string appraisalCycleId,
            string companyId,
            CancellationToken token);
        Task<IReadOnlyList<TemplateQuestionDto>> GetViewerTemplateQuestionsAsync(
    string appraisalCycleId,
    string companyId,
    CancellationToken token);
    }
}

