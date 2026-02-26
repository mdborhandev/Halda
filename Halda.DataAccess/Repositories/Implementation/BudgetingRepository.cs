using Halda.Core.DTO;
using Halda.Core.DTO.Budgeting;
using Halda.Core.Models.Budgeting;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
namespace Halda.DataAccess.Repositories.Implementation
{
    public class BudgetingRepository : BaseRepository<Budget, string>, IBudgetingRepository
    {
        private readonly HaldaDbContext _dbContext;
        public BudgetingRepository(HaldaDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<DepartmentSalaryCostViewModel>> GetDepartmentWiseSalaryCostAsync(CancellationToken token)
        {
            var data = await _dbContext.Database.SqlQuery<DepartmentSalaryCostViewModel>(
                $"""
                SELECT * FROM get_department_wise_salary_cost()
                """
            ).ToListAsync(token);
            return data;
        }
        public async Task<IEnumerable<DesignationSalaryCostViewModel>> GetDesignationWiseSalaryCostAsync(CancellationToken token)
        {
            var data = await _dbContext.Database.SqlQuery<DesignationSalaryCostViewModel>(
                $"""
                SELECT * FROM get_designation_wise_salary_cost()
                """
            ).ToListAsync(token);
            return data;
        }
        public async Task<IEnumerable<SalaryCostViewModel>> GetSalaryCostDataAsync(CancellationToken token)
        {
            return await _dbContext.Database.SqlQuery<SalaryCostViewModel>(
                $"""
                SELECT * FROM get_department_and_designation_wise_salary_cost()
                """
            ).ToListAsync(token);
        }
        public async Task<IEnumerable<Budget>> GetBudgetDataFromTableAsync(CancellationToken token)
        {
            return await _dbContext.Set<Budget>()
                .Include(b => b.Department)
                    .ThenInclude(d => d.Company)
                .Include(b => b.Designation)
                .OrderBy(b => b.Department.CompanyId)
                .ThenBy(b => b.DeptId)
                .ThenBy(b => b.DesgId)
                .ToListAsync(token);
        }
        public async Task AddBudgetRangeAsync(List<Budget> budgets, CancellationToken token)
        {
            await _dbContext.Set<Budget>().AddRangeAsync(budgets, token);
        }
        public async Task<Budget?> GetLatestBudgetByDesignation(string designationId, string companyId, CancellationToken token)
        {
            return await _dbContext.Budgets
                .Where(b => b.DesgId == designationId && b.CompanyId == companyId
                       // && (!b.IsDelete.HasValue || b.IsDelete.Value == false)
                       )
                .OrderByDescending(b => b.DateAdded)
                .FirstOrDefaultAsync(token);
        }
        public async Task<List<SelectListdto>> GetAllDesignation(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.Designations.AsQueryable()
                .Where(x => x.CompanyId == companyId);
            // Check if searchTerm is null or empty, if so load the first 10 departments

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.DesigName
            }).ToListAsync(token);

            return result;
        }
    }
}