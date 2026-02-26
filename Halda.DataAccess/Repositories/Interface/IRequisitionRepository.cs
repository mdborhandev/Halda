using Halda.Core.DTO.Budgeting;
using Halda.Core.DTO.Requisitions;
using Halda.Core.Enums;

using Halda.Core.Models.Budgeting;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IRequisitionRepository : IBaseRepository<Requisition, string>
    {
        Task<IEnumerable<object>> GetNewRequisitionDataAsync(string? companyId, CancellationToken token);
        Task<IEnumerable<object>> GetRequisitionApprovalDataAsync(string? companyId, CancellationToken token);
        Task UpdateApprovalStatusAsync(string id, Status status, string companyId, string userId);
        Task<IEnumerable<RequisitionQuestionTemplate>> GetQuestionTemplatesAsync(string? companyId);
        Task<RequisitionQuestionTemplate> GetQuestionTemplateByIdAsync(string id, string? companyId);
        Task SaveQuestionTemplateAsync(string? companyId, QuestionTemplateDTO templateDto);
        Task UpdateQuestionTemplateAsync(string? companyId, QuestionTemplateDTO templateDto);
        Task DeleteQuestionTemplateAsync(string? companyId, string templateId);
        Task UpdateQuestionTemplateActiveStatusAsync(string id, bool isActive, string? companyId);
        Task<IEnumerable<RequisitionTemplateQuestion>> GetActiveQuestionsAsync(string? companyId);
        Task SaveHiringBudgetAsync(HiringBudget hiringBudget);
        Task SaveRequisitionQuestionAsync(RequisitionQuestion requisitionQuestion);
        Task<RequisitionTemplateQuestion> GetAssociatedQuestionByIdAsync(string id, string? companyId);
        Task<Requisition> GetRequisitionDetailsByIdAsync(string id, string? companyId);
        Task<List<DepartmentViewModel>> GetDepartmentNamesAsync(string companyId);
        Task<ForecastingViewModel> GetForecastDataAsync(string? companyId, string forecastId);
        Task<IEnumerable<MinMaxSalaryViewModel>> GetMinMaxSalaryByDesignationAsync(string companyId, string designation, CancellationToken token);
        Task<List<DesignationViewModel>> GetDesignationIdsAsync(string companyId);
        Task<Requisition?> GetLatestRequisitionByDesignation(string designationId, string companyId, CancellationToken token);
        Task<HiringBudget> GetHiringBudgetByRequisitionIdAsync(string requisitionId, string companyId);
        Task UpdateHiringBudgetAsync(HiringBudget hiringBudget);
        Task RemoveQuestionsByRequisitionIdAsync(string requisitionId, string companyId);
        void Update(Requisition requisition);
        Task<DateTime?> GetStartDateByIdAsync(string id, string? companyId, CancellationToken token);
        Task<List<RequisitionQuestion>> GetQuestionsByRequisitionIdAsync(string requisitionId, string companyId);
        Task UpdateRequisitionQuestionAsync(RequisitionQuestion requisitionQuestion);
        Task<Requisition?> GetTheFirstRequisitionWithTheSameRequisitionCodeAndCompanyIdAsync(string requisitionCode, string companyId);
    }
}
