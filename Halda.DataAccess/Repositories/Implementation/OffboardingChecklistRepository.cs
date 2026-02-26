using Halda.Core.DTO.FilterDTO;
using Halda.Core.Models.Offboarding;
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
    public class OffboardingChecklistRepository : BaseRepository<OffboardingChecklist, string>, IOffboardingChecklistRepository
    {
        public OffboardingChecklistRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        // Updated method without async total record count
        public async Task<List<DesignationOffBoardingChecklistViewModel>> GetOffBoardingCheckListAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.offboardingChecklists
                .Include(x => x.Designation) // Include department for grouping
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                // Perform case-insensitive search
                query = query.Where(x =>
                    x.Title.ToLower().Contains(searchTerm) ||
                    x.Task.ToLower().Contains(searchTerm));
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId);

            // Group data by department, titles, and tasks
            var groupedData = query
                .GroupBy(x => x.Designation)
                .Select(designationGroup => new DesignationOffBoardingChecklistViewModel
                {
                    DesignationId = designationGroup.Key.Id,
                    DesignationName = designationGroup.Key.DesigName,
                    Titles = designationGroup
                        .GroupBy(x => x.Title)
                        .Select(titleGroup => new TitleOffBoardingChecklistViewModel
                        {
                            Title = titleGroup.Key,
                            Tasks = titleGroup.Select(x => new TaskOffBoardingChecklistViewModel
                            {
                                Task = x.Task
                            }).ToList()
                        }).ToList()
                });

            // Return all the data (no pagination)
            return await groupedData
                .OrderBy(x => x.DesignationName) // Order by DepartmentName
                .ToListAsync(token);
        }

        public async Task<IEnumerable<OffboardingChecklist>> GetAllByDepartmentIdAsync(string departmentId, CancellationToken token)
        {
            return await _dbContext.offboardingChecklists
                                   .Where(e => e.DesignationId == departmentId) // Assuming the DepartmentId field exists
                                   .ToListAsync(token);
        }

        public async Task<DesignationOffBoardingChecklistViewModel> GetDesignationOffboardingCheckListAsync(string designationId, string companyId, CancellationToken token)
        {
            var query = from checklist in _dbContext.offboardingChecklists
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
                .Select(designationGroup => new DesignationOffBoardingChecklistViewModel
                {
                    DesignationId = designationGroup.Key.Id,
                    DesignationName = designationGroup.Key.DesigName,
                    Titles = designationGroup
                        .GroupBy(x => x.checklist.Title)
                        .Select(titleGroup => new TitleOffBoardingChecklistViewModel
                        {
                            Title = titleGroup.Key,
                            Tasks = titleGroup.Select(x => new TaskOffBoardingChecklistViewModel
                            {
                                Id = x.checklist.Id,
                                Task = x.checklist.Task,
                                Notes = x.checklist.Notes,
                                EmployeeId = x.Employee != null ? x.Employee.Id : null, // Add EmployeeId
                                PointofContact = x.Employee != null ? $"{x.Employee.EmployeeCode} {x.Employee.FirstName} {x.Employee.LastName}" : x.checklist.PointofContact,
                                PocEmail = x.checklist.PocEmail
                            }).ToList()
                        }).ToList()
                })
                .FirstOrDefaultAsync(token);

            return designationData ?? new DesignationOffBoardingChecklistViewModel();
        }

        public async Task<bool> SaveUserOffboardingChecklistAsync(SaveUserOffboardingChecklistRequest request, string companyId, string employeeId, CancellationToken token)
        {
            var userOffboardChecklists = new List<UserOffboardChecklist>();

            // Get all employees for the company
            var employees = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId)
                .ToListAsync(token);

            // Create a dictionary for name lookup, handling duplicates by grouping
            var employeeNameGroups = employees
                .GroupBy(e => $"{e.FirstName} {e.LastName}", StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.Id).ToList(),
                    StringComparer.OrdinalIgnoreCase
                );

            foreach (var title in request.Titles)
            {
                foreach (var task in title.Tasks)
                {
                    if (task.IsSelected)
                    {
                        string contactId = task.PointofContact;

                        if (!string.IsNullOrEmpty(contactId))
                        {
                            // Method 1: Check if it's already a valid employee ID
                            bool isValidEmployeeId = employees.Any(e => e.Id == contactId);

                            if (!isValidEmployeeId)
                            {
                                // Method 2: Check if the string starts with an ID prefix (like "IGTRC-105 NAME")
                                var idMatch = System.Text.RegularExpressions.Regex.Match(contactId, @"^([A-Za-z0-9-]+)\s+");
                                if (idMatch.Success)
                                {
                                    string extractedId = idMatch.Groups[1].Value;
                                    // Check if this ID exists in the employees list
                                    var matchingEmployee = employees.FirstOrDefault(e =>
                                        e.Id == extractedId ||
                                        (!string.IsNullOrEmpty(e.EmployeeCode) && e.EmployeeCode == extractedId));

                                    if (matchingEmployee != null)
                                    {
                                        contactId = matchingEmployee.Id; // Use the actual ID
                                    }
                                }

                                // Method 3: Try to find by full name as a fallback
                                if (!isValidEmployeeId && employeeNameGroups.TryGetValue(contactId, out var foundIds))
                                {
                                    // If there's only one employee with this name, use their ID
                                    if (foundIds.Count == 1)
                                    {
                                        contactId = foundIds[0];
                                    }
                                    // If there are multiple, we'll keep the name as is, or you could 
                                    // implement additional logic to resolve the ambiguity
                                }

                                // Method 4: If it contains spaces, try to extract just the ID part
                                if (!isValidEmployeeId && contactId.Contains(" "))
                                {
                                    string possibleId = contactId.Split(' ')[0];
                                    if (employees.Any(e => e.Id == possibleId ||
                                        (!string.IsNullOrEmpty(e.EmployeeCode) && e.EmployeeCode == possibleId)))
                                    {
                                        contactId = possibleId;
                                    }
                                }
                            }
                        }

                        var userOffboardChecklist = new UserOffboardChecklist
                        {
                            EmpId = employeeId,
                            DesignationId = request.DesignationId ?? string.Empty, // Handle null DesignationId
                            Title = title.Title,
                            Task = task.Task,
                            Notes = task.Notes ?? string.Empty, // Handle null Notes
                            PointofContact = contactId ?? string.Empty, // Handle null PointofContact
                            PocEmail = task.PocEmail ?? string.Empty, // Handle null PocEmail
                            DocPath = task.DocPath ?? string.Empty, // Handle null DocPath
                            CompanyId = companyId
                        };
                        userOffboardChecklists.Add(userOffboardChecklist);
                    }
                }
            }

            _dbContext.UserOffboardChecklists.AddRange(userOffboardChecklists);
            await _dbContext.SaveChangesAsync(token);
            return true;
        }

        public async Task<List<UserOffboardChecklistDto>> GetUserOffboardingChecklistAsync(
    string employeeId,
    string companyId,
    CancellationToken token,
    Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            // Start with base query to get checklist items
            var query = _dbContext.UserOffboardChecklists
                .Where(c => c.EmpId == employeeId && c.CompanyId == companyId)
                .AsQueryable();

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    // Check if the filter contains "N/A" value
                    bool containsNAValue = values.Any(v => v?.ToLower() == "n/a");

                    switch (field)
                    {
                        case "title":
                            query = containsNAValue
                                ? query.Where(x => x.Title == null || x.Title == "N/A" || values.Contains(x.Title))
                                : query.Where(x => x.Title != null && values.Any(v => x.Title.Contains(v)));
                            break;

                        case "task":
                            query = containsNAValue
                                ? query.Where(x => x.Task == null || x.Task == "N/A" || values.Contains(x.Task))
                                : query.Where(x => x.Task != null && values.Any(v => x.Task.Contains(v)));
                            break;

                        case "notes":
                            query = containsNAValue
                                ? query.Where(x => x.Notes == null || x.Notes == "N/A" || values.Contains(x.Notes))
                                : query.Where(x => x.Notes != null && values.Any(v => x.Notes.Contains(v)));
                            break;

                        case "pointofcontact":
                        case "point of contact":
                            query = containsNAValue
                                ? query.Where(x => x.PointofContact == null || x.PointofContact == "N/A" || values.Contains(x.PointofContact))
                                : query.Where(x => x.PointofContact != null && values.Any(v => x.PointofContact.Contains(v)));
                            break;

                        case "pocemail":
                        case "poc email":
                            query = containsNAValue
                                ? query.Where(x => x.PocEmail == null || x.PocEmail == "N/A" || values.Contains(x.PocEmail))
                                : query.Where(x => x.PocEmail != null && values.Any(v => x.PocEmail.Contains(v)));
                            break;

                        case "docpath":
                        case "document":
                            query = containsNAValue
                                ? query.Where(x => string.IsNullOrEmpty(x.DocPath) || x.DocPath == "N/A" || values.Contains(x.DocPath))
                                : query.Where(x => !string.IsNullOrEmpty(x.DocPath) && values.Any(v => x.DocPath.Contains(v)));
                            break;
                    }
                }
            }

            // First get all the checklist items
            var checklistItems = await query.ToListAsync(token);

            // Extract all unique point of contact IDs
            var contactIds = checklistItems
                .Where(c => !string.IsNullOrEmpty(c.PointofContact))
                .Select(c => c.PointofContact)
                .Distinct()
                .ToList();

            // Fetch all employees with those IDs in a single query
            var employeeDict = await _dbContext.Employees
                .Where(e => contactIds.Contains(e.Id) && e.CompanyId == companyId)
                .ToDictionaryAsync(
                    e => e.Id,
                    e => $"{e.EmployeeCode} {e.FirstName} {e.LastName}",
                    token
                );

            // Map to DTOs with resolved employee names
            var result = checklistItems.Select(item => new UserOffboardChecklistDto
            {
                Title = item.Title,
                Task = item.Task,
                Notes = item.Notes,
                PointofContact = !string.IsNullOrEmpty(item.PointofContact) && employeeDict.ContainsKey(item.PointofContact)
                    ? employeeDict[item.PointofContact]
                    : item.PointofContact, // Fall back to ID if employee not found
                PocEmail = item.PocEmail,
                DocPath = item.DocPath
            }).ToList();

            return result;
        }

        public async Task<List<UserOffboardChecklistDto>> GetSavedChecklistDataAsync(string employeeId, string companyId, CancellationToken token)
        {
            var query = from checklist in _dbContext.UserOffboardChecklists
                        join employee in _dbContext.Employees
                            on checklist.PointofContact equals employee.Id into empGroup
                        from emp in empGroup.DefaultIfEmpty()
                        where checklist.EmpId == employeeId && checklist.CompanyId == companyId
                        orderby checklist.Title, checklist.Task
                        select new UserOffboardChecklistDto
                        {
                            Title = checklist.Title,
                            Task = checklist.Task,
                            Notes = checklist.Notes,
                            PointofContact = emp != null ? $"{emp.EmployeeCode} {emp.FirstName} {emp.LastName}" : checklist.PointofContact, // Use employee name or fallback to PointofContact
                            PocEmail = checklist.PocEmail,
                            DocPath = checklist.DocPath
                        };

            return await query.ToListAsync(token);
        }
    }
}

