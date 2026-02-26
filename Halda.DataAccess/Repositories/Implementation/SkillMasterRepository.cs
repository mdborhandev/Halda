using Halda.Core.DTO;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SkillMasterRepository : BaseRepository<SkillMaster, string>, ISkillMasterRepository
    {


        public SkillMasterRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<List<SkillMaster>> GetSkillMasterListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {


            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.SkillMasters.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm));
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            //Paginate the results
            var skillMasters = await query
                .OrderBy(x => x.Name) // Adjust the ordering as needed
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return skillMasters;
        }

        public async Task<int> GetTotalSkillMasterCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.SkillMasters.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm));
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            return await query.CountAsync(token);
        }

        public async Task<List<SelectListdto>> GetAllSkillMasterAsync(
    string searchTerm,
    string companyId,
    string selectedValue,
    CancellationToken token)
        {
            var query = _dbContext.SkillMasters.AsQueryable();

            query = query.Where(x => x.CompanyId == companyId);

            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(s => s.Name.ToLower().Contains(lowerCaseSearchTerm));
            }

            query = query.OrderBy(s => s.Name);

            var result = await query
                .Select(s => new SelectListdto
                {
                    Id = s.Id,
                    Text = s.Name
                })
                .ToListAsync(token);

            return result;
        }
  

    public async Task<string> GetOrCreateSkillIdAsync(string skillName, string companyId, CancellationToken token)
        {
            // Validate and normalize the Skill name for case-insensitive comparison
            if (string.IsNullOrWhiteSpace(skillName))
            {
                throw new ArgumentException("Skill name cannot be null or empty.", nameof(skillName));
            }
            skillName = skillName.Trim().ToLowerInvariant();

            // Check if the Skill already exists for the given company
            var existingSkill = await _dbContext.SkillMasters
                .Where(s => s.Name.ToLower() == skillName && s.CompanyId == companyId && !s.IsDelete)
                .FirstOrDefaultAsync(token);

            if (existingSkill != null)
            {
                return existingSkill.Id; // Return existing Skill ID
            }

            // If the Skill does not exist, create a new one
            var newSkill = new SkillMaster
            {
                Id = Guid.NewGuid().ToString(),
                Name = skillName, // Store as normalized or as provided, depending on needs
                CompanyId = companyId,
                IsDelete = false
                // Add other properties if needed
            };

            _dbContext.SkillMasters.Add(newSkill);
            await _dbContext.SaveChangesAsync(token);

            return newSkill.Id; // Return the newly created Skill ID
        }

    } 
}
