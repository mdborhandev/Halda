using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Budgeting;
using Halda.Core.Models.Budgeting;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Security.Claims;
using System.Text.Json;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class BudgetingController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuditLogDbContext _auditContext;
        public BudgetingController(IUnitOfWork unitOfWork, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _auditContext = auditContext;
        }

        public IActionResult Index(string? designationId) {
            if (!String.IsNullOrEmpty(designationId))
            {
                ViewBag.DesignationId = designationId;
            }
            return View(); 
        }

        [HttpGet("GetBudgetData")]
        public async Task<IActionResult> GetBudgetData(CancellationToken cancellationToken)
        {
            try
            {
                var rawData = await _unitOfWork.budgetingRepository.GetSalaryCostDataAsync(cancellationToken);
                if (!rawData.Any())
                {
                    return Json(new { error = "No data found" });
                }

                string GetDurationString()
                {
                    var currentDate = DateTime.Now;
                    var startMonth = currentDate.AddMonths(-11);  // Go back 11 months to get a 12-month range
                    return $"{startMonth:MMM}-{currentDate:MMM}";  // Format: "Jan-Dec"
                }

                // Group by company first
                var result = rawData
                    .GroupBy(d => new { d.CompanyId, d.CompanyName })
                    .Select(company => new
                    {
                        Id = company.Key.CompanyId,
                        Department = company.Key.CompanyName,
                        FiscalYear = DateTime.Now.Year.ToString() + "-" + (DateTime.Now.Year + 1).ToString(),
                        Duration = GetDurationString(),
                        // Company level aggregations
                        ManpowerCurrent = company.Sum(d => d.ManpowerCurrent),
                        //ManpowerForecasted = 0,
                        SalaryCurrent = Math.Round(company.Average(d => d.CurrentSalary), 2),
                        SalaryMax = Math.Round(company.Max(d => d.MaximumSalary), 2),
                        SalaryMin = Math.Round(company.Min(d => d.MinimumSalary), 2),
                        // SalaryForecasted = 0M,
                        // SalaryRealCost = 0M,
                        // Department level grouping
                        Children = company
                            .GroupBy(d => new { d.DeptId, d.DeptName })
                            .Select(dept => new
                            {
                                DepId = dept.Key.DeptId,
                                Department = dept.Key.DeptName,
                                // Department level aggregations
                                ManpowerCurrent = dept.Sum(d => d.ManpowerCurrent),
                                //ManpowerForecasted = 0,
                                SalaryCurrent = Math.Round(dept.Average(d => d.CurrentSalary), 2),
                                SalaryMax = Math.Round(dept.Max(d => d.MaximumSalary), 2),
                                SalaryMin = Math.Round(dept.Min(d => d.MinimumSalary), 2),
                                //SalaryForecasted = 0M,
                                //SalaryRealCost = 0M,
                                // Designation level data
                                Children = dept
                                    .GroupBy(des => new { des.DesigId, des.DesigName })
                                    .Select(desig => new
                                    {
                                        DepId = dept.Key.DeptId,
                                        DesgId = desig.Key.DesigId,
                                        Department = desig.Key.DesigName,
                                        ManpowerCurrent = desig.Sum(d => d.ManpowerCurrent),
                                        ManpowerForecasted = 0,
                                        SalaryCurrent = Math.Round(desig.Average(d => d.CurrentSalary), 2),
                                        SalaryMax = Math.Round(desig.Max(d => d.MaximumSalary), 2),
                                        SalaryMin = Math.Round(desig.Min(d => d.MinimumSalary), 2),
                                        SalaryForecasted = 0M,
                                        marketSalary = 0M,
                                        SalaryRealCost = 0M
                                    }).ToList()
                            }).ToList()
                    }).ToList();
                return Json(result);
            }
            catch (Exception ex)
            {
                // Log the error details
                return Json(new { error = "Failed to fetch budget data", details = ex.Message });
            }
        }

        [HttpGet("GetBudgetDataFromTable")]
        public async Task<IActionResult> GetBudgetDataFromTable(CancellationToken cancellationToken)
        {
            try
            {
                var companyId =  User.GetCompanyId();;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized(new { error = "User company not found" });
                }
                var rawData = await _unitOfWork.budgetingRepository.GetBudgetDataFromTableAsync(cancellationToken);
                var filteredData = rawData.Where(d => d.Department.CompanyId.ToString() == companyId);
                if (!filteredData.Any())
                {
                    return Json(new { error = "No budget data found for your company" });
                }

                var result = filteredData.Select(d => new
                {
                    Id = d.Id,
                    DeptId = d.DeptId,
                    DesgId = d.DesgId,
                    Department = new
                    {
                        DeptName = d.Department.DeptName,
                        CompanyId = d.Department.CompanyId,
                        Company = new
                        {
                            CompanyName = d.Department.Company.CompanyName
                        }
                    },
                    Designation = new
                    {
                        DesigName = d.Designation.DesigName
                    },
                    FiscalYear = d.FiscalYear,
                    Duration = d.Duration,
                    CurrentManPower = d.CurrentManPower,
                    ManPowerRequested = d.ManPowerRequested,
                    EstimatedCost = Math.Round(d.EstimatedCost, 2),
                    RealCost = d.RealCost.HasValue ? Math.Round(d.RealCost.Value, 2) : (double?)null
                });
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Failed to fetch budget data", details = ex.Message });
            }
        }

        [HttpPost("UpdateRealCost")]
        public async Task<IActionResult> UpdateRealCost([FromBody] UpdateRealCostDto updateDto, CancellationToken cancellationToken)
        {
            if (updateDto == null || string.IsNullOrEmpty(updateDto.Id))
                return BadRequest(new { error = "Invalid data" });

            try
            {
                var budget = await _unitOfWork.budgetingRepository.GetByIdAsync(updateDto.Id, cancellationToken);
                if (budget == null)
                    return NotFound(new { error = "Budget record not found" });

                
                var oldBudget = JsonSerializer.Deserialize<Budget>(JsonSerializer.Serialize(budget));

                // update
                budget.RealCost = updateDto.RealCost;
                budget.DateUpdated = DateTime.UtcNow;

                await _unitOfWork.SaveAsync(cancellationToken);

                // Audit log
                var newBudget = JsonSerializer.Deserialize<Budget>(JsonSerializer.Serialize(budget));

                await InsertIntoAuditLog(
                    tableName: "Budget",
                    action: "Update",
                    oldValues: oldBudget,
                    newValues: newBudget
                );

                return Ok(new { success = true, message = "RealCost updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred", details = ex.Message });
            }
        }

        [HttpPost("SaveBudgetData")]
        public async Task<IActionResult> SaveBudgetData([FromBody] List<Budget> budgetDataList, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "Company ID not found in user claims" });
                }

                if (budgetDataList == null || !budgetDataList.Any())
                {
                    return BadRequest(new { success = false, message = "No budget data provided" });
                }

                // Validate all budgets first
                foreach (var budgetData in budgetDataList)
                {
                    if (string.IsNullOrEmpty(budgetData.DeptId) || string.IsNullOrEmpty(budgetData.DesgId))
                    {
                        return BadRequest(new { success = false, message = "Department ID and Designation ID are required for all records" });
                    }

                    if (budgetData.StartDate > budgetData.EndDate)
                    {
                        return BadRequest(new { success = false, message = "Start date must be before or equal to end date" });
                    }

                    // Convert dates to UTC if they're not already
                    budgetData.StartDate = budgetData.StartDate.Kind == DateTimeKind.Unspecified
                        ? DateTime.SpecifyKind(budgetData.StartDate, DateTimeKind.Utc)
                        : budgetData.StartDate.ToUniversalTime();

                    budgetData.EndDate = budgetData.EndDate.Kind == DateTimeKind.Unspecified
                        ? DateTime.SpecifyKind(budgetData.EndDate, DateTimeKind.Utc)
                        : budgetData.EndDate.ToUniversalTime();

                    
                    budgetData.Id = Guid.NewGuid().ToString();
                    budgetData.CompanyId = companyId;
                    budgetData.CreatedByUserId = userId;
                    
                }

                // Add all budgets at once
                await _unitOfWork.budgetingRepository.AddBudgetRangeAsync(budgetDataList, token);

                // Save changes to database
                await _unitOfWork.SaveAsync(token);

                
                foreach (var budget in budgetDataList)
                {
                    // Deep copy to make it detached / safe for logging
                    var detachedBudget = JsonSerializer.Deserialize<Budget>(
                        JsonSerializer.Serialize(budget)
                    );

                    await InsertIntoAuditLog(
                        tableName: nameof(Budget),         
                        action: "Create",
                        oldValues: null,
                        newValues: detachedBudget
                        
                    );
                }
                

                return Ok(new
                {
                    success = true,
                    message = $"Budget data saved successfully ({budgetDataList.Count} records)",
                    count = budgetDataList.Count
                });
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
                {
                    return StatusCode(400, new
                    {
                        success = false,
                        error = "duplicate_key",
                        message = "A budget for this designation and similar period already exists. Please choose a different timeframe."
                    });
                }

                
                return StatusCode(500, new
                {
                    success = false,
                    message = "A database error occurred while saving",
                    details = ex.InnerException?.Message ?? ex.Message
                });
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, new { success = false, message = "Operation cancelled by user" });
            }
            catch (Exception ex)
            {
                // Log exception properly in production (Serilog / ILogger)
                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred while saving the budget data",
                    details = ex.Message
                });
            }
        }

        // Method to fetch hiring budget templates
        [HttpGet]
        public async Task<IActionResult> GetHiringTemplates()
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }
            try
            {
                var templates = await _unitOfWork.hiringBudgetTemplateRepository.GetAllAsync(companyId);
                var templateData = templates.Select(t => new
                {
                    id = t.Id,
                    templateName = t.TemplateName,
                    designation = t.Designation,
                    totalBudget = t.TotalBudget,
                    totalDurationHours = t.TotalDurationHours,
                    stages = t.Stages.Select(s => new
                    {
                        stageType = s.StageType,
                        totalAmount = s.TotalAmount,
                        totalDurationHours = s.TotalDurationHours,
                        categories = s.Categories.Select(c => new
                        {
                            categoryType = c.CategoryType,
                            totalAmount = c.TotalAmount,
                            totalDurationHours = c.TotalDurationHours,
                            items = c.Items.Select(i => new
                            {
                                name = i.Name,
                                amount = i.Amount,
                                durationHours = i.DurationHours//.ToString(@"hh\:mm")
                            })
                        })
                    })
                });
                return Json(templateData);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Failed to fetch templates", details = ex.Message });
            }
        }

        // Method to fetch a specific hiring budget template by ID
        [HttpGet]
        public async Task<IActionResult> GetHiringTemplate(string id)
        {
            string? companyId =  User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }
            try
            {
                var template = await _unitOfWork.hiringBudgetTemplateRepository.GetByIdAsync(id, companyId);
                if (template == null)
                    return NotFound();

                return Json(template);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Failed to fetch template", details = ex.Message });
            }
        }

        // Method to create a new hiring budget template
        [HttpPost]
        public async Task<IActionResult> CreateHiringTemplate(string jsonData)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            if (string.IsNullOrEmpty(jsonData))
            {
                return Json(new { success = false, message = "No data provided" });
            }

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid model state",
                    errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var dto = System.Text.Json.JsonSerializer.Deserialize<CreateHiringBudgetTemplateViewModel>(
                    jsonData,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                // Create main template
                var template = new HiringBudgetTemplate
                {
                    TemplateName = dto.TemplateName,
                    DesignationId = dto.DesignationId,
                    Designation = dto.Designation,
                    DepartmentId = dto.DepartmentId,
                    TotalBudget = dto.TotalBudget,
                    TotalDurationHours = dto.TotalDurationHours,
                    CreatedAt = DateTime.UtcNow,
                    Stages = new List<HiringBudgetStage>(),
                    CompanyId = companyId
                };

                // Create stages, categories and items
                foreach (var stageDto in dto.Stages)
                {
                    var stage = new HiringBudgetStage
                    {
                        Id = Guid.NewGuid().ToString(),
                        HiringBudgetTemplateId = template.Id,  
                        StageType = stageDto.StageType,
                        TotalAmount = stageDto.TotalAmount,
                        TotalDurationHours = stageDto.TotalDurationHours,
                        Categories = new List<HiringBudgetCategory>(),
                        CompanyId = companyId
                    };

                    foreach (var categoryDto in stageDto.Categories)
                    {
                        var category = new HiringBudgetCategory
                        {
                            Id = Guid.NewGuid().ToString(),
                            HiringStageId = stage.Id,   
                            CategoryType = categoryDto.CategoryType,
                            TotalAmount = categoryDto.TotalAmount,
                            TotalDurationHours = categoryDto.TotalDurationHours,
                            Items = new List<HiringBudgetItem>(),
                            CompanyId = companyId
                        };

                        // Create budget items for each category
                        foreach (var itemDto in categoryDto.Items)
                        {
                            var item = new HiringBudgetItem
                            {
                                Id = Guid.NewGuid().ToString(),
                                BudgetCategoryId = category.Id,   
                                Name = itemDto.Name,
                                Amount = itemDto.Amount,
                                DurationHours = itemDto.DurationHours,
                                CompanyId = companyId
                            };
                            category.Items.Add(item);
                        }

                        stage.Categories.Add(category);
                    }

                    template.Stages.Add(stage);
                }

                
                await _unitOfWork.hiringBudgetTemplateRepository.AddAsync(template);
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

                var detachedTemplate = JsonSerializer.Deserialize<HiringBudgetTemplate>(
                    JsonSerializer.Serialize(template)
                );
                
                await InsertIntoAuditLog(
                    tableName: "HiringBudgetTemplate",
                    action: "Create",
                    oldValues: null,                    
                    newValues: detachedTemplate
                
                );

               
                return Json(new
                {
                    success = true,
                    template = new
                    {
                        id = template.Id,
                        templateName = template.TemplateName,
                        designation = template.Designation,
                        totalBudget = template.TotalBudget,
                        totalDurationHours = template.TotalDurationHours,
                        createdAt = template.CreatedAt,
                        CompanyId = companyId
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while saving the hiring budget template",
                    details = $"Exception: {ex.Message} | Inner Exception: {ex.InnerException?.Message ?? "No inner exception"}"
                });
            }
        }

        // Method to update an existing hiring budget template
        [HttpPost]
        public async Task<IActionResult> UpdateHiringTemplate(string jsonData)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            if (string.IsNullOrEmpty(jsonData))
            {
                return Json(new { success = false, message = "No data provided" });
            }

            try
            {
                var dto = JsonSerializer.Deserialize<UpdateHiringBudgetTemplateViewModel>(
                    jsonData,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                var existingTemplate = await _unitOfWork.hiringBudgetTemplateRepository.GetByIdAsync(dto.Id, companyId);
                if (existingTemplate == null)
                {
                    return Json(new { success = false, message = "Template not found" });
                }

                
                var oldTemplate = JsonSerializer.Deserialize<HiringBudgetTemplate>(
                    JsonSerializer.Serialize(existingTemplate)
                );  
                existingTemplate.TemplateName = dto.TemplateName;
                existingTemplate.DesignationId = dto.DesignationId;
                existingTemplate.Designation = dto.Designation;
                existingTemplate.TotalBudget = dto.TotalBudget;
                existingTemplate.TotalDurationHours = dto.TotalDurationHours;
                existingTemplate.UpdatedAt = DateTime.UtcNow;

                
                existingTemplate.Stages.Clear();

                foreach (var stageDto in dto.Stages)
                {
                    var stage = new HiringBudgetStage
                    {
                        HiringBudgetTemplateId = existingTemplate.Id,
                        StageType = stageDto.StageType,
                        TotalAmount = stageDto.TotalAmount,
                        TotalDurationHours = stageDto.TotalDurationHours,
                        Categories = new Collection<HiringBudgetCategory>(),
                        CompanyId = companyId
                    };

                    // Add updated categories and items
                    foreach (var categoryDto in stageDto.Categories)
                    {
                        var category = new HiringBudgetCategory
                        {
                            HiringStageId = stage.Id,
                            CategoryType = categoryDto.CategoryType,
                            TotalAmount = categoryDto.TotalAmount,
                            TotalDurationHours = categoryDto.TotalDurationHours,
                            Items = new Collection<HiringBudgetItem>(),
                            CompanyId = companyId
                        };

                        foreach (var itemDto in categoryDto.Items)
                        {
                            var item = new HiringBudgetItem
                            {
                                BudgetCategoryId = category.Id,
                                Name = itemDto.Name,
                                Amount = itemDto.Amount,
                                DurationHours = itemDto.DurationHours,
                                CompanyId = companyId
                            };
                            category.Items.Add(item);
                        }

                        stage.Categories.Add(category);
                    }

                    existingTemplate.Stages.Add(stage);
                }

                
                _unitOfWork.hiringBudgetTemplateRepository.Update(existingTemplate);

                // Save changes
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

                var detachedNewTemplate = JsonSerializer.Deserialize<HiringBudgetTemplate>(
                    JsonSerializer.Serialize(existingTemplate)
                );
                
                await InsertIntoAuditLog(
                    tableName: "HiringBudgetTemplate",
                    action: "Update",
                    oldValues: oldTemplate,
                    newValues: detachedNewTemplate
                
                );

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to update template", details = ex.Message });
            }
        }

        // Method to delete a hiring budget template
        [HttpGet]
        public async Task<IActionResult> DeleteHiringTemplate(string id)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null) return Json(new { success = false, message = "Company not found" });

            try
            {
                var template = await _unitOfWork.hiringBudgetTemplateRepository.GetByIdAsync(id, companyId);
                if (template == null) return NotFound();

                var oldTemplate = JsonSerializer.Deserialize<HiringBudgetTemplate>(
                    JsonSerializer.Serialize(template)
                );

                _unitOfWork.hiringBudgetTemplateRepository.Remove(template);
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

                await InsertIntoAuditLog(
                    tableName: "HiringBudgetTemplate",
                    action: "Delete",
                    oldValues: oldTemplate,
                    newValues: null
                );

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        public IActionResult Create()
        {
            return View();
        }
        // Method to fetch designations for the current company

        //[HttpGet]
        //public async Task<IActionResult> GetDesignations()
        //{
        //    string? companyId =  User.GetCompanyId();
        //    if (companyId == null)
        //    {
        //        return Json(new { success = false, message = "An error occurred while determining company" });
        //    }
        //    List<Core.DTO.Requisitions.DesignationViewModel> designations = await _unitOfWork.hiringBudgetTemplateRepository.GetDesignationsAsync(companyId);
        //    return Json(designations);
        //}
        [HttpGet]
        public async Task<IActionResult> GetDesignations(string search)
        {
            string companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return Json(new List<object>());

            var designationsList = _unitOfWork.designationRepository.GetAll()
                .Where(d => d.CompanyId == companyId);

            if (!string.IsNullOrEmpty(search))
            {
                designationsList = designationsList.Where(d => d.DesigName.Contains(search, StringComparison.OrdinalIgnoreCase));
                
                designationsList = designationsList.OrderBy(d => d.DesigName).Take(50);
            }
            else
            {
                
                designationsList = designationsList.OrderBy(d => d.DesigName);
            }

            var designations = designationsList
                .Select(d => new { id = d.Id, name = d.DesigName })
                .ToList();

            return Json(designations);
        }

    }
}
