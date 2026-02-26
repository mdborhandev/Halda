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
    internal class EmpResourcesRepository : BaseRepository<EmpResource, string>, IEmpResourcesRepository
    {
        public EmpResourcesRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<EmpResource>> GetEmployeeResourcesAsync(string employeeId, string designationId, string companyId, string userId, CancellationToken token)
        {
            var existingResources = await _dbContext.EmpResources
                .Where(x => x.EmployeeId == employeeId && x.CompanyId == companyId)
                .AnyAsync(token);

            if (!existingResources)
            {
                // Fetch resource templates for the designation
                var resourceTemplates = await _dbContext.resourceTemplates
                    .Where(x => x.DesignationId == designationId)
                    .ToListAsync(token);

                var newResources = resourceTemplates
                    .Select(template => new EmpResource
                    {
                        EmployeeId = employeeId,
                        ResourceName = template.ResourceName,
                        Description = template.Description,
                        OnboardingTask = template.OnboardingTask,
                        DocumentFilePath = template.DocumentFilePath,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    }).ToList();

                await _dbContext.EmpResources.AddRangeAsync(newResources, token);
                await _dbContext.SaveChangesAsync(token);
            }

            // Fetch and return assigned resources
            var employeeResources = await _dbContext.EmpResources
                .Where(x => x.EmployeeId == employeeId && x.CompanyId == companyId && !x.IsDelete)
                .OrderBy(x => x.DateAdded)
                .ToListAsync(token);

            return employeeResources;
        }



        public async Task AddOrUpdateRangeAsync(List<EmpResourceDto> models, string companyId, string userId, CancellationToken token)
        {
            foreach (var model in models)
            {
                var isNew = string.IsNullOrEmpty(model.Id);
                var resource = new EmpResource
                {
                    Id = isNew ? Guid.NewGuid().ToString() : model.Id,
                    ResourceName = model.ResourceName,
                    Description = model.Description,
                    OnboardingTask = model.OnboardingTask,
                    DocumentFilePath = model.DocumentFilePath,
                    EmployeeId = model.EmployeeId,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = isNew ? DateTime.UtcNow : null,
                    DateUpdated = DateTime.UtcNow
                };

                if (isNew)
                {
                    await _dbContext.EmpResources.AddAsync(resource, token);
                }
                else
                {
                    var exists = await _dbContext.EmpResources.AnyAsync(x => x.Id == model.Id, token);
                    if (!exists)
                    {
                        throw new InvalidOperationException($"Employee resource with ID {model.Id} not found");
                    }

                    var existingResource = await _dbContext.EmpResources.FindAsync(new object[] { model.Id }, token);
                    if (existingResource != null)
                    {
                        // Update existing resource properties
                        existingResource.ResourceName = resource.ResourceName;
                        existingResource.Description = resource.Description;
                        existingResource.OnboardingTask = resource.OnboardingTask;
                        existingResource.DocumentFilePath = resource.DocumentFilePath;
                        existingResource.EmployeeId = resource.EmployeeId;
                        existingResource.DateUpdated = DateTime.UtcNow;

                        _dbContext.EmpResources.Update(existingResource);
                    }
                }
            }

            await _dbContext.SaveChangesAsync(token);
        }


        public async Task<List<EmployeeResourceViewModel>> ReassignEmployeeResourcesAsync(string employeeId, string newDesignationId, string companyId, string userId, CancellationToken token)
        {
            // Delete the existing resources for the employee
            var existingResources = await _dbContext.EmpResources
                .Where(x => x.CompanyId == companyId && x.EmployeeId == employeeId)
                .ToListAsync(token);

            if (existingResources.Any())
            {
                _dbContext.EmpResources.RemoveRange(existingResources);
                await _dbContext.SaveChangesAsync(token);
            }

            // Assign new resources based on the new designation from ResourceTemplates
            var resourceTemplates = await _dbContext.resourceTemplates
                .Where(x => x.DesignationId == newDesignationId && x.CompanyId == companyId)
                .ToListAsync(token);

            var newResources = resourceTemplates
                .Select(template => new EmpResource
                {
                    EmployeeId = employeeId,
                    ResourceName = template.ResourceName?.Trim(),
                    Description = template.Description,
                    OnboardingTask = template.OnboardingTask,
                    DocumentFilePath = template.DocumentFilePath,
                    CompanyId = companyId,
                    CreatedByUserId = userId, // Assuming EmpResource has a CreatedByUserId field
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    IsDelete = false // Assuming EmpResource has an IsDelete field
                }).ToList();

            if (newResources.Any())
            {
                await _dbContext.EmpResources.AddRangeAsync(newResources, token);
                await _dbContext.SaveChangesAsync(token);
            }

            // Fetch the updated employee resources and return them
            var employeeResources = await _dbContext.EmpResources
                .Where(x => x.EmployeeId == employeeId && x.CompanyId == companyId)
                .OrderBy(x => x.DateAdded) // You can change this to another field if needed
                .Select(x => new EmployeeResourceViewModel
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    ResourceName = x.ResourceName,
                    Description = x.Description,
                    OnboardingTask = x.OnboardingTask,
                    DocumentFilePath = x.DocumentFilePath
                })
                .ToListAsync(token);

            return employeeResources;
        }
    }
}
