using Halda.Core.DTO;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmployeeChecklistAdminRepository : BaseRepository<EmployeeChecklistAdmin, string>, IEmployeeChecklistAdminRepository
    {
        public EmployeeChecklistAdminRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        // Updated method without async total record count
        public async Task<List<DesignationChecklistViewModel>> GetCheckListAsync(string searchTerm, string companyId, CancellationToken token, int page, int size)
        {
            var query = _dbContext.EmployeeChecklistAdmins
                .Include(x => x.Designation)
                .AsQueryable();
            // Apply search filter (optional)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchTerm));
            }

            //if (!string.IsNullOrEmpty(searchTerm))
            //{
            //    searchTerm = searchTerm.ToLower();

            //    query = query.Where(x =>
            //        x.Title.ToLower().Contains(searchTerm) ||
            //        x.Task.ToLower().Contains(searchTerm));
            //}

            query = query.Where(x => x.CompanyId == companyId);

            var groupedData = query
                .GroupBy(x => x.Designation)
                .Select(designationGroup => new DesignationChecklistViewModel
                {
                    Id = designationGroup.Key.Id,
                    DesignationId = designationGroup.Key.Id,
                    DesignationName = designationGroup.Key.DesigName,

                    DateAdded = designationGroup.Any(x => x.DateAdded != null)
                        ? designationGroup.Min(x => x.DateAdded).Value.ToString("dd-MMM-yyyy")
                        : null,
                    ActivationDate = designationGroup.Any(x => x.ActivationDate != null)
                        ? designationGroup.Min(x => x.ActivationDate).Value.ToString("dd-MMM-yyyy")
                        : null,
                    EffectiveDate = designationGroup.Any(x => x.EffectiveDate != null)
                        ? designationGroup.Min(x => x.EffectiveDate).Value.ToString("dd-MMM-yyyy")
                        : null,
                    Attachment = designationGroup
                        .Where(x => !string.IsNullOrEmpty(x.Attachment))
                        .Select(x => x.Attachment)
                        .FirstOrDefault(),
                    Remarks = designationGroup
                        .Where(x => !string.IsNullOrEmpty(x.Remarks))
                        .Select(x => x.Remarks)
                        .FirstOrDefault(),
                    Purpose = designationGroup
                        .Where(x => !string.IsNullOrEmpty(x.Purpose))
                        .Select(x => x.Purpose)
                        .FirstOrDefault(),
                    IsActive = designationGroup.Any(x => x.IsActive),
                    ActiveToBe = designationGroup.Any(x => x.ActiveToBe),

                    Titles = designationGroup
                        .GroupBy(x => x.Title)
                        .Select(titleGroup => new TitleChecklistViewModel
                        {
                            Title = titleGroup.Key,
                            Tasks = titleGroup.Select(x => new TaskChecklistViewModel
                            {
                                Task = x.Task
                            }).ToList()
                        }).ToList()
                });


            //return await groupedData
            //    .OrderBy(x => x.DesignationName)
            //    .ToListAsync(token);
            // Apply pagination
            var pagedData = await groupedData
                .OrderBy(x => x.DesignationName)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return pagedData;
        }


        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.EmployeeChecklistAdmins
                 .Include(x => x.Designation)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                // Perform case-insensitive search on string fields
                query = query.Where(x => x.Title.ToLower().Contains(searchTerm) ||
                                x.Task.ToLower().Contains(searchTerm)); // Convert TotalManpower to string for search
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId);

            // Return the total count
            return await query.CountAsync(token);
        }

        public async Task<DesignationChecklistViewModel> GetDesignationCheckListAsync(
     string designationId,
     string companyId,
     CancellationToken token)
        {
            var query = from checklist in _dbContext.EmployeeChecklistAdmins
                        join designation in _dbContext.Designations
                            on checklist.DesignationId equals designation.Id
                        join employee in _dbContext.Employees
                            on checklist.PointofContact equals employee.Id into employeeJoin
                        from emp in employeeJoin.DefaultIfEmpty()
                        where checklist.CompanyId == companyId && checklist.DesignationId == designationId
                        select new
                        {
                            checklist,
                            Designation = designation,
                            Employee = emp
                        };

            var designationData = await query
                .GroupBy(x => x.Designation)
                .Select(designationGroup => new DesignationChecklistViewModel
                {
                    DesignationId = designationGroup.Key.Id,
                    DesignationName = designationGroup.Key.DesigName,
                    Titles = designationGroup
                    .GroupBy(x => new { x.checklist.Title, x.checklist.InDays }) // Modify this line
                    .Select(titleGroup => new TitleChecklistViewModel
                    {
                        Title = titleGroup.Key.Title,
                        InDays = titleGroup.Key.InDays, // Add this line
                        Tasks = titleGroup.Select(x => new TaskChecklistViewModel
                        {
                            Id = x.checklist.Id,
                            Task = x.checklist.Task,
                            Notes = x.checklist.Notes,
                            EmployeeId = x.Employee != null ? x.Employee.Id : null,
                            PointofContact = x.Employee != null
                                ? $"{x.Employee.EmployeeCode} {x.Employee.FirstName} {x.Employee.LastName}"
                                : x.checklist.PointofContact,
                            PocEmail = x.checklist.PocEmail
                        }).ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync(token);

            return designationData ?? new DesignationChecklistViewModel();
        }


        public async Task<IEnumerable<EmployeeChecklistAdmin>> GetAllByDepartmentIdAsync(string departmentId, CancellationToken token)
        {
            return await _dbContext.EmployeeChecklistAdmins
                                   .Where(e => e.DesignationId == departmentId) // Assuming the DepartmentId field exists
                                   .ToListAsync(token);
        }

        public async Task<List<SelectListdto>> GetAllEmployeeChecklistAdmins(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.EmployeeChecklistAdmins
                .Include(e => e.Designation)
                .ThenInclude(d => d.Department) // Ensure Department is included
                .AsQueryable();

            query = query.Where(x =>
                      x.CompanyId == companyId &&
                      x.IsActive == true &&
                      x.IsDelete == false);


            if (!string.IsNullOrEmpty(searchTerm))
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(e => e.Designation.DesigName.ToLower().Contains(lowerCaseSearchTerm) ||
                                         e.Designation.Department.DeptName.ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query
                .OrderBy(e => e.Designation.DesigName) // Order by Designation Name
                .Select(e => new SelectListdto
                {
                    Id = e.DesignationId,
                    Text = e.Designation.DesigName + " - " + e.Designation.Department.DeptName + " (Template)"
                })
                .Distinct() // Ensure only unique DesignationId entries
                .ToListAsync(token);

            // Remove duplicates by DesignationId manually (because Distinct() works on full objects)
            var uniqueResults = result.GroupBy(r => r.Id)
                                      .Select(g => g.First()) // Take the first unique DesignationId entry
                                      .ToList();

            return uniqueResults;
        }
        public async Task<int> GetTotalCheckListRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.EmployeeChecklistAdmins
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
            Console.WriteLine($"Calculated totalRecordCount: {totalCount}");

            return totalCount;
        }

        public async Task<bool> TemplateActivation(TemplateActivationDTO templateActivationDTO, CancellationToken token)
        {
            // Get all rows with the matching DesignationId
            var templates = await _dbContext.EmployeeChecklistAdmins
                .Where(x => x.DesignationId == templateActivationDTO.TemplateId
                            && !x.IsDelete)
                .ToListAsync(token);

            if (templates.Count == 0)
                return false;

            foreach (var template in templates)
            {
                template.ActiveToBe = templateActivationDTO.IsActive;
                template.Purpose = templateActivationDTO.Purpose;
                template.Remarks = templateActivationDTO.Remarks;
                template.EffectiveDate = templateActivationDTO.EffectiveFrom;
                template.Attachment = templateActivationDTO.FilePath;
            }

            return true;
        }

        public async Task<bool> TemplateUpdate(string comId, CancellationToken token)
        {
            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

            // Get all templates for this company
            var templates = await _dbContext.EmployeeChecklistAdmins
                .Where(x => x.CompanyId == comId && !x.IsDelete && x.ActivationDate <= currentDate)
                .ToListAsync(token);

            foreach (var template in templates)
            {
                // Update the EffectiveDate to the current date
                template.ActivationDate = template.EffectiveDate;
                template.EffectiveDate = null;
                // Set IsActive to true if ActiveToBe is true
                if (template.ActiveToBe)
                {
                    template.IsActive = true;
                }
                else
                {
                    template.IsActive = false;
                }
            }

            return true;
        }

        public Task<int> GetTotalCheckListRecordCountAsync(string searchquery, string companyId, CancellationToken token, string fromDate, string toDate)
        {
            throw new NotImplementedException();
        }
    }
}
