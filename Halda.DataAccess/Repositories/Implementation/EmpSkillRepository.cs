using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpSkillRepository : BaseRepository<EmpSkill, string>, IEmpSkillRepository
    {
        public EmpSkillRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<SelectListdto>> GetAllSkill(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {

            var query = _dbContext.EmpSkills.AsQueryable();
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
                query = query.Where(d => d.SkillName.ToLower().Contains(lowerCaseSearchTerm) ||
                                 d.ShortName.ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.SkillName
            }).ToListAsync(token);

            return result;
        }
    }
}
