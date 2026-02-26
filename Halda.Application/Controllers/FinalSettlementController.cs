using DocumentFormat.OpenXml.Wordprocessing;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Implementation;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Npgsql;
using NuGet.Protocol.Core.Types;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using JsonException = Newtonsoft.Json.JsonException;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class FinalSettlementController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public FinalSettlementController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult CreateTemplate()
        {
            return View();
        }

        public IActionResult SettlementSheet()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> setup()
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                ViewBag.ErrorMessage = "Company ID is missing.";
                return View(new settlement_setup_TEST());
            }

            var existingSetup = await _unitOfWork.finalSettlementRepository
                .SingleOrDefaultSettlementSetupAsync(s => s.CompanyId == companyId, CancellationToken.None);

            return View(existingSetup ?? new settlement_setup_TEST());
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryComponents(int componentType)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var components = await _unitOfWork.finalSettlementRepository.GetSalaryComponentsByTypeAndCompany(companyId, componentType);
                return Json(new { success = true, data = components });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryTemplateComponentByComponentId(string componentId)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var templateComponent = await _unitOfWork.finalSettlementRepository.GetSalaryTemplateComponentByComponentId(componentId, companyId);
                return Json(new { success = true, data = templateComponent });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadTemplateAttachments(List<IFormFile> files)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (files == null || !files.Any())
                {
                    return Json(new { success = false, message = "No files were uploaded." });
                }

                List<string> filePaths = new List<string>();
                var fileService = HttpContext.RequestServices.GetService(typeof(IFileService)) as IFileService;

                if (fileService == null)
                {
                    return Json(new { success = false, message = "File service is not available." });
                }

                // Define the folder where files will be stored
                string saveFolder = Path.Combine("Media", "OffboardDocs");
                string physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", saveFolder);

                // Create directory if it doesn't exist
                if (!Directory.Exists(physicalPath))
                {
                    Directory.CreateDirectory(physicalPath);
                }

                // Optional: Define maximum file size (e.g., 10MB)
                const long maxFileSize = 10 * 1024 * 1024; // 10MB in bytes

                foreach (var file in files)
                {
                    if (file.Length == 0)
                    {
                        continue; // Skip empty files
                    }

                    // Validate file size
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { success = false, message = $"File {file.FileName} exceeds the maximum size of 10MB." });
                    }

                    try
                    {
                        // Get original filename and extension
                        string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                        string extension = Path.GetExtension(file.FileName)?.ToLower() ?? "";
                        if (string.IsNullOrEmpty(fileName))
                        {
                            fileName = "unnamed"; // Handle files with no name
                        }

                        // Generate a unique filename
                        string finalFileName = $"{fileName}{extension}";
                        string fullPath = Path.Combine(physicalPath, finalFileName);
                        int counter = 1;

                        // Handle duplicate filenames
                        while (System.IO.File.Exists(fullPath))
                        {
                            finalFileName = $"{fileName}_{counter}{extension}";
                            fullPath = Path.Combine(physicalPath, finalFileName);
                            counter++;
                        }

                        // Save the file
                        using (var fileStream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        // Add the relative path to be saved in the database
                        string relativePath = Path.Combine(saveFolder, finalFileName).Replace("\\", "/");
                        filePaths.Add(relativePath);
                    }
                    catch (Exception ex)
                    {
                        // Log the error (you can use a logging framework like Serilog or NLog)
                        Console.WriteLine($"Error uploading file {file.FileName}: {ex.Message}");
                        return Json(new { success = false, message = $"Error uploading file {file.FileName}: {ex.Message}" });
                    }
                }

                if (!filePaths.Any())
                {
                    return Json(new { success = false, message = "No valid files were uploaded." });
                }

                return Json(new { success = true, filePaths });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error in UploadTemplateAttachments: {ex.Message}");
                return Json(new { success = false, message = "An unexpected error occurred while uploading files." });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveFinalSettlementTemplate([FromBody] FinalSettlementTemplateViewModel model)
        {
            try
            {
                // Check if model is null
                if (model == null)
                {
                    return Json(new { success = false, message = "Request data is missing or invalid." });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                // Validate unit of work and repository
                if (_unitOfWork == null || _unitOfWork.finalSettlementRepository == null)
                {
                    return Json(new { success = false, message = "Internal service configuration error." });
                }

                if (!Enum.TryParse<SettlementProcessType>(model.ProcessType, out var processType))
                {
                    return Json(new { success = false, message = "Invalid process type selected." });
                }

                if (!Enum.TryParse<PerDayRatePolicy>(model.PerDayRatePolicy, out var perDayRatePolicy))
                {
                    return Json(new { success = false, message = "Invalid per day rate policy selected." });
                }

                if (!string.IsNullOrEmpty(model.Attachments))
                {
                    if (model.Attachments.StartsWith("http"))
                    {
                        var urlPattern = @"^(https?:\/\/)?([\w-]+\.)+[\w-]+(\/[\w- ./?%&=]*)?$";
                        if (!System.Text.RegularExpressions.Regex.IsMatch(model.Attachments, urlPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                        {
                            return Json(new { success = false, message = "Invalid URL format for attachments." });
                        }
                    }
                }

                if (!string.IsNullOrEmpty(model.OriginalTemplateName))
                {
                    var existingSettlements = await _unitOfWork.finalSettlementRepository
                        .GetTemplateDetailsByName(model.OriginalTemplateName, companyId);
                    if (existingSettlements?.Any() == true)
                    {
                        foreach (var settlement in existingSettlements)
                        {
                            settlement.IsDelete = true;
                        }
                        await _unitOfWork.SaveAsync(CancellationToken.None);
                    }
                }

                var finalSettlements = new List<FinalSettlement>();

                if (model.AdditionComponents != null)
                {
                    foreach (var component in model.AdditionComponents)
                    {
                        if (component == null || string.IsNullOrEmpty(component.SalaryComponentId))
                            continue;

                        var finalSettlement = new FinalSettlement
                        {
                            Id = Guid.NewGuid().ToString(),
                            TemplateName = model.TemplateName,
                            FinalSettlementTemplateType = SettlementTemplateType.Addition,
                            CompanyId = companyId,
                            Amount = component.Amount,
                            Formula = component.Formula,
                            Condition = component.Condition,
                            SettlementProcessType = processType,
                            PerDayRatePolicy = perDayRatePolicy,
                            Attachments = model.Attachments,
                            Installment = model.Installment
                        };

                        if (component.Source == "SalaryComponents")
                            finalSettlement.SalaryComponentId = component.SalaryComponentId;
                        else if (component.Source == "NewComponents")
                            finalSettlement.NewComponentId = component.SalaryComponentId;
                        else if (component.Source == "FixedComponent")
                            finalSettlement.FixedComponentId = component.SalaryComponentId;
                        else if (component.Source == "Leaves")
                            finalSettlement.LeaveID = component.SalaryComponentId;
                        else if (component.Source == "Allowance")
                            finalSettlement.AllowanceComponentId = component.SalaryComponentId;

                        finalSettlements.Add(finalSettlement);
                    }
                }

                if (model.DeductionComponents != null)
                {
                    foreach (var component in model.DeductionComponents)
                    {
                        if (component == null || string.IsNullOrEmpty(component.SalaryComponentId))
                            continue;

                        var finalSettlement = new FinalSettlement
                        {
                            Id = Guid.NewGuid().ToString(),
                            TemplateName = model.TemplateName,
                            FinalSettlementTemplateType = SettlementTemplateType.Deduction,
                            CompanyId = companyId,
                            Amount = component.Amount,
                            Formula = component.Formula,
                            Condition = component.Condition,
                            SettlementProcessType = processType,
                            PerDayRatePolicy = perDayRatePolicy,
                            Attachments = model.Attachments,
                            Installment = model.Installment
                        };

                        if (component.Source == "SalaryComponents")
                            finalSettlement.SalaryComponentId = component.SalaryComponentId;
                        else if (component.Source == "NewComponents")
                            finalSettlement.NewComponentId = component.SalaryComponentId;
                        else if (component.Source == "FixedComponent")
                            finalSettlement.FixedComponentId = component.SalaryComponentId;
                        else if (component.Source == "Leaves")
                            finalSettlement.LeaveID = component.SalaryComponentId;
                        else if (component.Source == "Allowance")
                            finalSettlement.AllowanceComponentId = component.SalaryComponentId;

                        finalSettlements.Add(finalSettlement);
                    }
                }

                foreach (var settlement in finalSettlements)
                {
                    _unitOfWork.finalSettlementRepository.Add(settlement);
                }

                await _unitOfWork.SaveAsync(CancellationToken.None);

                return Json(new { success = true, message = "Template saved successfully." });
            }
            catch (Exception ex)
            {
                // Enhanced logging for debugging
                Console.WriteLine($"Error saving final settlement template: {ex}");
                return Json(new { success = false, message = $"An error occurred while saving the template: {ex.Message}" });
            }
        }


        public class FinalSettlementTemplateViewModel
        {
            public string TemplateName { get; set; }
            public string OriginalTemplateName { get; set; }
            public string ProcessType { get; set; } // Add this to capture Base or NetPayable
            public string PerDayRatePolicy { get; set; }
            public string Attachments { get; set; }
            public string? Installment { get; set; }
            public List<FinalSettlementComponentViewModel> AdditionComponents { get; set; } = new List<FinalSettlementComponentViewModel>();
            public List<FinalSettlementComponentViewModel> DeductionComponents { get; set; } = new List<FinalSettlementComponentViewModel>();
        }

        public class FinalSettlementComponentViewModel
        {
            public string SalaryComponentId { get; set; }
            public string Amount { get; set; }
            public string Formula { get; set; }
            public string Condition { get; set; }
            public int FinalSettlementTemplateType { get; set; }
            public string Source { get; set; } // "SalaryComponents" or "NewComponents" or "Leaves"
        }

        [HttpGet]
        public async Task<IActionResult> GetTemplates(string searchTerm = "", bool forDropdown = false)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var templates = await _unitOfWork.finalSettlementRepository.GetAllTemplatesByCompany(companyId, searchTerm, forDropdown);
                return Json(new { success = true, templates });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTemplate(string templateName)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var result = await _unitOfWork.finalSettlementRepository.SoftDeleteTemplateAsync(templateName, companyId);
                if (result)
                {
                    return Json(new { success = true, message = "Template deleted successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to delete template or template not found." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees(string searchquery = "", string filterData = null, int size = 0)
        {
            // Log received parameters
            Console.WriteLine($"GetEmployees called with searchquery: {searchquery}, filterData: {filterData}, size: {size}");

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
                    Console.WriteLine("Deserialized filters count: " + (filters?.Count ?? 0));
                    if (filters != null)
                    {
                        foreach (var filter in filters)
                        {
                            Console.WriteLine($"Field: {filter.Key}, Values count: {filter.Value.Values?.Count ?? 0}");
                        }
                    }
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"Invalid filter format: {ex.Message}");
                    return Json(new EmployeeDTO[0]); // Return empty array
                }
            }

            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    Console.WriteLine("Company ID is missing");
                    return Json(new EmployeeDTO[0]); // Return empty array
                }

                var employees = await _unitOfWork.finalSettlementRepository.GetEmployeesByCompany(companyId, searchquery, filters);

                // Always return a plain array of employee objects
                var employeeData = employees
                    .Select(e => new EmployeeDTO
                    {
                        EmployeeCode = e.EmployeeCode != "N/A" ? e.EmployeeCode : null,
                        FullName = e.FullName != " " ? e.FullName : null,
                        Designation = e.Designation != "N/A" ? e.Designation : null,
                        Department = e.Department != "N/A" ? e.Department : null,
                        EmpId = e.EmpId,
                        PhotoPath = e.PhotoPath ?? ""
                    })
                    .Where(e => e.EmployeeCode != null || e.FullName != null || e.Designation != null || e.Department != null)
                    .ToList();

                Console.WriteLine($"Returning {employeeData.Count} employees as array");
                return Json(employeeData); // Always return plain array
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetEmployees: {ex.Message}");
                return Json(new EmployeeDTO[0]); // Return empty array
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveSalaryComponent([FromBody] NewComponent model, CancellationToken token)
        {
            if (model == null || string.IsNullOrEmpty(model.ComponentName))
            {
                return BadRequest(new { error = true, message = "Invalid Component data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                var existingComponent = await _unitOfWork.finalSettlementRepository.SingleOrDefaultNewComponentAsync(
                    g => g,
                    token,
                    predicate: g =>
                        g.CompanyId == companyId &&
                        g.ComponentName.ToLower() == model.ComponentName.ToLower() &&
                        g.FinalSettlementTemplateType == model.FinalSettlementTemplateType
                );

                if (existingComponent != null)
                {
                    return BadRequest(new { error = true, message = "This component already exists in the company" });
                }

                model.CompanyId = companyId;
                model.Id = Guid.NewGuid().ToString();

                var componentCount = await _unitOfWork.finalSettlementRepository.CountNewComponentsAsync(
                    g => g.CompanyId == companyId && g.FinalSettlementTemplateType == model.FinalSettlementTemplateType,
                    token
                );
                var prefix = model.FinalSettlementTemplateType == SettlementTemplateType.Addition ? "earn" : "ded";
                model.ColumnName = $"{prefix}{componentCount + 1:D3}";

                await _unitOfWork.finalSettlementRepository.AddNewComponentAsync(model, token);
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    error = false,
                    message = "Component saved successfully",
                    value = model.ComponentName,
                    id = model.Id
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving Component: {ex}");
                return StatusCode(500, new { error = true, message = "An error occurred while processing your request." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AssignEmployeesToTemplate([FromBody] AssignEmployeesViewModel model)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (model == null)
                {
                    return Json(new { success = false, message = "Request data is null." });
                }

                if (string.IsNullOrEmpty(model.TemplateName))
                {
                    return Json(new { success = false, message = "Template name is missing." });
                }

                if (model.EmployeeIds == null || !model.EmployeeIds.Any())
                {
                    return Json(new { success = false, message = "No employees selected." });
                }

                if (model.ComponentIds == null || !model.ComponentIds.Any())
                {
                    return Json(new { success = false, message = "No components selected." });
                }

                // Convert EmployeeIds and ComponentIds to comma-separated strings
                var employeeIds = string.Join(",", model.EmployeeIds);
                var componentIds = string.Join(",", model.ComponentIds);

                // Call the stored procedure
                await _unitOfWork.finalSettlementRepository.ProcessFinalSettlement(
                    model.TemplateName,
                    employeeIds,
                    companyId,
                    componentIds
                );

                return Json(new { success = true, message = "Employees assigned to template successfully." });
            }
            catch (Exception ex)
            {
                // Clean up the error message
                string errorMessage = ex.Message;
                if (errorMessage.Contains("Error processing settlement: P0001:"))
                {
                    errorMessage = errorMessage.Replace("Error processing settlement: P0001:", "").Trim();
                }

                // Check if the error is related to missing salary data
                if (errorMessage.Contains("No salary data found") || errorMessage.Contains("No Base value found") || errorMessage.Contains("No NetPayable value found"))
                {
                    return Json(new { success = false, message = errorMessage });
                }

                return Json(new { success = false, message = $"Error: {errorMessage}. Stack trace: {ex.StackTrace}" });
            }
        }

        public class AssignEmployeesViewModel
        {
            public string TemplateName { get; set; }
            public List<string> EmployeeIds { get; set; }
            public List<string> ComponentIds { get; set; }
        }


        [HttpGet]
        public async Task<IActionResult> GetTemplateForEdit(string templateName)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var templateComponents = await _unitOfWork.finalSettlementRepository.GetTemplateDetailsByName(templateName, companyId);

                if (!templateComponents.Any())
                {
                    return Json(new { success = false, message = "Template not found." });
                }

                var firstComponent = templateComponents.FirstOrDefault();
                var processType = firstComponent?.SettlementProcessType.ToString();
                var perDayRatePolicy = firstComponent?.PerDayRatePolicy.ToString();
                var attachments = firstComponent?.Attachments;

                var additionComponents = templateComponents
                    .Where(c => c.FinalSettlementTemplateType == SettlementTemplateType.Addition)
                    .Select(c => new
                    {
                        id = c.Id,
                        templateName = c.TemplateName,
                        type = c.SalaryComponentId ?? c.NewComponentId ?? c.FixedComponentId ?? c.LeaveID ?? c.AllowanceComponentId,
                        salaryComponentName = c.SalaryComponent?.SalaryComponentName ?? c.NewComponent?.ComponentName ?? c.ComponentName?.ComponentName ?? c.LeaveName?.LeaveName ?? c.AllowanceComponent?.Name ?? "Unknown",
                        fixedAmount = c.Amount,
                        formula = c.Formula,
                        condition = c.Condition ?? "{}",
                        source = c.SalaryComponentId != null ? "SalaryComponents" : c.NewComponentId != null ? "NewComponents" : c.FixedComponentId != null ? "FixedComponent" : c.LeaveID != null ? "Leaves" : c.AllowanceComponentId != null ? "Allowance" : "Unknown"
                    }).ToList();

                var deductionComponents = templateComponents
                    .Where(c => c.FinalSettlementTemplateType == SettlementTemplateType.Deduction)
                    .Select(c => new
                    {
                        id = c.Id,
                        templateName = c.TemplateName,
                        type = c.SalaryComponentId ?? c.NewComponentId ?? c.FixedComponentId ?? c.LeaveID ?? c.AllowanceComponentId,
                        salaryComponentName = c.SalaryComponent?.SalaryComponentName ?? c.NewComponent?.ComponentName ?? c.ComponentName?.ComponentName ?? c.LeaveName?.LeaveName ?? c.AllowanceComponent?.Name ?? "Unknown",
                        fixedAmount = c.Amount,
                        formula = c.Formula,
                        condition = c.Condition ?? "{}",
                        source = c.SalaryComponentId != null ? "SalaryComponents" : c.NewComponentId != null ? "NewComponents" : c.FixedComponentId != null ? "FixedComponent" : c.LeaveID != null ? "Leaves" : c.AllowanceComponentId != null ? "Allowance" : "Unknown"
                    }).ToList();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        templateName = templateName,
                        processType = processType,
                        perDayRatePolicy = perDayRatePolicy,
                        additionComponents = additionComponents,
                        deductionComponents = deductionComponents,
                        attachments = attachments
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> SearchNewComponents(string searchTerm, int page, int componentType, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var query = await _unitOfWork.finalSettlementRepository
                    .GetAllNewComponents(g => g, token);

                query = query.Where(nc => nc.CompanyId == companyId &&
                                         nc.FinalSettlementTemplateType == (SettlementTemplateType)componentType);

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(nc => nc.ComponentName.ToLower().Contains(searchTerm.ToLower()));
                }

                var components = await query
                    .Select(nc => new
                    {
                        id = nc.Id,
                        text = nc.ComponentName,
                        columnName = nc.ColumnName
                    })
                    .ToListAsync(token);

                return Json(new { success = true, data = components });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching components: {ex.Message}" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetSystemComponents()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var components = await _unitOfWork.finalSettlementRepository.GetSystemComponents(companyId);
                return Json(new { success = true, data = components });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetFinalSettlementSheetData(
     string year = null,
     string month = null,
     string searchquery = "",
     string filterData = null,
     int page = 1,
     int size = 10)
        {
            Console.WriteLine($"Received request with year: {year}, month: {month}, searchquery: {searchquery}, filterData: '{filterData ?? "null"}', page: {page}, size: {size}");

            // Parse filter data
            Dictionary<string, FilterDTO.FilterField> filters = null;
            if (!string.IsNullOrEmpty(filterData) && filterData.ToLower() != "null")
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                try
                {
                    // Decode filterData to handle URL-encoded characters
                    string decodedFilterData = System.Net.WebUtility.UrlDecode(filterData);
                    Console.WriteLine($"Decoded filterData: {decodedFilterData}");
                    filters = JsonSerializer.Deserialize<Dictionary<string, FilterDTO.FilterField>>(decodedFilterData, options);
                    Console.WriteLine($"Deserialized filters count: {filters?.Count ?? 0}");
                    if (filters != null)
                    {
                        foreach (var filter in filters)
                        {
                            Console.WriteLine($"Field: {filter.Key}, Values: {string.Join(", ", filter.Value.Values)}, Operator: {filter.Value.Operator}");
                        }
                    }
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"Filter deserialization error: {ex.Message}");
                    return Json(new { success = false, message = "Invalid filter data format: " + ex.Message });
                }
            }

            try
            {
                var companyId = User.GetCompanyId();
                Console.WriteLine($"Fetching data for companyId: {companyId}");

                (List<FinalSettlementSheetDTO> data, int totalRecords) = await _unitOfWork.finalSettlementRepository.GetFinalSettlementSheetData(
                    companyId, year, month, searchquery, filters, page, size, CancellationToken.None);

                var lastPage = (int)Math.Ceiling((double)totalRecords / size);

                foreach (var item in data)
                {
                    if (item.componentMappings != null)
                    {
                        var componentLabels = new Dictionary<string, string>();
                        foreach (var mapping in item.componentMappings)
                        {
                            componentLabels[mapping.Key] = mapping.Value;
                        }
                        item.componentLabels = componentLabels;
                    }
                    item.componentDays = item.componentDays;
                }

                Console.WriteLine($"Returning {data.Count} records for page {page}, total records: {totalRecords}");
                return Json(new
                {
                    success = true,
                    data = data,
                    last_page = lastPage
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving final settlement data: {ex.Message}");
                return Json(new
                {
                    success = false,
                    message = "An error occurred while retrieving data: " + ex.Message
                });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetAvailableYearsAndMonths()
        {
            try
            {
                var companyId = User.GetCompanyId(); // Get the current company ID from the user claims

                var yearMonthData = await _unitOfWork.finalSettlementRepository.GetAvailableYearsAndMonths(companyId, CancellationToken.None);

                // Extract distinct years and months
                var years = yearMonthData.Select(x => x.Year).Distinct().Where(y => y != null).OrderBy(y => y).ToList();
                var months = yearMonthData.Select(x => x.Month).Distinct().Where(m => m != null).OrderBy(m => m).ToList();

                return Json(new { success = true, years, months });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving years and months: {ex}");
                return Json(new { success = false, message = "An error occurred while retrieving years and months." });
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetUserFinalSettlementSheetData()
        {
            try
            {
                var companyId = User.GetCompanyId();
                var employeeId = Request.Cookies["EmployeeId"]?.Trim();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (string.IsNullOrEmpty(employeeId))
                {
                    return Json(new { success = false, message = "Employee ID is missing from cookies." });
                }

                var data = await _unitOfWork.finalSettlementRepository
                    .GetFinalSettlementSheetDataByEmployeeId(employeeId, companyId, CancellationToken.None);

                // Always return success, even if no data
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving user final settlement data: {ex}");
                return Json(new { success = false, message = "An error occurred while retrieving data." });
            }
        }


        [HttpPost]
        public async Task<IActionResult> DownloadBulkFiles([FromBody] BulkDownloadRequest request)
        {
            try
            {
                if (request == null || request.FileUrls == null || !request.FileUrls.Any())
                {
                    return BadRequest(new { success = false, message = "No files selected for download." });
                }

                // Log the received file URLs for debugging

                // Create a memory stream for the ZIP archive
                using (var memoryStream = new MemoryStream())
                {
                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        foreach (var fileUrl in request.FileUrls)
                        {
                            // Skip external URLs
                            if (fileUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }

                            // Clean the file URL (remove leading slashes and normalize)
                            var relativePath = fileUrl.TrimStart('/').Replace("\\", "/");
                            // Construct the full file path relative to wwwroot
                            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);


                            if (System.IO.File.Exists(filePath))
                            {
                                var fileName = Path.GetFileName(filePath);
                                // Ensure unique file names in the ZIP to avoid conflicts
                                var entryName = fileName;
                                var entry = archive.CreateEntry(entryName);
                                using (var entryStream = entry.Open())
                                using (var fileStream = System.IO.File.OpenRead(filePath))
                                {
                                    await fileStream.CopyToAsync(entryStream);
                                }
                            }
                            else
                            {
                            }
                        }
                    }

                    if (memoryStream.Length == 0)
                    {
                        return BadRequest(new { success = false, message = "No valid files found to include in the ZIP." });
                    }

                    memoryStream.Seek(0, SeekOrigin.Begin);
                    return File(memoryStream.ToArray(), "application/zip", "attachments.zip");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error creating ZIP file: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetFixedComponents(int? processType)
        {
            try
            {
                var components = await _unitOfWork.finalSettlementRepository.GetFixedComponents(processType);
                var result = components.Select(c => new
                {
                    id = c.Id,
                    componentName = c.ComponentName,
                    componentType = c.ComponentType,
                    settlementProcessType = c.settlementProcessType
                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveProcessType([FromForm] settlement_setup_TEST model)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    TempData["ErrorMessage"] = "Company ID is missing.";
                    return RedirectToAction("setup");
                }

                if (model == null || !Enum.IsDefined(typeof(SettlementTypeByCompany), model.processtype))
                {
                    TempData["ErrorMessage"] = "Invalid process type selected.";
                    return RedirectToAction("setup");
                }

                // Check for existing record
                var existingSetup = await _unitOfWork.finalSettlementRepository
                    .SingleOrDefaultSettlementSetupAsync(s => s.CompanyId == companyId, CancellationToken.None);

                if (existingSetup != null)
                {
                    // Update existing record
                    existingSetup.processtype = model.processtype;
                    _unitOfWork.finalSettlementRepository.UpdateSettlementSetup(existingSetup);
                }
                else
                {
                    // Create new record
                    model.CompanyId = companyId;
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.finalSettlementRepository.AddSettlementSetupAsync(model, CancellationToken.None);
                }

                await _unitOfWork.SaveAsync(CancellationToken.None);

                TempData["SuccessMessage"] = "Process type saved successfully.";
                return RedirectToAction("setup");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving process type: {ex.Message}");
                TempData["ErrorMessage"] = "An error occurred while saving the process type.";
                return RedirectToAction("setup");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSavedProcessType()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var setup = await _unitOfWork.finalSettlementRepository
                    .SingleOrDefaultSettlementSetupAsync(s => s.CompanyId == companyId, CancellationToken.None);

                return Json(new
                {
                    success = true,
                    processType = setup?.processtype
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaves()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var leaves = await _unitOfWork.finalSettlementRepository.GetLeavesByCompany(companyId);
                return Json(new { success = true, data = leaves });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CopyTemplate([FromBody] CopyTemplateViewModel model)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (model == null || string.IsNullOrEmpty(model.OriginalTemplateName) || string.IsNullOrEmpty(model.NewTemplateName))
                {
                    return Json(new { success = false, message = "Invalid request data." });
                }

                // Check if the new template name already exists
                var existingTemplate = await _unitOfWork.finalSettlementRepository
                    .GetTemplateDetailsByName(model.NewTemplateName, companyId);
                if (existingTemplate.Any())
                {
                    return Json(new { success = false, message = $"A template named '{model.NewTemplateName}' already exists." });
                }

                // Get the original template details
                var originalSettlements = await _unitOfWork.finalSettlementRepository
                    .GetTemplateDetailsByName(model.OriginalTemplateName, companyId);
                if (!originalSettlements.Any())
                {
                    return Json(new { success = false, message = "Original template not found." });
                }

                // Create new final settlement entries for the copied template
                var newSettlements = new List<FinalSettlement>();
                foreach (var original in originalSettlements)
                {
                    var newSettlement = new FinalSettlement
                    {
                        Id = Guid.NewGuid().ToString(),
                        TemplateName = model.NewTemplateName,
                        FinalSettlementTemplateType = original.FinalSettlementTemplateType,
                        CompanyId = companyId,
                        Amount = original.Amount,
                        Formula = original.Formula,
                        Condition = original.Condition,
                        SettlementProcessType = original.SettlementProcessType,
                        Attachments = original.Attachments,
                        SalaryComponentId = original.SalaryComponentId,
                        NewComponentId = original.NewComponentId,
                        FixedComponentId = original.FixedComponentId
                    };
                    newSettlements.Add(newSettlement);
                }

                // Save the new settlements
                foreach (var settlement in newSettlements)
                {
                    _unitOfWork.finalSettlementRepository.Add(settlement);
                }
                await _unitOfWork.SaveAsync(CancellationToken.None);

                return Json(new { success = true, message = $"Template copied successfully as '{model.NewTemplateName}'." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error copying template: {ex}");
                return Json(new { success = false, message = "An error occurred while copying the template." });
            }
        }

        public class CopyTemplateViewModel
        {
            public string OriginalTemplateName { get; set; }
            public string NewTemplateName { get; set; }
        }


        [HttpPost]
        public async Task<IActionResult> SaveTemplateInfo([FromBody] TemplateInfoViewModel model)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (string.IsNullOrEmpty(model.TemplateName))
                {
                    return Json(new { success = false, message = "Template name is missing." });
                }

                // Validate EffectiveDate
                DateTime? effectiveDate = null;
                if (!string.IsNullOrEmpty(model.EffectiveDate))
                {
                    if (DateTime.TryParse(model.EffectiveDate, out var parsedDate))
                    {
                        effectiveDate = DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc);
                    }
                    else
                    {
                        return Json(new { success = false, message = "Invalid effective date format." });
                    }
                }

                // Create new record
                var newDetails = new FinalSettlementDetails
                {
                    Id = Guid.NewGuid().ToString(),
                    TemplateName = model.TemplateName,
                    CompanyId = companyId,
                    Purpose = model.Purpose,
                    EffectiveDate = effectiveDate,
                    IsActive = model.IsActive,
                    Remarks = model.Remarks,
                    Attachments = model.Attachments, // Save comma-separated file paths
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow
                };
                await _unitOfWork.finalSettlementRepository.AddFinalSettlementDetailsAsync(newDetails, CancellationToken.None);

                await _unitOfWork.SaveAsync(CancellationToken.None);

                return Json(new { success = true, message = "Template information saved successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving template info: {ex}");
                return Json(new { success = false, message = "An error occurred while saving the template information." });
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetTemplateInfo(string templateName)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (string.IsNullOrEmpty(templateName))
                {
                    return Json(new { success = false, message = "Template name is missing." });
                }

                // Fetch the latest FinalSettlement record
                var template = await _unitOfWork.finalSettlementRepository
                    .GetLatestFinalSettlementAsync(
                        fs => fs.TemplateName == templateName && fs.CompanyId == companyId && !fs.IsDelete,
                        CancellationToken.None);

                if (template == null)
                {
                    return Json(new { success = true, data = new { } }); // Empty object for no data
                }

                // Fetch the latest FinalSettlementDetails for additional fields
                var templateDetails = await _unitOfWork.finalSettlementRepository
                    .GetLatestFinalSettlementDetailsAsync(
                        fs => fs.TemplateName == templateName && fs.CompanyId == companyId && !fs.IsDelete,
                        CancellationToken.None);

                var responseData = new
                {
                    creationDate = template.DateAdded?.ToString("d MMM yyyy") ?? string.Empty, // From FinalSettlement
                    purpose = templateDetails?.Purpose ?? string.Empty,
                    effectiveDate = templateDetails?.EffectiveDate?.ToString("d MMM yyyy") ?? string.Empty,
                    remarks = templateDetails?.Remarks ?? string.Empty,
                    isActive = templateDetails?.IsActive ?? false,
                    attachments = templateDetails?.Attachments?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? new string[0] // Split attachments into array
                };

                return Json(new { success = true, data = responseData });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching template info for template {templateName}: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while fetching template information." });
            }
        }

        [HttpGet]
        public IActionResult DownloadFile(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return Json(new { success = false, message = "File path is missing." });
                }

                // Ensure the file path is within the allowed directory
                var basePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Media", "OffboardDocs");
                var fullPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath));

                // Security check: Ensure the file is within the OffboardDocs directory
                if (!fullPath.StartsWith(basePath) || !System.IO.File.Exists(fullPath))
                {
                    return Json(new { success = false, message = "File not found or access denied." });
                }

                // Get the file name for the download
                var fileName = Path.GetFileName(fullPath);
                var contentType = "application/octet-stream"; // Default MIME type

                // Read the file
                var fileBytes = System.IO.File.ReadAllBytes(fullPath);

                // Return the file for download
                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading file {filePath}: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while downloading the file." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAssignedEmployees(string templateName)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (string.IsNullOrEmpty(templateName))
                {
                    return Json(new { success = false, message = "Template name is missing." });
                }

                // Call the repository method to get assigned employee IDs
                var assignedEmployeeIds = await _unitOfWork.finalSettlementRepository.GetAssignedEmployeeIdsByTemplate(templateName, companyId);

                return Json(new { success = true, employeeIds = assignedEmployeeIds });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetNoticePeriodValue()
        {
            try
            {
                var value = await _unitOfWork.finalSettlementRepository.GetNoticePeriodValue();
                if (value.HasValue)
                {
                    return Json(new { success = true, data = value.Value });
                }
                return Json(new { success = false, message = "No Notice Period value found or invalid format in VariableData table." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Failed to fetch Notice Period value: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateDefaultTemplate()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var result = await _unitOfWork.finalSettlementRepository.CreateDefaultTemplateAsync(companyId);
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error creating default template: {ex.Message}" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveEditedRow([FromBody] FinalSettlementSheetDTO updatedData)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var componentMappings = updatedData.componentMappings ?? new Dictionary<string, string>();
                var componentValues = new Dictionary<string, double>();
                var componentDays = new Dictionary<string, double>(); // Non-nullable for repository
                var allowanceDetails = new Dictionary<string, Dictionary<string, object>>();

                // Extract component values (add1, ded1, etc.)
                foreach (var key in componentMappings.Keys)
                {
                    var value = (double?)typeof(FinalSettlementSheetDTO).GetProperty(key)?.GetValue(updatedData);
                    if (value.HasValue)
                    {
                        componentValues[key] = value.Value;
                    }
                }

                // Extract component days - FIXED: Handle nullable doubles
                if (updatedData.componentDays != null)
                {
                    foreach (var kvp in updatedData.componentDays)
                    {
                        // Convert nullable double to non-nullable, defaulting to 0.0 for null
                        componentDays[kvp.Key] = kvp.Value ?? 0.0;
                    }
                }

                // Extract and deserialize attnAllowDetails
                if (!string.IsNullOrEmpty(updatedData.attnAllowDetails))
                {
                    try
                    {
                        allowanceDetails = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, object>>>(updatedData.attnAllowDetails);
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"Error deserializing attnAllowDetails: {ex.Message}");
                        return Json(new { success = false, message = "Invalid format for attendance allowance details." });
                    }
                }

                // Log raw input and processed values
                Console.WriteLine("Raw updatedData: " + JsonConvert.SerializeObject(updatedData));
                Console.WriteLine("Component values sent: " + JsonConvert.SerializeObject(componentValues));
                Console.WriteLine("Component days sent: " + JsonConvert.SerializeObject(componentDays));
                Console.WriteLine("Allowance details sent: " + JsonConvert.SerializeObject(allowanceDetails));

                // Only send installment if non-zero
                var installmentJson = "{}";
                if (updatedData.installment != null && updatedData.installment.Any(kvp => kvp.Value != 0))
                {
                    installmentJson = JsonConvert.SerializeObject(updatedData.installment);
                }

                // Call the repository method
                await _unitOfWork.finalSettlementRepository.UpdateAndRecalculateFinalSettlement(
                    updatedData.employeeId,
                    companyId,
                    string.Join(",", componentValues.Keys),
                    componentValues,
                    installmentJson,
                    componentDays,
                    allowanceDetails
                );

                return Json(new { success = true, message = "Row updated and recalculated successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving edited row: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while saving: " + ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkPaymentStatus([FromBody] MarkPaymentStatusModel model)
        {
            try
            {
                if (model == null || model.Ids == null || !model.Ids.Any())
                {
                    return Json(new { success = false, message = "No records selected to update." });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                await _unitOfWork.finalSettlementRepository.UpdateIsPaidAsync(model.Ids, companyId, model.IsPaid, CancellationToken.None);

                return Json(new { success = true, message = $"Selected rows marked as {(model.IsPaid ? "paid" : "unpaid")} successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating payment status: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while updating payment status: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllowanceVariables()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var allowanceVariables = await _unitOfWork.finalSettlementRepository.GetAllowanceVariablesAsync(companyId);
                return Json(new { success = true, data = allowanceVariables });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching allowance variables: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class MarkPaymentStatusModel
        {
            public List<string> Ids { get; set; }
            public bool IsPaid { get; set; }
        }

    }


}
