using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Bibliography;

using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OfficeOpenXml;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using static Halda.Core.DTO.Payroll.SalaryImportDTO;
using JsonException = System.Text.Json.JsonException;
using JsonSerializer = System.Text.Json.JsonSerializer;


namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class SalaryController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IFileService fileService;
        private readonly IRawQueryHelper _rawQueryHelper;
        private readonly AuditLogDbContext _auditContext;
        public SalaryController(IUnitOfWork unitOfWork, IConfiguration configuration, IFileService fileService, IRawQueryHelper rawQueryHelper, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            this.fileService = fileService;
            _rawQueryHelper = rawQueryHelper;
            _auditContext = auditContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult SalaryDataImport()
        {
            return View();
        }

        public IActionResult SalaryProcess()
        {
            return View();
        }

        public IActionResult SalaryAddition()
        {
            return View();
        }

        public IActionResult SalarySheet()
        {
            return View();
        }
        

        [HttpGet]
        public IActionResult TemplateManagement(string templateId = null)
        {
            ViewBag.TemplateId = templateId;  // Pass templateId to view
            return View();
        }

        //[HttpPost]
        //public async Task<IActionResult> SaveSalaryComponent([FromBody] SalaryComponentDto dto, CancellationToken token)
        //{
        //    // Validate input
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    // Get the current company ID from cookies
        //    var companyId = User.GetCompanyId();
        //    if (string.IsNullOrWhiteSpace(companyId))
        //    {
        //        return Unauthorized("Company ID is missing.");
        //    }

        //    try
        //    {
        //        var existingComponent = await _unitOfWork.salaryComponentRepository
        //         .GetFirstOrDefaultAsync(
        //             sc => sc.CompanyId == companyId && sc.IsDelete==false &&
        //                   ((sc.SalaryComponentName.ToLower() == dto.ComponentName.ToLower()) ||
        //                    (sc.SalaryComponentShortName.ToLower() == dto.ComponentShortName.ToLower())) &&
        //                   (dto.Id == null || sc.Id != dto.Id),
        //             token);

        //        if (existingComponent != null)
        //        {
        //            if (existingComponent.SalaryComponentName.ToLower() == dto.ComponentName.ToLower())
        //            {
        //                return Conflict($"A salary component with the name '{dto.ComponentName}' already exists.");
        //            }
        //            return Conflict($"A salary component with the shortname '{dto.ComponentShortName}' already exists.");
        //        }

        //        SalaryComponent salaryComponent;

        //        if (string.IsNullOrWhiteSpace(dto.Id))
        //        {
        //            // Create new SalaryComponent
        //            salaryComponent = new SalaryComponent
        //            {
        //                Id = Guid.NewGuid().ToString(),
        //                SalaryComponentName = dto.ComponentName,
        //                SalaryComponentShortName = dto.ComponentShortName,
        //                ColumnName = dto.ColumnName,
        //                CType = (ComponentType)Enum.Parse(typeof(ComponentType), dto.ComponentType),
        //                Condition = dto.ComponentCondition,
        //                LegalReference = dto.ComponentLegalReference,
        //                FinanceAccountCode = dto.FinanceAccountCode,
        //                CostCenterCode = dto.CostCenterCode,
        //                IsActive = dto.IsActive,
        //               // IsFixed = dto.IsFixed,
        //                IsPF=dto.IsPF,
        //                CompanyId = companyId,
        //                DateAdded = DateTime.UtcNow
        //            };

        //            // Add the new component
        //            await _unitOfWork.salaryComponentRepository.AddAsync(salaryComponent);
        //        }
        //        else
        //        {
        //            // Get existing component for edit
        //            salaryComponent = await _unitOfWork.salaryComponentRepository
        //                .GetFirstOrDefaultAsync(sc => sc.Id == dto.Id && sc.CompanyId == companyId, token);

        //            if (salaryComponent == null)
        //            {
        //                return NotFound($"Salary component with ID '{dto.Id}' not found.");
        //            }

        //            // Update properties
        //            salaryComponent.SalaryComponentName = dto.ComponentName;
        //            salaryComponent.SalaryComponentShortName = dto.ComponentShortName;
        //            salaryComponent.ColumnName = dto.ColumnName;
        //            salaryComponent.CType = (ComponentType)Enum.Parse(typeof(ComponentType), dto.ComponentType);
        //            salaryComponent.Condition = dto.ComponentCondition;
        //            salaryComponent.LegalReference = dto.ComponentLegalReference;
        //            salaryComponent.FinanceAccountCode = dto.FinanceAccountCode;
        //            salaryComponent.CostCenterCode = dto.CostCenterCode;
        //            salaryComponent.IsActive = dto.IsActive;
        //           // salaryComponent.IsFixed = dto.IsFixed;
        //            salaryComponent.IsPF = dto.IsPF;
        //            salaryComponent.DateUpdated = DateTime.UtcNow;
        //            // Update the component
        //            await _unitOfWork.salaryComponentRepository.EditAsync(salaryComponent);
        //        }

        //        // Save changes
        //        await _unitOfWork.SaveAsync(token);

        //        return Ok(new { message = $"Salary component {(string.IsNullOrWhiteSpace(dto.Id) ? "saved" : "updated")} successfully", componentId = salaryComponent.Id });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception
        //        return StatusCode(500, $"An error occurred while {(string.IsNullOrWhiteSpace(dto.Id) ? "saving" : "updating")} the salary component.");
        //    }
        //}


        [HttpPost]
        public async Task<IActionResult> SaveSalaryComponent([FromBody] SalaryComponentDto dto, CancellationToken token)
        {
            // Validate input
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Get the current company ID from cookies
            var companyId = User.GetCompanyId();
            if (string.IsNullOrWhiteSpace(companyId))
            {
                return Unauthorized("Company ID is missing.");
            }

            try
            {
                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = !string.IsNullOrWhiteSpace(dto.Id);

                SalaryComponent salaryComponent;

                if (isUpdate)
                {
                    // Update case — existing component 
                    var existingComponent = await _unitOfWork.salaryComponentRepository
                        .GetFirstOrDefaultAsync(sc => sc.Id == dto.Id && sc.CompanyId == companyId, token);

                    if (existingComponent == null)
                    {
                        return NotFound($"Salary component with ID '{dto.Id}' not found.");
                    }

                    // old values capture (deep copy)
                    oldDetached = JsonSerializer.Deserialize<SalaryComponent>(
                        JsonSerializer.Serialize(existingComponent, jsonOptions), jsonOptions
                    );

                    // Update properties
                    existingComponent.SalaryComponentName = dto.ComponentName;
                    existingComponent.SalaryComponentShortName = dto.ComponentShortName;
                    existingComponent.ColumnName = dto.ColumnName;
                    existingComponent.CType = (ComponentType)Enum.Parse(typeof(ComponentType), dto.ComponentType);
                    existingComponent.Condition = dto.ComponentCondition;
                    existingComponent.LegalReference = dto.ComponentLegalReference;
                    existingComponent.FinanceAccountCode = dto.FinanceAccountCode;
                    existingComponent.CostCenterCode = dto.CostCenterCode;
                    existingComponent.IsActive = dto.IsActive;
                    existingComponent.IsPF = dto.IsPF;
                    existingComponent.DateUpdated = DateTime.UtcNow;

                    salaryComponent = existingComponent;

                    await _unitOfWork.salaryComponentRepository.EditAsync(salaryComponent);
                }
                else
                {
                    // Duplicate check for new component
                    var existingLeaves = await _unitOfWork.salaryComponentRepository
                        .GetAllAsync(token);

                    var existingComponent = existingLeaves.FirstOrDefault(sc =>
                        sc.CompanyId == companyId &&
                        (sc.SalaryComponentName.ToLower() == dto.ComponentName.ToLower() ||
                         sc.SalaryComponentShortName.ToLower() == dto.ComponentShortName.ToLower())
                    );

                    if (existingComponent != null)
                    {
                        if (existingComponent.SalaryComponentName.ToLower() == dto.ComponentName.ToLower())
                        {
                            return Conflict($"A salary component with the name '{dto.ComponentName}' already exists.");
                        }
                        return Conflict($"A salary component with the shortname '{dto.ComponentShortName}' already exists.");
                    }

                    // Create new SalaryComponent
                    salaryComponent = new SalaryComponent
                    {
                        Id = Guid.NewGuid().ToString(),
                        SalaryComponentName = dto.ComponentName,
                        SalaryComponentShortName = dto.ComponentShortName,
                        ColumnName = dto.ColumnName,
                        CType = (ComponentType)Enum.Parse(typeof(ComponentType), dto.ComponentType),
                        Condition = dto.ComponentCondition,
                        LegalReference = dto.ComponentLegalReference,
                        FinanceAccountCode = dto.FinanceAccountCode,
                        CostCenterCode = dto.CostCenterCode,
                        IsActive = dto.IsActive,
                        IsPF = dto.IsPF,
                        CompanyId = companyId,
                        DateAdded = DateTime.UtcNow
                    };

                    await _unitOfWork.salaryComponentRepository.AddAsync(salaryComponent);
                }

                // Save changes
                await _unitOfWork.SaveAsync(token);

                
                var newDetached = JsonSerializer.Deserialize<SalaryComponent>(
                    JsonSerializer.Serialize(salaryComponent, jsonOptions), jsonOptions
                );

                // Audit log insert
                await InsertIntoAuditLog(
                    tableName: "SalaryComponent",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"ComponentName: {salaryComponent.SalaryComponentName ?? "N/A"} | ShortName: {salaryComponent.SalaryComponentShortName ?? "N/A"}"
                );

                return Ok(new { message = $"Salary component {(string.IsNullOrWhiteSpace(dto.Id) ? "saved" : "updated")} successfully", componentId = salaryComponent.Id });
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, $"An error occurred while {(string.IsNullOrWhiteSpace(dto.Id) ? "saving" : "updating")} the salary component.");
            }
        }

        [HttpGet]
        [Route("Salary/GetColumnName")]
        public IActionResult GetColumnName(ComponentType componentType)
        {
            // Validate input
            if (componentType == null)
            {
                return BadRequest("Component type cannot be null.");
            }

            // Get the current company ID from cookies with null check
            var companyId =  User.GetCompanyId();;
            if (string.IsNullOrWhiteSpace(companyId))
            {
                return Unauthorized("Company ID is missing.");
            }

            try
            {
                // Await the retrieval of used column names
                var usedColumnNames = _unitOfWork
            .salaryComponentRepository
            .GetUsedColumnNames(componentType, companyId);

                // Get the first available unused column name
                var availableColumn = _unitOfWork
                    .salaryColumnRepository
                    .GetAvailableColumnName(componentType, usedColumnNames);

                // Check if an available column exists
                if (string.IsNullOrWhiteSpace(availableColumn))
                {
                    return NotFound("No available column found for the specified component type.");
                }

                // Return the available column name
                return Ok(availableColumn);
            }
            catch (Exception ex)
            {               
                return StatusCode(500, "An error occurred while processing the request.");
            }
        }

        [HttpGet]
        [Route("Salary/GetSalaryComponents")]
        public async Task<IActionResult> GetSalaryComponents(string? componentType = null)
        {
            var companyId =  User.GetCompanyId();;

            var components = await _unitOfWork.salaryComponentRepository
        .GetActiveSalaryComponentsByCompanyAsync(companyId, componentType);

            return Ok(components);
        }

        [HttpGet]
        [Route("Salary/GetSalaryTemplates")]
        public async Task<IActionResult> GetSalaryTemplates()
        {
            var companyId = User.GetCompanyId(); ;
            var salaryTemplates = await _unitOfWork.salaryTemplateComponentRepository
                .GetActiveSalaryTemplatesByCompanyAsync(companyId);
            return Ok(salaryTemplates);
        }

        [HttpGet]
        [Route("Salary/GetTemplateById")]
        public async Task<IActionResult> GetTemplateById(string templateId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                // Get template components
                var templates = await _unitOfWork.salaryTemplateComponentRepository
                    .GetTemplateComponentsByTemplateIdAsync(templateId);

                // Get the template to access status fields
                var template = await _unitOfWork.salaryTemplateRepository
                    .GetByIdAsync(templateId, token);

                if (template == null || !templates.Any())
                    return NotFound(new { message = "Template not found" });

                return Ok(new
                {
                    templateName = templates.FirstOrDefault()?.TemplateName,
                    cashpercentage = template.CashPercentage,
                    bankpercentage = template.BankPercentage,
                    components = templates,
                    // Include status information
                    isActive = template.IsActive,
                    purpose = template.Purpose,
                    activationEffectiveDate = template.ActivationEffectiveDate,
                    deactivationEffectiveDate = template.DeactivationEffectiveDate,
                    activationRemarks = template.ActivationRemarks,
                    deactivationRemarks = template.DeactivationRemarks,
                    activationReference = template.ActivationReference,
                    deactivationReference = template.DeactivationReference
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving template", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckTemplateAssignedEmployees(string templateId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(templateId))
                {
                    return BadRequest(new { message = "Template ID is required" });
                }

                // Check if any employees are using this template
                var empSalaries = await _unitOfWork.empSalRepository.GetByConditionAsync(
                    es => es.TemplateId == templateId, token);

                if (empSalaries != null && empSalaries.Any())
                {
                    var employeeCount = empSalaries.Count();

                    return Ok(new
                    {
                        hasAssignedEmployees = true,
                        employeeCount = employeeCount,
                        message = $"Template has {employeeCount} employees assigned"
                    });
                }

                return Ok(new
                {
                    hasAssignedEmployees = false,
                    employeeCount = 0,
                    message = "No employees assigned to this template"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while checking assigned employees",
                    error = ex.Message
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveSalaryTemplate(
    [FromForm] string TemplateId,
    [FromForm] string TemplateName,
    [FromForm] string Additions,
    [FromForm] string Deductions,
    [FromForm] int CashPercentage,
    [FromForm] int BankPercentage,
    [FromForm] string References,
    [FromForm] bool IsActive,
    [FromForm] string Purpose,
    [FromForm] string ActivationEffectiveDate,
    [FromForm] string DeactivationEffectiveDate,
    [FromForm] string ActivationRemarks,
    [FromForm] string DeactivationRemarks,
    IFormFile ReferenceFile,
    IFormFile StatusFile,
    CancellationToken token)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrEmpty(TemplateName))
                {
                    return BadRequest(new { message = "Template name is required" });
                }

                // Create the DTO manually
                var templateDto = new SalaryTemplateDto
                {
                    TemplateId = TemplateId,
                    TemplateName = TemplateName,
                    CashPercentage = CashPercentage,
                    BankPercentage = BankPercentage,
                    Additions = JsonConvert.DeserializeObject<List<SalaryTemplateItemDto>>(Additions) ?? new List<SalaryTemplateItemDto>(),
                    Deductions = JsonConvert.DeserializeObject<List<SalaryTemplateItemDto>>(Deductions) ?? new List<SalaryTemplateItemDto>()
                };

                // Validate components
                if (!templateDto.Additions.Any() && !templateDto.Deductions.Any())
                {
                    return BadRequest(new { message = "At least one addition or deduction component is required" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Handle file upload for template reference
                if (ReferenceFile != null)
                {
                    templateDto.References = fileService.FileUploadProcessing(ReferenceFile, "Media/SalaryTemplate");
                }

                // Parse dates for status fields
                DateOnly? activationDate = null;
                DateOnly? deactivationDate = null;

                if (!string.IsNullOrEmpty(ActivationEffectiveDate))
                {
                    activationDate = DateOnly.Parse(ActivationEffectiveDate);
                }

                if (!string.IsNullOrEmpty(DeactivationEffectiveDate))
                {
                    deactivationDate = DateOnly.Parse(DeactivationEffectiveDate);
                }

                // Handle status file upload
                string statusFilePath = null;
                if (StatusFile != null)
                {
                    statusFilePath = fileService.FileUploadProcessing(StatusFile, "Media/SalaryStatus");
                }

                // Create or update SalaryTemplateName entry
                SalaryTemplateName salaryTemplateName = new SalaryTemplateName
                {
                    TemplateName = templateDto.TemplateName,
                    CompanyId = companyId,
                    CreatedByUserId = userId
                };
                await _unitOfWork.salaryTemplateNameRepository.AddAsync(salaryTemplateName);
                await _unitOfWork.SaveAsync(token);

                // Create main SalaryTemplate with status fields
                var salaryTemplate = new SalaryTemplate
                {
                    TemplateNameId = salaryTemplateName.Id,
                    CashPercentage = CashPercentage,
                    BankPercentage = BankPercentage,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    // Status fields
                    IsActive = IsActive,
                    Purpose = Purpose,
                    ActivationEffectiveDate = activationDate,
                    DeactivationEffectiveDate = deactivationDate,
                    ActivationRemarks = ActivationRemarks,
                    DeactivationRemarks = DeactivationRemarks
                };

                // Set references based on active status
                if (IsActive && statusFilePath != null)
                {
                    salaryTemplate.ActivationReference = statusFilePath;
                }
                else if (!IsActive && statusFilePath != null)
                {
                    salaryTemplate.DeactivationReference = statusFilePath;
                }

                await _unitOfWork.salaryTemplateRepository.AddAsync(salaryTemplate);
                await _unitOfWork.SaveAsync(token);

                // Process components (similar to before)
                var templateComponents = new List<SalaryTemplateComponent>();

                // Add additions
                var additions = templateDto.Additions.Select((addition, index) => new SalaryTemplateComponent
                {
                    TemplateId = salaryTemplate.Id,
                    ComponentId = addition.ComponentId,
                    FixedAmount = addition.FixedAmount,
                    Formula = addition.Formula,
                    ColumnFormula = addition.ColumnFormula,
                    Remarks = addition.Remarks,
                    Reference = templateDto.References,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    IsBase = addition.IsBase ?? (index == 0),
                    IsFixedAmt = addition.IsFixedAmt // Assuming IsFixed is a property in SalaryTemplateItemDto
                });
                templateComponents.AddRange(additions);

                // Add deductions
                var deductions = templateDto.Deductions.Select(deduction => new SalaryTemplateComponent
                {
                    TemplateId = salaryTemplate.Id,
                    ComponentId = deduction.ComponentId,
                    FixedAmount = deduction.FixedAmount,
                    Formula = deduction.Formula,
                    ColumnFormula = deduction.ColumnFormula,
                    Remarks = deduction.Remarks,
                    Reference = templateDto.References,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    IsBase = false,
                    IsFixedAmt = deduction.IsFixedAmt
                });
                templateComponents.AddRange(deductions);

                // Save components
                await _unitOfWork.salaryTemplateComponentRepository.AddRangeAsync(templateComponents);
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    templateId = salaryTemplate.Id,
                    templateNameId = salaryTemplateName.Id,
                    message = "Salary template saved successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while saving the salary template",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSalaryTemplate(
     [FromForm] string TemplateId,
     [FromForm] string TemplateName,
     [FromForm] string Additions,
     [FromForm] string Deductions,
     [FromForm] int CashPercentage,
     [FromForm] int BankPercentage,
     [FromForm] string References,
     [FromForm] bool IsActive,
     [FromForm] string Purpose,
     [FromForm] string ActivationEffectiveDate,
     [FromForm] string DeactivationEffectiveDate,
     [FromForm] string ActivationRemarks,
     [FromForm] string DeactivationRemarks,
     IFormFile ReferenceFile,
     IFormFile StatusFile,
     CancellationToken token)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrEmpty(TemplateName))
                {
                    return BadRequest(new { message = "Template name is required" });
                }

                // Create the DTO manually
                var templateDto = new SalaryTemplateDto
                {
                    TemplateId = TemplateId,
                    TemplateName = TemplateName,
                    CashPercentage = CashPercentage,
                    BankPercentage = BankPercentage,
                    Additions = JsonConvert.DeserializeObject<List<SalaryTemplateItemDto>>(Additions) ?? new List<SalaryTemplateItemDto>(),
                    Deductions = JsonConvert.DeserializeObject<List<SalaryTemplateItemDto>>(Deductions) ?? new List<SalaryTemplateItemDto>()
                };

                // Validate components
                if (!templateDto.Additions.Any() && !templateDto.Deductions.Any())
                {
                    return BadRequest(new { message = "At least one addition or deduction component is required" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Parse dates for status fields
                DateOnly? activationDate = null;
                DateOnly? deactivationDate = null;

                if (!string.IsNullOrEmpty(ActivationEffectiveDate))
                {
                    activationDate = DateOnly.Parse(ActivationEffectiveDate);
                }

                if (!string.IsNullOrEmpty(DeactivationEffectiveDate))
                {
                    deactivationDate = DateOnly.Parse(DeactivationEffectiveDate);
                }

                var existingTemplate = await _unitOfWork.salaryTemplateRepository
                    .GetByIdAsync(templateDto.TemplateId, token);

                if (existingTemplate == null)
                    return NotFound(new { message = "Template not found" });

                // Then get the template name using the foreign key
                var existingTemplateName = await _unitOfWork.salaryTemplateNameRepository
                    .GetByIdAsync(existingTemplate.TemplateNameId, token);

                if (existingTemplateName == null)
                    return NotFound(new { message = "Template name not found" });

                // Update template name
                existingTemplateName.TemplateName = templateDto.TemplateName;
                await _unitOfWork.salaryTemplateNameRepository.EditAsync(existingTemplateName);

                // Update template fields
                existingTemplate.CashPercentage = templateDto.CashPercentage;
                existingTemplate.BankPercentage = templateDto.BankPercentage;

                // Update status fields
                existingTemplate.IsActive = IsActive;
                existingTemplate.Purpose = Purpose;
                existingTemplate.ActivationEffectiveDate = activationDate;
                existingTemplate.DeactivationEffectiveDate = deactivationDate;
                existingTemplate.ActivationRemarks = ActivationRemarks;
                existingTemplate.DeactivationRemarks = DeactivationRemarks;

                // Handle status file upload
                string statusFilePath = null;
                if (StatusFile != null)
                {
                    statusFilePath = fileService.FileUploadProcessing(StatusFile, "Media/SalaryStatus");

                    // Set references based on active status
                    if (IsActive)
                    {
                        // If there's an existing reference, delete the old file
                        if (!string.IsNullOrEmpty(existingTemplate.ActivationReference))
                        {
                            fileService.DeleteFile(existingTemplate.ActivationReference);
                        }
                        existingTemplate.ActivationReference = statusFilePath;
                    }
                    else
                    {
                        // If there's an existing reference, delete the old file
                        if (!string.IsNullOrEmpty(existingTemplate.DeactivationReference))
                        {
                            fileService.DeleteFile(existingTemplate.DeactivationReference);
                        }
                        existingTemplate.DeactivationReference = statusFilePath;
                    }
                }

                await _unitOfWork.salaryTemplateRepository.EditAsync(existingTemplate);
                await _unitOfWork.SaveAsync(token);

                // Get existing components to retrieve current reference
                var existingTemplateComponents = await _unitOfWork.salaryTemplateComponentRepository
                    .GetByConditionAsync(s => s.TemplateId == existingTemplate.Id, token);

                // Get existing reference from the first component (if any)
                string existingReference = existingTemplateComponents.FirstOrDefault()?.Reference;

                // Handle file upload
                if (ReferenceFile != null)
                {
                    // If there's an existing reference, delete the old file
                    if (!string.IsNullOrEmpty(existingReference))
                    {
                        fileService.DeleteFile(existingReference);
                    }
                    templateDto.References = fileService.FileUploadProcessing(ReferenceFile, "Media/SalaryTemplate");
                }
                else
                {
                    // Keep the existing reference if no new file is uploaded
                    templateDto.References = existingReference;
                }

                // Remove existing components
                _unitOfWork.salaryTemplateComponentRepository.RemoveRange(existingTemplateComponents);
                await _unitOfWork.SaveAsync(token);

                // Process components
                var templateComponents = new List<SalaryTemplateComponent>();

                // Add additions
                var additions = templateDto.Additions.Select((addition, index) => new SalaryTemplateComponent
                {
                    TemplateId = existingTemplate.Id,
                    ComponentId = addition.ComponentId,
                    FixedAmount = addition.FixedAmount,
                    Formula = addition.Formula,
                    ColumnFormula = addition.ColumnFormula,
                    Remarks = addition.Remarks,
                    Reference = templateDto.References,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    IsBase = addition.IsBase ?? (index == 0),
                    IsFixedAmt = addition.IsFixedAmt
                });
                templateComponents.AddRange(additions);

                // Add deductions
                var deductions = templateDto.Deductions.Select(deduction => new SalaryTemplateComponent
                {
                    TemplateId = existingTemplate.Id,
                    ComponentId = deduction.ComponentId,
                    FixedAmount = deduction.FixedAmount,
                    Formula = deduction.Formula,
                    ColumnFormula = deduction.ColumnFormula,
                    Remarks = deduction.Remarks,
                    Reference = templateDto.References,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    IsBase = false,
                    IsFixedAmt = deduction.IsFixedAmt
                });
                templateComponents.AddRange(deductions);

                // Save new components
                await _unitOfWork.salaryTemplateComponentRepository.AddRangeAsync(templateComponents);
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    templateId = existingTemplate.Id,
                    templateNameId = existingTemplateName.Id,
                    message = "Salary template updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while updating the salary template",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSalaryTemplate(string templateId, CancellationToken token)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrEmpty(templateId))
                {
                    return BadRequest(new { message = "Template ID is required" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Get the existing template with tracking enabled
                var existingTemplate = await _unitOfWork.salaryTemplateRepository.GetByIdAsync(templateId, token);
                if (existingTemplate == null)
                {
                    return NotFound(new { message = "Template not found" });
                }

                // Save the template name ID before deletion
                var templateNameId = existingTemplate.TemplateNameId;

                try
                {
                    // 1. Delete employee salaries first
                    var empSalaries = await _unitOfWork.empSalRepository.GetByConditionAsync(es => es.TemplateId == templateId, token);
                    if (empSalaries != null && empSalaries.Any())
                    {
                        // Get the employee IDs from the salary records
                        var employeeIds = empSalaries.Select(es => es.EmployeeId).ToList();

                        // Fetch the employee details with related entities
                        var employees = await _unitOfWork.employeeRepository.GetAsync(
                            token,
                            e => employeeIds.Contains(e.Id),
                            query => query.Include(e => e.Department).Include(e => e.Designation)
                        );

                        // Create a dictionary for quick lookup
                        var employeeDict = employees.ToDictionary(e => e.Id);

                        // Prepare the data for the response
                        var employeeData = empSalaries.Select(emp => {
                            // Try to get employee from dictionary
                            employeeDict.TryGetValue(emp.EmployeeId, out var employee);

                            return new
                            {
                                employeeId = emp.EmployeeId,
                                employeeName = employee != null ?
                                    $"{employee.FirstName ?? ""} {employee.LastName ?? ""}" :
                                    "Unknown Employee",
                                departmentName = employee?.Department?.DeptName ?? "Unknown Department",
                                designationName = employee?.Designation?.DesigName ?? "Unknown Designation",
                                employeeCode = employee?.EmployeeCode?? "N/A"
                            };
                        }).ToList();

                        return BadRequest(new
                        {
                            success = false,
                            message = "Cannot delete template because it is associated with employee salaries. Please remove the association first.",
                            data = employeeData
                        });
                    }


                    // 2. Delete template components
                    var templateComponents = await _unitOfWork.salaryTemplateComponentRepository.GetByConditionAsync(s => s.TemplateId == templateId, token);
                    if (templateComponents != null && templateComponents.Any())
                    {
                        _unitOfWork.salaryTemplateComponentRepository.RemoveRange(templateComponents);
                        await _unitOfWork.SaveAsync(token);
                    }

                    // 3. Delete the salary template itself - make sure it's still valid
                    var freshTemplate = await _unitOfWork.salaryTemplateRepository.GetByIdAsync(templateId, token);
                    if (freshTemplate != null)
                    {
                        _unitOfWork.salaryTemplateRepository.Remove(freshTemplate);
                        await _unitOfWork.SaveAsync(token);
                    }

                    // 4. Finally delete the template name if it exists and isn't referenced elsewhere
                    if (templateNameId != null)
                    {
                        // Check if templateName exists
                        var templateName = await _unitOfWork.salaryTemplateNameRepository.GetByIdAsync(templateNameId, token);
                        if (templateName != null)
                        {
                            // Check if it's used by other templates
                            var otherTemplates = await _unitOfWork.salaryTemplateRepository
                                .GetByConditionAsync(t => t.TemplateNameId == templateNameId, token);

                            if (otherTemplates == null || !otherTemplates.Any())
                            {
                                _unitOfWork.salaryTemplateNameRepository.Remove(templateName);
                                await _unitOfWork.SaveAsync(token);
                            }
                        }
                    }

                    return Ok(new
                    {
                        templateId = templateId,
                        message = "Salary template and all associated data deleted successfully"
                    });
                }
                catch (DbUpdateConcurrencyException concurrencyEx)
                {
                    return StatusCode(409, new
                    {
                        message = "The template has been modified by another user. Please refresh and try again.",
                        error = concurrencyEx.Message
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while deleting the salary template",
                    error = ex.Message
                });
            }
        }


        [HttpGet("Salary/GetSalaryComponentTypes")]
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
                var companyId =  User.GetCompanyId();;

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
        public async Task<IActionResult> GetEmployeeData(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId =  User.GetCompanyId();;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var employeeData = await _unitOfWork.SalaryAdditionRepository.GetAllEmployee(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(employeeData);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetEmployeeSalaryComponents(
    CancellationToken token,
    int page = 1,
    int size = 10,
    string searchquery = "",
    string filterData = null,
    string startDate = null,
    string endDate = null)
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

                // Parse filter data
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
                            message = "Invalid filter format: " + ex.Message
                        });
                    }
                }

                // Parse date parameters using DateOnly (.NET 8 approach)
                DateTime? parsedStartDate = null;
                DateTime? parsedEndDate = null;

                if (!string.IsNullOrEmpty(startDate) && DateOnly.TryParse(startDate, out var start))
                {
                    // Convert DateOnly to UTC DateTime at start of day
                    parsedStartDate = start.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                }

                if (!string.IsNullOrEmpty(endDate) && DateOnly.TryParse(endDate, out var end))
                {
                    // Convert DateOnly to UTC DateTime at end of day
                    parsedEndDate = end.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
                }

                // Log for debugging
                Console.WriteLine($"Date filter applied: {startDate} to {endDate}");
                Console.WriteLine($"Parsed UTC dates: {parsedStartDate} to {parsedEndDate}");

                // Call repository method with UTC date parameters
                var salaryComponents = await _unitOfWork.salaryComponentRepository
                    .GetEmployeeSalaryComponentsAsync(companyId, searchquery, filters, page, size, parsedStartDate, parsedEndDate);

                var totalCount = await _unitOfWork.salaryComponentRepository
                    .GetSalaryComponentsCountAsync(companyId, searchquery, filters, parsedStartDate, parsedEndDate);

                return Ok(new
                {
                    success = true,
                    data = salaryComponents,
                    last_page = (int)Math.Ceiling((decimal)totalCount / size),
                    totalRecordCount = totalCount,
                    // Add debug info
                    debug = new
                    {
                        appliedDateFilter = $"{startDate} to {endDate}",
                        utcDates = $"{parsedStartDate} to {parsedEndDate}",
                        totalRecords = totalCount
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeSalaryComponent(string id, CancellationToken token)
        {
            try
            {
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

        //[HttpPost]
        //public async Task<IActionResult> CreateEmployeeSalaryComponent(EmployeeSalaryComponentDto empSalaryComponentDto, CancellationToken token)
        //{
        //    try
        //    {
        //        // Validate the input
        //        if (empSalaryComponentDto == null)
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "Invalid data received."
        //            });
        //        }

        //        // Retrieve the company ID from the user's claims
        //        var companyId = User.GetCompanyId();

        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }

        //        var inputDate = (DateTime)ConvertToUtc(empSalaryComponentDto.InputDate);

        //        // Check for duplicate entry
        //        var isDuplicate = await _unitOfWork.salaryComponentRepository
        //            .IsDuplicateEmployeeSalaryComponentAsync(
        //                empSalaryComponentDto.EmployeeId,
        //                empSalaryComponentDto.SalaryComponentId,
        //                inputDate,
        //                companyId);

        //        if (isDuplicate)
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "A salary component with the same employee, component type, and date already exists."
        //            });
        //        }

        //        // Map the DTO to the domain model
        //        var employeeSalaryComponent = new EmployeeSalaryComponent
        //        {
        //            EmployeeId = empSalaryComponentDto.EmployeeId,
        //            SalaryComponentId = empSalaryComponentDto.SalaryComponentId,
        //            Amount = empSalaryComponentDto.Amount,
        //            InputDate = inputDate,
        //            Remarks = empSalaryComponentDto.Remarks,
        //            DateAdded = DateTime.UtcNow,
        //            CompanyId = companyId,
        //        };

        //        // Add the new salary component to the database using the repository
        //        await _unitOfWork.salaryComponentRepository.AddEmployeeSalaryComponentAsync(employeeSalaryComponent);
        //        await _unitOfWork.SaveAsync(token);

        //        // Return a successful response
        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Employee salary component created successfully."
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle exceptions and return an error response
        //        return StatusCode(500, new { error = true, message = ex.Message });
        //    }
        //}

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

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // নতুন values capture 
                var newDetached = JsonSerializer.Deserialize<EmployeeSalaryComponentDto>(
                    JsonSerializer.Serialize(empSalaryComponentDto, jsonOptions), jsonOptions
                );

                // Retrieve the company ID from the user's claims
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var inputDate = (DateTime)ConvertToUtc(empSalaryComponentDto.InputDate);

                // Check for duplicate entry
                var isDuplicate = await _unitOfWork.salaryComponentRepository
                    .IsDuplicateEmployeeSalaryComponentAsync(
                        empSalaryComponentDto.EmployeeId,
                        empSalaryComponentDto.SalaryComponentId,
                        inputDate,
                        companyId);

                if (isDuplicate)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "A salary component with the same employee, component type, and date already exists."
                    });
                }

                // Map the DTO to the domain model
                var employeeSalaryComponent = new EmployeeSalaryComponent
                {
                    EmployeeId = empSalaryComponentDto.EmployeeId,
                    SalaryComponentId = empSalaryComponentDto.SalaryComponentId,
                    Amount = empSalaryComponentDto.Amount,
                    InputDate = inputDate,
                    Remarks = empSalaryComponentDto.Remarks,
                    DateAdded = DateTime.UtcNow,
                    CompanyId = companyId,
                };

                // Add the new salary component to the database using the repository
                await _unitOfWork.salaryComponentRepository.AddEmployeeSalaryComponentAsync(employeeSalaryComponent);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmployeeSalaryComponent",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {empSalaryComponentDto.EmployeeId ?? "N/A"} | SalaryComponentId: {empSalaryComponentDto.SalaryComponentId ?? "N/A"} | Amount: {empSalaryComponentDto.Amount}"
                );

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

        //[HttpPost]
        //public async Task<IActionResult> EditEmployeeSalaryComponent(EmployeeSalaryComponentDto empSalaryComponentDto, CancellationToken token)
        //{
        //    try
        //    {
        //        // Validate the input
        //        if (empSalaryComponentDto == null || empSalaryComponentDto.Id == null)
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "Invalid data received."
        //            });
        //        }

        //        // Retrieve the company ID from the user's claims
        //        var companyId = User.GetCompanyId();

        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }

        //        var inputDate = (DateTime)ConvertToUtc(empSalaryComponentDto.InputDate);

        //        // Check for duplicate entry (excluding current record)
        //        var isDuplicate = await _unitOfWork.salaryComponentRepository
        //            .IsDuplicateEmployeeSalaryComponentAsync(
        //                empSalaryComponentDto.EmployeeId,
        //                empSalaryComponentDto.SalaryComponentId,
        //                inputDate,
        //                companyId,
        //                empSalaryComponentDto.Id); // Exclude current record

        //        if (isDuplicate)
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "A salary component with the same employee, component type, and date already exists."
        //            });
        //        }

        //        // Create an entity with only the updated fields
        //        var updatedComponent = new EmployeeSalaryComponent
        //        {
        //            Id = empSalaryComponentDto.Id,
        //            EmployeeId = empSalaryComponentDto.EmployeeId,
        //            SalaryComponentId = empSalaryComponentDto.SalaryComponentId,
        //            Amount = empSalaryComponentDto.Amount,
        //            InputDate = inputDate,
        //            Remarks = empSalaryComponentDto.Remarks,
        //            DateUpdated = DateTime.UtcNow,
        //            CompanyId = companyId
        //        };

        //        // Mark the entity as modified
        //        _unitOfWork.salaryComponentRepository.UpdateEmployeeSalaryComponent(updatedComponent);
        //        await _unitOfWork.SaveAsync(token);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Employee salary component updated successfully."
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = true, message = ex.Message });
        //    }
        //}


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

                object? oldDetached = null;

                // Existing record 
                var existingComponent = await _unitOfWork.salaryComponentRepository.GetByIdAsync(empSalaryComponentDto.Id, token);
                if (existingComponent != null)
                {
                    oldDetached = JsonSerializer.Deserialize<EmployeeSalaryComponent>(
                        JsonSerializer.Serialize(existingComponent, jsonOptions), jsonOptions
                    );
                }

                var inputDate = (DateTime)ConvertToUtc(empSalaryComponentDto.InputDate);

                // Check for duplicate entry (excluding current record)
                var isDuplicate = await _unitOfWork.salaryComponentRepository
                    .IsDuplicateEmployeeSalaryComponentAsync(
                        empSalaryComponentDto.EmployeeId,
                        empSalaryComponentDto.SalaryComponentId,
                        inputDate,
                        companyId,
                        empSalaryComponentDto.Id); // Exclude current record

                if (isDuplicate)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "A salary component with the same employee, component type, and date already exists."
                    });
                }

                // Create an entity with only the updated fields
                var updatedComponent = new EmployeeSalaryComponent
                {
                    Id = empSalaryComponentDto.Id,
                    EmployeeId = empSalaryComponentDto.EmployeeId,
                    SalaryComponentId = empSalaryComponentDto.SalaryComponentId,
                    Amount = empSalaryComponentDto.Amount,
                    InputDate = inputDate,
                    Remarks = empSalaryComponentDto.Remarks,
                    DateUpdated = DateTime.UtcNow,
                    CompanyId = companyId
                };

                // Mark the entity as modified
                _unitOfWork.salaryComponentRepository.UpdateEmployeeSalaryComponent(updatedComponent);
                await _unitOfWork.SaveAsync(token);

                
                var newDetached = JsonSerializer.Deserialize<EmployeeSalaryComponent>(
                    JsonSerializer.Serialize(updatedComponent, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmployeeSalaryComponent",
                    action: "Update",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {empSalaryComponentDto.EmployeeId ?? "N/A"} | SalaryComponentId: {empSalaryComponentDto.SalaryComponentId ?? "N/A"}"
                );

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

        //[HttpPost]
        //public async Task<IActionResult> DeleteEmployeeSalaryComponent(string id, CancellationToken token)
        //{
        //    try
        //    {
        //        // Validate the input
        //        if (id == null)
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "Invalid component ID received."
        //            });
        //        }

        //        // Retrieve the company ID from the user's claims
        //        var companyId = User.GetCompanyId(); ;

        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }

        //        // Check if the salary component exists
        //        var existingComponent = await _unitOfWork.salaryComponentRepository.GetEmployeeSalaryComponentByIdAsync(id, companyId);
        //        if (existingComponent == null)
        //        {
        //            return NotFound(new
        //            {
        //                success = false,
        //                message = "Employee salary component not found."
        //            });
        //        }

        //        // Delete the salary component
        //        await _unitOfWork.salaryComponentRepository.DeleteEmployeeSalaryComponent(existingComponent);
        //        await _unitOfWork.SaveAsync(token);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Employee salary component deleted successfully."
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = true, message = ex.Message });
        //    }
        //}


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

                // Fetch the existing salary component for audit
                var existingComponent = await _unitOfWork.salaryComponentRepository.GetEmployeeSalaryComponentByIdAsync(id, companyId);
                if (existingComponent == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Employee salary component not found."
                    });
                }

                // old values capture (deep copy)
                var oldDetached = JsonSerializer.Deserialize<object>(
                    JsonSerializer.Serialize(existingComponent, jsonOptions), jsonOptions
                );

                // Delete the salary component
                await _unitOfWork.salaryComponentRepository.DeleteEmployeeSalaryComponent(existingComponent);

                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmployeeSalaryComponent",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"ComponentId: {id} | EmployeeId: {existingComponent.EmployeeId ?? "N/A"}"
                );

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
        public async Task<IActionResult> ValidateBulkSalaryComponents([FromBody] BulkUploadValidationRequest request, CancellationToken token)
        {
            try
            {
                // Validate request
                if (request == null || request.Data == null || !request.Data.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No data provided for validation."
                    });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Get the component details
                var component = await _unitOfWork.salaryComponentRepository.GetByIdAsync(request.ComponentId, token);
                if (component == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid salary component selected."
                    });
                }

                // Prepare validation results
                var validationResults = new List<EmployeeSalaryComponentValidationResult>();
                bool allValid = true;

                // Keep track of duplicates within the Excel file itself
                var excelDuplicateTracker = new HashSet<string>();

                // Validate each row
                foreach (var row in request.Data)
                {
                    var validationResult = new EmployeeSalaryComponentValidationResult
                    {
                        EmployeeCode = row.ContainsKey("Employee Code") ? row["Employee Code"]?.ToString() : null,
                        Amount = row.ContainsKey("Amount") ? row["Amount"]?.ToString() : null,
                        InputDate = row.ContainsKey("Input Date") ? row["Input Date"]?.ToString() : null,
                        Remarks = row.ContainsKey("Remarks") ? row["Remarks"]?.ToString() : null,
                        IsValid = true
                    };

                    var errorMessages = new List<string>();

                    // Validate Employee Code
                    string employeeId = null;
                    DateTime parsedInputDate = DateTime.MinValue;

                    if (string.IsNullOrEmpty(validationResult.EmployeeCode))
                    {
                        validationResult.IsValid = false;
                        errorMessages.Add("Employee Code is required");
                        allValid = false;
                    }
                    else
                    {
                        // Check if employee exists
                        var employee = await _unitOfWork.employeeRepository.GetEmployeeByCodeAsync(validationResult.EmployeeCode, companyId, token);
                        if (employee == null)
                        {
                            validationResult.IsValid = false;
                            errorMessages.Add("Employee not found");
                            allValid = false;
                        }
                        else
                        {
                            // Store employee ID for later use
                            validationResult.EmployeeId = employee.Id;
                            validationResult.JoiningDate = employee.JoiningDate;
                            employeeId = employee.Id;
                        }
                    }

                    // Validate Amount
                    if (string.IsNullOrEmpty(validationResult.Amount) || !double.TryParse(validationResult.Amount, out double amount))
                    {
                        validationResult.IsValid = false;
                        errorMessages.Add("Invalid amount");
                        allValid = false;
                    }
                    else if (amount < 0)
                    {
                        validationResult.IsValid = false;
                        errorMessages.Add("Amount cannot be negative");
                        allValid = false;
                    }

                    // Validate Input Date
                    if (string.IsNullOrEmpty(validationResult.InputDate) || !DateTime.TryParse(validationResult.InputDate, out parsedInputDate))
                    {
                        validationResult.IsValid = false;
                        errorMessages.Add("Invalid input date");
                        allValid = false;
                    }

                    // Check for duplicates (only if basic validations pass)
                    if (!string.IsNullOrEmpty(employeeId) && parsedInputDate != DateTime.MinValue)
                    {
                        var convertedInputDate = (DateTime)ConvertToUtc(parsedInputDate);

                        // Create a unique key for duplicate checking
                        var duplicateKey = $"{employeeId}|{request.ComponentId}|{convertedInputDate.Date:yyyy-MM-dd}";

                        // Check for duplicates within the Excel file
                        if (excelDuplicateTracker.Contains(duplicateKey))
                        {
                            validationResult.IsValid = false;
                            errorMessages.Add("Duplicate entry within Excel file");
                            allValid = false;
                        }
                        else
                        {
                            excelDuplicateTracker.Add(duplicateKey);

                            // Check for duplicates in the database
                            var isDuplicate = await _unitOfWork.salaryComponentRepository
                                .IsDuplicateEmployeeSalaryComponentAsync(
                                    employeeId,
                                    request.ComponentId,
                                    convertedInputDate,
                                    companyId);

                            if (isDuplicate)
                            {
                                validationResult.IsValid = false;
                                errorMessages.Add("Entry already exists in database");
                                allValid = false;
                            }
                        }
                    }

                    // Combine all error messages
                    if (errorMessages.Any())
                    {
                        validationResult.ErrorMessage = string.Join(", ", errorMessages);
                    }

                    // Add to results
                    validationResults.Add(validationResult);
                }

                return Ok(new
                {
                    success = allValid,
                    message = allValid ? "All records are valid" : "Some records are invalid",
                    data = validationResults
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessBulkSalaryComponents([FromBody] BulkUploadProcessRequest request, CancellationToken token)
        {
            try
            {
                // Validate request
                if (request == null || request.Records == null || !request.Records.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No data provided for processing."
                    });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Get the component details
                var component = await _unitOfWork.salaryComponentRepository.GetByIdAsync(request.ComponentId,token);
                if (component == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid salary component selected."
                    });
                }

                // Filter valid records
                var validRecords = request.Records.Where(r => r.IsValid && !string.IsNullOrEmpty(r.EmployeeId)).ToList();
                if (!validRecords.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No valid records found for processing."
                    });
                }

                // Process each valid record
                int processedCount = 0;
                foreach (var record in validRecords)
                {
                    // Parse values
                    double.TryParse(record.Amount, out double amount);
                    DateTime.TryParse(record.InputDate, out DateTime inputDate);

                    // Create employee salary component
                    var salaryComponent = new EmployeeSalaryComponent
                    {
                        EmployeeId = record.EmployeeId,
                        SalaryComponentId = request.ComponentId,
                        Amount = amount,
                        InputDate = (DateTime)ConvertToUtc(inputDate),
                        Remarks = record.Remarks,
                        DateAdded = DateTime.UtcNow,
                        CompanyId = companyId
                    };

                    // Add to database
                    await _unitOfWork.salaryComponentRepository.AddEmployeeSalaryComponentAsync(salaryComponent);
                    processedCount++;
                }

                // Save all changes
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    message = $"Successfully processed {processedCount} records.",
                    processedCount = processedCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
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
                var existingComponent = await _unitOfWork.salaryComponentRepository.GetByIdAsync(componentid, token);
                if (existingComponent == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Employee salary component not found."
                    });
                }
                //Check if the component exist on a template
                var templatecomponent = await _unitOfWork.salaryTemplateComponentRepository.GetByConditionAsync(tc => tc.ComponentId == componentid && tc.CompanyId == companyId, token);

                if (templatecomponent != null && templatecomponent.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Cannot delete this component as it is used in a salary template."
                    });
                }
                // Delete the salary component
                //await _unitOfWork.salaryTemplateRepository.RemoveComponentFromTemplatesAsync(componentid);
                await _unitOfWork.salaryComponentRepository.SoftDeleteAsync(existingComponent);
                await _unitOfWork.SaveAsync(token);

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


        [HttpGet]
        public async Task<IActionResult> GetSalarySheet(int month, int year, string employeeId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                //companyId = "e9f5604f-9829-4399-9b0d-fec74950b328";
                //employeeId = "3f3e630e-5188-49be-a23d-69120c8a738b";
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

                // Then filter as you did before
                var attendanceStatuses = allAttendanceStatuses
                    .Where(v => !(v.Value.EndsWith("L") && v.Value.Length > 1))
                    .ToList();

                var leaveTypes = allAttendanceStatuses
                    .Where(v => v.Value.EndsWith("L") && v.Value.Length > 1)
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
                        Field = GetAllowanceFieldName(av.Serial.Value),
                        Type = av.AType.ToString()// Use helper method to map serial to field name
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

                // Build the filter expression based on whether employeeId is provided
                System.Linq.Expressions.Expression<Func<SalaryProcessedData, bool>> salaryFilter;

                if (!string.IsNullOrEmpty(employeeId))
                {
                    // Filter for a specific employee
                    salaryFilter = s => s.CompanyId == companyId && s.Month == month && s.Year == year && s.EmpId == employeeId && (s.IsVisible == true || s.IsVisible == null);
                }
                else
                {
                    // Filter for all employees
                    salaryFilter = s => s.CompanyId == companyId && s.Month == month && s.Year == year && (s.IsVisible == true || s.IsVisible ==null);
                }

                // Get salary data with the constructed filter
                var salaryData = await _unitOfWork.salaryProcessedDataRepository
                                 .GetAsync(
                                     token,
                                     salaryFilter,
                                     include: q => q
                                         .Include(s => s.Department)
                                         .Include(s => s.Designation)
                                         .Include(s => s.Section)
                                         .Include(s => s.Line)
                                         .Include(s => s.Floor)
                                         .Include(s => s.Shift)
                                         .Include(s => s.SubSection)
                                 );

                // If we're looking for a specific employee but didn't find them, return NotFound
                if (!string.IsNullOrEmpty(employeeId) && !salaryData.Any())
                {
                    return NotFound($"No salary data found for employee ID {employeeId} for {month}/{year}");
                }

                // Get employee details for enriching the data
                var employeeIds = salaryData.Select(s => s.EmpId).Distinct().ToList();
                var employeesList = await _unitOfWork.employeeRepository.GetAsync(
                     filter: e => employeeIds.Contains(e.Id),
                     include: q => q.Include(e => e.EmployeeBank), // Include EmployeeBank
                     isTrackingOff: true // Optional: disable tracking for better performance
                 );

                // Now apply Select on the retrieved list
                var employees = employeesList.Select(e => new
                {
                    e.Id,
                    e.FirstName,
                    e.LastName,
                    e.JoiningDate,
                    AccountNo = e.EmployeeBank != null ? e.EmployeeBank.AccNumber : null // Get Account Number
                }).ToList();


                // Map salary components to their field names based on CType
                var additionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Addition)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName // This should be in the form "Add1", "Add2", etc.

                    })
                    .ToDictionary(c => c.Field, c => c);

                var deductionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Deduction)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName // This should be in the form "Ded1", "Ded2", etc.

                    })
                    .ToDictionary(c => c.Field, c => c);

                var earningsComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Earning)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName // This should be in the form "Earn1", "Earn2", etc.

                    })
                    .ToDictionary(c => c.Field, c => c);

                // Map attendance statuses to their field names
                var attendanceMapping = attendanceStatuses
                    .Select((a, i) => new { Name = a.Value1, Field = $"Attn{i + 1}" })
                    .ToDictionary(a => a.Field, a => a.Name);

                // Create SalarySheetItem objects with the necessary data
                var salaryItems = new List<SalarySheetItemDTO>();

                foreach (var salary in salaryData)
                {
                    var employee = employees.FirstOrDefault(e => e.Id == salary.EmpId);
                    if (employee == null) continue;

                    var item = new SalarySheetItemDTO
                    {
                        Id = salary.Id,
                        EmployeeId = salary.EmpId,
                        FirstName = employee.FirstName,
                        LastName = employee.LastName,
                        EmpType = salary.EmpType ?? string.Empty,
                        EmployeeCode = salary.EmployeeCode ?? string.Empty,
                        Designation = salary?.Designation?.DesigName ?? string.Empty,
                        Department = salary?.Department?.DeptName ?? string.Empty,
                        Section = salary?.Section?.SecName ?? string.Empty,
                        Line = salary?.Line?.LineName ?? string.Empty,
                        Floor = salary?.Floor?.FloorName ?? string.Empty,
                        Shift = salary?.Shift?.ShiftName ?? string.Empty,
                        SubSection = salary?.SubSection?.SubSectionName ?? string.Empty,
                        JoiningDate = employee?.JoiningDate ?? DateTime.MinValue,
                        AccountNo = employee.AccountNo,
                        Month = salary.Month,
                        Year = salary.Year,

                        // Initialize component dictionaries
                        Additions = new Dictionary<string, double>(),
                        Deductions = new Dictionary<string, double>(),
                        Earnings = new Dictionary<string, double>(),
                        Attendance = new Dictionary<string, int>(),
                        Leaves = new Dictionary<string, int>(), // New dictionary for leave data
                        Allowances = new Dictionary<string, double>(),
                        //
                        NetPayable = salary.NetPayable ?? 0,
                        WorkingDays = salary.WorkingDays ?? 0,
                        TotalAdditions = salary.TotalAddition ?? 0,
                        TotalDeductions = salary.TotalDeduction ?? 0,

                        TotalOtHours = salary.TotalOTHours ?? 0,
                        OTRate = salary.OTRate ?? 0,
                        TotalOTAmount = salary.TotalOTAmount ?? 0,

                        Payrollvalue = salary.PayrollValue ?? 0,
                        AttendanceBonus = salary.AttendanceBonus ?? 0,

                        AbsentDeduction = salary.AbsentDeduction ?? 0,
                        LateDeduction = salary.LateDeduction ?? 0,
                        Loan = salary.Loan?? 0,

                    };

                    // Fill in additions
                    foreach (var add in additionComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                        .FirstOrDefault(p => string.Equals(p.Name, add.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        
                            //item.Additions[add.Value.ShortName] = Convert.ToDouble(propValue);
                        item.Additions[add.Value.ShortName] = (propValue != null) ? Convert.ToDouble(propValue) : 0;

                    }

                    // Fill in deductions
                    foreach (var ded in deductionComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                        .FirstOrDefault(p => string.Equals(p.Name, ded.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        //if (propValue != null && Convert.ToDouble(propValue) != 0) // Only include non-zero values
                        //{
                        //    item.Deductions[ded.Value.ShortName] = Convert.ToDouble(propValue);
                        //}

                        item.Deductions[ded.Value.ShortName] = (propValue != null) ? Convert.ToDouble(propValue) : 0;
                    }

                    // Fill in earnings
                    foreach (var earn in earningsComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, earn.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        //if (propValue != null && Convert.ToDouble(propValue) != 0) // Only include non-zero values
                        //{
                        //    item.Earnings[earn.Value.ShortName] = Convert.ToDouble(propValue);
                        //}
                        item.Earnings[earn.Value.ShortName] = (propValue != null) ? Convert.ToDouble(propValue) : 0;
                    }

                    // Process attendance (non-leave types)
                    foreach (var att in attendanceStatuses)
                    {
                        // Use the order to get the correct attn field
                        var fieldName = orderToFieldMap[att.Order];
                        var propValue = typeof(SalaryProcessedData).GetProperty(fieldName)?.GetValue(salary);
                        item.Attendance[att.Value1] = (propValue != null) ? Convert.ToInt32(propValue) : 0;
                    }

                    // Process leave data separately from attendance statuses that end with "L"
                    foreach (var leave in leaveTypes)
                    {
                        // Use the order to get the correct attn field
                        var fieldName = orderToFieldMap[leave.Order];
                        var propValue = typeof(SalaryProcessedData).GetProperty(fieldName)?.GetValue(salary);
                        item.Leaves[leave.Value1] = (propValue != null) ? Convert.ToInt32(propValue) : 0;
                    }

                    foreach (var allow in allowanceComponents)
                    {
                        // Make sure to use case-insensitive property name matching
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, allow.Key, StringComparison.OrdinalIgnoreCase));

                        // Default value is 0
                        double value = 0;

                        if (propertyInfo != null)
                        {
                            var propValue = propertyInfo.GetValue(salary);

                            if (propValue != null)
                            {
                                value = Convert.ToDouble(propValue);
                            }
                        }

                        // Set negative if it's a deduction
                        if (allow.Key.Contains("AllowDed", StringComparison.OrdinalIgnoreCase))
                        {
                            item.Deductions[allow.Value.ShortName] = value;
                        }
                        else
                        {
                            item.Additions[allow.Value.ShortName] = value;
                        }

                        // Always add the entry to the dictionary
                        
                    }


                    // Calculate totals
                    item.TotalAllowances = item.Allowances.Values.Sum();

                    salaryItems.Add(item);
                }

                //// Calculate summary data
                //var summaryData = new SalarySummary
                //{
                //    TotalEmployees = salaryItems.Count,
                //    TotalAdditions = salaryItems.Sum(i => i.TotalAdditions),
                //    TotalDeductions = salaryItems.Sum(i => i.TotalDeductions),
                //    TotalAllowances = salaryItems.Sum(i => i.TotalAllowances),
                //    TotalNetPayable = salaryItems.Sum(i => i.NetPayable)
                //};

                // Create column definitions for the UI
                var columnDefinitions = new List<ColumnDef>
                {
                    new ColumnDef { Field = "empType", Title = "Employee Type", Type = "text" },
                    new ColumnDef { Field = "firstName", Title = "First Name", Type = "text" },
                    new ColumnDef { Field = "lastName", Title = "Last Name", Type = "text" },
                    new ColumnDef { Field = "designation", Title = "Designation", Type = "text" },
                    new ColumnDef { Field = "department", Title = "Department", Type = "text" },
                    new ColumnDef { Field = "netPayable", Title = "Net Payable", Type = "money" },
                    new ColumnDef { Field = "attendanceBonus", Title = "Attendance Bonus", Type = "money" },
                    new ColumnDef { Field = "workingDays", Title = "Working Days", Type = "money" },
                    new ColumnDef { Field = "lateDeduction", Title = "Late Deduction", Type = "money" },
                    new ColumnDef { Field = "absentDeduction", Title = "Absent Deduction", Type = "money" },
                    new ColumnDef { Field = "loan", Title = "Loan", Type = "money" },

                };

                // Add dynamic columns for earnings
                foreach (var earn in earningsComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"earnings.{earn.ShortName}",  // Keep original spacing in property access
                        Title = earn.ShortName ?? earn.Name,
                        Type = "money"
                    });
                }

                // Add dynamic columns for additions
                foreach (var add in additionComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"additions.{add.ShortName}",
                        Title = add.ShortName ?? add.Name,
                        Type = "money"
                    });
                }

                // Add total additions column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalAdditions",
                    Title = "Total Additions",
                    Type = "money"
                });

                // Add dynamic columns for deductions
                foreach (var ded in deductionComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"deductions.{ded.ShortName}", // Keep original spacing in property access
                        Title = ded.ShortName ?? ded.Name,
                        Type = "money"
                    });
                }

                // Add total deductions column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalDeductions",
                    Title = "Total Deductions",
                    Type = "money"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalOtHours",
                    Title = "Total OT Hours",
                    Type = "number"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "otRate",
                    Title = "OT Rate",
                    Type = "number"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalOtAmount",
                    Title = "Total OT Amount",
                    Type = "number"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "payrollvalue",
                    Title = "PayrollValue",
                    Type = "number"
                });

                // Add attendance columns
                foreach (var att in attendanceStatuses)
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"attendance.{att.Value1}", // Keep original spacing in property access
                        Title = att.Value1,
                        Type = "number"
                    });
                }

                // Add leave columns
                foreach (var leave in leaveTypes)
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"leaves.{leave.Value1}", // Keep original spacing in property access
                        Title = $"{leave.Value1}",
                        Type = "number"
                    });
                }

                foreach (var allow in allowanceComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"{allow.Type}.{allow.ShortName}",
                        Title = allow.ShortName ?? allow.Name,
                        Type = "money"
                    });
                }

                // Add total allowances column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalAllowances",
                    Title = "Total Allowances",
                    Type = "money"
                });

                // Add actions column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "actions",
                    Title = "Actions",
                    Type = "actions"
                });

                // Create response
                var response = new SalarySheetResponse
                {
                    Data = salaryItems,
                    //Summary = summaryData,
                    Columns = columnDefinitions,
                    SalaryComponents = new
                    {
                        Additions = additionComponents.Values.Select(c => c.ShortName)
                        .Concat(allowanceComponents.Values
                            .Where(c => c.Type == "additions") // Filter allowances that are additions
                            .Select(c => c.ShortName))
                        .OrderBy(n => n),

                        Deductions = deductionComponents.Values.Select(c => c.ShortName)
                        .Concat(allowanceComponents.Values
                            .Where(c => c.Type == "deductions") // Filter allowances that are deductions
                            .Select(c => c.ShortName))
                        .OrderBy(n => n),
                        Earnings = earningsComponents.Values.Select(c => c.ShortName).OrderBy(n => n),
                        Allowances = allowanceComponents.Values.Select(c => c.ShortName).OrderBy(n => n)
                    },
                    AttendanceStatuses = attendanceMapping.Values.OrderBy(n => n),
                    LeaveTypes = leaveTypes.Select(l => l.Value1).OrderBy(n => n)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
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




        [HttpPost]
        public async Task<IActionResult> SalaryProcess([FromBody] SalaryProcessRequestDTO request, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId();
                var userId = User.GetUserId();

                await _unitOfWork.salaryProcessedDataRepository.UpdateChecklistStatus(
                    request.ChecklistStatuses, "Salary", comId, userId, token);

                // Validate dates
                if (request.FromDate == default || request.ToDate == default)
                {
                    return BadRequest("Invalid date format. Please use 'dd MMM yyyy' format.");
                }

                // Check if stored procedure exists
                var procedureExists = await _rawQueryHelper.QueryAsync<int>(
                    $"SELECT COUNT(*) FROM pg_proc WHERE proname = 'salary_process_{comId}'"
                );

                if (procedureExists.FirstOrDefault() == 0)
                {
                    await _rawQueryHelper.QueryAsync<int>(
                        "CALL public.generate_salary_procedure(@comId)",
                        new { comId });
                }

                // Execute the stored procedure with proper date formatting
                var query = $"CALL public.\"salary_process_{comId}\"(@fromDate, @toDate)";

                await _rawQueryHelper.QueryAsync<int>(query, new
                {
                    fromDate = request.FromDate,
                    toDate = request.ToDate
                });

                await _unitOfWork.SaveAsync(token);
                return Ok("Salary process executed successfully.");
            }
            catch (Npgsql.NpgsqlException npgsqlEx) when (npgsqlEx.ErrorCode == -2147467259)
            {
                // Timeout specific handling
                return StatusCode(408, "The salary process is taking longer than expected. Please try again or contact support if the issue persists.");
            }
            catch (Npgsql.NpgsqlException npgsqlEx)
            {
                // Other PostgreSQL exceptions
                return StatusCode(500, $"Database error: {npgsqlEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error processing salary: {ex.Message}");
            }
        }


        public async Task<IActionResult> GetSalarySetup(CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId();

                // Fetch the salary setup for the company
                var salarySetup = await _unitOfWork.salarySetupRepository
                    .SingleOrDefaultAsync(
                        selector: u => new
                        {
                            u.RangeStartDay,
                            u.IsEndDayLastDay,
                            u.SalaryType,
                            u.RangeEndDay
                        },
                        predicate: u => u.CompanyId == comId,
                        token:token);

                if (salarySetup == null)
                {
                    throw new Exception("Salary setup not found for the company.");
                }

                // Extract values
                var salaryType = salarySetup.SalaryType;
                var startDay = salarySetup.RangeStartDay;
                var isEndDayLastDay = salarySetup.IsEndDayLastDay;
                var endDay = salarySetup.RangeEndDay;

                // Return the result
                return Ok(new
                {
                    SalaryType = salaryType,
                    StartDay = startDay,
                    IsEndDayLastDay = isEndDayLastDay,
                    EndDay = endDay
                });
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetSalaryTemplateStatus(string templateId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(templateId))
                {
                    return BadRequest(new { message = "Template ID is required" });
                }

                // Get the template directly instead of the status
                var template = await _unitOfWork.salaryTemplateRepository
                    .GetByIdAsync(templateId, token);

                if (template == null)
                {
                    // Return empty status with default values
                    return Ok(new
                    {
                        isActive = true,
                        createdAt = DateTime.UtcNow
                    });
                }

                // Return the status fields from the template
                return Ok(new
                {
                    isActive = template.IsActive,
                    purpose = template.Purpose,
                    activationEffectiveDate = template.ActivationEffectiveDate,
                    deactivationEffectiveDate = template.DeactivationEffectiveDate,
                    activationRemarks = template.ActivationRemarks,
                    deactivationRemarks = template.DeactivationRemarks,
                    activationReference = template.ActivationReference,
                    deactivationReference = template.DeactivationReference,
                    createdAt = template.DateAdded
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving the template status",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSalaryTemplateStatus(
         [FromForm] string TemplateId,
         [FromForm] string Purpose,
         [FromForm] bool IsActive,
         [FromForm] string ActivationEffectiveDate,
         [FromForm] string DeactivationEffectiveDate,
         [FromForm] string ActivationRemarks,
         [FromForm] string DeactivationRemarks,
         IFormFile StatusFile,
         CancellationToken token)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrEmpty(TemplateId))
                {
                    return BadRequest(new { message = "Template ID is required" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Parse dates
                DateOnly? activationDate = null;
                DateOnly? deactivationDate = null;

                if (!string.IsNullOrEmpty(ActivationEffectiveDate))
                {
                    activationDate = DateOnly.Parse(ActivationEffectiveDate);
                }

                if (!string.IsNullOrEmpty(DeactivationEffectiveDate))
                {
                    deactivationDate = DateOnly.Parse(DeactivationEffectiveDate);
                }

                // Get existing template
                var template = await _unitOfWork.salaryTemplateRepository
                    .GetByIdAsync(TemplateId, token);

                if (template == null)
                {
                    return NotFound(new { message = "Template not found" });
                }

                // Check if we're trying to deactivate an active template
                if (template.IsActive && !IsActive)
                {
                    // Check if any employees are using this template
                    var empSalaries = await _unitOfWork.empSalRepository.GetByConditionAsync(
                        es => es.TemplateId == TemplateId, token);

                    if (empSalaries != null && empSalaries.Any())
                    {
                        // Get the employee IDs from the salary records
                        var employeeIds = empSalaries.Select(es => es.EmployeeId).ToList();

                        // Fetch the employee details with related entities
                        var employees = await _unitOfWork.employeeRepository.GetAsync(
                            token,
                            e => employeeIds.Contains(e.Id),
                            query => query.Include(e => e.Department).Include(e => e.Designation)
                        );

                        // Create a dictionary for quick lookup
                        var employeeDict = employees.ToDictionary(e => e.Id);

                        // Prepare the data for the response
                        var employeeData = empSalaries.Select(emp => {
                            // Try to get employee from dictionary
                            employeeDict.TryGetValue(emp.EmployeeId, out var employee);

                            return new
                            {
                                employeeId = emp.EmployeeId,
                                employeeName = employee != null ?
                                    $"{employee.FirstName ?? ""} {employee.LastName ?? ""}" :
                                    "Unknown Employee",
                                departmentName = employee?.Department?.DeptName ?? "Unknown Department",
                                designationName = employee?.Designation?.DesigName ?? "Unknown Designation",
                                employeeCode = employee?.EmployeeCode ?? "N/A"
                            };
                        }).ToList();

                        return BadRequest(new
                        {
                            success = false,
                            message = "Cannot deactivate template because it is associated with employee salaries. Please reassign these employees to another template first.",
                            data = employeeData
                        });
                    }
                }

                string filePath = null;

                // Process file if uploaded
                if (StatusFile != null)
                {
                    // Upload the status file using your file service
                    filePath = fileService.FileUploadProcessing(StatusFile, "Media/SalaryStatus");
                }

                // Update template status fields
                template.Purpose = Purpose;
                template.IsActive = IsActive;

                // Set activation or deactivation details
                if (IsActive)
                {
                    template.ActivationEffectiveDate = activationDate;
                    template.ActivationRemarks = ActivationRemarks;

                    if (filePath != null)
                    {
                        // If there's an existing reference, delete the old file
                        if (!string.IsNullOrEmpty(template.ActivationReference))
                        {
                            fileService.DeleteFile(template.ActivationReference);
                        }
                        template.ActivationReference = filePath;
                    }
                }
                else
                {
                    template.DeactivationEffectiveDate = deactivationDate;
                    template.DeactivationRemarks = DeactivationRemarks;

                    if (filePath != null)
                    {
                        // If there's an existing reference, delete the old file
                        if (!string.IsNullOrEmpty(template.DeactivationReference))
                        {
                            fileService.DeleteFile(template.DeactivationReference);
                        }
                        template.DeactivationReference = filePath;
                    }
                }

                await _unitOfWork.salaryTemplateRepository.EditAsync(template);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Template status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while updating the template status",
                    error = ex.Message
                });
            }
        }


        /// Buyer Portion

        public IActionResult BuyerProcess()
        {
            return View();
        }
        public IActionResult SalarySheetBuyer()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SalaryProcessBuyer([FromBody] SalaryProcessRequestDTO request, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId();
                var userId = User.GetUserId();
                await _unitOfWork.salaryProcessedDataRepository.UpdateChecklistStatus(request.ChecklistStatuses, "Salary", comId, userId, token);

                // Ensure that dates are parsed correctly
                if (request.FromDate == default || request.ToDate == default)
                {
                    return BadRequest("Invalid date format. Please use 'dd MMM yyyy' format.");
                }

                // Check if stored procedure exists
                var procedureExists = await _rawQueryHelper.QueryAsync<int>(
                    $"SELECT COUNT(*) FROM pg_proc WHERE proname = 'salary_process_buyer_{comId}'"
                );

                if (procedureExists.FirstOrDefault() == 0)
                {
                    await _rawQueryHelper.QueryAsync<int>("CALL public.generate_salary_procedure_buyer(@comId)", new { comId });
                }

                // Execute the stored procedure
                var query = $"CALL public.\"salary_process_buyer_{comId}\"(@fromDate, @toDate)";
                await _rawQueryHelper.QueryAsync<int>(query, new { fromDate = request.FromDate, toDate = request.ToDate });
                await _unitOfWork.SaveAsync(token);

                return Ok("Salary process executed successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error processing salary: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSalarySheetBuyer(int month, int year, string employeeId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                //companyId = "e9f5604f-9829-4399-9b0d-fec74950b328";
                //employeeId = "3f3e630e-5188-49be-a23d-69120c8a738b";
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

                // Then filter as you did before
                var attendanceStatuses = allAttendanceStatuses
                    .Where(v => !(v.Value.EndsWith("L") && v.Value.Length > 1))
                    .ToList();

                var leaveTypes = allAttendanceStatuses
                    .Where(v => v.Value.EndsWith("L") && v.Value.Length > 1)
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
                        Field = GetAllowanceFieldName(av.Serial.Value),
                        Type = av.AType.ToString()// Use helper method to map serial to field name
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

                // Build the filter expression based on whether employeeId is provided
                System.Linq.Expressions.Expression<Func<SalaryProcessedData_Buyer, bool>> salaryFilter;

                if (!string.IsNullOrEmpty(employeeId))
                {
                    // Filter for a specific employee
                    salaryFilter = s => s.CompanyId == companyId && s.Month == month && s.Year == year && s.EmpId == employeeId && (s.IsVisible == true || s.IsVisible == null);
                }
                else
                {
                    // Filter for all employees
                    salaryFilter = s => s.CompanyId == companyId && s.Month == month && s.Year == year && (s.IsVisible == true || s.IsVisible == null);
                }

                // Get salary data with the constructed filter
                var salaryData = await _unitOfWork.salaryProcessedData_BuyerRepository
                                 .GetAsync(
                                     token,
                                     salaryFilter,
                                     include: q => q
                                         .Include(s => s.Department)
                                         .Include(s => s.Designation)
                                         .Include(s => s.Section)
                                         .Include(s => s.Line)
                                         .Include(s => s.Floor)
                                         .Include(s => s.Shift)
                                         .Include(s => s.SubSection)
                                 );

                // If we're looking for a specific employee but didn't find them, return NotFound
                if (!string.IsNullOrEmpty(employeeId) && !salaryData.Any())
                {
                    return NotFound($"No salary data found for employee ID {employeeId} for {month}/{year}");
                }

                // Get employee details for enriching the data
                var employeeIds = salaryData.Select(s => s.EmpId).Distinct().ToList();
                var employeesList = await _unitOfWork.employeeRepository.GetAsync(
                     filter: e => employeeIds.Contains(e.Id),
                     include: q => q.Include(e => e.EmployeeBank), // Include EmployeeBank
                     isTrackingOff: true // Optional: disable tracking for better performance
                 );

                // Now apply Select on the retrieved list
                var employees = employeesList.Select(e => new
                {
                    e.Id,
                    e.FirstName,
                    e.LastName,
                    e.JoiningDate,
                    AccountNo = e.EmployeeBank != null ? e.EmployeeBank.AccNumber : null // Get Account Number
                }).ToList();


                // Map salary components to their field names based on CType
                var additionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Addition)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName // This should be in the form "Add1", "Add2", etc.

                    })
                    .ToDictionary(c => c.Field, c => c);

                var deductionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Deduction)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName // This should be in the form "Ded1", "Ded2", etc.

                    })
                    .ToDictionary(c => c.Field, c => c);

                var earningsComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Earning)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName // This should be in the form "Earn1", "Earn2", etc.

                    })
                    .ToDictionary(c => c.Field, c => c);

                // Map attendance statuses to their field names
                var attendanceMapping = attendanceStatuses
                    .Select((a, i) => new { Name = a.Value1, Field = $"Attn{i + 1}" })
                    .ToDictionary(a => a.Field, a => a.Name);

                // Create SalarySheetItem objects with the necessary data
                var salaryItems = new List<SalarySheetItemDTO>();

                foreach (var salary in salaryData)
                {
                    var employee = employees.FirstOrDefault(e => e.Id == salary.EmpId);
                    if (employee == null) continue;

                    var item = new SalarySheetItemDTO
                    {
                        Id = salary.Id,
                        EmployeeId = salary.EmpId,
                        FirstName = employee.FirstName,
                        LastName = employee.LastName,
                        EmpType = salary.EmpType ?? string.Empty,
                        EmployeeCode = salary.EmployeeCode ?? string.Empty,
                        Designation = salary?.Designation?.DesigName ?? string.Empty,
                        Department = salary?.Department?.DeptName ?? string.Empty,
                        Section = salary?.Section?.SecName ?? string.Empty,
                        Line = salary?.Line?.LineName ?? string.Empty,
                        Floor = salary?.Floor?.FloorName ?? string.Empty,
                        Shift = salary?.Shift?.ShiftName ?? string.Empty,
                        SubSection = salary?.SubSection?.SubSectionName ?? string.Empty,
                        JoiningDate = employee?.JoiningDate ?? DateTime.MinValue,
                        AccountNo = employee.AccountNo,
                        Month = salary.Month,
                        Year = salary.Year,

                        // Initialize component dictionaries
                        Additions = new Dictionary<string, double>(),
                        Deductions = new Dictionary<string, double>(),
                        Earnings = new Dictionary<string, double>(),
                        Attendance = new Dictionary<string, int>(),
                        Leaves = new Dictionary<string, int>(), // New dictionary for leave data
                        Allowances = new Dictionary<string, double>(),
                        //
                        NetPayable = salary.NetPayable ?? 0,
                        WorkingDays = salary.WorkingDays ?? 0,
                        TotalAdditions = salary.TotalAddition ?? 0,
                        TotalDeductions = salary.TotalDeduction ?? 0,

                        TotalOtHours = salary.TotalOTHours ?? 0,
                        OTRate = salary.OTRate ?? 0,
                        TotalOTAmount = salary.TotalOTAmount ?? 0,

                        Payrollvalue = salary.PayrollValue ?? 0,
                        AttendanceBonus = salary.AttendanceBonus ?? 0,

                        AbsentDeduction = salary.AbsentDeduction ?? 0,
                        LateDeduction = salary.LateDeduction ?? 0,
                        Loan = salary.Loan ?? 0,

                    };

                    // Fill in additions
                    foreach (var add in additionComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData_Buyer).GetProperties()
                        .FirstOrDefault(p => string.Equals(p.Name, add.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);

                        //item.Additions[add.Value.ShortName] = Convert.ToDouble(propValue);
                        item.Additions[add.Value.ShortName] = (propValue != null) ? Convert.ToDouble(propValue) : 0;

                    }

                    // Fill in deductions
                    foreach (var ded in deductionComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData_Buyer).GetProperties()
                        .FirstOrDefault(p => string.Equals(p.Name, ded.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        //if (propValue != null && Convert.ToDouble(propValue) != 0) // Only include non-zero values
                        //{
                        //    item.Deductions[ded.Value.ShortName] = Convert.ToDouble(propValue);
                        //}

                        item.Deductions[ded.Value.ShortName] = (propValue != null) ? Convert.ToDouble(propValue) : 0;
                    }

                    // Fill in earnings
                    foreach (var earn in earningsComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData_Buyer).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, earn.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        //if (propValue != null && Convert.ToDouble(propValue) != 0) // Only include non-zero values
                        //{
                        //    item.Earnings[earn.Value.ShortName] = Convert.ToDouble(propValue);
                        //}
                        item.Earnings[earn.Value.ShortName] = (propValue != null) ? Convert.ToDouble(propValue) : 0;
                    }

                    // Process attendance (non-leave types)
                    foreach (var att in attendanceStatuses)
                    {
                        // Use the order to get the correct attn field
                        var fieldName = orderToFieldMap[att.Order];
                        var propValue = typeof(SalaryProcessedData_Buyer).GetProperty(fieldName)?.GetValue(salary);
                        item.Attendance[att.Value1] = (propValue != null) ? Convert.ToInt32(propValue) : 0;
                    }

                    // Process leave data separately from attendance statuses that end with "L"
                    foreach (var leave in leaveTypes)
                    {
                        // Use the order to get the correct attn field
                        var fieldName = orderToFieldMap[leave.Order];
                        var propValue = typeof(SalaryProcessedData_Buyer).GetProperty(fieldName)?.GetValue(salary);
                        item.Leaves[leave.Value1] = (propValue != null) ? Convert.ToInt32(propValue) : 0;
                    }

                    foreach (var allow in allowanceComponents)
                    {
                        // Make sure to use case-insensitive property name matching
                        var propertyInfo = typeof(SalaryProcessedData_Buyer).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, allow.Key, StringComparison.OrdinalIgnoreCase));

                        // Default value is 0
                        double value = 0;

                        if (propertyInfo != null)
                        {
                            var propValue = propertyInfo.GetValue(salary);

                            if (propValue != null)
                            {
                                value = Convert.ToDouble(propValue);
                            }
                        }

                        // Set negative if it's a deduction
                        if (allow.Key.Contains("AllowDed", StringComparison.OrdinalIgnoreCase))
                        {
                            item.Deductions[allow.Value.ShortName] = value;
                        }
                        else
                        {
                            item.Additions[allow.Value.ShortName] = value;
                        }

                        // Always add the entry to the dictionary

                    }


                    // Calculate totals
                    item.TotalAllowances = item.Allowances.Values.Sum();

                    salaryItems.Add(item);
                }

                //// Calculate summary data
                //var summaryData = new SalarySummary
                //{
                //    TotalEmployees = salaryItems.Count,
                //    TotalAdditions = salaryItems.Sum(i => i.TotalAdditions),
                //    TotalDeductions = salaryItems.Sum(i => i.TotalDeductions),
                //    TotalAllowances = salaryItems.Sum(i => i.TotalAllowances),
                //    TotalNetPayable = salaryItems.Sum(i => i.NetPayable)
                //};

                // Create column definitions for the UI
                var columnDefinitions = new List<ColumnDef>
                {
                    new ColumnDef { Field = "empType", Title = "Employee Type", Type = "text" },
                    new ColumnDef { Field = "firstName", Title = "First Name", Type = "text" },
                    new ColumnDef { Field = "lastName", Title = "Last Name", Type = "text" },
                    new ColumnDef { Field = "designation", Title = "Designation", Type = "text" },
                    new ColumnDef { Field = "department", Title = "Department", Type = "text" },
                    new ColumnDef { Field = "netPayable", Title = "Net Payable", Type = "money" },
                    new ColumnDef { Field = "attendanceBonus", Title = "Attendance Bonus", Type = "money" },
                    new ColumnDef { Field = "workingDays", Title = "Working Days", Type = "money" },
                    new ColumnDef { Field = "lateDeduction", Title = "Late Deduction", Type = "money" },
                    new ColumnDef { Field = "absentDeduction", Title = "Absent Deduction", Type = "money" },
                    new ColumnDef { Field = "loan", Title = "Loan", Type = "money" },

                };

                // Add dynamic columns for earnings
                foreach (var earn in earningsComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"earnings.{earn.ShortName}",  // Keep original spacing in property access
                        Title = earn.ShortName ?? earn.Name,
                        Type = "money"
                    });
                }

                // Add dynamic columns for additions
                foreach (var add in additionComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"additions.{add.ShortName}",
                        Title = add.ShortName ?? add.Name,
                        Type = "money"
                    });
                }

                // Add total additions column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalAdditions",
                    Title = "Total Additions",
                    Type = "money"
                });

                // Add dynamic columns for deductions
                foreach (var ded in deductionComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"deductions.{ded.ShortName}", // Keep original spacing in property access
                        Title = ded.ShortName ?? ded.Name,
                        Type = "money"
                    });
                }

                // Add total deductions column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalDeductions",
                    Title = "Total Deductions",
                    Type = "money"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalOtHours",
                    Title = "Total OT Hours",
                    Type = "number"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "otRate",
                    Title = "OT Rate",
                    Type = "number"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalOtAmount",
                    Title = "Total OT Amount",
                    Type = "number"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "payrollvalue",
                    Title = "PayrollValue",
                    Type = "number"
                });

                // Add attendance columns
                foreach (var att in attendanceStatuses)
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"attendance.{att.Value1}", // Keep original spacing in property access
                        Title = att.Value1,
                        Type = "number"
                    });
                }

                // Add leave columns
                foreach (var leave in leaveTypes)
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"leaves.{leave.Value1}", // Keep original spacing in property access
                        Title = $"{leave.Value1}",
                        Type = "number"
                    });
                }

                foreach (var allow in allowanceComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"{allow.Type}.{allow.ShortName}",
                        Title = allow.ShortName ?? allow.Name,
                        Type = "money"
                    });
                }

                // Add total allowances column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalAllowances",
                    Title = "Total Allowances",
                    Type = "money"
                });

                // Add actions column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "actions",
                    Title = "Actions",
                    Type = "actions"
                });

                // Create response
                var response = new SalarySheetResponse
                {
                    Data = salaryItems,
                    //Summary = summaryData,
                    Columns = columnDefinitions,
                    SalaryComponents = new
                    {
                        Additions = additionComponents.Values.Select(c => c.ShortName)
                        .Concat(allowanceComponents.Values
                            .Where(c => c.Type == "additions") // Filter allowances that are additions
                            .Select(c => c.ShortName))
                        .OrderBy(n => n),

                        Deductions = deductionComponents.Values.Select(c => c.ShortName)
                        .Concat(allowanceComponents.Values
                            .Where(c => c.Type == "deductions") // Filter allowances that are deductions
                            .Select(c => c.ShortName))
                        .OrderBy(n => n),
                        Earnings = earningsComponents.Values.Select(c => c.ShortName).OrderBy(n => n),
                        Allowances = allowanceComponents.Values.Select(c => c.ShortName).OrderBy(n => n)
                    },
                    AttendanceStatuses = attendanceMapping.Values.OrderBy(n => n),
                    LeaveTypes = leaveTypes.Select(l => l.Value1).OrderBy(n => n)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeSalaryComponentsForImport(CancellationToken token)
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

                // Get active salary components
                var components = await _unitOfWork.salaryComponentRepository
                    .GetAsync(sc => sc.CompanyId == companyId && sc.IsActive == true && !sc.IsDelete,
                              orderBy: q => q.OrderBy(sc => sc.CType).ThenBy(sc => sc.SalaryComponentName),
                              include: null,
                              isTrackingOff: false);

                var result = components.Select(c => new
                {
                    id = c.Id,
                    salaryComponentName = c.SalaryComponentName,
                    salaryComponentShortName = c.SalaryComponentShortName,
                    columnName = c.ColumnName,
                    cTypeString = c.CType.ToString(),
                    isActive = c.IsActive
                }).ToList();

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadSalaryFile([FromForm] IFormFile file, [FromForm] string effectiveDate, CancellationToken token)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { success = false, message = "No file uploaded" });
                }

                var companyId = User.GetCompanyId();

                // Validate file extension
                var allowedExtensions = new[] { ".csv", ".xlsx", ".xls" };
                var fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                if (!allowedExtensions.Any(ext => string.Equals(ext, fileExtension, StringComparison.OrdinalIgnoreCase)))
                {
                    return BadRequest(new { success = false, message = "Invalid file format. Only CSV, XLSX, and XLS files are allowed." });
                }

                // Read file data
                List<Dictionary<string, string>> data;
                List<string> headers;

                if (fileExtension == ".csv")
                {
                    using var reader = new StreamReader(file.OpenReadStream());
                    var csvContent = await reader.ReadToEndAsync();
                    (data, headers) = ParseCsv(csvContent);
                }
                else
                {
                    using var stream = new MemoryStream();
                    await file.CopyToAsync(stream);
                    stream.Position = 0;
                    (data, headers) = ParseExcel(stream);
                }

                if (data.Count == 0)
                {
                    return BadRequest(new { success = false, message = "No data found in file" });
                }

                // Get sample data for each column
                var columnSamples = new List<object>();
                foreach (var header in headers)
                {
                    var sampleValue = data.FirstOrDefault()?.ContainsKey(header) == true
                        ? data.First()[header]
                        : string.Empty;

                    columnSamples.Add(new
                    {
                        header,
                        sampleValue,
                        dataType = DetectDataType(sampleValue)
                    });
                }

                return Ok(new
                {
                    success = true,
                    fileName = file.FileName,
                    rowCount = data.Count,
                    headers = columnSamples,
                    sampleData = data.Take(5).ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error processing file: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessSalaryImport([FromBody] SalaryImportRequest request, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "Company ID not found" });
                }

                if (request == null || request.Employees == null || !request.Employees.Any())
                {
                    return BadRequest(new { success = false, message = "No data to import" });
                }

                // Parse effective date
                if (!DateOnly.TryParse(request.EffectiveDate, out var effectiveDate))
                {
                    effectiveDate = DateOnly.FromDateTime(DateTime.UtcNow);
                }

                // Process import
                var result = await _unitOfWork.empSalRepository.ProcessSalaryImportAsync(
                    request.Employees,
                    companyId,
                    userId,
                    effectiveDate,
                    request.UpdateExisting,
                    token
                );

                return Ok(new
                {
                    success = true,
                    message = "Salary data imported successfully",
                    totalRecords = request.Employees.Count,
                    successCount = result.SuccessCount,
                    failedCount = result.FailedCount,
                    updatedCount = result.UpdatedCount,
                    createdCount = result.CreatedCount,
                    failedRecords = result.FailedRecords
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error importing salary data: {ex.Message}" });
            }
        }

        // Method to download sample Excel file using OpenXml
        [HttpGet]
        public async Task<IActionResult> DownloadSampleSalaryFile()
        {
            try
            {
                var companyId = User.GetCompanyId();

                // Define the important component keywords to look for (case-insensitive partial match)
                var importantComponentKeywords = new List<string>
        {
            "gross salary",
            "basic salary",
            "house rent",
            "medical allowance",
            "provident fund",
            "pf"
        };

                // Get all salary components for this company first
                var allComponents = await _unitOfWork.salaryComponentRepository
                    .GetAsync(sc => sc.CompanyId == companyId
                                 && sc.IsActive == true
                                 && !sc.IsDelete,
                             orderBy: q => q.OrderBy(sc => sc.CType).ThenBy(sc => sc.SalaryComponentName),
                             include: null,
                             isTrackingOff: false);

                // Filter components using case-insensitive partial matching
                var components = allComponents.Where(c =>
                    importantComponentKeywords.Any(keyword =>
                        c.SalaryComponentName.ToLower().Contains(keyword)
                    )
                ).ToList();

                // If no components found, return error
                if (!components.Any())
                {
                    return BadRequest(new { message = "No salary components configured for your company. Please set up the required components first." });
                }

                // Create Excel file in memory
                using var memoryStream = new MemoryStream();

                // Create spreadsheet document
                using (var spreadsheetDocument = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook))
                {
                    // Add a WorkbookPart to the document
                    var workbookpart = spreadsheetDocument.AddWorkbookPart();
                    workbookpart.Workbook = new Workbook();

                    // Add a WorksheetPart to the WorkbookPart
                    var worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet(new SheetData());

                    // Add Sheets to the Workbook
                    var sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());

                    // Append a new sheet and associate it with the workbook
                    var sheet = new Sheet()
                    {
                        Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Salary Data"
                    };
                    sheets.Append(sheet);

                    // Get the sheetData cell table
                    var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                    // Add header row (Row 1)
                    var headerRow = new Row() { RowIndex = 1 };

                    // Add EmployeeCode header
                    headerRow.Append(new Cell()
                    {
                        CellValue = new CellValue("EmployeeCode"),
                        DataType = new EnumValue<CellValues>(CellValues.String),
                        StyleIndex = CreateHeaderStyle(workbookpart)
                    });

                    // Add salary component headers
                    int componentCount = 0;
                    foreach (var component in components)
                    {
                        headerRow.Append(new Cell()
                        {
                            CellValue = new CellValue(component.SalaryComponentName),
                            DataType = new EnumValue<CellValues>(CellValues.String),
                            StyleIndex = CreateHeaderStyle(workbookpart)
                        });
                        componentCount++;
                    }

                    sheetData.Append(headerRow);

                    // Add sample data rows (rows 2-6)
                    for (int rowIndex = 2; rowIndex <= 6; rowIndex++)
                    {
                        var dataRow = new Row() { RowIndex = (uint)rowIndex };

                        // EmployeeCode
                        dataRow.Append(new Cell()
                        {
                            CellValue = new CellValue($"EMP{rowIndex - 1:000}"),
                            DataType = new EnumValue<CellValues>(CellValues.String)
                        });

                        // Salary component values
                        for (int i = 0; i < componentCount; i++)
                        {
                            dataRow.Append(new Cell()
                            {
                                CellValue = new CellValue((5000 + ((rowIndex - 1) * 500) + (i * 100)).ToString()),
                                DataType = new EnumValue<CellValues>(CellValues.Number),
                                StyleIndex = CreateNumberStyle(workbookpart)
                            });
                        }

                        sheetData.Append(dataRow);
                    }

                    // Auto-fit columns
                    worksheetPart.Worksheet.Append(new AutoFilter() { Reference = "A1:Z1" });

                    // Save the worksheet
                    worksheetPart.Worksheet.Save();

                    // Save the workbook
                    workbookpart.Workbook.Save();
                }

                memoryStream.Position = 0;
                var fileBytes = memoryStream.ToArray();

                return File(fileBytes,
                           "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                           "Salary_Import_Template.xlsx");
            }
            catch (Exception ex)
            {
                // Fallback to CSV
                return await DownloadSampleSalaryCsv();
            }
        }

        // Helper method to create header cell style
        private static uint CreateHeaderStyle(WorkbookPart workbookPart)
        {
            var stylesheet = new Stylesheet();

            // Font for header
            var font = new Font(
                new Bold(),
                new DocumentFormat.OpenXml.Spreadsheet.FontSize() { Val = 12 },
                new Color() { Rgb = "FFFFFF" }
            );

            // Fill for header
            var fill = new Fill(
                new PatternFill(
                    new ForegroundColor() { Rgb = "4F81BD" }
                )
                { PatternType = PatternValues.Solid }
            );

            // Alignment for header
            var alignment = new Alignment()
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center
            };

            var cellFormat = new CellFormat()
            {
                FontId = 0,
                FillId = 0,
                Alignment = alignment,
                ApplyFont = true,
                ApplyFill = true,
                ApplyAlignment = true
            };

            stylesheet.Fonts = new Fonts(font);
            stylesheet.Fills = new Fills(
                new Fill(new PatternFill() { PatternType = PatternValues.None }), // Default fill
                fill // Header fill
            );
            stylesheet.CellFormats = new CellFormats(
                new CellFormat(), // Default cell format
                cellFormat // Header cell format
            );

            // Add stylesheet to workbook
            var stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylePart.Stylesheet = stylesheet;

            return 1; // Return style index for header
        }

        // Helper method to create number cell style
        private static uint CreateNumberStyle(WorkbookPart workbookPart)
        {
            var stylesheet = workbookPart.WorkbookStylesPart?.Stylesheet;
            if (stylesheet == null) return 0;

            // Number format for currency
            var numberFormat = new NumberingFormat()
            {
                NumberFormatId = 164, // Custom format ID
                FormatCode = "#,##0.00"
            };

            // Check if this format already exists
            if (stylesheet.NumberingFormats == null)
            {
                stylesheet.NumberingFormats = new NumberingFormats();
            }

            stylesheet.NumberingFormats.Append(numberFormat);
            stylesheet.NumberingFormats.Count = (uint)stylesheet.NumberingFormats.Count();

            var cellFormat = new CellFormat()
            {
                NumberFormatId = 164,
                ApplyNumberFormat = true
            };

            // Add to cell formats
            stylesheet.CellFormats.Append(cellFormat);
            var formatIndex = (uint)stylesheet.CellFormats.Count() - 1;

            return formatIndex;
        }

        // Method to download sample CSV file
        [HttpGet]
        public async Task<IActionResult> DownloadSampleSalaryCsv()
        {
            try
            {
                var companyId = User.GetCompanyId();

                // Define the important component keywords to look for (case-insensitive partial match)
                var importantComponentKeywords = new List<string>
        {
            "gross salary",
            "basic salary",
            "house rent",
            "medical allowance",
            "provident fund",
            "pf"
        };

                // Get all salary components for this company first
                var allComponents = await _unitOfWork.salaryComponentRepository
                    .GetAsync(sc => sc.CompanyId == companyId
                                 && sc.IsActive == true
                                 && !sc.IsDelete,
                             orderBy: q => q.OrderBy(sc => sc.CType).ThenBy(sc => sc.SalaryComponentName),
                             include: null,
                             isTrackingOff: false);

                // Filter components using case-insensitive partial matching
                var components = allComponents.Where(c =>
                    importantComponentKeywords.Any(keyword =>
                        c.SalaryComponentName != null && c.SalaryComponentName.ToLower().Contains(keyword)
                    )
                ).ToList();

                // If no components found, create basic template
                if (!components.Any())
                {
                    var basicCsv = "EmployeeCode,Gross Salary,Basic Salary,House Rent,Medical Allowance,PF\r\nEMP001,25000.00,15000.00,5000.00,3000.00,2000.00\r\nEMP002,30000.00,18000.00,6000.00,3500.00,2500.00\r\nEMP003,35000.00,21000.00,7000.00,4000.00,3000.00";
                    var basicBytes = Encoding.UTF8.GetBytes(basicCsv);
                    return File(basicBytes, "text/csv", "Salary_Import_Template.csv");
                }

                var csvBuilder = new StringBuilder();

                // Add headers - escape column names that contain commas
                var headers = new List<string> { "EmployeeCode" };
                headers.AddRange(components.Select(c =>
                    c.SalaryComponentName.Contains(",") ? $"\"{c.SalaryComponentName}\"" : c.SalaryComponentName
                ));
                csvBuilder.AppendLine(string.Join(",", headers));

                // Add sample data
                for (int row = 1; row <= 5; row++)
                {
                    var rowData = new List<string> { $"EMP{row:000}" };
                    rowData.AddRange(Enumerable.Range(1, components.Count())
                        .Select(i => (5000 + (row * 500) + (i * 100)).ToString("0.00")));
                    csvBuilder.AppendLine(string.Join(",", rowData));
                }

                var csvContent = csvBuilder.ToString();
                var fileBytes = Encoding.UTF8.GetBytes(csvContent);

                return File(fileBytes, "text/csv", "Salary_Import_Template.csv");
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                Console.WriteLine($"Error in DownloadSampleSalaryCsv: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                // Create a basic CSV if everything fails
                var basicCsv = "EmployeeCode,Gross Salary,Basic Salary,House Rent,Medical Allowance,PF\r\nEMP001,25000.00,15000.00,5000.00,3000.00,2000.00\r\nEMP002,30000.00,18000.00,6000.00,3500.00,2500.00\r\nEMP003,35000.00,21000.00,7000.00,4000.00,3000.00";
                var fallbackBytes = Encoding.UTF8.GetBytes(basicCsv);
                return File(fallbackBytes, "text/csv", "Salary_Import_Template.csv");
            }
        }

        // Helper methods for parsing files
        private (List<Dictionary<string, string>> data, List<string> headers) ParseCsv(string csvContent)
        {
            var data = new List<Dictionary<string, string>>();
            var lines = csvContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length == 0)
                return (data, new List<string>());

            var headers = lines[0].Split(',').Select(h => h.Trim('"', ' ', '\t')).ToList();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                var values = lines[i].Split(',').Select(v => v.Trim('"', ' ', '\t')).ToArray();
                var row = new Dictionary<string, string>();

                for (int j = 0; j < Math.Min(headers.Count, values.Length); j++)
                {
                    row[headers[j]] = values[j];
                }

                data.Add(row);
            }

            return (data, headers);
        }

        private (List<Dictionary<string, string>> data, List<string> headers) ParseExcel(MemoryStream stream)
        {
            var data = new List<Dictionary<string, string>>();
            var headers = new List<string>();

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(stream, false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;
                    var worksheetPart = workbookPart.WorksheetParts.First();
                    var sheet = worksheetPart.Worksheet;
                    var sheetData = sheet.GetFirstChild<SheetData>();

                    if (sheetData == null)
                        return (data, headers);

                    // Get string table
                    var stringTable = workbookPart.SharedStringTablePart?.SharedStringTable;

                    // Process each row
                    foreach (var row in sheetData.Elements<Row>())
                    {
                        var rowData = new Dictionary<string, string>();

                        foreach (var cell in row.Elements<Cell>())
                        {
                            var cellValue = GetCellValue(cell, stringTable);
                            var columnName = GetColumnName(cell.CellReference);

                            if (row.RowIndex == 1)
                            {
                                // This is header row
                                if (!string.IsNullOrEmpty(cellValue))
                                    headers.Add(cellValue);
                            }
                            else
                            {
                                // This is data row
                                if (headers.Count > 0)
                                {
                                    var columnIndex = GetColumnIndex(columnName) - 1;
                                    if (columnIndex < headers.Count)
                                    {
                                        rowData[headers[columnIndex]] = cellValue;
                                    }
                                }
                            }
                        }

                        if (row.RowIndex > 1 && rowData.Count > 0)
                        {
                            data.Add(rowData);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // If OpenXml fails, try using simple CSV parsing for Excel
                Console.WriteLine($"OpenXml parsing failed: {ex.Message}");
                // You could add fallback parsing here if needed
            }

            return (data, headers);
        }

        // Helper method to get cell value
        private string GetCellValue(Cell cell, SharedStringTable stringTable)
        {
            if (cell == null || cell.CellValue == null)
                return string.Empty;

            var value = cell.CellValue.Text;

            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                if (stringTable != null && int.TryParse(value, out int index))
                {
                    return stringTable.ElementAt(index).InnerText;
                }
            }

            return value;
        }

        // Helper method to get column name from cell reference
        private string GetColumnName(string cellReference)
        {
            // Extract column letters from cell reference (e.g., "A1" -> "A")
            var match = System.Text.RegularExpressions.Regex.Match(cellReference, "^([A-Z]+)");
            return match.Success ? match.Value : string.Empty;
        }

        // Helper method to get column index from column name
        private int GetColumnIndex(string columnName)
        {
            int index = 0;
            foreach (char ch in columnName)
            {
                index = index * 26 + (ch - 'A' + 1);
            }
            return index;
        }

        private string DetectDataType(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "string";

            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                return "number";

            if (DateTime.TryParse(value, out _))
                return "date";

            return "string";
        }

    }
}
