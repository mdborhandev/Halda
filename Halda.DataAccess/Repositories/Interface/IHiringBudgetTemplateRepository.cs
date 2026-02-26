using Halda.Core.Models.Budgeting;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IHiringBudgetTemplateRepository : IBaseRepository<HiringBudgetTemplate, string>
    {
        Task<IEnumerable<HiringBudgetTemplate>> GetAllAsync(string? companyId);
        Task<HiringBudgetTemplate> GetByIdAsync(string id, string? companyId);
        Task<IEnumerable<HiringBudgetTemplate>> GetByDesignationAsync(string designation);
        Task AddAsync(HiringBudgetTemplate template);
        void Update(HiringBudgetTemplate template);
        void Remove(HiringBudgetTemplate template);
        Task<decimal> GetTotalBudgetAsync();
        Task<bool> ExistsAsync(string id);
        Task<IEnumerable<HiringBudgetTemplate>> GetActiveTemplatesAsync();
        Task<List<Core.DTO.Requisitions.DesignationViewModel>> GetDesignationsAsync(string companyId);
    }
}