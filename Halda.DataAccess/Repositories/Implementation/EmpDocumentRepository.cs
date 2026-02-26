using Halda.Core.DTO.Onboarding;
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
    public class EmpDocumentRepository : BaseRepository<EmpDocument, string>, IEmpDocumentRepository
    {
        public EmpDocumentRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<EmpDocumentViewModel>> GetEmployeeDocumentsAsync(string employeeId, string designationId, string companyId, string userId, CancellationToken token)
        {
            // Check if documents exist for the employee
            var existingDocuments = await _dbContext.empDocuments
                .AnyAsync(x => x.CompanyId == companyId &&
                               x.EmployeeId == employeeId &&
                               !x.IsDelete,
                         token);

            // If no documents exist, create them from templates
            if (!existingDocuments)
            {
                var documentTemplates = await _dbContext.documentTemplates
                    .Where(x => x.DesignationId == designationId &&
                               x.CompanyId == companyId &&
                               !x.IsDelete)
                    .ToListAsync(token);

                var newDocuments = documentTemplates
                    .Select(template => new EmpDocument
                    {
                        EmployeeId = employeeId,
                        DocumentName = template.DocumentName?.Trim(),
                        IsRequired = template.IsRequired,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    })
                    .ToList();

                if (newDocuments.Any())
                {
                    await _dbContext.empDocuments.AddRangeAsync(newDocuments, token);
                    await _dbContext.SaveChangesAsync(token);
                }
            }

            // Retrieve and return employee documents
            return await _dbContext.empDocuments
                .Where(x => x.EmployeeId == employeeId &&
                            x.CompanyId == companyId &&
                            !x.IsDelete)
                .OrderBy(x => x.DateAdded)
                .Select(x => new EmpDocumentViewModel
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    DocumentName = x.DocumentName,
                    IsRequired = x.IsRequired,
                    DocumentPath = x.DocumentPath
                })
                .ToListAsync(token);
        }

        public async Task<EmpDocument> GetEmpDocumentByIdAsync(string id, CancellationToken token)
        {
            return await _dbContext.empDocuments
                .FirstOrDefaultAsync(e => e.Id == id, token);
        }

        public async Task AddOrUpdateRangeAsync(List<EmpDocumentDto> models, string companyId, string userId, CancellationToken token)
        {
            // Map the models to database entities
            var empDocuments = models.Select(model => new EmpDocument
            {
                Id = string.IsNullOrEmpty(model.Id) ? Guid.NewGuid().ToString() : model.Id,
                DocumentName = model.DocumentName,
                IsRequired = model.IsRequired,
                DocumentPath = model.DocumentPath, // File path already set in the action method
                EmployeeId = model.EmployeeId,
                CompanyId = companyId,
                CreatedByUserId = userId,
                DateAdded = string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null,
                DateUpdated = DateTime.UtcNow
            }).ToList();

            foreach (var document in empDocuments)
            {
                // Check if the document exists in the database
                var existingDocument = await _dbContext.empDocuments
                    .FirstOrDefaultAsync(e => e.Id == document.Id, token);

                if (existingDocument == null)
                {
                    // Add new document
                    await _dbContext.empDocuments.AddAsync(document, token);
                }
                else
                {
                    // Update existing document
                    existingDocument.DocumentName = document.DocumentName;
                    existingDocument.IsRequired = document.IsRequired;
                    existingDocument.DocumentPath = document.DocumentPath;
                    existingDocument.DateUpdated = DateTime.UtcNow;

                    _dbContext.Entry(existingDocument).State = EntityState.Modified;
                }
            }

            // Save changes to the database
            await _dbContext.SaveChangesAsync(token);
        }

    }
}
