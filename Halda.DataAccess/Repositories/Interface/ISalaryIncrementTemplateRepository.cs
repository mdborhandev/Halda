using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISalaryIncrementTemplateRepository : IBaseRepository<SalaryIncrementTemplate, string>
    {
        // Template Methods
        Task<List<SalaryIncrementTemplateListDto>> GetAllIncrementTemplatesAsync(
            string searchQuery,
            string companyId,
            int page,
            int size,
            CancellationToken token);

        Task<int> GetTotalIncrementTemplateCountAsync(
            string searchQuery,
            string companyId,
            CancellationToken token);

        Task<SalaryIncrementTemplateDetailDto?> GetIncrementTemplateByIdAsync(
            string templateId,
            string companyId,
            CancellationToken token);

        Task<string> SaveIncrementTemplateAsync(
            SaveSalaryIncrementTemplateDto dto,
            string companyId,
            string userId,
            CancellationToken token);

        Task DeleteIncrementTemplateAsync(
            string templateId,
            string companyId,
            CancellationToken token);

        // Assignment Methods
        Task<List<SalaryIncrementTemplateAssignmentListDto>> GetAllIncrementAssignmentsAsync(
            string companyId,
            string templateId,
            string searchTerm,
            int page,
            int size,
            CancellationToken token);

        Task<int> GetTotalIncrementAssignmentCountAsync(
            string companyId,
            string templateId,
            string searchTerm,
            CancellationToken token);

        Task<string> AssignIncrementTemplateAsync(
            SaveSalaryIncrementTemplateAssignmentDto dto,
            string companyId,
            string userId,
            CancellationToken token);

        Task DeleteIncrementAssignmentAsync(
            string assignmentId,
            string companyId,
            CancellationToken token);

        // Validation Methods
        Task<bool> IsIncrementTemplateCodeExistsAsync(
            string code,
            string companyId,
            string? excludedTemplateId,
            CancellationToken token);

        Task<bool> IsIncrementTemplateNameExistsAsync(
            string name,
            string companyId,
            string? excludedTemplateId,
            CancellationToken token);

        Task<bool> IsCycleAssignedToAnotherIncrementTemplateAsync(
            string appraisalCycleId,
            string currentTemplateId,
            string companyId,
            CancellationToken token);

        Task<bool> HasDefaultIncrementTemplateAsync(
            string companyId,
            string? excludedTemplateId,
            CancellationToken token);

        Task<bool> IsDuplicateIncrementAssignmentAsync(
            string templateId,
            string appraisalCycleId,
            string companyId,
            CancellationToken token);

        Task<bool> HasActiveIncrementAssignmentsAsync(
            string templateId,
            CancellationToken token);
    }
}

