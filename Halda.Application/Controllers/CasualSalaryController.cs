using Halda.Application.AuthorizationAttribute;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Process;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class CasualSalaryController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;

        public CasualSalaryController(IUnitOfWork unitOfWork, IFileService fileService, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
        }

        public IActionResult CasualSalary()
        {
            ViewBag.CompanyId = User?.FindFirst("CompanyId")?.Value ?? "defaultCompanyId";
            ViewBag.UserId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "defaultUserId";
            return View("~/Views/processIndex/CasualSalary.cshtml");
        }

        [HttpGet]
        public IActionResult CasualSalaryView()
        {
            ViewBag.CompanyId = User?.FindFirst("CompanyId")?.Value ?? "defaultCompanyId";
            return View("~/Views/processIndex/CasualSalaryView.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryComponents(string componentType)
        {
            try
            {
                var companyId = User?.FindFirst("CompanyId")?.Value;
                int cType = componentType.ToLower() == "deduction" ? 1 : 0;

                var components = await _unitOfWork.casualSalaryRepository
                    .GetSalaryComponentsByTypeAndCompany(companyId, cType, HttpContext.RequestAborted);

                var response = components.Select(c => new
                {
                    id = c.Id,
                    salaryComponentName = c.SalaryComponentName,
                    salaryComponentShortName = c.SalaryComponentShortName,
                    columnName = c.ColumnName
                }).ToList();

                return Json(new { data = response });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Failed to load {componentType} components: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCasualSalarySetting()
        {
            try
            {
                var companyId = User?.FindFirst("CompanyId")?.Value;
                var settings = await _unitOfWork.casualSalaryRepository
                    .GetByConditionAsync(
                        predicate: s => s.CompanyId == companyId && !s.IsDelete,
                        token: HttpContext.RequestAborted);

                var setting = settings.FirstOrDefault();
                if (settings.Count > 1)
                {
                    Console.WriteLine($"Warning: Multiple CasualSalarySetting records found for CompanyId {companyId}");
                }

                if (setting != null)
                {
                    // Get all components for the company
                    var allComponents = await _unitOfWork.casualSalaryRepository
                        .GetSalaryComponentsByCompany(companyId, HttpContext.RequestAborted);

                    var includedNames = setting.IncludedNames?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();
                    var includedColumns = setting.IncludedColumns?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();

                    // Calculate excluded components
                    var excludedNames = allComponents
                        .Where(c => !includedNames.Contains(c.SalaryComponentName))
                        .Select(c => c.SalaryComponentName)
                        .ToArray();
                    var excludedColumns = allComponents
                        .Where(c => !includedColumns.Contains(c.ColumnName))
                        .Select(c => c.ColumnName)
                        .ToArray();

                    var response = new
                    {
                        setting.Id,
                        excludedNames = string.Join(",", excludedNames),
                        excludedColumns = string.Join(",", excludedColumns),
                        setting.SalaryType,
                        setting.CompanyId
                    };
                    return Json(response);
                }

                return Json(new { excludedNames = "", excludedColumns = "", salaryType = "", companyId = companyId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to load configuration: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveCasualSalarySetting([FromBody] CasualSalarySettingDTO model)
        {
            try
            {
                var modelJson = JsonSerializer.Serialize(model);
                Console.WriteLine($"Received SaveCasualSalarySetting request: {modelJson}");

                var companyId = User?.FindFirst("CompanyId")?.Value;
                var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    Console.WriteLine($"CompanyId or UserId is missing. CompanyId: {companyId}, UserId: {userId}");
                    return BadRequest(new { message = "Company ID or User ID is missing." });
                }

                // Get all components for the company
                var allComponents = await _unitOfWork.casualSalaryRepository
                    .GetSalaryComponentsByCompany(companyId, HttpContext.RequestAborted);

                // Parse excluded components from client
                var excludedNames = model.ExcludedNames?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToArray() ?? Array.Empty<string>();
                var excludedColumns = model.ExcludedColumns?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToArray() ?? Array.Empty<string>();

                // Validate excluded components
                if (excludedNames.Length != excludedColumns.Length)
                {
                    Console.WriteLine($"Mismatched excludedNames and excludedColumns counts. Names: {model.ExcludedNames}, Columns: {model.ExcludedColumns}");
                    return BadRequest(new { message = "The number of excluded names and columns must match." });
                }

                // Calculate included components
                var includedNames = allComponents
                    .Where(c => !excludedNames.Contains(c.SalaryComponentName))
                    .Select(c => c.SalaryComponentName)
                    .ToArray();
                var includedColumns = allComponents
                    .Where(c => !excludedColumns.Contains(c.ColumnName))
                    .Select(c => c.ColumnName)
                    .ToArray();

                // Ensure includedNames is not empty to satisfy NOT NULL constraint
                var includedNamesString = includedNames.Any() ? string.Join(",", includedNames) : "None";
                var includedColumnsString = includedColumns.Any() ? string.Join(",", includedColumns) : "None";

                // Validate included components
                if (includedNames.Length != includedColumns.Length)
                {
                    Console.WriteLine($"Mismatched includedNames and includedColumns counts. Names: {includedNamesString}, Columns: {includedColumnsString}");
                    return BadRequest(new { message = "The number of included names and columns must match." });
                }

                var repo = _unitOfWork.casualSalaryRepository;
                var casualSalarySetting = new CasualSalarySetting
                {
                    Id = string.IsNullOrEmpty(model.Id) ? Guid.NewGuid().ToString() : model.Id,
                    IncludedNames = includedNamesString,
                    IncludedColumns = includedColumnsString,
                    SalaryType = model.SalaryType,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow
                };

                if (string.IsNullOrEmpty(model.Id))
                {
                    Console.WriteLine($"Creating new CasualSalarySetting with ID: {casualSalarySetting.Id}");
                    await repo.AddAsync(casualSalarySetting);
                }
                else
                {
                    Console.WriteLine($"Updating existing CasualSalarySetting with ID: {casualSalarySetting.Id}");
                    var settings = await repo.GetByConditionAsync(
                        predicate: s => s.Id == model.Id && s.CompanyId == companyId && !s.IsDelete,
                        token: HttpContext.RequestAborted);

                    var existing = settings.FirstOrDefault();
                    if (existing == null)
                    {
                        Console.WriteLine($"Configuration not found for ID: {model.Id}, CompanyId: {companyId}. Creating new record.");
                        casualSalarySetting.Id = Guid.NewGuid().ToString();
                        casualSalarySetting.CreatedByUserId = userId;
                        casualSalarySetting.DateAdded = DateTime.UtcNow;
                        await repo.AddAsync(casualSalarySetting);
                    }
                    else
                    {
                        existing.IncludedNames = casualSalarySetting.IncludedNames;
                        existing.IncludedColumns = casualSalarySetting.IncludedColumns;
                        existing.SalaryType = casualSalarySetting.SalaryType;
                        existing.UpdateByUserId = userId;
                        existing.DateUpdated = DateTime.UtcNow;

                        Console.WriteLine($"Updating CasualSalarySetting: IncludedNames: {existing.IncludedNames}, IncludedColumns: {existing.IncludedColumns}, SalaryType: {existing.SalaryType}, UpdateByUserId: {userId}, DateUpdated: {existing.DateUpdated}");
                        await repo.EditAsync(existing);
                    }
                }

                Console.WriteLine("Saving changes to database...");
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);
                Console.WriteLine($"CasualSalarySetting saved successfully: {casualSalarySetting.Id}");

                // Return response with excludedNames and excludedColumns for client compatibility
                var response = new
                {
                    Id = casualSalarySetting.Id,
                    excludedNames = model.ExcludedNames,
                    excludedColumns = model.ExcludedColumns,
                    SalaryType = casualSalarySetting.SalaryType,
                    CompanyId = casualSalarySetting.CompanyId
                };

                return Json(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save CasualSalarySetting: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return StatusCode(500, new { message = "Failed to save configuration: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCasualSalarySetting(string id)
        {
            try
            {
                var companyId = User?.FindFirst("CompanyId")?.Value;
                var settings = await _unitOfWork.casualSalaryRepository
                    .GetByConditionAsync(
                        predicate: s => s.Id == id && s.CompanyId == companyId && !s.IsDelete,
                        token: HttpContext.RequestAborted);

                var setting = settings.FirstOrDefault();
                if (setting == null)
                {
                    return BadRequest(new { message = "Configuration not found." });
                }

                await _unitOfWork.casualSalaryRepository.SoftDeleteAsync(setting);
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete configuration: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessCasualSalary([FromBody] ProcessCasualSalaryModel model)
        {
            try
            {
                var companyId = User?.FindFirst("CompanyId")?.Value;
                var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { message = "Company ID or User ID is missing." });
                }

                // Get the current configuration for the company
                var settings = await _unitOfWork.casualSalaryRepository
                    .GetByConditionAsync(
                        predicate: s => s.CompanyId == companyId && !s.IsDelete,
                        token: HttpContext.RequestAborted);

                var setting = settings.FirstOrDefault();
                if (setting == null)
                {
                    return BadRequest(new { message = "No configuration found. Please configure the casual salary settings first." });
                }

                // Determine the date range - using current month
                var today = DateTime.Today;
                var fromDate = new DateTime(today.Year, today.Month, 1);
                var toDate = fromDate.AddMonths(1).AddDays(-1);

                // Call the stored procedure
                await _unitOfWork.casualSalaryRepository.ProcessCasualSalaryAsync(
                    companyId,
                    fromDate,
                    toDate,
                    setting.IncludedColumns,
                    setting.SalaryType,
                    model.EmployeeIds,
                    HttpContext.RequestAborted);

                return Json(new { success = true, message = "Casual salary processed successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to process casual salary: " + ex.Message });
            }
        }

        public class ProcessCasualSalaryModel
        {
            public List<string> EmployeeIds { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> GetCasualSalaryList(int? month, int? year, string quarter, string filterType = "monthly")
        {
            try
            {
                var companyId = User?.FindFirst("CompanyId")?.Value;
                var data = await _unitOfWork.casualSalaryRepository.GetCasualSalaryData(companyId);

                // Apply filters in memory since we're now working with a List
                if (filterType == "monthly" && month.HasValue && year.HasValue)
                {
                    data = data.Where(s => s.Month == month.Value && s.Year == year.Value).ToList();
                }
                else if (filterType == "quarterly" && !string.IsNullOrEmpty(quarter) && year.HasValue)
                {
                    int startMonth = 0;
                    int endMonth = 0;

                    switch (quarter)
                    {
                        case "Q1":
                            startMonth = 1;
                            endMonth = 3;
                            break;
                        case "Q2":
                            startMonth = 4;
                            endMonth = 6;
                            break;
                        case "Q3":
                            startMonth = 7;
                            endMonth = 9;
                            break;
                        case "Q4":
                            startMonth = 10;
                            endMonth = 12;
                            break;
                    }

                    data = data.Where(s => s.Year == year.Value && s.Month >= startMonth && s.Month <= endMonth).ToList();
                }
                else if (filterType == "annually" && year.HasValue)
                {
                    data = data.Where(s => s.Year == year.Value).ToList();
                }

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCasualSalarySheet(int? month, int? year, string quarter, string filterType = "monthly")
        {
            try
            {
                var companyId = User?.FindFirst("CompanyId")?.Value;
                var result = await _unitOfWork.casualSalaryRepository.GetCasualSalarySheet(companyId, month, year, quarter, filterType);
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCasualSalaryPdf(string id)
        {
            try
            {
                var companyId = User?.FindFirst("CompanyId")?.Value;
                var salaryData = await _unitOfWork.casualSalaryRepository.GetCasualSalaryById(id, companyId);

                if (salaryData == null)
                {
                    return NotFound();
                }

                // Generate PDF logic here
                // This would typically use a library like iTextSharp or PdfSharp
                // For now, we'll return a placeholder response
                return File(new byte[0], "application/pdf", "CasualSalary.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }

    public class CasualSalarySettingDTO
    {
        public string Id { get; set; }
        public string ExcludedNames { get; set; }
        public string ExcludedColumns { get; set; }
        public string SalaryType { get; set; }
        public string CompanyId { get; set; }
    }
}