using Halda.Core.DTO;
using Halda.Core.Models.Learning;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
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
    public class ResourceTemplatesRepository : BaseRepository<ResourceTemplates, string>, IResourceTemplatesRepository
    {
        public ResourceTemplatesRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task AddOrUpdateRangeAsync(List<ResourceTemplateDto> models, string companyId, string userId, CancellationToken token)
        {
            foreach (var model in models)
            {
                var isNew = string.IsNullOrEmpty(model.Id);
                var template = new ResourceTemplates
                {
                    Id = isNew ? Guid.NewGuid().ToString() : model.Id,
                    ResourceName = model.ResourceName,
                    Description = model.Description,
                    OnboardingTask = model.OnboardingTask,
                    DocumentFilePath = model.DocumentFilePath,
                    DesignationId = model.DesignationId,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = isNew ? DateTime.UtcNow : null,
                    DateUpdated = DateTime.UtcNow
                };

                if (isNew)
                {
                    await _dbContext.resourceTemplates.AddAsync(template, token);
                }
                else
                {
                    var exists = await _dbContext.resourceTemplates.AnyAsync(x => x.Id == model.Id, token);
                    if (!exists)
                    {
                        throw new InvalidOperationException($"Resource template with ID {model.Id} not found");
                    }

                    var existingTemplate = await _dbContext.resourceTemplates.FindAsync(new object[] { model.Id }, token);
                    if (existingTemplate != null)
                    {
                        // Update existing template properties
                        existingTemplate.ResourceName = template.ResourceName;
                        existingTemplate.Description = template.Description;
                        existingTemplate.OnboardingTask = template.OnboardingTask;
                        existingTemplate.DocumentFilePath = template.DocumentFilePath;
                        existingTemplate.DesignationId = template.DesignationId;
                        existingTemplate.DateUpdated = DateTime.UtcNow;

                        _dbContext.resourceTemplates.Update(existingTemplate);
                    }
                }
            }

            await _dbContext.SaveChangesAsync(token);
        }

        public async Task<ResourceTemplates> GetResourceTemplateByIdAsync(string id, CancellationToken token)
        {
            return await _dbContext.resourceTemplates
                .FirstOrDefaultAsync(e => e.Id == id, token);
        }

        public async Task<IEnumerable<ResourceTemplates>> GetResourceTemplatesByDesignationIdAsync(string designationId, CancellationToken token)
        {
            return await _dbContext.resourceTemplates
                .Where(e => e.DesignationId == designationId)
                .ToListAsync(token);
        }


        public async Task<List<DesignationResourceTemplateViewModel>> GetResourceTemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size)
        {
            var query = _dbContext.resourceTemplates
                .Include(x => x.Designation)
                .Where(x => x.Designation != null)
                .AsQueryable();

            // Apply search filter (optional)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchTerm));
            }
            // Apply search filter (optional)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchTerm));
            }


            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId);

            // Group data by Designation and ResourceTemplate
            var groupedData = query
                .GroupBy(x => x.Designation)
                .Select(designationGroup => new DesignationResourceTemplateViewModel
                {
                    DesignationId = designationGroup.Key.Id,
                    DesignationName = designationGroup.Key.DesigName,
                    ResourceTemplates = designationGroup
                        .Select(resourceTemplate => new ResourceTemplateViewModel
                        {
                            ResourceName = resourceTemplate.ResourceName ?? "N/A",
                            Description = resourceTemplate.Description ?? "N/A",
                            OnboardingTask = resourceTemplate.OnboardingTask ?? "None",
                            DocumentFilePath = resourceTemplate.DocumentFilePath ?? "No File"
                        }).ToList()
                });

            // Apply pagination
            var pagedData = await groupedData
                .OrderBy(x => x.DesignationName)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return pagedData;
        }
        public async Task<int> GetTotalResourceRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.resourceTemplates
                .Include(x => x.Designation)
                .Where(x => x.Designation != null)
                .AsQueryable();

            // Apply search filter (optional)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchTerm));
            }


            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId);

            // Count distinct designations
            var totalCount = await query
                .GroupBy(x => x.Designation.Id)
                .CountAsync(token);

            Console.WriteLine($"Calculated totalResourceRecordCount: {totalCount}");

            return totalCount;
        }
        public async Task<List<ResourceViewModel>> GetResourceTemplatesAsync(string designationId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(designationId))
            {
                return new List<ResourceViewModel>(); // Return empty list if designationId is invalid
            }

            var query = _dbContext.resourceTemplates
                .Include(x => x.Designation) // Include related designation data
                .AsQueryable();

            // Filter by DesignationId
            query = query.Where(x => x.DesignationId == designationId);

            // Fetch and map data to ViewModel
            var resourceTemplates = await query
                .Select(x => new ResourceViewModel
                {
                    Id = x.Id,
                    ResourceName = x.ResourceName,
                    Description = x.Description,
                    OnboardingTask = x.OnboardingTask,
                    DocumentFilePath = x.DocumentFilePath,
                    DesignationId = x.DesignationId,
                    DesignationName = x.Designation.DesigName
                })
                .ToListAsync(token);

            return resourceTemplates;
        }


        public async Task<List<SelectListdto>> GetAllResourceTemplates(string searchTerm, string companyId, string selectedValue, CancellationToken token)
        {
            var query = _dbContext.resourceTemplates
                .Include(r => r.Designation) // Include Designation navigation property
                .AsQueryable();

            query = query.Where(x => x.CompanyId == companyId); // Assuming ResourceTemplates has a CompanyId property

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(r => r.ResourceName.ToLower().Contains(lowerCaseSearchTerm) ||
                                         r.Designation.DesigName.ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query
                .OrderBy(r => r.ResourceName) // Order by ResourceName
                .Select(r => new SelectListdto
                {
                    Id = r.DesignationId, // Use DesignationId as the identifier
                    Text = r.ResourceName + " - " + r.Designation.DesigName + " (Template)" // Combine ResourceName and Designation Name
                })
                .Distinct() // Ensure unique entries
                .ToListAsync(token);

            // Remove duplicates by DesignationId manually
            var uniqueResults = result.GroupBy(r => r.Id)
                                      .Select(g => g.First()) // Take the first unique entry for each DesignationId
                                      .ToList();

            return uniqueResults;
        }

    }
}
