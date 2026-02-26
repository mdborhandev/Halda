using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class GradeRepository : BaseRepository<Grade, string>, IGradeRepostiory
    {
        public GradeRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<List<Grade>> GetGradeListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Grades.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.GradeName.ToLower().Contains(searchTerm) ||
                    x.LocalName.ToLower().Contains(searchTerm) ||
                    x.SalaryRange.ToLower().Contains(searchTerm) ||  // Handle SalaryRange as a string
                    x.MinimumGS.ToString().Contains(searchTerm) ||   // Convert MinimumGS to string for search
                    x.TotalManpower.ToString().Contains(searchTerm)   // Convert TotalManpower to string for search
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Paginate the results
            var grades = await query
                 .OrderBy(x => x.Order)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return grades;
        }
        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Grades.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.GradeName.ToLower().Contains(searchTerm) ||
                    x.LocalName.ToLower().Contains(searchTerm) ||
                    x.SalaryRange.ToLower().Contains(searchTerm) ||  // Handle SalaryRange as a string
                    x.MinimumGS.ToString().Contains(searchTerm) ||   // Convert MinimumGS to string for search
                    x.TotalManpower.ToString().Contains(searchTerm)   // Convert TotalManpower to string for search
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            return await query.CountAsync(token);
        }


        public async Task<List<SelectListdto>> GetAllGrade(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {

            var query = _dbContext.Grades.AsQueryable();

            query = query.Where(x => x.CompanyId == companyId);

            // Check if searchTerm is null or empty, if so load the first 10 departments
            if (string.IsNullOrEmpty(searchTerm))
            {
                // Convert the result of GetAll() to IQueryable
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.GradeName.ToLower().Contains(lowerCaseSearchTerm) ||
                                 d.LocalName.ToLower().Contains(lowerCaseSearchTerm));
            }
            query = query.OrderBy(d => d.Order);
            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.GradeName
            }).ToListAsync(token);

            return result;
        }


        public async Task<string> GetOrCreateGradeIdAsync(string gradeName, string companyId, CancellationToken token)
        {
            // Check if the grade already exists for the given company using case-insensitive comparison
            var existingGrade = await _dbContext.Grades
                .Where(g => EF.Functions.Like(g.GradeName, gradeName) && g.CompanyId == companyId)
                .FirstOrDefaultAsync(token); // Pass token to support cancellation

            if (existingGrade != null)
            {
                return existingGrade.Id; // Return existing grade ID
            }

            // If the grade does not exist, create a new one
            var newGrade = new Grade
            {
                GradeName = gradeName,
                CompanyId = companyId,
                // You can add other properties as needed (e.g. Level, Description)
            };

            _dbContext.Grades.Add(newGrade);
            await _dbContext.SaveChangesAsync(token); // Pass token to support cancellation

            return newGrade.Id; // Return the newly created grade ID
        }

    }
}
