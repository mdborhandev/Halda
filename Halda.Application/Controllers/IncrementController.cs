using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.InkML;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class IncrementController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuditLogDbContext _auditContext;
        public IncrementController(IUnitOfWork unitOfWork, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _auditContext = auditContext;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetEligibleEmployees(DateTime startDate, DateTime endDate, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                // Convert to UTC
                startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
                endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);
                var startMonth = startDate.Month;
                var endMonth = endDate.Month;

                // Get active salary records with template and components
                var employeeSalaries = await _unitOfWork.empSalRepository.GetAsync(
                    token,
                    filter: es => es.CompanyId == companyId && es.IsActive == true,
                    include: es => es
                        .Include(s => s.Template)
                        .ThenInclude(t => t.SalaryTemplateComponents)
                        .ThenInclude(stc => stc.Component)
                );

                // Get all salary components for the company
                var salaryComponents = await _unitOfWork.salaryComponentRepository.GetAsync(
                    token,
                    filter: sc => sc.CompanyId == companyId && sc.IsActive
                );

                // Get only the employees who have salary records and meet the date criteria
                var employeeIds = employeeSalaries.Select(es => es.EmployeeId);
                var employees = await _unitOfWork.employeeRepository.GetAsync(
                    token,
                    filter: e => e.CompanyId == companyId &&
                                employeeIds.Contains(e.Id) &&
                                e.JoiningDate.HasValue &&
                                e.JoiningDate.Value.Month >= startMonth &&
                                e.JoiningDate.Value.Month <= endMonth &&
                                e.JoiningDate < startDate,
                    include: f => f
                        .Include(j => j.Department)
                        .Include(j => j.Designation)
                        .Include(j => j.Section)
                        .Include(j => j.Floor)
                        .Include(j => j.Line)
                );

                // Create dictionary for quick salary lookups
                var salaryDict = employeeSalaries.ToDictionary(es => es.EmployeeId);

                // Map employee data with their salary information
                var result = employees.Select(e =>
                {
                    var employeeData = new
                    {
                        id = e.Id,
                        empCode = e.EmployeeCode ?? "N/A",
                        empName = (e.FirstName + " " + e.LastName).Trim() ?? "N/A",
                        dtJoin = e.JoiningDate.HasValue ? e.JoiningDate.Value.ToString("yyyy-MM-dd") : "N/A",
                        designName = e.Designation?.DesigName ?? "N/A",
                        deptName = e.Department?.DeptName ?? "N/A",
                        secName = e.Section?.SecName ?? "N/A",
                        empType = e.EmployeeType ?? "N/A",
                        floor = e.Floor?.FloorName ?? "N/A",
                        line = e.Line?.LineName ?? "N/A"
                    };

                    var salary = salaryDict[e.Id];
                    var componentValues = new List<object>();

                    if (salary.Template != null)
                    {
                        var salaryProps = typeof(Emp_Sal).GetProperties()
                            .Where(p => p.Name.StartsWith("earn") ||
                                       p.Name.StartsWith("add") ||
                                       p.Name.StartsWith("ded") ||
                                       p.Name.Equals("base", StringComparison.OrdinalIgnoreCase));

                        foreach (var prop in salaryProps)
                        {
                            var value = (double?)prop.GetValue(salary) ?? 0.0;
                            if (value == 0) continue;

                            var templateComponent = salary.Template.SalaryTemplateComponents
                                .FirstOrDefault(stc =>
                                    stc.Component.ColumnName.Equals(prop.Name, StringComparison.OrdinalIgnoreCase));

                            if (templateComponent != null)
                            {
                                componentValues.Add(new
                                {
                                    componentId = templateComponent.ComponentId,
                                    componentName = templateComponent.Component.SalaryComponentName,
                                    columnName = prop.Name,
                                    value = value,
                                    formula = templateComponent.Formula,
                                    columnFormula = templateComponent.ColumnFormula,
                                    isFixed = templateComponent.IsFixedAmt,
                                    componentType = templateComponent.Component.CType,
                                    isBase = templateComponent.IsBase
                                });
                            }
                        }
                    }

                    return new
                    {
                        employeeData.id,
                        employeeData.empCode,
                        employeeData.empName,
                        employeeData.dtJoin,
                        employeeData.designName,
                        employeeData.deptName,
                        employeeData.secName,
                        employeeData.empType,
                        employeeData.floor,
                        employeeData.line,
                        salaryComponents = componentValues,
                        templateId = salary.TemplateId,
                        effectiveDate = salary.EffectiveDate,
                        isActive = salary.IsActive
                    };
                }).ToList();

                return Ok(new
                {
                    success = true,
                    data = result,
                    salaryComponents = salaryComponents.Select(sc => new
                    {
                        sc.SalaryComponentName,
                        sc.ColumnName,
                        //sc.IsFixed,
                        sc.CType,
                        sc.SalaryComponentShortName
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> FetchAllEmployee(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var employees = await _unitOfWork.empSalRepository.GetAsync(
                    token,
                    filter: e => e.CompanyId==companyId && e.IsActive==true && e.IsDelete==false,
                    include: e => e.Include(emp => emp.Employee)
                );

                var result = employees.Select(e => new
                {
                    value = e.EmployeeId,
                    text = $"{e.Employee.FirstName} {e.Employee.LastName}"
                })
                .OrderBy(e => e.text)
                .ToList();

                if (!result.Any())
                {
                    return Json(new
                    {
                        success = true,
                        data = new List<object>(),
                        message = "No employees found."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = result,
                    message = "Employees fetched successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeDetails(CancellationToken token, string empId)
        {
            try
            {
                var CompanyId = User.GetCompanyId();
                var UserId = User.GetUserId();
                var empdetail = await _unitOfWork.employeeRepository.GetAsync(token, filter: e => e.CompanyId == CompanyId && e.Id == empId, include: f => f.Include(j => j.Designation).Include(j => j.Section));

                var defaultConfirmationDate = new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);

                var result = empdetail.Select(e => new
                {
                    designation = e.Designation?.DesigName ?? "N/A",
                    designationId = e.Designation?.Id,
                    section = e.Section?.SecName ?? "N/A",
                    sectionId = e.Section?.Id,
                    empType = e.EmployeeType ?? "N/A",
                    confirmationDate = e.ConfirmationDate?.ToString("yyyy-MM-dd"),
                    isConfirmed = e.EmpStatus == "Confirmed" // Boolean flag for frontend

                });


                if (!result.Any())
                {
                    return Json(new
                    {
                        success = true,
                        data = new List<object>(),
                        message = "No employees found."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = result,
                    message = "Employees fetched successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> FetchAllDropdown(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var designations = await _unitOfWork.designationRepository.GetAsync(token, filter: d => d.CompanyId == companyId);
                var sections = await _unitOfWork.sectionRepository.GetAsync(token, filter: s => s.CompanyId == companyId);

                var designation = designations.Select(d => new
                {
                    value = d.Id,
                    text = d.DesigName
                }).OrderBy(e => e.text)
                .ToList();

                var section = sections.Select(s => new
                {
                    value = s.Id,
                    text = s.SecName
                }).OrderBy(e => e.text).ToList();



                return Json(new
                {
                    success = true,
                    designation = designation,
                    section = section,
                    message = "Data fetched successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryComponents(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Get active components with their template associations
                var components = await _unitOfWork.salaryComponentRepository.GetAsync(
                    token,
                    filter: sc => sc.CompanyId == companyId && sc.IsActive,
                    include: sc => sc
                        .Include(c => c.SalaryTemplateComponents)
                        .ThenInclude(stc => stc.Template)
                );

                var result = components.Select(sc => new
                {
                    id = sc.Id,
                    salaryComponentName = sc.SalaryComponentName,
                    columnName = sc.ColumnName,
                    componentType = sc.CType.ToString(), // This will be Earning, Deduction, or Addition
                    //isFixed = sc.IsFixed,
                    IsPF = sc.IsPF,
                    templates = sc.SalaryTemplateComponents
                        .Select(stc => new
                        {
                            templateId = stc.TemplateId,
                            templateName = stc.Template.TemplateName?.TemplateName ?? "N/A",
                            isBase = stc.IsBase,
                            formula = stc.Formula,
                            fixedAmount = stc.FixedAmount
                        })
                        .ToList()
                }).ToList();

                // Get a separate list of base components by template
                var baseComponentsByTemplate = components
                    .SelectMany(sc => sc.SalaryTemplateComponents)
                    .Where(stc => stc.IsBase)
                    .Select(stc => new
                    {
                        templateId = stc.TemplateId,
                        templateName = stc.Template.TemplateName?.TemplateName ?? "N/A",
                        componentId = stc.ComponentId,
                        componentName = stc.Component.SalaryComponentName,
                        columnName = stc.Component.ColumnName
                    })
                    .ToList();

                if (!result.Any())
                {
                    return Json(new
                    {
                        success = true,
                        data = new List<object>(),
                        baseComponents = new List<object>(),
                        message = "No salary components found."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = result,
                    baseComponents = baseComponentsByTemplate,
                    message = "Salary components fetched successfully."
                });
            }
            catch (Exception ex)
            {
                // Log the exception here if you have logging configured
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeSalaryComponents(string empId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                // Fetch active employee salary with Template
                var employeeSalary = (await _unitOfWork.empSalRepository.GetAsync(
                    token,
                    filter: e => e.EmployeeId == empId &&
                                e.CompanyId == companyId &&
                                e.IsActive == true,
                    include: f => f
                        .Include(x => x.Employee)
                        .Include(x => x.Template)
                            .ThenInclude(t => t.TemplateName)
                        .Include(x => x.Template)
                            .ThenInclude(t => t.SalaryTemplateComponents)
                                .ThenInclude(stc => stc.Component)
                )).FirstOrDefault();

                if (employeeSalary == null)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No active salary record found for this employee. Please set up their salary first."
                    });
                }

                // Get the template components directly from the loaded navigation property
                var templateComponents = employeeSalary.Template?.SalaryTemplateComponents ?? new List<SalaryTemplateComponent>();

                var salaryComponents = new List<SalaryComponentDetailDto>();

                // Get properties (earn1, add1, ded1, etc.)
                var properties = typeof(Emp_Sal).GetProperties()
                    .Where(p => p.Name.StartsWith("earn") ||
                               p.Name.StartsWith("add") ||
                               p.Name.StartsWith("ded") ||
                               p.Name.Equals("base", StringComparison.OrdinalIgnoreCase));

                foreach (var prop in properties)
                {
                    var value = (double?)prop.GetValue(employeeSalary) ?? 0.0;

                    // Only process if there's a value or if it's a fixed component
                    var templateComponent = templateComponents.FirstOrDefault(tc =>
                        tc.Component != null &&
                        tc.Component.ColumnName.Equals(prop.Name, StringComparison.OrdinalIgnoreCase));

                    if (templateComponent != null && (value != 0 || templateComponent.IsFixedAmt==true))
                    {
                        salaryComponents.Add(new SalaryComponentDetailDto
                        {
                            ComponentId = templateComponent.ComponentId,
                            ComponentName = templateComponent.Component.SalaryComponentName,
                            ColumnName = prop.Name,
                            ComponentType = templateComponent.Component.CType,
                            Value = value,
                            Formula = templateComponent.Formula,
                            ColumnFormula = templateComponent.ColumnFormula,
                            IsFixed = templateComponent.IsFixedAmt,
                            IsBase = templateComponent.IsBase,
                            TemplateId = employeeSalary.TemplateId
                        });
                    }
                }

                // Order components by type and name
                var orderedComponents = salaryComponents
                    .OrderBy(sc => sc.ComponentType)
                    .ThenBy(sc => sc.ComponentName)
                    .ToList();

                return Ok(new
                {
                    success = true,
                    data = orderedComponents,
                    templateName = employeeSalary.Template?.TemplateName?.TemplateName,
                    message = "Success."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployeeSalaryComponents([FromBody] SalaryComponentUpdateRequest request, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var templateId = "";
                // Validate employee exists
                var employee = await _unitOfWork.employeeRepository
                    .GetAsync(token, filter: e => e.Id == request.EmployeeId);
                if (employee == null)
                {
                    return Json(new { success = false, message = "Employee not found" });
                }

                // Instead of getting all active components and then updating them individually,
                // we'll update only those components that correspond to the new request
                var componentsToUpdate = await _unitOfWork.empSalComponentRepository
                    .GetAsync(token, filter: esc =>
                        esc.EmployeeId == request.EmployeeId &&
                        esc.IsActive == true &&
                        request.Components.Select(c => c.SalaryComponentId).Contains(esc.SalaryComponentId));

                // Deactivate matching components
                foreach (var component in componentsToUpdate)
                {
                    templateId = component.TemplateId;
                    component.IsActive = false;
                    component.IsDelete = true;
                    await _unitOfWork.empSalComponentRepository.EditAsync(component);
                }

                // Create new components in bulk
                var newComponents = request.Components.Select(c => new Emp_Sal_Component
                {
                    EmployeeId = request.EmployeeId,
                    SalaryComponentId = c.SalaryComponentId.Trim(),
                    Amount = c.Amount,
                    EffectiveDate = DateOnly.FromDateTime(request.EffectiveDate),
                    IsActive = true,
                    CompanyId = companyId,
                    TemplateId = templateId

                }).ToList();

                // Add new components
                foreach (var component in newComponents)
                {
                    await _unitOfWork.empSalComponentRepository.AddAsync(component);
                }

                // Save all changes in one transaction
                await _unitOfWork.SaveAsync(token);

                return Json(new { success = true, message = "Salary components updated successfully" });
            }
            catch (Exception ex)
            {
                // Log the actual exception
                Console.WriteLine($"Error in UpdateEmployeeSalaryComponents: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return Json(new { success = false, message = "An error occurred while updating salary components" });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> SaveIncrement([FromBody] Increment increment, CancellationToken token)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();

        //        // Validate employee exists
        //        var employee = await _unitOfWork.employeeRepository
        //            .GetAsync(token, filter: e => e.Id == increment.EmployeeId);
        //        if (employee == null)
        //        {
        //            return Json(new { success = false, message = "Employee not found" });
        //        }

        //        increment.CompanyId = companyId;

        //        // Get employee for updates
        //        var emp = (await _unitOfWork.employeeRepository
        //            .GetAsync(token, filter: e => e.Id == increment.EmployeeId)).FirstOrDefault();

        //        if (emp != null)
        //        {
        //            // Convert DateOnly to UTC DateTime for PostgreSQL
        //            var effectiveDateTime = DateTime.SpecifyKind(
        //                increment.EffectiveDate.ToDateTime(TimeOnly.MinValue),
        //                DateTimeKind.Utc
        //            );

        //            // Update increment date for increment types
        //            if (increment.Type == IncrementType.Increment ||
        //                increment.Type == IncrementType.IncrementAndPromotion ||
        //                increment.Type == IncrementType.IncrementAndConfirmation)
        //            {
        //                emp.IncrementDate = effectiveDateTime;
        //            }

        //            // Update confirmation date for confirmation types
        //            if (increment.Type == IncrementType.Confirmation ||
        //                increment.Type == IncrementType.IncrementAndConfirmation)
        //            {
        //                emp.ConfirmationDate = effectiveDateTime;
        //                emp.EmpStatus = "Confirmed"; 
        //            }

        //            // Handle promotion changes
        //            if (increment.Type == IncrementType.Promotion ||
        //                increment.Type == IncrementType.IncrementAndPromotion)
        //            {
        //                // Store old values in the increment record for history
        //                increment.OldDesignationId = emp.DesignationId;
        //                increment.OldSectionId = emp.SectionId;
        //                increment.OldEmployeeType = emp.EmployeeType;


        //                if (!string.IsNullOrEmpty(increment.NewDesignationId))
        //                {
        //                    emp.DesignationId = increment.NewDesignationId;
        //                }
        //                else
        //                {
        //                    // Set null instead of empty string to avoid FK constraint violation
        //                    increment.NewDesignationId = null;
        //                }


        //                if (!string.IsNullOrEmpty(increment.NewSectionId))
        //                {
        //                    emp.SectionId = increment.NewSectionId;
        //                }
        //                else
        //                {
        //                    increment.NewSectionId = null;
        //                }

        //                if (!string.IsNullOrEmpty(increment.NewEmployeeType))
        //                {
        //                    emp.EmployeeType = increment.NewEmployeeType;
        //                }
        //                else
        //                {
        //                    increment.NewEmployeeType = null;
        //                }

        //                emp.PromotionDate = effectiveDateTime;
        //            }

        //            await _unitOfWork.employeeRepository.EditAsync(emp);
        //        }

        //        // Add the increment record
        //        await _unitOfWork.incrementRepository.AddAsync(increment);

        //        // Save all changes
        //        await _unitOfWork.SaveAsync(token);

        //        return Json(new { success = true, data = increment });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "An error occurred while saving the record" });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> SaveIncrement([FromBody] Increment increment, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = !string.IsNullOrEmpty(increment.Id);

                if (isUpdate)
                {
                    // Update case — existing increment
                    var existingIncrement = await _unitOfWork.incrementRepository.GetByIdAsync(increment.Id, token);
                    if (existingIncrement != null)
                    {
                        oldDetached = JsonSerializer.Deserialize<Increment>(
                            JsonSerializer.Serialize(existingIncrement, jsonOptions), jsonOptions
                        );
                    }
                }

                // Validate employee exists
                var employee = await _unitOfWork.employeeRepository
                    .GetAsync(token, filter: e => e.Id == increment.EmployeeId);
                if (employee == null)
                {
                    return Json(new { success = false, message = "Employee not found" });
                }

                increment.CompanyId = companyId;

                // Get employee for updates
                var emp = (await _unitOfWork.employeeRepository
                    .GetAsync(token, filter: e => e.Id == increment.EmployeeId)).FirstOrDefault();

                if (emp != null)
                {
                    // Convert DateOnly to UTC DateTime for PostgreSQL
                    var effectiveDateTime = DateTime.SpecifyKind(
                        increment.EffectiveDate.ToDateTime(TimeOnly.MinValue),
                        DateTimeKind.Utc
                    );

                    // Update increment date for increment types
                    if (increment.Type == IncrementType.Increment ||
                        increment.Type == IncrementType.IncrementAndPromotion ||
                        increment.Type == IncrementType.IncrementAndConfirmation)
                    {
                        emp.IncrementDate = effectiveDateTime;
                    }

                    // Update confirmation date for confirmation types
                    if (increment.Type == IncrementType.Confirmation ||
                        increment.Type == IncrementType.IncrementAndConfirmation)
                    {
                        emp.ConfirmationDate = effectiveDateTime;
                        emp.EmpStatus = "Confirmed";
                    }

                    // Handle promotion changes
                    if (increment.Type == IncrementType.Promotion ||
                        increment.Type == IncrementType.IncrementAndPromotion)
                    {
                        // Store old values in the increment record for history
                        increment.OldDesignationId = emp.DesignationId;
                        increment.OldSectionId = emp.SectionId;
                        increment.OldEmployeeType = emp.EmployeeType;

                        if (!string.IsNullOrEmpty(increment.NewDesignationId))
                        {
                            emp.DesignationId = increment.NewDesignationId;
                        }
                        else
                        {
                            increment.NewDesignationId = null;
                        }

                        if (!string.IsNullOrEmpty(increment.NewSectionId))
                        {
                            emp.SectionId = increment.NewSectionId;
                        }
                        else
                        {
                            increment.NewSectionId = null;
                        }

                        if (!string.IsNullOrEmpty(increment.NewEmployeeType))
                        {
                            emp.EmployeeType = increment.NewEmployeeType;
                        }
                        else
                        {
                            increment.NewEmployeeType = null;
                        }

                        emp.PromotionDate = effectiveDateTime;
                    }

                    await _unitOfWork.employeeRepository.EditAsync(emp);
                }

                // Add the increment record
                await _unitOfWork.incrementRepository.AddAsync(increment);

                // Save all changes
                await _unitOfWork.SaveAsync(token);

                
                var newDetached = JsonSerializer.Deserialize<Increment>(
                    JsonSerializer.Serialize(increment, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "Increment",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {increment.EmployeeId ?? "N/A"} | Type: {increment.Type.ToString() ?? "N/A"}"
                );

                return Json(new { success = true, data = increment });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while saving the record" });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetIncrementPromotionData()
        {
            try
            {
                var companyId = User.GetCompanyId();
                var records = await _unitOfWork.incrementRepository.GetAllIncrementsWithEmployee(companyId);

                var employeeData = records
                    .GroupBy(r => r.EmployeeId)
                    .Select(group =>
                    {
                        var employee = group.First().Employee;
                        return new
                        {
                            employeeName = employee != null
                                ? $"{employee.FirstName} {employee.LastName}"
                                : "Unknown",
                            employeeId = group.Key,
                            details = group.Select(r => new
                            {
                                id = r.Id.ToString(),
                                type = r.Type.ToString(),
                                effectiveDate = r.EffectiveDate, // Updated property name
                                isAmount = r.IsAmount,
                                isPercentage = r.IsPercentage,
                                isBulk = r.IsBulk,
                                amount = r.Amount,
                                percentage = r.Percentage,
                                oldbase = r.OldBase,
                                newbase = r.NewBase,
                                finalSalary = r.FinalSalary,
                                oldDesignation = r.OldDesignation?.DesigName ?? "",
                                newDesignation = r.NewDesignation?.DesigName ?? "",
                                oldSection = r.OldSection?.SecName ?? "",
                                newSection = r.NewSection?.SecName ?? "",
                                oldEmployeeType = r.OldEmployeeType ?? "",
                                newEmployeeType = r.NewEmployeeType ?? ""
                            })
                            .OrderByDescending(x => x.effectiveDate)
                        };
                    })
                    .ToList();

                return Json(employeeData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while fetching the data: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRecord(string recordId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Get the record
                var record = await _unitOfWork.incrementRepository.GetByIdAsync(recordId, cancellationToken);
                if (record == null)
                    return NotFound("Record not found");

                // Handle salary reversion for increment types
                if (record.Type == IncrementType.Increment ||
                    record.Type == IncrementType.IncrementAndPromotion ||
                    record.Type == IncrementType.IncrementAndConfirmation)
                {
                    await RevertSalaryComponents(record, cancellationToken);
                }

                // Handle employee details and date reversion
                await RevertEmployeeDetails(record, cancellationToken);

                // Delete the record
                await _unitOfWork.incrementRepository.SoftDeleteAsync(record);

                // Save all changes
                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok("Record deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while deleting the record: {ex.Message}");
            }
        }

        private async Task RevertSalaryComponents(Increment record, CancellationToken cancellationToken)
        {
            // Get current active components
            var currentComponents = await _unitOfWork.empSalComponentRepository.GetByConditionAsync(
                x => x.EmployeeId == record.EmployeeId && x.IsActive,
                cancellationToken);

            // Get previous components before the effective date
            var previousComponents = await _unitOfWork.empSalComponentRepository.Find(
                x => x.EmployeeId == record.EmployeeId &&
                     x.IsActive == false &&
                     x.EffectiveDate < record.EffectiveDate);

            if (previousComponents == null || !previousComponents.Any())
            {
                throw new InvalidOperationException("No previous salary components found. Cannot revert the increment.");
            }

            // Get salary components details
            var salaryComponents = await _unitOfWork.salaryComponentRepository.GetAllAsync(cancellationToken);
            var componentDict = salaryComponents.ToDictionary(x => x.Id);

            // Get most recent previous components
            var mostRecentPreviousComponents = previousComponents
                .GroupBy(x => x.SalaryComponentId)
                .Select(g => g.OrderByDescending(x => x.EffectiveDate).First())
                .ToList();

            if (!mostRecentPreviousComponents.Any())
            {
                throw new InvalidOperationException("No valid previous salary components found. Cannot revert the increment.");
            }

            // Get current emp_sal
            var currentEmpSal = await _unitOfWork.empSalRepository.Single(
                x => x.EmployeeId == record.EmployeeId && x.IsActive == true);

            if (currentEmpSal == null)
                throw new InvalidOperationException("Current salary record not found");

            // Revert salary components
            foreach (var component in currentComponents)
            {
                component.IsActive = false;
                component.IsDelete = true;
                await _unitOfWork.empSalComponentRepository.EditAsync(component);
            }

            foreach (var component in mostRecentPreviousComponents)
            {
                component.IsActive = true;
                component.IsDelete = false;
                await _unitOfWork.empSalComponentRepository.EditAsync(component);
            }

            // Calculate and save reverted salary
            var componentValues = new List<ComponentValue>();
            double baseValue = record.OldBase ?? currentEmpSal.Base;
            double maxEarning = 0;
            double totalAdditions = 0;
            double totalDeductions = 0;

            foreach (var comp in mostRecentPreviousComponents)
            {
                if (componentDict.TryGetValue(comp.SalaryComponentId, out var salaryComponent))
                {
                    componentValues.Add(new ComponentValue
                    {
                        Id = comp.SalaryComponentId,
                        Column = salaryComponent.ColumnName,
                        Value = comp.Amount
                    });

                    if (salaryComponent.CType == ComponentType.Earning)
                    {
                        maxEarning = Math.Max(maxEarning, comp.Amount);
                    }
                    else if (salaryComponent.CType == ComponentType.Addition)
                    {
                        totalAdditions += comp.Amount;
                    }
                    else if (salaryComponent.CType == ComponentType.Deduction)
                    {
                        totalDeductions += comp.Amount;
                    }
                }
            }

            double final = maxEarning + totalAdditions - totalDeductions;

            await _unitOfWork.empSalRepository.SaveEmployeeSalaryAsync(
                record.EmployeeId,
                currentEmpSal.TemplateId,
                record.OldBase ?? currentEmpSal.Base,
                componentValues,
                final,
                currentEmpSal.CompanyId
            );
        }

        private async Task RevertEmployeeDetails(Increment record, CancellationToken cancellationToken)
        {
            var employee = (await _unitOfWork.employeeRepository
                .GetAsync(cancellationToken, filter: e => e.Id == record.EmployeeId))
                .FirstOrDefault();

            if (employee == null) return;

            // Default date for when no previous records exist
            var defaultDate = new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Handle increment date reversion
            if (record.Type == IncrementType.Increment ||
                record.Type == IncrementType.IncrementAndPromotion ||
                record.Type == IncrementType.IncrementAndConfirmation)
            {
                employee.IncrementDate = await GetPreviousIncrementDate(record.EmployeeId, record.EffectiveDate, cancellationToken)
                                        ?? defaultDate;
            }

            // Handle confirmation date reversion
            if (record.Type == IncrementType.Confirmation ||
                record.Type == IncrementType.IncrementAndConfirmation)
            {
                employee.ConfirmationDate = await GetPreviousConfirmationDate(record.EmployeeId, record.EffectiveDate, cancellationToken)
                                          ?? defaultDate;
                employee.EmpStatus = "Probation";
            }

            // Handle promotion details and date reversion
            if (record.Type == IncrementType.Promotion || record.Type == IncrementType.IncrementAndPromotion)
            {
                // Revert to old designation and section
                if (!string.IsNullOrEmpty(record.OldDesignationId))
                {
                    employee.DesignationId = record.OldDesignationId;
                }
                if (!string.IsNullOrEmpty(record.OldSectionId))
                {
                    employee.SectionId = record.OldSectionId;
                }
                if (!string.IsNullOrEmpty(record.OldEmployeeType))
                {
                    employee.EmployeeType = record.OldEmployeeType;
                }

                employee.PromotionDate = await GetPreviousPromotionDate(record.EmployeeId, record.EffectiveDate, cancellationToken)
                                       ?? defaultDate;
            }

            await _unitOfWork.employeeRepository.EditAsync(employee);
        }

        private async Task<DateTime?> GetPreviousIncrementDate(string employeeId, DateOnly currentDate, CancellationToken cancellationToken)
        {
            var previousIncrements = await _unitOfWork.incrementRepository.GetByConditionAsync(
                x => x.EmployeeId == employeeId &&
                     (x.Type == IncrementType.Increment ||
                      x.Type == IncrementType.IncrementAndPromotion ||
                      x.Type == IncrementType.IncrementAndConfirmation) &&
                     x.EffectiveDate < currentDate &&
                     x.IsDelete == false,
                cancellationToken);

            if (previousIncrements != null && previousIncrements.Any())
            {
                var mostRecentIncrement = previousIncrements
                    .OrderByDescending(x => x.EffectiveDate)
                    .First();

                return DateTime.SpecifyKind(
                    mostRecentIncrement.EffectiveDate.ToDateTime(TimeOnly.MinValue),
                    DateTimeKind.Utc
                );
            }

            return null; // Will use default date
        }

        private async Task<DateTime?> GetPreviousPromotionDate(string employeeId, DateOnly currentDate, CancellationToken cancellationToken)
        {
            var previousPromotions = await _unitOfWork.incrementRepository.GetByConditionAsync(
                x => x.EmployeeId == employeeId &&
                     (x.Type == IncrementType.Promotion || x.Type == IncrementType.IncrementAndPromotion) &&
                     x.EffectiveDate < currentDate &&
                     x.IsDelete == false,
                cancellationToken);

            if (previousPromotions != null && previousPromotions.Any())
            {
                var mostRecentPromotion = previousPromotions
                    .OrderByDescending(x => x.EffectiveDate)
                    .First();

                return DateTime.SpecifyKind(
                    mostRecentPromotion.EffectiveDate.ToDateTime(TimeOnly.MinValue),
                    DateTimeKind.Utc
                );
            }

            return null; // Will use default date
        }

        private async Task<DateTime?> GetPreviousConfirmationDate(string employeeId, DateOnly currentDate, CancellationToken cancellationToken)
        {
            var previousConfirmations = await _unitOfWork.incrementRepository.GetByConditionAsync(
                x => x.EmployeeId == employeeId &&
                     (x.Type == IncrementType.Confirmation || x.Type == IncrementType.IncrementAndConfirmation) &&
                     x.EffectiveDate < currentDate &&
                     x.IsDelete == false,
                cancellationToken);

            if (previousConfirmations != null && previousConfirmations.Any())
            {
                var mostRecentConfirmation = previousConfirmations
                    .OrderByDescending(x => x.EffectiveDate)
                    .First();

                return DateTime.SpecifyKind(
                    mostRecentConfirmation.EffectiveDate.ToDateTime(TimeOnly.MinValue),
                    DateTimeKind.Utc
                );
            }

            return null; // Will use default date
        }

        //[HttpPost]
        //public async Task<IActionResult> SaveBulkIncrement([FromBody] List<Increment> increments, CancellationToken token)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();

        //        // Validate all employees exist
        //        var employeeIds = increments.Select(i => i.EmployeeId).ToList();
        //        var employees = await _unitOfWork.employeeRepository
        //            .GetAsync(token, filter: e => employeeIds.Contains(e.Id));

        //        if (employees.Count() != employeeIds.Count)
        //        {
        //            return Json(new { success = false, message = "One or more employees not found" });
        //        }

        //        // Set company ID for all increments
        //        foreach (var increment in increments)
        //        {
        //            increment.CompanyId = companyId;
        //        }

        //        // Add all increment records
        //        await _unitOfWork.incrementRepository.AddRangeAsync(increments);

        //        // Save all changes
        //        await _unitOfWork.SaveChangesAsync(token);

        //        return Json(new { success = true, data = increments });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error
        //        //_logger.LogError(ex, "Error saving bulk increments");
        //        return Json(new { success = false, message = "An error occurred while saving the increments" });
        //    }
        //}

    }
}
