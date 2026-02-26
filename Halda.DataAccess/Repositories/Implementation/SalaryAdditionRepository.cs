using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryAdditionRepository : BaseRepository<Designation, string>, ISalaryAdditionRepository

    {
        public SalaryAdditionRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<SelectListdto>> GetAllEmployee(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {

            var query = _dbContext.Employees.AsQueryable();
            query = query.Where(x => x.IsActive && x.CompanyId == companyId);
            // Check if searchTerm is null or empty, if so load the first 10 departments
            //if (!string.IsNullOrEmpty(searchTerm)) 
            if (string.IsNullOrEmpty(searchTerm))
            {
                // Convert the result of GetAll() to IQueryable
                query = query.Take(20);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.FirstName.ToLower().Contains(lowerCaseSearchTerm) ||
                                 d.LastName.ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = (string.Equals(d.LastName, "=N/A=") || string.Equals(d.LastName, "N/A") || string.Equals(d.LastName, string.Empty)) ? d.FirstName ?? string.Empty : (d.FirstName + " " + d.LastName).Trim(),
            }).ToListAsync(token);

            return result;
        }

        public async Task<DateTime?> GetJoiningDateAsync(string id, string companyId)
        {
            // Ensure the query is only filtered for the relevant company and ID
            var query = _dbContext.Employees
                                  .Where(x => x.CompanyId == companyId && (id == null || x.Id == id));

            // Retrieve the JoiningDate asynchronously
            var joiningDate = await query.Select(d => d.JoiningDate).FirstOrDefaultAsync();

            // Return the JoiningDate (it will be null if no matching record is found)
            return joiningDate;
        }

    }

}
