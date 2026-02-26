using DocumentFormat.OpenXml.InkML;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class PayrollController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly AuditLogDbContext _auditContext;
        public PayrollController(IUnitOfWork unitOfWork, IConfiguration configuration, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _auditContext = auditContext;
        }
        public IActionResult Index()
        {
            var company = _unitOfWork.companyRepository.GetById(User.GetCompanyId());
            ViewBag.companyName = company?.CompanyName;
            return View();
        }
  
        [HttpGet]
        public IActionResult Individual_details(string empId = null)
        {
            ViewBag.employeeId = empId;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartmentEmployeeCount(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                // Get all active departments
                var departments = await _unitOfWork.departmentRepository.GetAsync(
                    filter: d => !d.IsDelete && d.CompanyId==companyId,
                    orderBy: null,
                    include: null,
                    isTrackingOff: true);

                // Get employee counts by department using the repository method
                var employeeCounts = await _unitOfWork.employeeRepository.GetAsync<object>(
                    selector: g => new { DepartmentId = g.DepartmentId, Count = 1 },
                    predicate: e => e.IsActive && !e.IsDelete && e.CompanyId == companyId,
                    orderBy: null,
                    include: null,
                    disableTracking: true,
                    cancellationToken: token);

                // Group and count employees by department
                var groupedEmployeeCounts = employeeCounts
                    .Where(x => ((dynamic)x).DepartmentId != null)
                    .GroupBy(x => ((dynamic)x).DepartmentId)
                    .ToDictionary(g => g.Key, g => g.Count());

                // Create result with all departments and their employee counts
                var result = departments.Select(dept => new
                {
                    Department = dept.DeptName,
                    Employees = groupedEmployeeCounts.ContainsKey(dept.Id) ? groupedEmployeeCounts[dept.Id] : 0,
                    GrossSalary = "N/A",
                    TotalOTAmt = "N/A",
                    OTHour = "N/A",
                    AttBonus = "N/A",
                    ConvAllow = "N/A",
                    FoodAllow = "N/A",
                    OtherAllow = "N/A",
                    NetAmount = "N/A",
                    Absent = "N/A",
                    PF = "N/A",
                    Adv = "N/A",
                    OtherDeduct = "N/A",
                    Stamp = "N/A",
                    LunchDeduct = "N/A",
                    TotalDeduct = "N/A",
                    NetPayable = "N/A"
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Payroll/CalculateEmployeeSalary")]
        public async Task<IActionResult> CalculateEmployeeSalary([FromBody] SalaryCalculationRequest request)
        {
            try
            {
                var companyId =  User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("Company ID not found");
                }

                if (request == null || string.IsNullOrEmpty(request.EmployeeId))
                {
                    return BadRequest("Invalid request data");
                }

                var result = await _unitOfWork.empSalCalculationRepository.CalculateEmployeeSalaryAsync(
                  request.EmployeeId,
                  request.BaseValue,
                  request.Components,
                  request.FixedComponents,  
                  companyId
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the error
                return StatusCode(500, new { message = $"Error calculating salary: {ex.Message}" });
            }
        }

        //[HttpPost]
        //[Route("Payroll/SaveEmployeeSalary")]
        //public async Task<IActionResult> SaveEmployeeSalary([FromBody] SaveSalaryRequest request)
        //{
        //    try
        //    {
        //        var companyId =  User.GetCompanyId();
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return BadRequest("Company ID not found");
        //        }

        //        if (request == null || string.IsNullOrEmpty(request.EmployeeId))
        //        {
        //            return BadRequest("Invalid request data");
        //        }

        //        await _unitOfWork.empSalRepository.SaveEmployeeSalaryAsync(
        //            request.EmployeeId,
        //            request.TemplateId,
        //            request.Base,
        //            request.Components,
        //            request.Final,
        //            companyId
        //        );

        //        return Ok(new { message = "Salary saved successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error
        //        return StatusCode(500, new { message = $"Error saving salary: {ex.Message}" });
        //    }
        //}


        [HttpPost]
        [Route("Payroll/SaveEmployeeSalary")]
        public async Task<IActionResult> SaveEmployeeSalary([FromBody] SaveSalaryRequest request, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("Company ID not found");
                }

                if (request == null || string.IsNullOrEmpty(request.EmployeeId))
                {
                    return BadRequest("Invalid request data");
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                
                var newDetached = JsonSerializer.Deserialize<SaveSalaryRequest>(
                    JsonSerializer.Serialize(request, jsonOptions), jsonOptions
                );

                
                await _unitOfWork.empSalRepository.SaveEmployeeSalaryAsync(
                    request.EmployeeId,
                    request.TemplateId,
                    request.Base,
                    request.Components,
                    request.Final,
                    companyId
                );

                // Save changes to the database
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmployeeSalary",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {request.EmployeeId ?? "N/A"} | TemplateId: {request.TemplateId ?? "N/A"} | Final Salary: {request.Final}"
                );

                return Ok(new { message = "Salary saved successfully" });
            }
            catch (Exception ex)
            {
                // Log the error
                return StatusCode(500, new { message = $"Error saving salary: {ex.Message}" });
            }
        }
        [HttpPost]
        public async Task<IActionResult> SaveEmployeeComponentSalary([FromBody] SaveSalaryRequest saveData,CancellationToken token)
        {
            try
            {
                // Deactivate existing components
                await _unitOfWork.empSalComponentRepository.DeactivateExistingComponents(saveData.EmployeeId); 

                // Create new component records
                var newComponents = saveData.Components.Select(comp => new Emp_Sal_Component
                {
                    Id = Guid.NewGuid().ToString(),
                    EmployeeId = saveData.EmployeeId, 
                    SalaryComponentId = comp.Id,
                    Amount = comp.Value,
                    EffectiveDate = saveData.EffectiveDate?? DateOnly.FromDateTime(DateTime.UtcNow),
                    IsActive = true,
                    CompanyId = User.GetCompanyId(), 
                    IsDelete = false,
                    TemplateId=saveData.TemplateId,
                    DateAdded = DateTime.UtcNow
                }).ToList();

                await _unitOfWork.empSalComponentRepository.AddRangeAsync(newComponents);
                await _unitOfWork.SaveAsync(token);

                return Json(new { success = true, message = "Salary data saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }


        [HttpPost]
        [Route("Payroll/BatchSaveEmployeeSalary")]
        public async Task<IActionResult> BatchSaveEmployeeSalary([FromBody] BatchSalaryRequest request, CancellationToken token)
        {
            try
            {
                if (request == null || request.Employees == null || !request.Employees.Any())
                {
                    return BadRequest("Invalid request data or no employees provided");
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("Company ID not found");
                }

                // Process in chunks to avoid timeout/memory issues (adjust chunk size as needed)
                const int chunkSize = 100;
                var results = new List<EmployeeSalaryResult>();

              
             

                for (int i = 0; i < request.Employees.Count; i += chunkSize)
                {
                    var chunk = request.Employees.Skip(i).Take(chunkSize).ToList();

                    // Use the repository to process the batch
                    var chunkResults = await _unitOfWork.empSalRepository.ProcessEmployeeSalaryBatchAsync(
                        chunk,
                        companyId,
                        request.TemplateId,
                        request.EffectiveDate,
                        token);

                    results.AddRange(chunkResults);

                    // Give the server a small breather between chunks if needed
                    if (i + chunkSize < request.Employees.Count)
                    {
                        await Task.Delay(100, token);
                    }
                }

                return Ok(new
                {
                    message = "Salary assignments processed",
                    totalCount = request.Employees.Count,
                    successCount = results.Count(r => r.Success),
                    failedCount = results.Count(r => !r.Success),
                    failedEmployees = results.Where(r => !r.Success).Select(r => new { r.EmployeeId, r.Error })
                });
            }
           
            catch (Exception ex)
            {
                // Log the general error
                return StatusCode(500, new { message = $"Error processing batch salary assignments: {ex.Message}" });
            }
        }

        private void ResetComponentProperties(Emp_Sal salaryRecord)
        {
            // Get all numeric properties except Base and Final
            var componentPropertyNames = typeof(Emp_Sal).GetProperties()
                .Where(p => (p.PropertyType == typeof(double?) || p.PropertyType == typeof(double)) &&
                       p.Name.ToLower() != "base" && p.Name.ToLower() != "final")
                .Select(p => p.Name)
                .ToList();

            // Reset each component property to null
            foreach (var propName in componentPropertyNames)
            {
                typeof(Emp_Sal).GetProperty(propName)?.SetValue(salaryRecord, null);
            }
        }

        private void SetComponentProperty(Emp_Sal salaryRecord, string propertyName, double value)
        {
            var propertyInfo = typeof(Emp_Sal).GetProperty(propertyName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (propertyInfo != null &&
                (propertyInfo.PropertyType == typeof(double) || propertyInfo.PropertyType == typeof(double?)))
            {
                propertyInfo.SetValue(salaryRecord, value);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetActiveSalaryComponents(string employeeId,int month, int year, CancellationToken token)
        {
            try
            {
                //employeeId = "08cc6955-413e-43ba-a400-507fb96098a0";
                // Validate input
                if (string.IsNullOrEmpty(employeeId))
                {
                    return BadRequest(new { message = "Employee ID is required" });
                }

                var companyId = User.GetCompanyId();
                //var companyId = "085b90af-801c-4122-b302-14b8749d7b25";
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { message = "Company ID not found" });
                }

                // Get active salary
                var activeSalary = await _unitOfWork.empSalRepository
                    .GetByConditionAsync(s =>
                        s.EmployeeId == employeeId &&
                        s.CompanyId == companyId &&
                        s.IsActive == true, token);

                var salary = activeSalary.FirstOrDefault();
                if (salary == null)
                {
                    return NotFound(new { message = "No active salary found for the employee" });
                }

                // Get salary template with components
                var template = await _unitOfWork.salaryTemplateRepository
                    .GetByIdAsync(salary.TemplateId, token);

                if (template == null)
                {
                    return NotFound(new { message = "Salary template not found" });
                }

                // Get template name
                var templateName = await _unitOfWork.salaryTemplateNameRepository
                    .GetByIdAsync(template.TemplateNameId, token);

                // Get template components
                var templateComponents = await _unitOfWork.salaryTemplateComponentRepository
                    .GetByConditionAsync(tc => tc.TemplateId == template.Id, token);

                // Get all active salary components
                var activeComponents = await _unitOfWork.salaryComponentRepository
                    .GetByConditionAsync(c => c.CompanyId == companyId && c.IsActive == true, token);

                // Create component dictionaries
                var componentsDictionary = activeComponents.ToDictionary(
                    x => x.ColumnName.ToLower(),
                    x => x
                );

                var templateFormulas = templateComponents.ToDictionary(
                    x => x.ComponentId.ToLower(),
                    x => x  // Store the entire template component to access IsBase
                );

                var salaryComponents = new List<object>();
                var properties = typeof(Emp_Sal).GetProperties();

                // Process salary components
                foreach (var prop in properties)
                {
                    string propName = prop.Name.ToLower();
                    if ((propName.StartsWith("earn") ||
                         propName.StartsWith("add") ||
                         propName.StartsWith("ded")) &&
                        prop.PropertyType == typeof(double))
                    {
                        double value = (double)prop.GetValue(salary);
                        if (value != 0 && componentsDictionary.ContainsKey(propName))
                        {
                            var component = componentsDictionary[propName];
                            var templateComponent = templateFormulas.GetValueOrDefault(component.Id);
                            //if(propName.StartsWith("add") || propName.StartsWith("ded"))
                            //{
                            //    value = await _unitOfWork.salaryComponentRepository.GetEmployeeSalaryComponentAmount(
                            //         employeeId,
                            //         component.Id,
                            //         month,
                            //         year
                            //     );
                            //}
                            salaryComponents.Add(new
                            {
                                componentId = component.Id,
                                componentName = component.SalaryComponentName,
                                columnName = propName,
                                value = value,
                                componentType = component.CType.ToString(),
                                isBase = templateComponent?.IsBase ?? false,  // Get IsBase from template component
                                isFixedAmt = templateComponent?.IsFixedAmt ?? false,
                                formula = templateComponent?.Formula,
                                columnFormula = templateComponent?.ColumnFormula,
                                fixedAmount = templateComponent?.FixedAmount,
                                remarks = templateComponent?.Remarks,
                                reference = templateComponent?.Reference
                            });
                        }
                    }
                }

                // Find base component from template components
                var baseComponent = templateComponents.FirstOrDefault(tc => tc.IsBase);
                var baseComponentDetails = baseComponent != null && componentsDictionary.ContainsKey(baseComponent.ComponentId.ToLower())
                    ? componentsDictionary[baseComponent.ComponentId.ToLower()]
                    : null;

                return Ok(new
                {
                    employeeId = salary.EmployeeId,
                    templateId = salary.TemplateId,
                    templateNameId = template.TemplateNameId,
                    templateName = templateName?.TemplateName,
                    baseValue = salary.Base,
                    baseComponent = baseComponent != null ? new
                    {
                        componentId = baseComponent.ComponentId,
                        componentName = baseComponentDetails?.SalaryComponentName,
                        formula = baseComponent.Formula,
                        columnFormula = baseComponent.ColumnFormula,
                        fixedAmount = baseComponent.FixedAmount,
                        remarks = baseComponent.Remarks,
                        reference = baseComponent.Reference
                    } : null,
                    effectiveDate = salary.EffectiveDate,
                    isActive = salary.IsActive,
                    finalValue = salary.Final,
                    components = salaryComponents
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while processing the request",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeSalaryList(CancellationToken token, int month, int year, int page = 1, decimal size = 5, string searchquery = "", string filterData = null)
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user.",
                        data = new List<object>(),
                        totalRecordCount = 0,
                        pageCount = 0
                    });
                }

                // Parse filter data if provided
                Dictionary<string, FilterDTO.FilterField> filters = null;
                if (!string.IsNullOrEmpty(filterData))
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    try
                    {
                        filters = JsonSerializer.Deserialize<Dictionary<string, FilterDTO.FilterField>>(filterData, options);
                    }
                    catch (JsonException ex)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Invalid filter format: " + ex.Message,
                            data = new List<object>(),
                            totalRecordCount = 0,
                            pageCount = 0
                        });
                    }
                }

                var employeeList = await _unitOfWork.empSalRepository.GetEmployeeListWithSalaryAsync(month, year, searchquery, companyId, token, page, (int)size, filters);

                if (employeeList == null || !employeeList.Any())
                {
                    employeeList = await _unitOfWork.empSalRepository.GetAllEmployeesWithZeroSalaryAsync(searchquery, companyId, token, page, (int)size, filters);
                }

                // Calculate total record count with filters applied
                var totalRecordCount = await _unitOfWork.empSalRepository.GetTotalRecordCountAsync(searchquery, companyId, token, month, year, filters);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Ok(new
                {
                    success = true,
                    data = employeeList,
                    totalRecordCount,
                    pageCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while fetching employee salary data: " + ex.Message,
                    data = new List<object>(),
                    totalRecordCount = 0,
                    pageCount = 0
                });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> DeleteEmployeeSalary(string id, CancellationToken token)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }

        //        // Get salary records
        //        var salary = await _unitOfWork.empSalRepository.GetByConditionAsync(
        //            s => s.EmployeeId == id && s.CompanyId == companyId, token);
        //        if (salary == null || !salary.Any())
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No salary found for the specified employee."
        //            });
        //        }

        //        // Get salary component records
        //        var componentsalary = await _unitOfWork.empSalComponentRepository.GetByConditionAsync(
        //            sc => sc.EmployeeId == id && sc.CompanyId == companyId, token);
        //        if (componentsalary == null || !componentsalary.Any())
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No data found for the specified employee in salary component."
        //            });
        //        }

        //        // Get all increment/promotion records for this employee
        //        var incrementRecords = await _unitOfWork.incrementRepository.GetIncrementsByEmployeeId(id);

        //        // Before deleting, we need to revert any employee designation/section changes
        //        if (incrementRecords != null && incrementRecords.Any())
        //        {
        //            // Get the employee record
        //            var employee = (await _unitOfWork.employeeRepository
        //                .GetAsync(token, filter: e => e.Id == id)).FirstOrDefault();

        //            if (employee != null)
        //            {
        //                // Find the earliest promotion/increment+promotion record to get original designation/section
        //                var promotionRecords = incrementRecords
        //                    .Where(i => i.Type == IncrementType.Promotion || i.Type == IncrementType.IncrementAndPromotion)
        //                    .OrderBy(i => i.EffectiveDate) // Updated to use EffectiveDate
        //                    .ToList();

        //                if (promotionRecords.Any())
        //                {
        //                    var earliestPromotion = promotionRecords.First();

        //                    // Revert employee to original designation and section
        //                    if (!string.IsNullOrEmpty(earliestPromotion.OldDesignationId))
        //                    {
        //                        employee.DesignationId = earliestPromotion.OldDesignationId;
        //                    }
        //                    if (!string.IsNullOrEmpty(earliestPromotion.OldSectionId))
        //                    {
        //                        employee.SectionId = earliestPromotion.OldSectionId;
        //                    }

        //                    // Update the employee record
        //                    await _unitOfWork.employeeRepository.EditAsync(employee);
        //                }
        //            }
        //        }

        //        // Delete salary and component salary records
        //        await _unitOfWork.empSalRepository.RemoveRangeAsync(salary);
        //        await _unitOfWork.empSalComponentRepository.RemoveRangeAsync(componentsalary);

        //        // Delete increment/promotion records if they exist
        //        if (incrementRecords != null && incrementRecords.Any())
        //        {
        //            await _unitOfWork.incrementRepository.RemoveRangeAsync(incrementRecords);
        //        }

        //        // Save all changes
        //        await _unitOfWork.SaveAsync(token);

        //        return Json(new
        //        {
        //            success = true,
        //            message = "Employee salary and related records deleted successfully."
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = $"An error occurred while deleting employee salary: {ex.Message}"
        //        });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> DeleteEmployeeSalary(string id, CancellationToken token)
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

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture 
                var salaryRecords = await _unitOfWork.empSalRepository.GetByConditionAsync(
                    s => s.EmployeeId == id && s.CompanyId == companyId, token);

                var componentRecords = await _unitOfWork.empSalComponentRepository.GetByConditionAsync(
                    sc => sc.EmployeeId == id && sc.CompanyId == companyId, token);

                var incrementRecords = await _unitOfWork.incrementRepository.GetIncrementsByEmployeeId(id);

                var employee = (await _unitOfWork.employeeRepository
                    .GetAsync(token, filter: e => e.Id == id)).FirstOrDefault();

                object? oldDetached = null;
                if (salaryRecords?.Any() == true || componentRecords?.Any() == true || incrementRecords?.Any() == true)
                {
                    // deep copy for old values 
                    var oldSalary = salaryRecords?.Select(s => JsonSerializer.Deserialize<EmployeeSalaryComponent>(
                        JsonSerializer.Serialize(s, jsonOptions), jsonOptions
                    )).ToList() ?? new List<EmployeeSalaryComponent>();

                    var oldComponents = componentRecords?.Select(sc => JsonSerializer.Deserialize<EmployeeSalaryComponent>(
                        JsonSerializer.Serialize(sc, jsonOptions), jsonOptions
                    )).ToList() ?? new List<EmployeeSalaryComponent>();

                    var oldIncrements = incrementRecords?.Select(i => JsonSerializer.Deserialize<Increment>(
                        JsonSerializer.Serialize(i, jsonOptions), jsonOptions
                    )).ToList() ?? new List<Increment>();

                    oldDetached = new
                    {
                        SalaryRecords = oldSalary,
                        ComponentRecords = oldComponents,
                        IncrementRecords = oldIncrements,
                        Employee = employee != null ? JsonSerializer.Deserialize<Employee>(
                            JsonSerializer.Serialize(employee, jsonOptions), jsonOptions
                        ) : null
                    };
                }

                
                if (salaryRecords == null || !salaryRecords.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No salary found for the specified employee."
                    });
                }

                if (componentRecords == null || !componentRecords.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No data found for the specified employee in salary component."
                    });
                }

                // Before deleting, we need to revert any employee designation/section changes
                if (incrementRecords != null && incrementRecords.Any())
                {
                    if (employee != null)
                    {
                        var promotionRecords = incrementRecords
                            .Where(i => i.Type == IncrementType.Promotion || i.Type == IncrementType.IncrementAndPromotion)
                            .OrderBy(i => i.EffectiveDate)
                            .ToList();

                        if (promotionRecords.Any())
                        {
                            var earliestPromotion = promotionRecords.First();
                            if (!string.IsNullOrEmpty(earliestPromotion.OldDesignationId))
                            {
                                employee.DesignationId = earliestPromotion.OldDesignationId;
                            }
                            if (!string.IsNullOrEmpty(earliestPromotion.OldSectionId))
                            {
                                employee.SectionId = earliestPromotion.OldSectionId;
                            }
                            await _unitOfWork.employeeRepository.EditAsync(employee);
                        }
                    }
                }

                // Delete salary and component salary records
                await _unitOfWork.empSalRepository.RemoveRangeAsync(salaryRecords);
                await _unitOfWork.empSalComponentRepository.RemoveRangeAsync(componentRecords);

                // Delete increment/promotion records if they exist
                if (incrementRecords != null && incrementRecords.Any())
                {
                    await _unitOfWork.incrementRepository.RemoveRangeAsync(incrementRecords);
                }

                // Save all changes
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmployeeSalary",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"EmployeeId: {id} | Salary Records: {salaryRecords.Count} | Components: {componentRecords.Count} | Increments: {incrementRecords?.Count ?? 0}"
                );

                return Json(new
                {
                    success = true,
                    message = "Employee salary and related records deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"An error occurred while deleting employee salary: {ex.Message}"
                });
            }
        }

        public IActionResult Increment()
        {
            return View();
        }
        public IActionResult Userbak()
        {
            return View();
        }

        [HttpGet("Payroll/GetSalaryComponentTypes")]
        public IActionResult GetTypes()
        {
            var enumValues = Enum.GetNames(typeof(ComponentType));
            return Ok(enumValues);
        }

        [HttpGet]
        public async Task<IActionResult> GetJoiningDate(string employeeId)
        {
            try
            {
                var companyId =  User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                DateTime? joiningDate = await _unitOfWork.SalaryAdditionRepository.GetJoiningDateAsync(employeeId, companyId);

                return Ok(joiningDate);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeSalaryComponents(CancellationToken token)
        {
            try
            {
                // Retrieve the company ID from the user's claims
                var companyId =  User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Call the repository function to fetch employee salary components
                var salaryComponents = await _unitOfWork.salaryComponentRepository.GetEmployeeSalaryComponentsAsync(companyId);

                // Check if data is available
                if (salaryComponents == null || !salaryComponents.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No salary components found for the specified company."
                    });
                }

                // Return the salary components as a successful response
                return Ok(new
                {
                    success = true,
                    data = salaryComponents
                });
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeSalaryComponent(string id, CancellationToken token)
        {
            try
            {
                // Retrieve the company ID from the user's claims
                var companyId =  User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Call the repository function to fetch employee salary components
                var salaryComponent = await _unitOfWork.salaryComponentRepository.GetEmployeeSalaryComponentByIdAsync(id, companyId);

                // Check if data is available
                if (salaryComponent == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "No salary components found for the specified company."
                    });
                }

                // Return the salary components as a successful response
                return Ok(new
                {
                    success = true,
                    data = salaryComponent
                });
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployeeSalaryComponent(EmployeeSalaryComponentDto empSalaryComponentDto, CancellationToken token)
        {
            try
            {
                // Validate the input
                if (empSalaryComponentDto == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid data received."
                    });
                }

                // Retrieve the company ID from the user's claims
                var companyId =  User.GetCompanyId();;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Map the DTO to the domain model
                var employeeSalaryComponent = new EmployeeSalaryComponent
                {
                    EmployeeId = empSalaryComponentDto.EmployeeId,
                    SalaryComponentId = empSalaryComponentDto.SalaryComponentId,
                    Amount = empSalaryComponentDto.Amount,
                    InputDate = (DateTime)ConvertToUtc(empSalaryComponentDto.InputDate),
                    Remarks = empSalaryComponentDto.Remarks,
                    DateAdded = DateTime.UtcNow,
                    CompanyId = companyId,
                };

                // Add the new salary component to the database using the repository
                await _unitOfWork.salaryComponentRepository.AddEmployeeSalaryComponentAsync(employeeSalaryComponent);
                await _unitOfWork.SaveAsync(token);

                // Return a successful response
                return Ok(new
                {
                    success = true,
                    message = "Employee salary component created successfully."
                });
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditEmployeeSalaryComponent(EmployeeSalaryComponentDto empSalaryComponentDto, CancellationToken token)
        {
            try
            {
                // Validate the input
                if (empSalaryComponentDto == null || empSalaryComponentDto.Id == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid data received."
                    });
                }

                // Retrieve the company ID from the user's claims
                var companyId =  User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Create an entity with only the updated fields
                var updatedComponent = new EmployeeSalaryComponent
                {
                    Id = empSalaryComponentDto.Id,
                    EmployeeId = empSalaryComponentDto.EmployeeId,
                    SalaryComponentId = empSalaryComponentDto.SalaryComponentId,
                    Amount = empSalaryComponentDto.Amount,
                    InputDate = (DateTime)ConvertToUtc(empSalaryComponentDto.InputDate),
                    Remarks = empSalaryComponentDto.Remarks,
                    DateUpdated = DateTime.UtcNow,
                    CompanyId = companyId
                };

                // Mark the entity as modified
                _unitOfWork.salaryComponentRepository.UpdateEmployeeSalaryComponent(updatedComponent);
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    message = "Employee salary component updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployeeSalaryComponent(string id, CancellationToken token)
        {
            try
            {
                // Validate the input
                if (id == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid component ID received."
                    });
                }

                // Retrieve the company ID from the user's claims
                var companyId =  User.GetCompanyId();;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Check if the salary component exists
                var existingComponent = await _unitOfWork.salaryComponentRepository.GetEmployeeSalaryComponentByIdAsync(id, companyId);
                if (existingComponent == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Employee salary component not found."
                    });
                }

                // Delete the salary component
                await _unitOfWork.salaryComponentRepository.DeleteEmployeeSalaryComponent(existingComponent);
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    message = "Employee salary component deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSalaryComponent(string componentid, CancellationToken token)
        {
            try
            {
                // Validate the input
                if (componentid == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid component ID received."
                    });
                }

                // Retrieve the company ID from the user's claims
                var companyId =  User.GetCompanyId();;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Check if the salary component exists
                var existingComponent = await _unitOfWork.salaryComponentRepository.GetByIdAsync(componentid,token);
                if (existingComponent == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Employee salary component not found."
                    });
                }
                
                // Delete the salary component
                await _unitOfWork.salaryComponentRepository.SoftDeleteAsync(existingComponent);
                _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    message = "Salary component deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        private DateTime? ConvertToUtc(DateTime? dateTime)
        {
            if (!dateTime.HasValue)
                return null;

            return dateTime.Value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc)
                : dateTime.Value.ToUniversalTime();
        }

        public async Task<IActionResult> GetPayrollSummaryList(DateOnly fromDate, DateOnly toDate, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                //companyId = "e9f5604f-9829-4399-9b0d-fec74950b328";
                //fromDate = new DateOnly(2024, 1, 1);
                //toDate = new DateOnly(2024, 3, 31);
                // Get dynamic salary component definitions for this company
                var salaryComponents = await _unitOfWork.salaryComponentRepository
                    .GetAsync(sc => sc.CompanyId == companyId, include: null, isTrackingOff: false);

                // Get ALL attendance statuses first 
                var allAttendanceStatuses = await _unitOfWork.variableRepository.GetAsync(
                    v => v.CompanyId == companyId
                         && v.Type == "Attendance Status",
                    orderBy: q => q.OrderBy(v => v.Order),
                    include: null,
                    isTrackingOff: false);

                // Create a dictionary to map Order to field name
                var orderToFieldMap = new Dictionary<int, string>();
                for (int i = 0; i < allAttendanceStatuses.Count; i++)
                {
                    orderToFieldMap[allAttendanceStatuses[i].Order] = $"Attn{i + 1}";
                }

                // Then filter as needed
                var attendanceStatuses = allAttendanceStatuses
                    .Where(v => !(v.Value.EndsWith("L") && v.Value.Length > 1))
                    .ToList();

                var allowanceVariables = await _unitOfWork.allowanceVariableRepository
                    .GetAsync(av => av.CompanyId == companyId,
                              orderBy: q => q.OrderBy(av => av.Serial),
                              include: null,
                              isTrackingOff: false);

                // Create mapping from Serial to Allow1-25 field names
                var serialToAllowFieldMap = new Dictionary<int, string>();
                foreach (var av in allowanceVariables.Where(av => av.Serial.HasValue))
                {
                    int serial = av.Serial.Value;

                    // Map to the correct field name based on serial ranges
                    if (serial >= 1 && serial <= 10)
                        serialToAllowFieldMap[serial] = $"AllowAdd{serial}";
                    else if (serial >= 11 && serial <= 20)
                        serialToAllowFieldMap[serial] = $"AllowDed{serial - 10}";
                    else if (serial >= 21 && serial <= 30)
                        serialToAllowFieldMap[serial] = $"AttnAllowAdd{serial - 20}";
                    else if (serial >= 31 && serial <= 40)
                        serialToAllowFieldMap[serial] = $"AttnAllowDed{serial - 30}";
                }

                // Create dictionary of allowance components
                var allowanceComponents = allowanceVariables
                    .Where(av => av.Serial.HasValue && av.Serial.Value <= 40)
                    .Select(av => new
                    {
                        Name = av.Name,
                        ShortName = av.ShortName,
                        Field = GetAllowanceFieldName(av.Serial.Value) // Use helper method to map serial to field name
                    })
                    .Where(a => !string.IsNullOrEmpty(a.Field)) // Skip any invalid field mappings
                    .ToDictionary(a => a.Field, a => a);

                string GetAllowanceFieldName(int serial)
                {
                    if (serial >= 1 && serial <= 10)
                        return $"AllowAdd{serial}";
                    else if (serial >= 11 && serial <= 20)
                        return $"AllowDed{serial - 10}";
                    else if (serial >= 21 && serial <= 30)
                        return $"AttnAllowAdd{serial - 20}";
                    else if (serial >= 31 && serial <= 40)
                        return $"AttnAllowDed{serial - 30}";
                    return null; // Invalid serial
                }

                // Build the filter expression based on date range
                System.Linq.Expressions.Expression<Func<SalaryProcessedData, bool>> salaryFilter;

                // Get all processed salary data within the date range
                salaryFilter = s => s.CompanyId == companyId &&
                                   // Convert DateOnly to month/year integers for comparison
                                   ((s.Year > fromDate.Year) ||
                                    (s.Year == fromDate.Year && s.Month >= fromDate.Month)) &&
                                   ((s.Year < toDate.Year) ||
                                    (s.Year == toDate.Year && s.Month <= toDate.Month));

                // Get salary data with the constructed filter
                var salaryData = await _unitOfWork.salaryProcessedDataRepository
                                 .GetAsync(
                                     token,
                                     salaryFilter,
                                     include: q => q
                                         .Include(s => s.Department)
                                         .Include(s => s.Designation)
                                 );

                // Map salary components to their field names based on CType
                var additionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Addition)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName
                    })
                    .ToDictionary(c => c.Field, c => c);

                var deductionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Deduction)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName
                    })
                    .ToDictionary(c => c.Field, c => c);

                var earningsComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Earning)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName
                    })
                    .ToDictionary(c => c.Field, c => c);

                // Group the salary data by department and compute summaries
                var departmentSummaries = salaryData
                    .GroupBy(s => new { DeptId = s.DepartmentId, DeptName = s.Department?.DeptName ?? "Unknown" })
                    .Select(group =>
                    {
                        // Initialize department summary
                        var deptSummary = new DepartmentSalarySum
                        {
                            DepartmentId = group.Key.DeptId,
                            DepartmentName = group.Key.DeptName,
                            EmployeeCount = group.Select(s => s.EmpId).Distinct().Count(),
                            TotalNetPayable = group.Sum(s => s.NetPayable ?? 0),
                            TotalAdditions = group.Sum(s => s.TotalAddition ?? 0),
                            TotalDeductions = group.Sum(s => s.TotalDeduction ?? 0),
                            TotalOTHours = group.Sum(s => s.TotalOTHours ?? 0),
                            TotalOTAmount = group.Sum(s => s.TotalOTAmount ?? 0),
                            AttBonus = group.Sum(s => s.AttendanceBonus ?? 0),
                            AdditionBreakdown = new Dictionary<string, double>(),
                            DeductionBreakdown = new Dictionary<string, double>(),
                            EarningBreakdown = new Dictionary<string, double>(),
                            AllowanceBreakdown = new Dictionary<string, double>(),
                            // Employee type counts
                            EmployeeTypeCounts = group
                                .GroupBy(s => s.EmpType)
                                .ToDictionary(
                                    typeGroup => typeGroup.Key ?? "Unknown",
                                    typeGroup => typeGroup.Count()
                                )
                        };

                        // Compute addition breakdowns
                        foreach (var add in additionComponents)
                        {
                            var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, add.Key, StringComparison.OrdinalIgnoreCase));

                            if (propertyInfo != null)
                            {
                                double sum = group.Sum(s =>
                                {
                                    var value = propertyInfo.GetValue(s);
                                    return value != null ? Convert.ToDouble(value) : 0;
                                });

                                if (sum != 0) // Only include non-zero values
                                {
                                    deptSummary.AdditionBreakdown[add.Value.Name] = sum;
                                }
                            }
                        }

                        // Compute deduction breakdowns
                        foreach (var ded in deductionComponents)
                        {
                            var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, ded.Key, StringComparison.OrdinalIgnoreCase));

                            if (propertyInfo != null)
                            {
                                double sum = group.Sum(s =>
                                {
                                    var value = propertyInfo.GetValue(s);
                                    return value != null ? Convert.ToDouble(value) : 0;
                                });

                                if (sum != 0) // Only include non-zero values
                                {
                                    deptSummary.DeductionBreakdown[ded.Value.Name] = sum;
                                }
                            }
                        }

                        // Compute earning breakdowns
                        foreach (var earn in earningsComponents)
                        {
                            var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, earn.Key, StringComparison.OrdinalIgnoreCase));

                            if (propertyInfo != null)
                            {
                                double sum = group.Sum(s =>
                                {
                                    var value = propertyInfo.GetValue(s);
                                    return value != null ? Convert.ToDouble(value) : 0;
                                });

                                if (sum != 0) // Only include non-zero values
                                {
                                    deptSummary.EarningBreakdown[earn.Value.Name] = sum;
                                }
                            }
                        }

                        // Compute allowance breakdowns
                        foreach (var allow in allowanceComponents)
                        {
                            var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, allow.Key, StringComparison.OrdinalIgnoreCase));

                            if (propertyInfo != null)
                            {
                                double sum = group.Sum(s =>
                                {
                                    var value = propertyInfo.GetValue(s);
                                    if (value == null) return 0;

                                    double amount = Convert.ToDouble(value);
                                    // Adjust sign based on allowance type
                                    if (allow.Key.Contains("AllowDed", StringComparison.OrdinalIgnoreCase))
                                    {
                                        amount = -Math.Abs(amount);
                                    }
                                    else
                                    {
                                        amount = Math.Abs(amount);
                                    }
                                    return amount;
                                });

                                if (sum != 0) // Only include non-zero values
                                {
                                    deptSummary.AllowanceBreakdown[allow.Value.Name] = sum;
                                }
                            }
                        }

                        // Calculate total allowances
                        deptSummary.TotalAllowances = deptSummary.AllowanceBreakdown.Values.Sum();

                        // Calculate designation-wise counts
                        deptSummary.DesignationCounts = group
                            .GroupBy(s => s.Designation?.DesigName ?? "Unknown")
                            .ToDictionary(
                                desigGroup => desigGroup.Key,
                                desigGroup => desigGroup.Count()
                            );

                        return deptSummary;
                    })
                    .OrderBy(d => d.DepartmentName)
                    .ToList();

                // Create column definitions for the UI
                var columnDefinitions = new List<ColumnDef>
        {
            new ColumnDef { Field = "departmentName", Title = "Department", Type = "text" },
            new ColumnDef { Field = "employeeCount", Title = "Employee Count", Type = "number" },
            new ColumnDef { Field = "totalNetPayable", Title = "Net Payable", Type = "money" },
            new ColumnDef { Field = "totalAdditions", Title = "Total Additions", Type = "money" },
            new ColumnDef { Field = "totalDeductions", Title = "Total Deductions", Type = "money" },
            new ColumnDef { Field = "totalAllowances", Title = "Total Allowances", Type = "money" },
            new ColumnDef { Field = "attBonus", Title = "AttBonus", Type = "money" },
            new ColumnDef { Field = "totalOTHours", Title = "Total OT Hours", Type = "number" },
            new ColumnDef { Field = "totalOTAmount", Title = "Total OT Amount", Type = "money" },
        };

                // Create company-wide summary 
                var companySummary = new CompanySalarySummary
                {
                    TotalEmployees = departmentSummaries.Sum(d => d.EmployeeCount),
                    TotalAdditions = departmentSummaries.Sum(d => d.TotalAdditions),
                    TotalDeductions = departmentSummaries.Sum(d => d.TotalDeductions),
                    TotalAllowances = departmentSummaries.Sum(d => d.TotalAllowances),
                    TotalNetPayable = departmentSummaries.Sum(d => d.TotalNetPayable),
                    TotalOTHours = departmentSummaries.Sum(d => d.TotalOTHours),
                    TotalOTAmount = departmentSummaries.Sum(d => d.TotalOTAmount),
                    AttBonus = departmentSummaries.Sum(d => d.AttBonus),
                    FromDate = fromDate,
                    ToDate = toDate,
                    // Company-wide employee type counts
                    EmployeeTypeCounts = departmentSummaries
                        .SelectMany(d => d.EmployeeTypeCounts)
                        .GroupBy(kv => kv.Key)
                        .ToDictionary(g => g.Key, g => g.Sum(kv => kv.Value)),
                    // Company-wide designation counts
                    DesignationCounts = departmentSummaries
                        .SelectMany(d => d.DesignationCounts)
                        .GroupBy(kv => kv.Key)
                        .ToDictionary(g => g.Key, g => g.Sum(kv => kv.Value))
                };

                // Create response with department-wise data
                var response = new DepartmentWiseSalaryResponse
                {
                    Departments = departmentSummaries,
                    CompanySummary = companySummary,
                    Columns = columnDefinitions,
                    SalaryComponents = new
                    {
                        Additions = additionComponents.Values.Select(c => c.Name).OrderBy(n => n),
                        Deductions = deductionComponents.Values.Select(c => c.Name).OrderBy(n => n),
                        Earnings = earningsComponents.Values.Select(c => c.Name).OrderBy(n => n),
                        Allowances = allowanceComponents.Values.Select(c => c.Name).OrderBy(n => n)
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

    }
}
