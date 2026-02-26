using Halda.Core.DTO.Offboarding;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTOs.Offboarding;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class HandOverTemplateRepository : BaseRepository<HandoverTemplate, string>, IHandOverTemplateRepository
    {
        public HandOverTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }


        public async Task<HandoverTemplate> CreateHandoverTemplateAsync(HandoverTemplateDTO templateData, string companyId)
        {
            if (templateData == null)
                throw new ArgumentNullException(nameof(templateData), "Template data cannot be null");

            // Validate company
            var company = await _dbContext.Companys
                .FirstOrDefaultAsync(c => c.Id == companyId);
            if (company == null)
                throw new InvalidOperationException($"Company with ID '{companyId}' not found");

            if (string.IsNullOrEmpty(templateData.DesignationId))
                throw new InvalidOperationException("Designation ID is required");

            // Validate designation using the ID instead of name
            var designation = await _dbContext.Designations
                .FirstOrDefaultAsync(d => d.Id == templateData.DesignationId);
            if (designation == null)
                throw new InvalidOperationException($"Designation with ID '{templateData.DesignationId}' not found");

            // Create handover template
            var handoverTemplate = new HandoverTemplate
            {
                CompanyId = companyId,
                DesigId = designation.Id,
                HandoverDepartments = new List<HandoverDepartments>()
            };

            // Process each department
            foreach (var deptData in templateData.Department)
            {
                // Validate department
                var department = await _dbContext.Departments
                    .FirstOrDefaultAsync(d => d.DeptName == deptData.Department && d.CompanyId == companyId);
                if (department == null)
                    throw new InvalidOperationException($"Department '{deptData.Department}' not found for the specified company");

                // Convert dates to UTC
                var deadlineUtc = deptData.Deadline.ToUniversalTime();
                var handoverDateUtc = deptData.HandoverDate.ToUniversalTime();

                // Validate handover employee
                var handoverToEmployee = await _dbContext.Employees
                    .Where(e => e.Id == deptData.HandoverTo)
                    .Select(e => new { e.Id })
                    .FirstOrDefaultAsync();
                if (handoverToEmployee == null)
                    throw new InvalidOperationException($"Handover employee with ID '{deptData.HandoverTo}' not found");

                // Create handover department
                var handoverDepartment = new HandoverDepartments
                {
                    HandoverTemplateId = handoverTemplate.Id,
                    HandoverToId = handoverToEmployee.Id,
                    DeptId = department.Id,
                    Deadline = deadlineUtc,
                    HandoverDate = handoverDateUtc,
                    CompanyId = companyId,
                    HandoverStages = new List<HandoverStage>()
                };

                // Process stages
                foreach (var stageData in deptData.Stages)
                {
                    var stage = new HandoverStage
                    {
                        StageType = stageData.StageName,
                        HandoverDepartmentsId = handoverDepartment.Id,
                        CompanyId = companyId,
                        Items = null,
                        Categories = null
                    };

                    // Handle direct stage-level items
                    if (stageData.Items != null && stageData.Items.Any())
                    {
                        stage.Items = stageData.Items.Select(itemData => new HandoverItems
                        {
                            HandoverStagesId = stage.Id,
                            DocType = itemData.Name,
                            DocPath = itemData.File ?? string.Empty,
                            CompanyId = companyId,
                        }).ToList();
                    }

                    // Handle categories
                    if (stageData.Categories != null && stageData.Categories.Any())
                    {
                        stage.Categories = stageData.Categories.Select(categoryData =>
                        {
                            var category = new HandoverCategory
                            {
                                CategoryType = categoryData.CategoryName,
                                HandoverStageId = stage.Id,
                                CompanyId = companyId,
                                Items = null
                            };

                            if (categoryData.Items != null && categoryData.Items.Any())
                            {
                                category.Items = categoryData.Items.Select(itemData => new HandoverItems
                                {
                                    HandoverCategoryId = category.Id,
                                    HandoverStagesId = stage.Id,
                                    DocType = itemData.Name,
                                    DocPath = itemData.File ?? string.Empty,
                                    CompanyId = companyId,
                                }).ToList();
                            }

                            return category;
                        }).ToList();
                    }

                    if (!string.IsNullOrEmpty(stage.StageType))
                    {
                        handoverDepartment.HandoverStages.Add(stage);
                    }
                }

                if (handoverDepartment.HandoverStages.Any())
                {
                    handoverTemplate.HandoverDepartments.Add(handoverDepartment);
                }
            }

            _dbContext.HandoverTemplates.Add(handoverTemplate);
            await _dbContext.SaveChangesAsync();

            return handoverTemplate;
        }


        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync(string companyId)
        {
            try
            {
                // Explicitly select the properties we need
                return await _dbContext.Departments
                    .Where(d => d.CompanyId == companyId)
                    .Select(d => new Department
                    {
                        Id = d.Id,
                        DeptName = d.DeptName
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all departments", ex);
            }
        }

        public async Task<List<Employee>> GetAllEmployeesAsync(string companyId)
        {
            return await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && e.IsActive)
                .Select(e => new Employee
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    EmployeeCode = e.EmployeeCode
                })
                .OrderBy(e => e.FirstName)
                .ToListAsync();
        }

        public async Task<List<Employee>> GetAllEmployeesWithEmailAsync(string companyId)
        {
            return await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && e.IsActive)
                .Select(e => new Employee
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    EmployeeCode = e.EmployeeCode,
                    PrimaryEmail = e.PrimaryEmail // Add email to the selection
                })
                .OrderBy(e => e.FirstName)
                .ToListAsync();
        }

        public async Task DeleteHandoverTemplateAsync(string templateId)
        {
            if (string.IsNullOrEmpty(templateId))
            {
                throw new ArgumentException("Template ID cannot be null or empty", nameof(templateId));
            }

            try
            {
                var template = await _dbContext.HandoverTemplates
                    .Include(t => t.HandoverDepartments)
                        .ThenInclude(hd => hd.HandoverStages)
                            .ThenInclude(hs => hs.Categories)
                                .ThenInclude(c => c.Items)
                    .FirstOrDefaultAsync(t => t.Id == templateId);

                if (template == null)
                {
                    throw new Exception($"Handover template with ID {templateId} not found");
                }

                // Remove related entities
                foreach (var department in template.HandoverDepartments)
                {
                    foreach (var stage in department.HandoverStages)
                    {
                        foreach (var category in stage.Categories)
                        {
                            _dbContext.HandoverItems.RemoveRange(category.Items);
                        }
                        _dbContext.HandoverCategories.RemoveRange(stage.Categories);
                    }
                    _dbContext.HandoverStage.RemoveRange(department.HandoverStages);
                }
                _dbContext.HandoverDepartments.RemoveRange(template.HandoverDepartments);
                _dbContext.HandoverTemplates.Remove(template);

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting handover template with ID {templateId}", ex);
            }
        }


        public async Task<List<HandoverDesignationDTO>> GetDesignationsAsync(string companyId)
        {
            return await _dbContext.Designations
                .Where(d => d.CompanyId == companyId)
                .Select(d => new HandoverDesignationDTO
                {
                    Id = d.Id,
                    DesigName = d.DesigName
                })
                .ToListAsync();
        }

        public async Task<EmployeeDto> GetEmployeeByIdAsync(string id, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"Searching for employee with ID: {id} and Company ID: {companyId}");

                // Assuming the employee entity has a CompanyId field to filter by
                var employee = await _dbContext.Employees
                    .AsNoTracking()
                    .Where(e => e.Id == id && e.CompanyId == companyId && e.IsActive) // Filtering by both EmployeeId and CompanyId
                    .Select(e => new EmployeeDto
                    {
                        FirstName = e.FirstName ?? string.Empty,
                        LastName = e.LastName ?? string.Empty,
                        IsActive = e.IsActive,
                        PhotoPath = e.PhotoPath ?? string.Empty,
                        PrimaryMNo = e.PrimaryMNo ?? string.Empty,
                        PrimaryEmail = e.PrimaryEmail ?? string.Empty
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (employee == null)
                {
                    Console.WriteLine($"No employee found with ID: {id} and Company ID: {companyId}");
                }
                return employee;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving employee: {ex.Message}");
                throw;
            }
        }

        public async Task<List<HandoverTemplateDTO>> GetAllHandoverTemplatesDesignationWiseAsync(string companyId)
        {
            var templates = await _dbContext.HandoverTemplates
                .Where(t => t.CompanyId == companyId)
                .Include(t => t.Desig)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.Dept)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverTo)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverStages)
                        .ThenInclude(hs => hs.Categories)
                            .ThenInclude(c => c.Items)
                .GroupBy(t => new
                {
                    DesignationId = t.Desig.Id,
                    DesignationName = t.Desig.DesigName,
                    IsCopy = t.IsCopy
                })
                .Select(g => new HandoverTemplateDTO
                {
                    Id = g.First().Id,
                    DesignationId = g.Key.DesignationId,
                    DesignationName = g.Key.DesignationName,
                    IsCopy = g.Key.IsCopy,
                    DateAdded = g.First().DateAdded,
                    Stages = g.SelectMany(t => t.HandoverDepartments.SelectMany(hd => hd.HandoverStages.Select(hs => new HandoverStageDto
                    {
                        StageType = hs.StageType,
                        DepartmentName = hd.Dept.DeptName,
                        DepartmentId = hd.Dept.Id,
                        Deadline = hd.Deadline,
                        HandoverToName = $"{hd.HandoverTo.EmployeeCode} {hd.HandoverTo.FirstName} {hd.HandoverTo.LastName}".Trim(),
                        HandoverToCode = hd.HandoverTo.EmployeeCode,
                        HandoverDate = hd.HandoverDate,
                        Categories = hs.Categories.Select(c => new HandoverCategoryDto
                        {
                            CategoryType = c.CategoryType,
                            Items = c.Items.Select(i => new HandoverItemDto
                            {
                                Name = i.DocType ?? "N/A",
                                File = i.DocPath ?? "N/A"
                            }).ToList()
                        }).ToList()
                    }))).ToList()
                })
                .ToListAsync();

            return templates;
        }


        public async Task<List<HandoverTemplateDTO>> GetTemplatesByDesignationAsync(string designationId, string companyId)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                throw new ArgumentNullException(nameof(companyId));
            }

            // Get current date and time in UTC to compare with EffectiveDate
            var currentDateTime = DateTime.UtcNow;

            // Fetch all templates for the designation and company
            var templates = await _dbContext.HandoverTemplates
                .Where(t => t.DesigId == designationId && t.Desig.CompanyId == companyId && !t.IsDelete)
                .Include(t => t.Desig)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.Dept)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverTo)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverStages)
                        .ThenInclude(hs => hs.Categories)
                            .ThenInclude(c => c.Items)
                .ToListAsync();

            // Fetch the latest HandoverTemplateDetails for each designation
            var templateDetails = await _dbContext.HandoverTemplateDetails
                .Where(d => d.CompanyId == companyId && !d.IsDelete)
                .GroupBy(d => d.DesignationId)
                .Select(g => g.OrderByDescending(d => d.DateAdded).FirstOrDefault())
                .ToListAsync();

            // Filter templates based on details (in memory)
            var filteredTemplates = templates
                .Where(t =>
                {
                    var details = templateDetails.FirstOrDefault(d => d.DesignationId == t.DesigId);
                    if (details == null)
                    {
                        // No details exist, template is usable by default
                        return true;
                    }
                    else if (details.IsActive)
                    {
                        // Template is active, check if effective date is on or before current date
                        return details.EffectiveDate.HasValue ? details.EffectiveDate.Value <= currentDateTime : true;
                    }
                    else
                    {
                        // Template is inactive, check if effective date is after current date
                        // If effective date is null or in the future, template is still usable
                        return !details.EffectiveDate.HasValue || details.EffectiveDate.Value > currentDateTime;
                    }
                })
                .Select(t => new HandoverTemplateDTO
                {
                    Id = t.Id,
                    Designation = t.Desig.DesigName,
                    DesignationId = t.Desig.Id,
                    DesignationName = t.Desig.DesigName,
                    CompanyId = t.Desig.CompanyId,
                    Department = t.HandoverDepartments.Select(hd => new DepartmentDTO
                    {
                        Department = hd.Dept.DeptName,
                        Deadline = hd.Deadline,
                        HandoverTo = $"{hd.HandoverTo.EmployeeCode} {hd.HandoverTo.FirstName} {hd.HandoverTo.LastName}".Trim(),
                        HandoverDate = hd.HandoverDate,
                        Stages = hd.HandoverStages.Select(hs => new HandoverStageDto
                        {
                            StageType = hs.StageType,
                            DepartmentName = hd.Dept.DeptName,
                            DepartmentId = hd.Dept.Id,
                            Deadline = hd.Deadline,
                            HandoverToName = $"{hd.HandoverTo.EmployeeCode} {hd.HandoverTo.FirstName} {hd.HandoverTo.LastName}".Trim(),
                            HandoverToCode = hd.HandoverTo.EmployeeCode,
                            HandoverDate = hd.HandoverDate,
                            Categories = hs.Categories.Select(c => new HandoverCategoryDto
                            {
                                CategoryType = c.CategoryType,
                                CategoryName = c.CategoryType,
                                Items = c.Items.Select(i => new HandoverItemDto
                                {
                                    Name = i.DocType,
                                    File = i.DocPath
                                }).ToList()
                            }).ToList()
                        }).ToList()
                    }).ToList()
                })
                .ToList();

            return filteredTemplates;
        }


        public async Task<UserHandoverTemplate> SaveHandoverTemplateAsync(UserHandoverTemplateDTO templateData, string companyId)
        {
            // Validate input
            if (templateData == null)
                throw new ArgumentNullException(nameof(templateData), "Template data cannot be null");

            if (string.IsNullOrEmpty(templateData.EmployeeId))
                throw new ArgumentException("Employee ID cannot be null or empty", nameof(templateData.EmployeeId));

            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty", nameof(companyId));

            // Validate company
            var company = await _dbContext.Companys.FirstOrDefaultAsync(c => c.Id == companyId);
            if (company == null)
                throw new InvalidOperationException($"Company with ID '{companyId}' not found");

            // Validate employee
            var employee = await _dbContext.Employees.Where(e => e.Id == templateData.EmployeeId)
                .Select(e => new { e.Id })
                .FirstOrDefaultAsync();
            if (employee == null)
                throw new InvalidOperationException($"Employee with ID '{templateData.EmployeeId}' not found");

            // Validate designation - Modified to prioritize ID
            var designation = await _dbContext.Designations
                .FirstOrDefaultAsync(d =>
                    (!string.IsNullOrEmpty(templateData.DesignationId) && d.Id == templateData.DesignationId) ||
                    (string.IsNullOrEmpty(templateData.DesignationId) && d.DesigName == templateData.DesignationName));

            if (designation == null)
                throw new InvalidOperationException($"Designation with ID '{templateData.DesignationId}' or Name '{templateData.DesignationName}' not found");

            // Initialize template
            var handoverTemplate = new UserHandoverTemplate
            {
                EmpId = employee.Id,
                DesigId = designation.Id,
                CompanyId = companyId,
                HandoverDepartments = new List<UserHandoverDepartments>()
            };

            foreach (var deptData in templateData.Department)
            {
                // Validate department
                var department = await _dbContext.Departments
                    .FirstOrDefaultAsync(d => d.DeptName == deptData.Department && d.CompanyId == companyId);
                if (department == null)
                    throw new InvalidOperationException($"Department '{deptData.Department}' not found in company '{companyId}'");

                // Check if HandoverTo is provided at department level
                if (string.IsNullOrEmpty(deptData.HandoverTo))
                    throw new InvalidOperationException("Handover-to employee must be specified for department");

                var deadline = deptData.Deadline;
                var handoverDate = deptData.HandoverDate;

                // Validate handover-to employee
                var handoverToEmployee = await _dbContext.Employees
                    .Where(e => e.Id == deptData.HandoverTo)
                    .Select(e => new { e.Id })
                    .FirstOrDefaultAsync();
                if (handoverToEmployee == null)
                    throw new InvalidOperationException($"Handover-to employee with ID '{deptData.HandoverTo}' not found");

                var handoverDepartment = new UserHandoverDepartments
                {
                    DeptId = department.Id,
                    HandoverToId = handoverToEmployee.Id,
                    Deadline = deadline.ToUniversalTime(),
                    HandoverDate = handoverDate.ToUniversalTime(),
                    CompanyId = companyId,
                    HandoverStages = new List<UserHandoverStage>()
                };

                // Process stages
                foreach (var stageData in deptData.Stages)
                {
                    var stage = new UserHandoverStage
                    {
                        StageType = stageData.Stage,
                        CompanyId = companyId,
                        Categories = new List<UserHandoverCategory>()
                    };

                    foreach (var categoryData in stageData.Categories)
                    {
                        var category = new UserHandoverCategory
                        {
                            CategoryType = categoryData.Category,
                            CategoryPath = categoryData.CategoryPath,
                            CompanyId = companyId,
                            Items = new List<UserHandoverItems>()
                        };

                        foreach (var itemData in categoryData.Items)
                        {
                            // Check if HandoverTo is required at item level and validate
                            if (!string.IsNullOrEmpty(itemData.HandoverTo))
                            {
                                var itemHandoverToEmployee = await _dbContext.Employees
                                    .Where(e => e.Id == itemData.HandoverTo)
                                    .Select(e => new { e.Id })
                                    .FirstOrDefaultAsync();
                                if (itemHandoverToEmployee == null)
                                    throw new InvalidOperationException($"Handover-to employee with ID '{itemData.HandoverTo}' not found for item '{itemData.Name}'");
                            }

                            var existingDocument = await _dbContext.UserHandoverItems
                                .FirstOrDefaultAsync(d =>
                                    d.DocType == itemData.Name &&
                                    d.HandoverCategoryId == null);

                            var item = new UserHandoverItems
                            {
                                Id = Guid.NewGuid().ToString(),
                                DocType = itemData.Name,
                                DocPath = !string.IsNullOrEmpty(itemData.DocPath)
                                    ? itemData.DocPath
                                    : (existingDocument?.DocPath ?? string.Empty),
                                CompanyId = companyId,
                                HandoverStagesId = stage.Id,
                            };
                            category.Items.Add(item);
                        }
                        stage.Categories.Add(category);
                    }
                    handoverDepartment.HandoverStages.Add(stage);
                }
                handoverTemplate.HandoverDepartments.Add(handoverDepartment);
            }

            // Save to the database
            _dbContext.UserHandoverTemplates.Add(handoverTemplate);
            await _dbContext.SaveChangesAsync();

            return handoverTemplate;
        }


        public async Task<bool> SaveHandoverDocumentAsync(string employeeId, string designationId, string documentType, string filePath, string fileName, string companyId)
        {
            try
            {
                // Validate employee
                var employee = await _dbContext.Employees
                    .Where(e => e.Id == employeeId && e.CompanyId == companyId)
                    .Select(e => new { e.Id }) // Avoid other properties
                    .FirstOrDefaultAsync();

                if (employee == null)
                    throw new InvalidOperationException($"Employee with ID '{employeeId}' not found for company '{companyId}'");

                // Validate designation
                var designation = await _dbContext.Designations
                    .FirstOrDefaultAsync(d => d.Id == designationId && d.CompanyId == companyId);

                if (designation == null)
                    throw new InvalidOperationException($"Designation with ID '{designationId}' not found for company '{companyId}'");

                // Find the handover template for this employee
                var handoverTemplate = await _dbContext.UserHandoverTemplates
                    .Include(t => t.HandoverDepartments)
                        .ThenInclude(d => d.HandoverStages)
                            .ThenInclude(s => s.Categories)
                    .FirstOrDefaultAsync(t => t.EmpId == employeeId && t.CompanyId == companyId);

                if (handoverTemplate == null)
                    throw new InvalidOperationException($"No handover template found for employee '{employeeId}' in company '{companyId}'");

                // Try to find the most appropriate stage and category based on document type
                var matchingCategory = handoverTemplate.HandoverDepartments
                    .SelectMany(d => d.HandoverStages)
                    .SelectMany(s => s.Categories)
                    .FirstOrDefault(c => c.CategoryType.Equals(documentType, StringComparison.OrdinalIgnoreCase));

                // Create a new handover item
                var userHandoverItem = new UserHandoverItems
                {
                    Id = Guid.NewGuid().ToString(),
                    DocType = documentType,
                    DocPath = filePath,
                    HandoverCategoryId = matchingCategory?.Id,
                    CompanyId = companyId // Ensure the handover item is associated with the company
                };

                await _dbContext.UserHandoverItems.AddAsync(userHandoverItem);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.Error.WriteLine($"Error saving handover document: {ex.Message}");
                return false;
            }
        }

        public async Task<List<UserHandoverTemplateDTO>> GetHandoverTemplateByEmployeeIdAsync(string employeeId, string companyId)
        {
            return await _dbContext.UserHandoverTemplates
                .Include(t => t.Emp)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.Dept)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverTo)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverStages)
                        .ThenInclude(hs => hs.Categories)
                            .ThenInclude(c => c.Items)
                .Where(t => t.EmpId == employeeId && t.Emp.CompanyId == companyId)
                .OrderByDescending(t => t.DateAdded)
                .Take(1)
                .Select(t => new UserHandoverTemplateDTO
                {
                    Id = t.Id,
                    EmployeeId = t.EmpId,
                    CompanyId = t.Emp.CompanyId,
                    Designation = t.Desig.DesigName,
                    DesignationId = t.Desig.Id,
                    DesignationName = t.Desig.DesigName,
                    Department = t.HandoverDepartments.Select(hd => new UserHandoverDepartmentDTO
                    {
                        Department = hd.Dept.DeptName,
                        Deadline = hd.Deadline.ToLocalTime(),
                        HandoverTo = $"{hd.HandoverTo.EmployeeCode}  {hd.HandoverTo.FirstName} {hd.HandoverTo.LastName}",
                        HandoverDate = hd.HandoverDate.ToLocalTime(),
                        Stages = hd.HandoverStages.Select(hs => new UserHandoverStageDTO
                        {
                            Stage = hs.StageType,
                            Categories = hs.Categories.Select(c => new UserHandoverCategoryDTO
                            {
                                Category = c.CategoryType,
                                CategoryPath = c.CategoryPath, // Include category path
                                Items = c.Items.Select(i => new UserHandoverItemDTO
                                {
                                    Name = i.DocType,
                                    DocPath = i.DocPath,
                                    FileType = i.DocType
                                }).ToList()
                            }).ToList()
                        }).ToList()
                    }).ToList()
                }).ToListAsync();
        }


        public async Task<EditHandoverTemplateDto> GetHandoverTemplateByIdAsync(string id, string companyId)
        {
            var template = await _dbContext.HandoverTemplates
                .Where(t => t.CompanyId == companyId) // Add company filter here
                .Include(t => t.Desig)
                .Include(t => t.Emp)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.Dept)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverTo)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverStages)
                        .ThenInclude(hs => hs.Items)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverStages)
                        .ThenInclude(hs => hs.Categories)
                            .ThenInclude(hc => hc.Items)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (template == null)
            {
                return null;
            }

            return new EditHandoverTemplateDto
            {
                Id = template.Id,
                DesigId = template.DesigId,
                DesigName = template.Desig?.DesigName,
                EmpId = template.EmpId,
                EmpName = template.Emp?.FirstName + " " + template.Emp?.LastName,
                DateAdded = template.DateAdded,
                HandoverDepartments = template.HandoverDepartments?.Select(hd => new EditHandoverDepartmentDto
                {
                    DeptId = hd.DeptId,
                    DeptName = hd.Dept?.DeptName,
                    HandoverToId = hd.HandoverToId,
                    HandoverToName = hd.HandoverTo?.FirstName + " " + hd.HandoverTo?.LastName,
                    Deadline = hd.Deadline,
                    HandoverDate = hd.HandoverDate,
                    HandoverStages = hd.HandoverStages?.Select(hs => new EditHandoverStageDto
                    {
                        StageType = hs.StageType,
                        Items = hs.Items?.Select(i => new EditHandoverItemDto
                        {
                            DocType = i.DocType,
                            DocPath = i.DocPath
                        }).ToList(),
                        Categories = hs.Categories?.Select(c => new EditHandoverCategoryDto
                        {
                            CategoryType = c.CategoryType,
                            Items = c.Items?.Select(i => new EditHandoverItemDto
                            {
                                DocType = i.DocType,
                                DocPath = i.DocPath
                            }).ToList()
                        }).ToList()
                    }).ToList()
                }).ToList()
            };
        }



        public async Task<List<UserHandoverTemplateDTO>> GetEmployeeHandoverTemplatesAsync(string employeeId, string designationId, string companyId)
        {
            // First, find the most recent template ID for this employee/designation
            var latestTemplateId = await _dbContext.UserHandoverTemplates
                .Where(t => t.EmpId == employeeId && t.DesigId == designationId && t.CompanyId == companyId)
                .OrderByDescending(t => t.DateAdded) // Assuming you have a timestamp field like CreatedAt
                .Select(t => t.Id)
                .FirstOrDefaultAsync();

            // If no template exists, return empty list
            if (string.IsNullOrEmpty(latestTemplateId))
            {
                return new List<UserHandoverTemplateDTO>();
            }

            // Then retrieve only that specific template with all its related data
            return await _dbContext.UserHandoverTemplates
                .Include(t => t.Desig)
                .Include(t => t.Emp)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.Dept)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverTo)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverStages)
                        .ThenInclude(hs => hs.Categories)
                            .ThenInclude(c => c.Items)
                .Where(t => t.Id == latestTemplateId)
                .Select(t => new UserHandoverTemplateDTO
                {
                    Id = t.Id,
                    EmployeeId = t.EmpId,
                    DesignationId = t.DesigId,
                    DesignationName = t.Desig.DesigName,
                    CompanyId = t.CompanyId,
                    Department = t.HandoverDepartments.Select(hd => new UserHandoverDepartmentDTO
                    {
                        Department = hd.Dept.DeptName,
                        Deadline = hd.Deadline,
                        HandoverTo = hd.HandoverTo.EmployeeCode + " " + hd.HandoverTo.FirstName + " " + hd.HandoverTo.LastName,
                        HandoverDate = hd.HandoverDate,
                        Stages = hd.HandoverStages.Select(hs => new UserHandoverStageDTO
                        {
                            Stage = hs.StageType,
                            Categories = hs.Categories.Select(c => new UserHandoverCategoryDTO
                            {
                                Category = c.CategoryType,
                                CategoryPath = c.CategoryPath,
                                Items = c.Items.Select(i => new UserHandoverItemDTO
                                {
                                    Name = i.DocType,
                                    DocPath = i.DocPath,
                                    FileName = Path.GetFileName(i.DocPath)
                                }).ToList()
                            }).ToList()
                        }).ToList()
                    }).ToList()
                }).ToListAsync();
        }



        public async Task<HandoverTemplate> UpdateHandoverTemplateAsync(HandoverTemplateDTO templateData, string companyId)
        {
            if (templateData == null)
                throw new ArgumentNullException(nameof(templateData), "Template data cannot be null");

            // Validate company
            var company = await _dbContext.Companys
                .FirstOrDefaultAsync(c => c.Id == companyId);
            if (company == null)
                throw new InvalidOperationException($"Company with ID '{companyId}' not found");

            if (string.IsNullOrEmpty(templateData.DesignationId))
                throw new InvalidOperationException("Designation ID is required");

            // Validate designation using the ID instead of name
            var designation = await _dbContext.Designations
                .FirstOrDefaultAsync(d => d.Id == templateData.DesignationId);
            if (designation == null)
                throw new InvalidOperationException($"Designation with ID '{templateData.DesignationId}' not found");

            // Fetch the existing template
            var existingTemplate = await _dbContext.HandoverTemplates
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverStages)
                        .ThenInclude(hs => hs.Categories)
                            .ThenInclude(c => c.Items)
                .FirstOrDefaultAsync(t => t.Id == templateData.Id);

            if (existingTemplate == null)
                throw new InvalidOperationException($"Template with ID '{templateData.Id}' not found");

            // Update the template properties
            existingTemplate.DesigId = designation.Id;
            existingTemplate.HandoverDepartments = new List<HandoverDepartments>();

            // Process each department
            foreach (var deptData in templateData.Department)
            {
                // Validate department
                var department = await _dbContext.Departments
                    .FirstOrDefaultAsync(d => d.DeptName == deptData.Department && d.CompanyId == companyId);
                if (department == null)
                    throw new InvalidOperationException($"Department '{deptData.Department}' not found for the specified company");

                // Convert dates to UTC
                var deadlineUtc = deptData.Deadline.ToUniversalTime();
                var handoverDateUtc = deptData.HandoverDate.ToUniversalTime();

                // Validate handover employee
                var handoverToEmployee = await _dbContext.Employees
                    .Where(e => e.Id == deptData.HandoverTo)
                    .Select(e => new { e.Id })
                    .FirstOrDefaultAsync();
                if (handoverToEmployee == null)
                    throw new InvalidOperationException($"Handover employee with ID '{deptData.HandoverTo}' not found");

                // Create handover department
                var handoverDepartment = new HandoverDepartments
                {
                    HandoverTemplateId = existingTemplate.Id,
                    HandoverToId = handoverToEmployee.Id,
                    DeptId = department.Id,
                    Deadline = deadlineUtc,
                    HandoverDate = handoverDateUtc,
                    CompanyId = companyId,
                    HandoverStages = new List<HandoverStage>()
                };

                // Process stages
                foreach (var stageData in deptData.Stages)
                {
                    var stage = new HandoverStage
                    {
                        StageType = stageData.StageName,
                        HandoverDepartmentsId = handoverDepartment.Id,
                        CompanyId = companyId,
                        Items = null,
                        Categories = null
                    };

                    // Handle direct stage-level items
                    if (stageData.Items != null && stageData.Items.Any())
                    {
                        stage.Items = stageData.Items.Select(itemData => new HandoverItems
                        {
                            HandoverStagesId = stage.Id,
                            DocType = itemData.Name,
                            DocPath = itemData.File ?? string.Empty,
                            CompanyId = companyId,
                        }).ToList();
                    }

                    // Handle categories
                    if (stageData.Categories != null && stageData.Categories.Any())
                    {
                        stage.Categories = stageData.Categories.Select(categoryData =>
                        {
                            var category = new HandoverCategory
                            {
                                CategoryType = categoryData.CategoryName,
                                HandoverStageId = stage.Id,
                                CompanyId = companyId,
                                Items = null
                            };

                            if (categoryData.Items != null && categoryData.Items.Any())
                            {
                                category.Items = categoryData.Items.Select(itemData => new HandoverItems
                                {
                                    HandoverCategoryId = category.Id,
                                    HandoverStagesId = stage.Id,
                                    DocType = itemData.Name,
                                    DocPath = itemData.File ?? string.Empty,
                                    CompanyId = companyId,
                                }).ToList();
                            }

                            return category;
                        }).ToList();
                    }

                    if (!string.IsNullOrEmpty(stage.StageType))
                    {
                        handoverDepartment.HandoverStages.Add(stage);
                    }
                }

                if (handoverDepartment.HandoverStages.Any())
                {
                    existingTemplate.HandoverDepartments.Add(handoverDepartment);
                }
            }

            _dbContext.HandoverTemplates.Update(existingTemplate);
            await _dbContext.SaveChangesAsync();

            return existingTemplate;
        }

        public async Task CopyHandoverTemplateAsync(string templateId, string companyId)
        {
            if (string.IsNullOrEmpty(templateId))
                throw new ArgumentNullException(nameof(templateId));

            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentNullException(nameof(companyId));

            var sourceTemplate = await _dbContext.HandoverTemplates
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverStages)
                        .ThenInclude(hs => hs.Categories)
                            .ThenInclude(c => c.Items)
                .Include(t => t.HandoverDepartments)
                    .ThenInclude(hd => hd.HandoverStages)
                        .ThenInclude(hs => hs.Items)
                .FirstOrDefaultAsync(t => t.Id == templateId && t.CompanyId == companyId);

            if (sourceTemplate == null)
                throw new InvalidOperationException($"Template with ID '{templateId}' not found");

            var newTemplate = new HandoverTemplate
            {
                Id = Guid.NewGuid().ToString(),
                CompanyId = companyId,
                DesigId = sourceTemplate.DesigId,
                EmpId = sourceTemplate.EmpId,
                IsCopy = true,
                HandoverDepartments = new List<HandoverDepartments>()
            };

            foreach (var sourceDept in sourceTemplate.HandoverDepartments)
            {
                var newDept = new HandoverDepartments
                {
                    Id = Guid.NewGuid().ToString(),
                    DeptId = sourceDept.DeptId,
                    HandoverTemplateId = newTemplate.Id,
                    HandoverToId = sourceDept.HandoverToId,
                    Deadline = sourceDept.Deadline,
                    HandoverDate = sourceDept.HandoverDate,
                    CompanyId = companyId,
                    HandoverStages = new List<HandoverStage>()
                };

                foreach (var sourceStage in sourceDept.HandoverStages)
                {
                    var newStageId = Guid.NewGuid().ToString();

                    var newStage = new HandoverStage
                    {
                        Id = newStageId,
                        StageType = sourceStage.StageType,
                        HandoverDepartmentsId = newDept.Id,
                        CompanyId = companyId,
                        Items = sourceStage.Items?.Select(item => new HandoverItems
                        {
                            Id = Guid.NewGuid().ToString(),
                            DocType = item.DocType,
                            DocPath = item.DocPath,
                            HandoverStagesId = newStageId,
                            CompanyId = companyId
                        }).ToList(),
                        Categories = sourceStage.Categories?.Select(category =>
                        {
                            var newCategoryId = Guid.NewGuid().ToString();

                            return new HandoverCategory
                            {
                                Id = newCategoryId,
                                CategoryType = category.CategoryType,
                                HandoverStageId = newStageId,
                                CompanyId = companyId,
                                Items = category.Items?.Select(item => new HandoverItems
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    DocType = item.DocType,
                                    DocPath = item.DocPath,
                                    HandoverCategoryId = newCategoryId,
                                    HandoverStagesId = newStageId,
                                    CompanyId = companyId
                                }).ToList()
                            };
                        }).ToList()
                    };

                    newDept.HandoverStages.Add(newStage);
                }

                newTemplate.HandoverDepartments.Add(newDept);
            }

            _dbContext.HandoverTemplates.Add(newTemplate);
            await _dbContext.SaveChangesAsync();
        }

        public async Task SaveHandoverTemplateDetailsAsync(HandoverTemplateDetailsDTO detailsDto, string companyId)
        {
            if (string.IsNullOrEmpty(detailsDto.DesignationId))
            {
                throw new ArgumentException("DesignationId cannot be empty.");
            }

            try
            {
                // Always create a new record
                var details = new HandoverTemplateDetails
                {
                    Id = Guid.NewGuid().ToString(), // Generate new ID for each save
                    CompanyId = companyId,
                    DateAdded = DateTime.UtcNow,
                    DesignationId = detailsDto.DesignationId,
                    Purpose = detailsDto.Purpose,
                    EffectiveDate = detailsDto.EffectiveDate.HasValue
                        ? DateTime.SpecifyKind(detailsDto.EffectiveDate.Value, DateTimeKind.Utc)
                        : null,
                    IsActive = detailsDto.IsActive,
                    Remarks = detailsDto.Remarks,
                    Attachments = detailsDto.Attachment // Save comma-separated file paths
                };

                _dbContext.HandoverTemplateDetails.Add(details);
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Database error while saving template details.", ex);
            }
        }

        public async Task<HandoverTemplateDetails> GetHandoverTemplateDetailsAsync(string id, string companyId)
        {
            try
            {
                var latestTemplateDetails = await _dbContext.HandoverTemplateDetails
                    .Include(d => d.Designation)
                    .Where(d => d.Id == id && d.CompanyId == companyId && d.DesignationId != null)
                    .OrderByDescending(d => d.DateAdded)
                    .FirstOrDefaultAsync();

                return latestTemplateDetails;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving template details.", ex);
            }
        }

        // New method to get latest template details by DesignationId
        public async Task<HandoverTemplateDetails> GetHandoverTemplateDetailsByDesignationAsync(string designationId, string companyId)
        {
            try
            {
                var latestTemplateDetails = await _dbContext.HandoverTemplateDetails
                    .Include(d => d.Designation)
                    .Where(d => d.DesignationId == designationId && d.CompanyId == companyId)
                    .OrderByDescending(d => d.DateAdded)
                    .FirstOrDefaultAsync();

                return latestTemplateDetails;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving template details by designation.", ex);
            }
        }


    }
}