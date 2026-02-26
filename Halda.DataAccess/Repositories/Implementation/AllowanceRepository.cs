using Halda.Core.DTO;
using Halda.Core.Models.Setting_Configuration;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AllowanceRepository : BaseRepository<AllowanceTemplate, string>, IAllowanceRepository
    {
        public AllowanceRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<AllowanceGroupedByType>> GetAllowanceTemplateAsync(string companyId, CancellationToken token)
        {
            var groupedData = await _dbContext.AllowanceTemplates
                .Where(x => x.CompanyId == companyId)
                .Include(x => x.Allowance) // Ensure Allowance is included
                .OrderByDescending(x => x.Id)
                .ToListAsync(token);

            return groupedData
                .GroupBy(t => t.TemplateName)
                .Select(group => new AllowanceGroupedByType
                {
                    TemplateName = group.Key,
                    Allowances = group.Select(template => new AllowanceTemplate
                    {
                        TemplateName = template.TemplateName,
                        Allowance = template.Allowance != null ? new AllowanceVariable
                        {
                            Name = template.Allowance.Name,
                            ShortName = template.Allowance.ShortName
                        } : new AllowanceVariable(), // Handle null case
                        HasAllowance = template.HasAllowance,
                        IsFixed = template.IsFixed,
                        Amount = template.Amount,
                        Formula = template.Formula,
                        Description = template.Description,
                        ActivationDate = template.ActivationDate,
                        DeactivationDate = template.DeactivationDate
                    }).ToList()
                }).ToList();
        }



        public async Task<List<SingleAllowanceTemplateGroup>> GetAllowanceByTemplateNameAsync(string companyId, string templateName, CancellationToken token)
        {
            var allowanceTemplates = await (from allowanceTemplate in _dbContext.AllowanceTemplates
                                            join allowanceVar in _dbContext.allowanceVariables
                                            on allowanceTemplate.AllowanceId equals allowanceVar.Id
                                            where allowanceTemplate.CompanyId == companyId && allowanceTemplate.TemplateName == templateName
                                            select new
                                            {
                                                allowanceTemplate.AllowanceId,
                                                allowanceTemplate.Amount,
                                                allowanceTemplate.Formula,
                                                allowanceTemplate.IsFixed,
                                                allowanceTemplate.IsTemplateActive,
                                                allowanceTemplate.HasAllowance,
                                                allowanceTemplate.Description,
                                                allowanceTemplate.ActivationDate,
                                                allowanceTemplate.DeactivationDate,
                                                allowanceTemplate.Id,
                                                allowanceTemplate.CompanyId,
                                                allowanceTemplate.CreatedByUserId,
                                                allowanceTemplate.UpdateByUserId,
                                                allowanceTemplate.IsDelete,
                                                allowanceTemplate.DateAdded,
                                                allowanceTemplate.DateUpdated,
                                                allowanceVar.Name // Reference for AllowanceName
                                            })
                                            .ToListAsync(token);

            if (allowanceTemplates == null || !allowanceTemplates.Any())
            {
                return new List<SingleAllowanceTemplateGroup>(); // Updated to the new class name
            }

            // Map the results to SingleAllowanceTemplateData
            var groupedData = new List<SingleAllowanceTemplateGroup>  // Updated to the new class name
    {
        new SingleAllowanceTemplateGroup  // Updated to the new class name
        {
            TemplateName = templateName,
            Allowances = allowanceTemplates.Select(at => new SingleAllowanceTemplateData
            {
                AllowanceId = at.AllowanceId,
                Amount = at.Amount.HasValue ? at.Amount.Value : 0,  // Assign 0 if Amount is null
                Formula = at.Formula,
                IsFixed = at.IsFixed,
                IsTemplateActive = at.IsTemplateActive,
                HasAllowance = at.HasAllowance,
                Description = at.Description,
                ActivationDate = at.ActivationDate,
                DeactivationDate = at.DeactivationDate,
                Id = at.Id,
                CompanyId = at.CompanyId,
                UserId = at.CreatedByUserId,
                UpdateByUserId = at.UpdateByUserId,
                IsDelete = at.IsDelete,
                DateAdded = at.DateAdded,
                DateUpdated = at.DateUpdated,
                AllowanceName = at.Name
            }).ToList()
        }
    };

            return groupedData;
        }



        public async Task<IEnumerable<AllowanceTemplate>> GetAllowanceTemplatesByTemplateNameAsync(string templateName, CancellationToken token)
        {
            return await _dbContext.AllowanceTemplates
                .Where(e => e.TemplateName == templateName)
                .ToListAsync(token);
        }

        public async Task<List<SelectListdto>> GetUniqueAllowanceTemplates(string searchTerm, string companyId, string selectedValue, CancellationToken token)
        {
            var query = _dbContext.AllowanceTemplates
                .Where(x => x.CompanyId == companyId);

            // Apply search filter (case-insensitive)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(x => x.TemplateName.ToLower().Contains(lowerCaseSearchTerm));
            }

            // Handle selected value (if provided)
            if (!string.IsNullOrEmpty(selectedValue))
            {
                query = query.Where(x => x.TemplateName == selectedValue);
            }

            // Group by TemplateName to get distinct values and order by name
            var result = await query
                .GroupBy(x => x.TemplateName) // Ensure uniqueness
                .OrderBy(g => g.Key)          // Sort alphabetically by TemplateName
                .Select(g => new SelectListdto
                {
                    Id = g.First().Id, // Use the first Id in the group
                    Text = g.Key       // TemplateName as Text
                })
                .Take(10)              // Limit to 10 results
                .ToListAsync(token);

            return result;
        }


    }
}
