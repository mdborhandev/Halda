using Halda.Core.DTO;
using Halda.Core.DTO.Budgeting;
using Halda.Core.Models.Budgeting;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IBudgetingRepository : IBaseRepository<Budget, string>
    {
        Task<IEnumerable<DepartmentSalaryCostViewModel>> GetDepartmentWiseSalaryCostAsync(CancellationToken token);
        Task<IEnumerable<DesignationSalaryCostViewModel>> GetDesignationWiseSalaryCostAsync(CancellationToken token);
        Task<IEnumerable<SalaryCostViewModel>> GetSalaryCostDataAsync(CancellationToken token);
        Task AddBudgetRangeAsync(List<Budget> budgets, CancellationToken token);
        Task<IEnumerable<Budget>> GetBudgetDataFromTableAsync(CancellationToken token);
        Task<Budget?> GetLatestBudgetByDesignation(string designationId, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllDesignation(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
    }
}
