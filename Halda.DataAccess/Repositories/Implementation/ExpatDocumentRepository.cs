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
using System.Xml.XPath;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ExpatDocumentRepository : BaseRepository<ExpatDocuments, string>, IExpatDocumentRepository
    {
        public ExpatDocumentRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<ExpatDocuments>> GetExpatDocumentslist(string employeeId, string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {

            var query = _dbContext.ExpatDocuments
                //.Include(x => x.Line)
                //.Include(x => x.Floor)
                ////.Include(x => x.Department)
                //.Include(x => x.Section)
                //.Include(x => x.Designation)
                .AsQueryable();

            query = query.Where(x => x.CompanyId == companyId && x.EmployeeId == employeeId);
            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.ExpatType.ToLower().Contains(searchTerm) || x.NoticePeriod.ToLower().Contains(searchTerm)
                );
            }

            int totalRecordCount = await query.CountAsync(token);

            int pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            // Paginate the results
            var employees = await query
                .OrderByDescending(x => x.DateAdded)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            // Return only the employee list as expected by the interface
            return employees;

        }

        public async Task<int> GetTotalRecordCountAsync(string employeeId, string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.ExpatDocuments
                .Where(x => x.CompanyId == companyId && x.EmployeeId == employeeId)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.ExpatType.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync(token);
        }

        public async Task<ExpatDocuments> GetByIdAsync(string? id)
        {
            if (id == null)
                return null;

            return await _dbContext.ExpatDocuments.FindAsync(id);
        }


        public async Task AddOrUpdateRangeAsync(List<ExpatDocumentDto> models, string companyId, string userId, CancellationToken token)
        {
            // Map the models to database entities
            var expatDocuments = models.Select(model => new ExpatDocuments
            {
                Id = string.IsNullOrEmpty(model.Id) ? Guid.NewGuid().ToString() : model.Id,
                ExpatType = model.ExpatType,
                IsRequired = model.IsRequired,
                StartDate = model.StartDate,
                ExpiryDate = model.ExpiryDate,
                NoticePeriod = model.NoticePeriod,
                EmployeeId = model.EmployeeId,
                FilePath = model.FilePath, // File path already set in the action method
                CompanyId = companyId,
                CreatedByUserId = userId,
                DateAdded = string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null,
                DateUpdated = DateTime.UtcNow
            }).ToList();

            foreach (var document in expatDocuments)
            {
                // Check if the document exists in the database
                var existingDocument = await _dbContext.ExpatDocuments
                    .FirstOrDefaultAsync(e => e.Id == document.Id, token);

                if (existingDocument == null)
                {
                    // Add new document
                    await _dbContext.ExpatDocuments.AddAsync(document, token);
                }
                else
                {
                    // Update existing document
                    existingDocument.ExpatType = document.ExpatType;
                    existingDocument.IsRequired = document.IsRequired;
                    existingDocument.StartDate = document.StartDate;
                    existingDocument.ExpiryDate = document.ExpiryDate;
                    existingDocument.NoticePeriod = document.NoticePeriod;
                    existingDocument.EmployeeId = document.EmployeeId;
                    existingDocument.FilePath = document.FilePath;
                    existingDocument.DateUpdated = DateTime.UtcNow;

                    _dbContext.Entry(existingDocument).State = EntityState.Modified;
                }
            }

            // Save changes to the database
            await _dbContext.SaveChangesAsync(token);
        }

        public async Task<ExpatDocuments> GetExpatDocumentByIdAsync(string id, CancellationToken token)
        {
            return await _dbContext.ExpatDocuments
                .FirstOrDefaultAsync(e => e.Id == id, token);
        }



        //public async Task<List<ExpatDocuments>> GetExpatDocumentslistForAdmin(string employeeId, string searchTerm, string companyId, CancellationToken token)
        //{



        //    var query = _dbContext.ExpatDocuments
        //        .AsQueryable();

        //    query = query.Where(x => x.CompanyId == companyId && x.EmployeeId == employeeId && !x.IsDelete);

        //    // Apply search filter
        //    if (!string.IsNullOrEmpty(searchTerm))
        //    {
        //        searchTerm = searchTerm.ToLower();
        //        query = query.Where(x => x.ExpatType.ToLower().Contains(searchTerm) || x.NoticePeriod.ToLower().Contains(searchTerm));
        //    }

        //    // Get all records (no pagination)
        //    var expatDocuments = await query
        //        .OrderByDescending(x => x.DateAdded)
        //        .ToListAsync(token);

        //    return expatDocuments;
        //}




        public async Task<List<ExpatDocuments>> GetExpatDocumentslistForAdmin(string employeeId, string searchTerm, string companyId, CancellationToken token)
        {
            // Step 1: Check if documents already exist
            var existingDocuments = await _dbContext.ExpatDocuments
                .AnyAsync(x => x.CompanyId == companyId &&
                               x.EmployeeId == employeeId &&
                               !x.IsDelete, token);

            // Step 2: If not, create from templates
            if (!existingDocuments)
            {
                // Get DesignationId from Employee
                var designationId = await _dbContext.Employees
                    .Where(e => e.Id == employeeId)
                    .Select(e => e.DesignationId)
                    .FirstOrDefaultAsync(token);

                if (!string.IsNullOrEmpty(designationId))
                {
                    // Get templates for that designation
                    var templates = await _dbContext.ExpatDocumentTemplates
                        .Where(t => t.DesignationId == designationId &&
                                    t.CompanyId == companyId &&
                                    !t.IsDelete)
                        .ToListAsync(token);

                    // Create new document entries
                    var newDocuments = templates.Select(t => new ExpatDocuments
                    {
                        CompanyId = companyId,
                        EmployeeId = employeeId,
                        ExpatType = t.DocumentName?.Trim(), // Assuming template.DocumentName maps to ExpatType
                        IsRequired = t.IsRequired,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    }).ToList();

                    if (newDocuments.Any())
                    {
                        await _dbContext.ExpatDocuments.AddRangeAsync(newDocuments, token);
                        await _dbContext.SaveChangesAsync(token);
                    }
                }
            }

            // Step 3: Get documents with optional search
            var query = _dbContext.ExpatDocuments
                .Where(x => x.CompanyId == companyId &&
                            x.EmployeeId == employeeId &&
                            !x.IsDelete);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.ExpatType.ToLower().Contains(searchTerm) ||
                    x.NoticePeriod.ToLower().Contains(searchTerm));
            }

            var expatDocuments = await query
                .OrderByDescending(x => x.DateAdded)
                .ToListAsync(token);

            return expatDocuments;
        }

    }
}
