using Halda.Application.AuthorizationAttribute;
using Halda.Application.Email;
using Halda.Application.Handler;
using Halda.Core.DTO.Administration;
using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.LearningAdmin;
using Halda.Core.DTO.Offboarding;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTO.Payroll;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.DTO.Requisitions;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Budgeting;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Setting_Configuration;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.Utilities.Email;
using Halda.Utilities.FileUpload;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Newtonsoft.Json;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using JsonException = System.Text.Json.JsonException;
using JsonSerializer = System.Text.Json.JsonSerializer;


namespace Halda.Application.Controllers
{
    // [ChitraAuthorization]
    public class AdministrationController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IEmailService _emailService;
        private readonly IEmailComService _emailComService;
        private readonly AuditLogDbContext _auditContext;
        public AdministrationController(IUnitOfWork unitOfWork, IFileService fileService, IEmailService emailService, IEmailComService emailComService, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _emailService = emailService;
            _emailComService = emailComService;
            _auditContext = auditContext;
        }


        public async Task<IActionResult> GetTemplateAllowances(string templateName)
        {
            if (string.IsNullOrEmpty(templateName))
            {
                return Json(new { success = false, message = "Template name is missing" });
            }

            try
            {
                // Get CompanyId from current user
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing" });
                }

                // Get all allowances for the template
                var templateAllowances = await _unitOfWork.allowanceRepository.GetAsync(
                    selector: a => new
                    {
                        a.AllowanceId,
                        a.Allowance.Name,
                        a.IsFixed,
                        a.Amount,
                        a.Formula,
                        a.HasAllowance
                    },
                    predicate: a => a.CompanyId == companyId && a.TemplateName == templateName
                );

                return Json(new { success = true, allowances = templateAllowances });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> AssignAllowanceToEmployees(
    [FromForm] string templateName,
    [FromForm] string employeeIds,
    [FromForm] string allowanceData,
    IFormFile referenceFile,
    CancellationToken token = default)
        {
            try
            {
                // Parse the JSON strings to get the lists
                var employeeIdList = JsonConvert.DeserializeObject<List<string>>(employeeIds);
                var allowanceItems = JsonConvert.DeserializeObject<List<AllowanceItemData>>(allowanceData);

                if (string.IsNullOrEmpty(templateName) || employeeIdList == null || !employeeIdList.Any())
                {
                    return BadRequest(new { success = false, message = "Template name or employee IDs are missing" });
                }

                // Get CompanyId and CreatedByUserId from current user
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "CompanyId or UserId is missing" });
                }

                // Process the file upload if exists
                string referencePath = null;
                if (referenceFile != null)
                {
                    // Assuming fileService is injected in the constructor
                    referencePath = _fileService.FileUploadProcessing(referenceFile, "Media/Allowances");
                }

                // Step 1: Fetch template data - get all allowances for the template
                var templateAllowances = await _unitOfWork.allowanceRepository.GetAsync(
                    selector: a => a,
                    predicate: a => a.CompanyId == companyId && a.TemplateName == templateName
                );

                if (!templateAllowances.Any())
                {
                    return BadRequest(new { success = false, message = $"No allowances found for template: {templateName}" });
                }

                // Step 2: Create EmpAllowance records for each employee and each allowance in the template
                var newEmpAllowances = new List<EmpAllowance>();
                var updatedExistingAllowances = new List<EmpAllowance>();
                var currentUtcDateTime = DateTime.UtcNow;

                foreach (var employeeId in employeeIdList)
                {
                    // Check if employee exists
                    var employee = await _unitOfWork.employeeRepository.GetByIdAsync(employeeId, token);
                    if (employee == null || employee.CompanyId != companyId)
                    {
                        continue; // Skip this employee if they don't exist or don't belong to this company
                    }

                    // Get ALL existing allowances for this employee (including full details)
                    var allExistingEmployeeAllowances = await _unitOfWork.empAllowanceRepository.GetAsync(
                        selector: ea => ea,
                        predicate: ea => ea.CompanyId == companyId && ea.EmployeeId == employeeId
                    );

                    // Deactivate ALL previous active template allowances for this employee (regardless of type)
                    var activeExistingAllowances = allExistingEmployeeAllowances
                        .Where(ea => ea.IsTemplateActive)
                        .ToList();

                    // Deactivate all existing active allowances
                    foreach (var existingAllowance in activeExistingAllowances)
                    {
                        existingAllowance.IsTemplateActive = false;
                        existingAllowance.DeactivationDate = currentUtcDateTime;
                        existingAllowance.UpdateByUserId = userId;
                        existingAllowance.DateUpdated = currentUtcDateTime;

                        // Add to the list of allowances to update
                        updatedExistingAllowances.Add(existingAllowance);
                    }

                    // Now add the new allowances from the template
                    foreach (var templateAllowance in templateAllowances)
                    {
                        // Find the specific allowance data if available
                        var allowanceItem = allowanceItems?.FirstOrDefault(a => a.AllowanceId == templateAllowance.AllowanceId);

                        // Skip if allowance item is null (shouldn't happen but just in case)
                        if (allowanceItem == null) continue;

                        DateOnly? deactivateFrom = null;
                        DateOnly? deactivateTo = null;

                        // If allowance-specific deactivation dates are provided, use them
                        if (!string.IsNullOrEmpty(allowanceItem.DeactivateFrom))
                        {
                            deactivateFrom = DateOnly.Parse(allowanceItem.DeactivateFrom);
                        }

                        if (!string.IsNullOrEmpty(allowanceItem.DeactivateTo))
                        {
                            deactivateTo = DateOnly.Parse(allowanceItem.DeactivateTo);
                        }

                        // Create new allowance - use HasAllowance from user selection, not from template
                        var empAllowance = new EmpAllowance
                        {
                            Id = Guid.NewGuid().ToString(),
                            CompanyId = companyId,
                            CreatedByUserId = userId,
                            EmployeeId = employeeId,
                            AllowanceId = templateAllowance.AllowanceId,
                            TemplateName = templateName,
                            IsFixed = templateAllowance.IsFixed,
                            Amount = templateAllowance.Amount,
                            Formula = templateAllowance.Formula,
                            ColumnFormula = templateAllowance.ColumnFormula,
                            HasAllowance = allowanceItem.HasAllowance, // Use value from checkbox
                            IsTemplateActive = true,
                            ActivationDate = currentUtcDateTime,
                            DeactivateFrom = deactivateFrom,
                            DeactivateTo = deactivateTo,
                            DateAdded = currentUtcDateTime,
                            // Add reference file path
                            Reference = referencePath
                        };

                        newEmpAllowances.Add(empAllowance);
                    }
                }

                // Update existing allowances to mark them as deactivated
                if (updatedExistingAllowances.Any())
                {
                    foreach (var allowance in updatedExistingAllowances)
                    {
                        await _unitOfWork.empAllowanceRepository.EditAsync(allowance);
                    }
                }

                // Save all new employee allowances
                if (newEmpAllowances.Any())
                {
                    await _unitOfWork.empAllowanceRepository.AddRangeAsync(newEmpAllowances);
                    await _unitOfWork.SaveAsync(token);

                    return Ok(new
                    {
                        success = true,
                        message = $"Successfully assigned {newEmpAllowances.Count} allowances and deactivated {updatedExistingAllowances.Count} previous allowances"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No new allowances were assigned."
                    });
                }
            }
            catch (Exception ex)
            {
                // Log the exception details
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while assigning allowances",
                    error = ex.Message
                });
            }
        }

        private void SetCompanyAndUserId()
        {
            ViewBag.CompanyId = User.GetCompanyId();
            ViewBag.UserId = User.GetUserId();
        }

        public IActionResult Company()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult AllowanceVariable()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult CommonData()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Templates()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult ResourcesTemplate()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult CreateResourcesTemplate()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult EditResourcesTemplate()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Reports()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Menu()
        {
            return View();
        }

        public IActionResult GeneralSetting()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult ApprovalLevel()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult ApprovalLevel2nd()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult SubApprovalLevel()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult BusStop()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult ProcessLock()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Designation()
        {
            SetCompanyAndUserId();
            return View();
        }

        // [ChitraAuthorization("View")]
        public IActionResult Department()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Floor()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Fiscal()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult SalarySetup()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult LeaveSetup()
        {
            SetCompanyAndUserId();
            return View();
        }
        public IActionResult OvertimeSettings()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Section()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Line()
        {
            SetCompanyAndUserId();
            return View();
        }
        public IActionResult CompanyWeekdaysSetup()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Bankbranch()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Bank()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Unit()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Grade()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Stamp()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Document()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult SubSection()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Checklist()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult OffboardingChecklist()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Allowance()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult DocumentTemplate()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult CreateDocumentTemplate()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult EditDocumentTemplate()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult CreateAllowance()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult AllowanceDetails()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult Verification()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult PoliceStation()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult District()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult PostOffice()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult CreateChecklist()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult CreateOffboardingChecklist()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult EmpHrEmail()
        {
            SetCompanyAndUserId();
            return View();
        }

        //Attendance Bonus

        public IActionResult AttendanceBonus()
        {
            return View();
        }

        //turag
        public IActionResult ExpatDocumentTemplate()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult CreateExpatDocumentTemplate()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult EditExpatDocumentTemplate()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult BuyerOTSheet()
        {
            SetCompanyAndUserId();
            return View();
        }

        public IActionResult ApprovalExcelUpload()
        {
            SetCompanyAndUserId();
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetAllAttendanceStatuses(CancellationToken token)
        {
            try

            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }
                var attendancestatuses = await _unitOfWork.variableRepository.GetByConditionAsync(
                    a => a.Type == "Attendance Status" && a.CompanyId == companyId, token);

                var result = attendancestatuses.Select((a, index) => new
                {
                    Value = a.Value,
                    Sl = a.Order,
                    col = $"attn{a.Order}"
                }).ToList();

                result.Add(new
                {
                    Value = "Working Days",
                    Sl = 0,
                    col = "Working Days"
                });
                result.Add(new
                {
                    Value = "dday",
                    Sl = 111,
                    col = "Dday"
                });

                return Ok(result);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAttendanceBonus(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                var bonusSettings = await _unitOfWork.attendanceBonusRepository.GetByConditionAsync(
                    b => b.CompanyId == companyId && !b.IsDelete,
                    token);

                if (bonusSettings == null)
                {
                    return NotFound(new { error = true, message = "Attendance bonus settings not found" });
                }

                // Transform to tabulator format with camelCase property names
                var result = bonusSettings.Select((b, index) => new
                {
                    id = b.Id,
                    serial = b.Serial ?? (index + 1),
                    condition1 = b.Condition1,
                    condition2 = b.Condition2,
                    condition3 = b.Condition3,
                    condition4 = b.Condition4,
                    condition5 = b.Condition5,
                    conditionColumn = b.ConditionColumn,
                    bonusAmount = b.BonusAmount,
                    dateAdded = b.DateAdded
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAttendanceBonus([FromBody] AttendanceBonusSetting model, CancellationToken token)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "Invalid data provided" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                // Set model properties
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;
                model.DateAdded = DateTime.UtcNow;

                // Get the next serial number
                var existingSettings = await _unitOfWork.attendanceBonusRepository.GetByConditionAsync(
                    b => b.CompanyId == companyId && !b.IsDelete,
                    token);

                model.Serial = existingSettings.Any() ? existingSettings.Max(b => b.Serial ?? 0) + 1 : 1;

                model.Id = Guid.NewGuid().ToString();
                await _unitOfWork.attendanceBonusRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Attendance bonus setting created successfully", data = model });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An unexpected error occurred" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAttendanceBonus([FromBody] AttendanceBonusSetting model, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(model.Id))
                {
                    return BadRequest(new { success = false, message = "Id is required for updating" });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                // Get the existing setting
                var existingSetting = await _unitOfWork.attendanceBonusRepository.GetByIdAsync(model.Id, token);
                if (existingSetting == null || existingSetting.IsDelete || existingSetting.CompanyId != companyId)
                {
                    return NotFound(new { success = false, message = "Attendance bonus setting not found" });
                }

                // Update properties
                existingSetting.Condition1 = model.Condition1;
                existingSetting.Condition2 = model.Condition2;
                existingSetting.Condition3 = model.Condition3;
                existingSetting.Condition4 = model.Condition4;
                existingSetting.Condition5 = model.Condition5;
                existingSetting.ConditionColumn = model.ConditionColumn;
                existingSetting.BonusAmount = model.BonusAmount;
                existingSetting.UpdateByUserId = User.GetUserId();
                existingSetting.DateUpdated = DateTime.UtcNow;

                // Update the setting
                _unitOfWork.attendanceBonusRepository.EditAsync(existingSetting);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Attendance bonus setting updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An unexpected error occurred" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAttendanceBonus([FromBody] AttendanceBonusDeleteDTO model, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(model.Id))
                {
                    return BadRequest(new { success = false, message = "Id is required" });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                // Get the existing setting
                var existingSetting = await _unitOfWork.attendanceBonusRepository.GetByIdAsync(model.Id, token);
                if (existingSetting == null || existingSetting.IsDelete || existingSetting.CompanyId != companyId)
                {
                    return NotFound(new { success = false, message = "Attendance bonus setting not found" });
                }

                // Check if there are any employee associations with this bonus setting
                var employeeBonusAssociations = await _unitOfWork.employeeAttendanceBonusRepository.GetByConditionAsync(
                    a => a.AttendanceBonusId == model.Id && !a.IsDelete,
                    token
                );

                // If there are employee associations, soft delete them first
                if (employeeBonusAssociations.Any())
                {
                    foreach (var association in employeeBonusAssociations)
                    {
                        association.IsDelete = true;
                        association.UpdateByUserId = User.GetUserId();
                        association.DateUpdated = DateTime.UtcNow;
                        _unitOfWork.employeeAttendanceBonusRepository.EditAsync(association);
                    }
                }

                // Soft delete the attendance bonus setting
                existingSetting.IsDelete = true;
                existingSetting.UpdateByUserId = User.GetUserId();
                existingSetting.DateUpdated = DateTime.UtcNow;

                _unitOfWork.attendanceBonusRepository.EditAsync(existingSetting);
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    message = "Attendance bonus setting deleted successfully",
                    associationsRemoved = employeeBonusAssociations.Count()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An unexpected error occurred", error = ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetByIdAttendanceBonus(string id, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(new { error = true, message = "Id is required" });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                var bonusSetting = await _unitOfWork.attendanceBonusRepository.GetByIdAsync(id, token);
                if (bonusSetting == null || bonusSetting.IsDelete || bonusSetting.CompanyId != companyId)
                {
                    return NotFound(new { error = true, message = "Attendance bonus setting not found" });
                }

                return Ok(new { error = false, data = bonusSetting });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> AssignMultipleAttendanceBonusToEmployees(
       [FromForm] string bonusIds,
       [FromForm] string employeeIds,
       [FromForm] string effectiveDate,
       IFormFile referenceFile,
       CancellationToken token)
        {
            try
            {
                // Parse the JSON strings to get the lists
                var bonusIdList = JsonConvert.DeserializeObject<List<string>>(bonusIds);
                var employeeIdList = JsonConvert.DeserializeObject<List<string>>(employeeIds);
                var effectiveDateTime = DateOnly.Parse(effectiveDate);

                if (bonusIdList == null ||
                    !bonusIdList.Any() ||
                    employeeIdList == null ||
                    !employeeIdList.Any())
                {
                    return BadRequest(new { success = false, message = "Invalid request. Missing required data." });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                // Process the file upload if exists
                string referencePath = null;
                if (referenceFile != null)
                {
                    // Assuming fileService is injected in the constructor
                    referencePath = _fileService.FileUploadProcessing(referenceFile, "Media/AttendanceBonus");
                }

                // Verify all bonus entries exist and belong to the company
                var validBonusIds = new List<string>();
                foreach (var bonusId in bonusIdList)
                {
                    var bonus = await _unitOfWork.attendanceBonusRepository.GetByIdAsync(bonusId, token);
                    if (bonus != null && bonus.CompanyId == companyId)
                    {
                        validBonusIds.Add(bonusId);
                    }
                }

                if (!validBonusIds.Any())
                {
                    return BadRequest(new { success = false, message = "None of the selected attendance bonuses are valid." });
                }

                // Process each employee assignment
                int successCount = 0;
                var currentUserId = User.GetUserId();

                foreach (var employeeId in employeeIdList)
                {
                    // Check if employee exists and belongs to the company
                    var employee = await _unitOfWork.employeeRepository.GetByIdAsync(employeeId, token);
                    if (employee == null || employee.CompanyId != companyId)
                    {
                        continue; // Skip invalid employees
                    }

                    // Check if there's already an active assignment for this employee
                    var existingAssignment = await _unitOfWork.employeeAttendanceBonusRepository.GetByConditionAsync(
                        a => a.EmployeeId == employeeId && !a.IsDelete, token);

                    if (existingAssignment.Any())
                    {
                        // Mark existing assignments as deleted
                        foreach (var assignment in existingAssignment)
                        {
                            assignment.IsDelete = true;
                            assignment.UpdateByUserId = currentUserId;
                            assignment.DateUpdated = DateTime.UtcNow;
                            _unitOfWork.employeeAttendanceBonusRepository.EditAsync(assignment);
                        }
                    }

                    // Create new assignments for each valid bonus
                    foreach (var bonusId in validBonusIds)
                    {
                        var newAssignment = new EmpAttendanceBonus
                        {
                            EmployeeId = employeeId,
                            AttendanceBonusId = bonusId,
                            EffectiveDate = effectiveDateTime,
                            Reference = referencePath, // Add the reference path to the assignment
                            CompanyId = companyId,
                            CreatedByUserId = currentUserId,
                            DateAdded = DateTime.UtcNow
                        };

                        await _unitOfWork.employeeAttendanceBonusRepository.AddAsync(newAssignment);
                    }

                    successCount++;
                }

                await _unitOfWork.SaveAsync(token);

                int totalAssignments = successCount * validBonusIds.Count;
                return Ok(new
                {
                    success = true,
                    message = $"Successfully assigned {validBonusIds.Count} attendance bonus(es) to {successCount} employee(s) for a total of {totalAssignments} assignments."
                });
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetEmployeeAttendanceBonuses(
    CancellationToken token,
    string filterData = null,
    string searchquery = null,
    int page = 1,
    int size = 10)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Get base query
                var query = _unitOfWork.employeeAttendanceBonusRepository
                                .GetEmployeeBonusesWithDetailsQuery(companyId)
                                .AsQueryable();

                // Apply filtering
                if (!string.IsNullOrEmpty(filterData))
                {
                    var filters = JsonConvert.DeserializeObject<Dictionary<string, FilterDTO.FilterField>>(filterData);

                    foreach (var filter in filters)
                    {
                        var key = filter.Key;
                        var values = filter.Value.Values?.Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

                        if (values != null && values.Count > 0)
                        {
                            switch (key)
                            {
                                case "employeeName":
                                    query = query.Where(eb =>
                                        values.Any(val =>
                                            (eb.Employee.FirstName + " " + eb.Employee.LastName).ToLower().Equals(val.ToLower())));
                                    break;

                                case "departmentName":
                                    query = query.Where(eb =>
                                        values.Any(val =>
                                            eb.Employee.Department.DeptName.ToLower().Equals(val.ToLower())));
                                    break;

                                case "designationName":
                                    query = query.Where(eb =>
                                        values.Any(val =>
                                            eb.Employee.Designation.DesigName.ToLower().Equals(val.ToLower())));
                                    break;

                                case "bonusAmount":
                                    var parsedValues = values.Select(v => double.TryParse(v, out var amt) ? (double?)amt : null)
                                                             .Where(v => v.HasValue)
                                                             .Select(v => v.Value)
                                                             .ToList();
                                    if (parsedValues.Any())
                                    {
                                        query = query.Where(eb =>
                                            parsedValues.Contains(eb.AttendanceBonus.BonusAmount));
                                    }
                                    break;
                            }
                        }
                    }

                }

                // Apply search term
                if (!string.IsNullOrWhiteSpace(searchquery))
                {
                    var keyword = searchquery.ToLower();
                    query = query.Where(eb =>
                        (eb.Employee.FirstName + " " + eb.Employee.LastName).ToLower().Contains(keyword) ||
                        eb.Employee.Department.DeptName.ToLower().Contains(keyword) ||
                        eb.Employee.Designation.DesigName.ToLower().Contains(keyword));
                }

                // Total count before pagination
                var totalCount = await query.CountAsync(token);

                // Apply pagination
                var pagedData = await query
                    .OrderByDescending(eb => eb.DateAdded)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToListAsync(token);

                // Transform result
                var result = pagedData.Select(eb => new
                {
                    id = eb.Id,
                    employeeId = eb.EmployeeId,
                    employeeName = eb.Employee?.FirstName + " " + eb.Employee?.LastName,
                    departmentName = eb.Employee?.Department?.DeptName,
                    designationName = eb.Employee?.Designation?.DesigName,
                    attendanceBonusId = eb.AttendanceBonusId,
                    bonusAmount = eb.AttendanceBonus?.BonusAmount,
                    bonusCondition1 = eb.AttendanceBonus?.Condition1,
                    bonusCondition2 = eb.AttendanceBonus?.Condition2,
                    bonusCondition3 = eb.AttendanceBonus?.Condition3,
                    bonusCondition4 = eb.AttendanceBonus?.Condition4,
                    bonusCondition5 = eb.AttendanceBonus?.Condition5,
                    effectiveDate = eb.EffectiveDate,
                    reference = eb.Reference,
                    dateAdded = eb.DateAdded
                });

                return Ok(new
                {
                    data = result,
                    last_page = (int)Math.Ceiling(totalCount / (decimal)size),
                    total_count = totalCount
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployeeAttendanceBonus(
            [FromForm] string id,
            [FromForm] string employeeId,
            [FromForm] string attendanceBonusId,
            [FromForm] string effectiveDate,
            IFormFile referenceFile,
            CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(id) ||
                    string.IsNullOrEmpty(employeeId) ||
                    string.IsNullOrEmpty(attendanceBonusId) ||
                    string.IsNullOrEmpty(effectiveDate))
                {
                    return BadRequest(new { success = false, message = "Required fields are missing" });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                // Get the existing assignment
                var existingAssignment = await _unitOfWork.employeeAttendanceBonusRepository.GetByIdAsync(id, token);
                if (existingAssignment == null || existingAssignment.IsDelete || existingAssignment.CompanyId != companyId)
                {
                    return NotFound(new { success = false, message = "Employee bonus assignment not found" });
                }

                // Verify employee exists and belongs to company
                var employee = await _unitOfWork.employeeRepository.GetByIdAsync(employeeId, token);
                if (employee == null || employee.CompanyId != companyId)
                {
                    return BadRequest(new { success = false, message = "Invalid employee" });
                }

                // Verify attendance bonus exists and belongs to company
                var bonus = await _unitOfWork.attendanceBonusRepository.GetByIdAsync(attendanceBonusId, token);
                if (bonus == null || bonus.CompanyId != companyId)
                {
                    return BadRequest(new { success = false, message = "Invalid attendance bonus" });
                }

                // Process reference file if provided
                string referencePath = existingAssignment.Reference;
                if (referenceFile != null)
                {
                    // Upload new file
                    referencePath = _fileService.FileUploadProcessing(referenceFile, "Media/AttendanceBonus");
                }

                // Update the assignment
                existingAssignment.EmployeeId = employeeId;
                existingAssignment.AttendanceBonusId = attendanceBonusId;
                existingAssignment.EffectiveDate = DateOnly.Parse(effectiveDate);
                existingAssignment.Reference = referencePath;
                existingAssignment.UpdateByUserId = User.GetUserId();
                existingAssignment.DateUpdated = DateTime.UtcNow;

                _unitOfWork.employeeAttendanceBonusRepository.EditAsync(existingAssignment);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Employee bonus assignment updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An unexpected error occurred" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployeeAttendanceBonus([FromBody] AttendanceBonusDeleteDTO model, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(model.Id))
                {
                    return BadRequest(new { success = false, message = "Id is required" });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                // Get the existing assignment
                var existingAssignment = await _unitOfWork.employeeAttendanceBonusRepository.GetByIdAsync(model.Id, token);
                if (existingAssignment == null || existingAssignment.IsDelete || existingAssignment.CompanyId != companyId)
                {
                    return NotFound(new { success = false, message = "Employee bonus assignment not found" });
                }

                // Soft delete the assignment
                existingAssignment.IsDelete = true;
                existingAssignment.UpdateByUserId = User.GetUserId();
                existingAssignment.DateUpdated = DateTime.UtcNow;

                _unitOfWork.employeeAttendanceBonusRepository.EditAsync(existingAssignment);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Employee bonus assignment deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An unexpected error occurred", error = ex.Message });
            }
        }


        //Absent Deduction

        public IActionResult AbsentDeduction()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetAllAbsentDeductions(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Corrected the method call to match the repository signature.
                var deductions = await _unitOfWork.absentDeductionRepository.GetAsync(
                    filter: c => c.CompanyId == companyId && c.IsDelete == false,
                    token: token
                );

                return Ok(deductions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveAbsentDeduction([FromBody] AbsentDeduction model, CancellationToken token)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { success = false, message = "Absent deduction data is required" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "Invalid data", errors = ModelState });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "Company ID or User ID is missing" });
                }

                // Check if a record with the same employee status already exists
                var existingWithSameStatus = await _unitOfWork.absentDeductionRepository.GetAsync(
                    filter: c => c.CompanyId == companyId &&
                                 c.IsDelete == false &&
                                 c.EmpStatus == model.EmpStatus &&
                                 (string.IsNullOrEmpty(model.Id) || c.Id != model.Id), // Exclude the current record if editing
                    token: token
                );

                // If there's an existing record with the same status (and it's not the one being edited), return an error
                if (existingWithSameStatus.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = $"A deduction setting for employee status '{model.EmpStatus}' already exists."
                    });
                }

                // Set required properties
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (string.IsNullOrEmpty(model.Id))
                {
                    // This is a new record
                    model.Id = Guid.NewGuid().ToString();
                    model.DateAdded = DateTime.UtcNow;
                    await _unitOfWork.absentDeductionRepository.AddAsync(model);
                }
                else
                {
                    // This is an existing record
                    var existingRecord = await _unitOfWork.absentDeductionRepository.GetByIdAsync(model.Id, token);
                    if (existingRecord == null)
                    {
                        return NotFound(new { success = false, message = $"No absent deduction record found with ID: {model.Id}" });
                    }

                    // Update the properties of the existing entity
                    existingRecord.EmpStatus = model.EmpStatus;
                    existingRecord.DeductionBasedon = model.DeductionBasedon;
                    existingRecord.DeductionBasedonColumn = model.DeductionBasedonColumn;
                    existingRecord.DateUpdated = DateTime.UtcNow;
                    existingRecord.CompanyId = companyId;
                    existingRecord.CreatedByUserId = userId;

                    // Update the entity
                    await _unitOfWork.absentDeductionRepository.EditAsync(existingRecord);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Absent deduction setting saved successfully", data = model });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while saving the absent deduction", error = ex.Message });
            }
        }



        [HttpPost]
        public async Task<IActionResult> DeleteAbsentDeduction(string id, CancellationToken token)
        {
            try
            {
                // Fetch the record to delete
                var dataToDelete = await _unitOfWork.absentDeductionRepository.GetByIdAsync(id, token);

                if (dataToDelete == null)
                {
                    return NotFound(new { success = false, message = "Absent deduction record not found." });
                }

                // Perform soft delete
                dataToDelete.IsDelete = true;
                dataToDelete.DateUpdated = DateTime.UtcNow;

                await _unitOfWork.absentDeductionRepository.EditAsync(dataToDelete);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Absent deduction record deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while deleting the record.", error = ex.Message });
            }
        }

        //Late Deduction

        [HttpGet]
        public async Task<IActionResult> GetAllLateDeduction(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                var deductions = await _unitOfWork.lateDeductionRepository.GetAsync(
                    filter: c => c.CompanyId == companyId && c.IsDelete == false,
                    token: token
                );

                // Check if deductions is null or empty
                if (deductions == null || !deductions.Any())
                {
                    // Return 404 with clear message
                    return NotFound(new { error = true, message = "No late deduction setting found" });
                }

                // Return the first record since we expect only one
                return Ok(deductions.First());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred", details = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveLateDeduction([FromBody] LateDeduction model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid late deduction data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                model.CompanyId = companyId;
                model.CreatedByUserId = userId;


                if (!string.IsNullOrEmpty(model.Id))
                {
                    model.DateUpdated = DateTime.UtcNow;
                    await _unitOfWork.lateDeductionRepository.EditAsync(model);
                }
                else
                {
                    // Before creating a new record, check if one already exists for this company
                    var existingDeduction = await _unitOfWork.lateDeductionRepository.GetAsync(
                        filter: c => c.CompanyId == companyId && c.IsDelete == false,
                        token: token
                    );

                    if (existingDeduction != null && existingDeduction.Any())
                    {
                        // Use the existing ID instead of creating a new one
                        var existing = existingDeduction.First();
                        model.Id = existing.Id;
                        model.DateUpdated = DateTime.UtcNow;
                        await _unitOfWork.lateDeductionRepository.EditAsync(model);
                    }
                    else
                    {
                        // Create new record
                        model.Id = Guid.NewGuid().ToString();
                        model.DateAdded = DateTime.UtcNow;
                        await _unitOfWork.lateDeductionRepository.AddAsync(model);
                    }
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Late deduction settings saved successfully", data = model });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred", details = ex.Message });
            }
        }

        //BuyerOTSettings
        [HttpGet]
        public async Task<IActionResult> GetBuyerOTSetting(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Get the single BuyerOTSetting record for the company
                var setting = await _unitOfWork.buyerOTSettingRepository.GetAsync(
                    filter: c => c.CompanyId == companyId && c.IsDelete == false,
                    token: token
                );

                // Return the first record or null if none exists
                var result = setting.FirstOrDefault();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveBuyerOTSetting([FromBody] BuyerOTSetting model, CancellationToken token)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { success = false, message = "Buyer OT setting data is required" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "Invalid data", errors = ModelState });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "Company ID or User ID is missing" });
                }

                // Set required properties
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (string.IsNullOrEmpty(model.Id))
                {
                    // Check if a setting already exists for this company
                    var existingSetting = await _unitOfWork.buyerOTSettingRepository.GetAsync(
                        filter: c => c.CompanyId == companyId && c.IsDelete == false,
                        token: token
                    );

                    if (existingSetting.Any())
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "A Buyer OT setting already exists for this company. Please edit the existing setting."
                        });
                    }

                    // This is a new record
                    model.Id = Guid.NewGuid().ToString();
                    model.DateAdded = DateTime.UtcNow;
                    await _unitOfWork.buyerOTSettingRepository.AddAsync(model);
                }
                else
                {
                    // This is an existing record
                    var existingRecord = await _unitOfWork.buyerOTSettingRepository.GetByIdAsync(model.Id, token);
                    if (existingRecord == null)
                    {
                        return NotFound(new { success = false, message = $"No Buyer OT setting record found with ID: {model.Id}" });
                    }

                    // Update the properties of the existing entity
                    existingRecord.ExcludedNames = model.ExcludedNames;
                    existingRecord.ExcludedColumns = model.ExcludedColumns;
                    existingRecord.OTHours = model.OTHours;
                    existingRecord.DateUpdated = DateTime.UtcNow;
                    existingRecord.CompanyId = companyId;
                    existingRecord.CreatedByUserId = userId;

                    // Update the entity
                    await _unitOfWork.buyerOTSettingRepository.EditAsync(existingRecord);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Buyer OT setting saved successfully", data = model });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while saving the Buyer OT setting", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBuyerOTSetting(string id, CancellationToken token)
        {
            try
            {
                // Fetch the record to delete
                var dataToDelete = await _unitOfWork.buyerOTSettingRepository.GetByIdAsync(id, token);

                if (dataToDelete == null)
                {
                    return NotFound(new { success = false, message = "Buyer OT setting record not found." });
                }

                // Perform soft delete
                dataToDelete.IsDelete = true;
                dataToDelete.DateUpdated = DateTime.UtcNow;

                await _unitOfWork.buyerOTSettingRepository.EditAsync(dataToDelete);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Buyer OT setting record deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while deleting the record.", error = ex.Message });
            }
        }

        // HR Email

        [HttpGet]
        public async Task<IActionResult> GetEmployeeHrEmails(
        CancellationToken token,
        string filterData = null,
        string searchquery = null,
        int page = 1,
        int size = 10)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Get HR emails with employee includes - including HR employee details
                Func<IQueryable<EmpHrEmail>, IIncludableQueryable<EmpHrEmail, object>> include = query =>
                    query.Include(he => he.Employee)
                            .ThenInclude(e => e.Department)
                         .Include(he => he.Employee)
                            .ThenInclude(e => e.Designation)
                         .Include(he => he.HR)
                            .ThenInclude(hr => hr.Department)
                         .Include(he => he.HR)
                            .ThenInclude(hr => hr.Designation);

                // Get HR emails for the company with employee details
                var hrEmailsWithEmployees = await _unitOfWork.empHrMailRepository.GetAsync(
                    token,
                    he => he.CompanyId == companyId && !he.IsDelete &&
                          he.Employee != null && !he.Employee.IsDelete && he.Employee.IsActive == true,
                    include);

                // Group by employee and collect HR information
                var groupedData = hrEmailsWithEmployees
                    .GroupBy(he => new
                    {
                        EmployeeId = he.EmployeeId,
                        FirstName = he.Employee?.FirstName ?? "",
                        LastName = he.Employee?.LastName ?? "",
                        DepartmentName = he.Employee?.Department?.DeptName ?? "N/A",
                        DesignationName = he.Employee?.Designation?.DesigName ?? "N/A",
                        PhotoPath = he.Employee?.PhotoPath
                    })
                    .Select(g => new
                    {
                        EmployeeId = g.Key.EmployeeId,
                        FirstName = g.Key.FirstName,
                        LastName = g.Key.LastName,
                        EmployeeName = $"{g.Key.FirstName} {g.Key.LastName}".Trim(),
                        DepartmentName = g.Key.DepartmentName,
                        DesignationName = g.Key.DesignationName,
                        PhotoPath = g.Key.PhotoPath,
                        HREmployees = g.Where(he => he.HR != null).Select(he => new
                        {
                            HRId = he.HRId,
                            HRName = $"{he.HR.FirstName} {he.HR.LastName}".Trim(),
                            HREmployeeCode = he.HR.EmployeeCode,
                            HRDepartment = he.HR.Department?.DeptName ?? "N/A",
                            HRDesignation = he.HR.Designation?.DesigName ?? "N/A"
                        }).ToList(),
                        DateAdded = g.Max(he => he.DateAdded ?? DateTime.MinValue)
                    })
                    .AsQueryable();

                // Apply filtering
                if (!string.IsNullOrEmpty(filterData))
                {
                    var filters = JsonConvert.DeserializeObject<Dictionary<string, FilterDTO.FilterField>>(filterData);

                    foreach (var filter in filters)
                    {
                        var key = filter.Key;
                        var values = filter.Value.Values?.Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

                        if (values != null && values.Count > 0)
                        {
                            switch (key)
                            {
                                case "employeeName":
                                    groupedData = groupedData.Where(e =>
                                        values.Any(val => e.EmployeeName.ToLower().Contains(val.ToLower())));
                                    break;

                                case "departmentName":
                                    groupedData = groupedData.Where(e =>
                                        values.Any(val => e.DepartmentName.ToLower().Contains(val.ToLower())));
                                    break;

                                case "designationName":
                                    groupedData = groupedData.Where(e =>
                                        values.Any(val => e.DesignationName.ToLower().Contains(val.ToLower())));
                                    break;

                                case "hrEmployees":
                                    groupedData = groupedData.Where(e =>
                                        e.HREmployees.Any(hr => values.Any(val => hr.HRName.ToLower().Contains(val.ToLower()))));
                                    break;
                            }
                        }
                    }
                }

                // Apply search term
                if (!string.IsNullOrWhiteSpace(searchquery))
                {
                    var keyword = searchquery.ToLower();
                    groupedData = groupedData.Where(e =>
                        e.EmployeeName.ToLower().Contains(keyword) ||
                        e.DepartmentName.ToLower().Contains(keyword) ||
                        e.DesignationName.ToLower().Contains(keyword) ||
                        e.HREmployees.Any(hr => hr.HRName.ToLower().Contains(keyword)));
                }

                // Get total count
                var totalCount = groupedData.Count();

                // Apply pagination
                var pagedData = groupedData
                    .OrderByDescending(e => e.DateAdded)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToList();

                // Transform result
                var result = pagedData.Select(e => new
                {
                    employeeId = e.EmployeeId,
                    employeeName = e.EmployeeName,
                    departmentName = e.DepartmentName,
                    designationName = e.DesignationName,
                    photoPath = e.PhotoPath,
                    hrEmployees = e.HREmployees,
                    dateAdded = e.DateAdded
                });

                return Ok(new
                {
                    data = result,
                    last_page = (int)Math.Ceiling(totalCount / (decimal)size),
                    total_count = totalCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while fetching data" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AssignHrEmployeesToEmployees(
            [FromForm] string hrEmployeeIds,
            [FromForm] string employeeIds,
            CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(hrEmployeeIds) || string.IsNullOrEmpty(employeeIds))
                {
                    return BadRequest(new { success = false, message = "HR employees and employee selection are required" });
                }

                var hrEmployeeIdList = JsonConvert.DeserializeObject<List<string>>(hrEmployeeIds);
                var employeeIdList = JsonConvert.DeserializeObject<List<string>>(employeeIds);

                if (hrEmployeeIdList == null || !hrEmployeeIdList.Any() ||
                    employeeIdList == null || !employeeIdList.Any())
                {
                    return BadRequest(new { success = false, message = "Invalid HR employee or employee selection" });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                var currentUserId = User.GetUserId();
                int successCount = 0;

                foreach (var employeeId in employeeIdList)
                {
                    // Verify employee exists and belongs to the company
                    var employee = await _unitOfWork.employeeRepository.GetByIdAsync(employeeId, token);
                    if (employee == null || employee.CompanyId != companyId)
                    {
                        continue;
                    }

                    // Remove existing HR assignments for this employee
                    var existingHrAssignments = await _unitOfWork.empHrMailRepository.GetByConditionAsync(
                        e => e.EmployeeId == employeeId && !e.IsDelete, token);

                    foreach (var existing in existingHrAssignments)
                    {
                        await _unitOfWork.empHrMailRepository.SoftDeleteAsync(existing);
                    }

                    // Create new HR assignments
                    foreach (var hrEmployeeId in hrEmployeeIdList)
                    {
                        // Verify HR employee exists and belongs to the company
                        var hrEmployee = await _unitOfWork.employeeRepository.GetByIdAsync(hrEmployeeId, token);
                        if (hrEmployee == null || hrEmployee.CompanyId != companyId)
                        {
                            continue;
                        }

                        var newHrAssignment = new EmpHrEmail
                        {
                            EmployeeId = employeeId,
                            HRId = hrEmployeeId,
                            CompanyId = companyId,
                            CreatedByUserId = currentUserId,
                            DateAdded = DateTime.UtcNow
                        };
                        await _unitOfWork.empHrMailRepository.AddAsync(newHrAssignment);
                    }

                    successCount++;
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    message = $"HR employees successfully assigned to {successCount} employee(s)."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployeeHrAssignment(
            [FromForm] string employeeId,
            [FromForm] string hrEmployeeIds,
            CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(hrEmployeeIds))
                {
                    return BadRequest(new { success = false, message = "Employee and HR employees are required" });
                }

                var hrEmployeeIdList = JsonConvert.DeserializeObject<List<string>>(hrEmployeeIds);
                if (hrEmployeeIdList == null || !hrEmployeeIdList.Any())
                {
                    return BadRequest(new { success = false, message = "Invalid HR employee selection" });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                // Verify employee exists and belongs to company
                var employee = await _unitOfWork.employeeRepository.GetByIdAsync(employeeId, token);
                if (employee == null || employee.CompanyId != companyId)
                {
                    return BadRequest(new { success = false, message = "Invalid employee" });
                }

                var currentUserId = User.GetUserId();

                // Remove existing HR assignments for this employee
                var existingHrAssignments = await _unitOfWork.empHrMailRepository.GetByConditionAsync(
                    e => e.EmployeeId == employeeId && !e.IsDelete, token);

                foreach (var existing in existingHrAssignments)
                {
                    await _unitOfWork.empHrMailRepository.SoftDeleteAsync(existing);
                }

                // Create new HR assignments
                foreach (var hrEmployeeId in hrEmployeeIdList)
                {
                    // Verify HR employee exists and belongs to the company
                    var hrEmployee = await _unitOfWork.employeeRepository.GetByIdAsync(hrEmployeeId, token);
                    if (hrEmployee == null || hrEmployee.CompanyId != companyId)
                    {
                        continue;
                    }

                    var newHrAssignment = new EmpHrEmail
                    {
                        EmployeeId = employeeId,
                        HRId = hrEmployeeId,
                        CompanyId = companyId,
                        CreatedByUserId = currentUserId,
                        DateAdded = DateTime.UtcNow
                    };
                    await _unitOfWork.empHrMailRepository.AddAsync(newHrAssignment);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "HR assignment updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An unexpected error occurred" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployeeHrAssignment([FromBody] EmployeeHrEmailDeleteDTO model, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(model.EmployeeId))
                {
                    return BadRequest(new { success = false, message = "Employee ID is required" });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                // Get existing HR assignments
                var existingHrAssignments = await _unitOfWork.empHrMailRepository.GetByConditionAsync(
                    e => e.EmployeeId == model.EmployeeId && !e.IsDelete, token);

                if (!existingHrAssignments.Any())
                {
                    return NotFound(new { success = false, message = "HR assignment record not found" });
                }

                // Verify belongs to company
                if (existingHrAssignments.Any(hr => hr.CompanyId != companyId))
                {
                    return BadRequest(new { success = false, message = "Access denied" });
                }

                // Soft delete all HR assignments for this employee
                foreach (var hrAssignment in existingHrAssignments)
                {
                    await _unitOfWork.empHrMailRepository.SoftDeleteAsync(hrAssignment);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "HR assignments deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An unexpected error occurred" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeHrAssignments(string employeeId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(employeeId))
                {
                    return BadRequest(new { success = false, message = "Employee ID is required" });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "CompanyId is missing" });
                }

                // Get HR assignments with HR employee details
                Func<IQueryable<EmpHrEmail>, IIncludableQueryable<EmpHrEmail, object>> include = query =>
                    query.Include(he => he.HR)
                            .ThenInclude(hr => hr.Department)
                         .Include(he => he.HR)
                            .ThenInclude(hr => hr.Designation);

                var hrAssignments = await _unitOfWork.empHrMailRepository.GetAsync(
                    token,
                    he => he.EmployeeId == employeeId && !he.IsDelete && he.CompanyId == companyId,
                    include);

                var result = hrAssignments.Select(he => new
                {
                    hrId = he.HRId,
                    hrName = $"{he.HR?.FirstName} {he.HR?.LastName}".Trim(),
                    hrEmployeeCode = he.HR?.EmployeeCode,
                    hrDepartment = he.HR?.Department?.DeptName ?? "N/A",
                    hrDesignation = he.HR?.Designation?.DesigName ?? "N/A"
                }).ToList();

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while fetching data" });
            }
        }


        ///

        public async Task<IActionResult> DepartmentCheckList(string designationId, string companyId)
        {
            ViewBag.UserId = User.GetUserId();

            if (string.IsNullOrEmpty(designationId) || string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Invalid department or company ID." });
            }

            var departmentChecklist = await _unitOfWork.empChecklistAdminRepository
                .GetDesignationCheckListAsync(designationId, companyId, CancellationToken.None);

            if (departmentChecklist == null)
            {
                return Json(new { success = false, message = "No checklist found for the specified Department." });
            }

            return View(departmentChecklist);
        }


        [HttpPost]
        public async Task<IActionResult> SaveGrade([FromBody] Grade model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Grade data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Check for duplicate grade name within the same company
                var existingGrade = await _unitOfWork.gradeRepostiory.SingleOrDefaultAsync(
                    g => g,
                    token,
                    predicate: g =>
                        g.CompanyId == companyId &&
                        g.GradeName.ToLower() == model.GradeName.ToLower() &&
                        g.Id != model.Id // Exclude the current grade when updating
                );

                if (existingGrade != null)
                {
                    return BadRequest(new { error = true, message = "A grade with this name already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.gradeRepostiory.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.gradeRepostiory.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetGradeList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var gradeList = await _unitOfWork.gradeRepostiory.GetGradeListAsync(searchquery, companyId, token, page, (int)size);

                if (gradeList == null || !gradeList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.gradeRepostiory.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = gradeList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteGrade(string gradeid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.gradeRepostiory.SoftDeleteAsync(gradeid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchGrade(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var grades = await _unitOfWork.gradeRepostiory.GetAllGrade(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(grades);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveUnit([FromBody] Unit model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Unit data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Check for duplicate unit name within the same company
                var existingUnit = await _unitOfWork.unitRepository.SingleOrDefaultAsync(
                    u => u,
                    token,
                    predicate: u =>
                        u.CompanyId == companyId &&
                        u.UnitName.ToLower() == model.UnitName.ToLower() &&
                        u.Id != model.Id // Exclude the current unit when updating
                );

                if (existingUnit != null)
                {
                    return BadRequest(new { error = true, message = "A unit with this name already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.unitRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.unitRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUnitSLNo(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var Sl = await _unitOfWork.unitRepository.GetSLNo(companyId, token);

                return Ok(Sl);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SavePlusUnit([FromBody] Unit model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Unit data" });
            }

            try
            {
                var CompanyId = User.GetCompanyId(); ;
                var UserId = User.GetUserId();

                var existingDesignation = await _unitOfWork.unitRepository.SingleOrDefaultAsync(
                   d => d,
                   token,
                   predicate: d =>
                       // Ensure it's within the same department
                       d.UnitName.ToLower() == model.UnitName.ToLower() &&
                       d.CompanyId == CompanyId
               );

                if (existingDesignation != null)
                {
                    return BadRequest(new { error = true, message = "This Unit name is already in use within the Company." });
                }

                model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                await _unitOfWork.unitRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, model.Id, model.UnitName, message = "Saved successfully" });
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SavePlusFloor([FromBody] Floor model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Floor data" });
            }

            try
            {
                var CompanyId = User.GetCompanyId(); ;
                var UserId = User.GetUserId();

                var existingDesignation = await _unitOfWork.floorRepository.SingleOrDefaultAsync(
                   d => d,
                   token,
                   predicate: d =>
                       // Ensure it's within the same department
                       d.FloorName.ToLower() == model.FloorName.ToLower() &&
                       d.CompanyId == CompanyId
               );

                if (existingDesignation != null)
                {
                    return BadRequest(new { error = true, message = "This Floor name already exists in the Comapany" });
                }

                model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                await _unitOfWork.floorRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, model.Id, model.FloorName, message = "Saved successfully" });
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetUnitList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var unitList = await _unitOfWork.unitRepository.GetUnitListAsync(searchquery, companyId, token, page, (int)size);

                if (unitList == null || !unitList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.unitRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = unitList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteUnit(string unitid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.unitRepository.SoftDeleteAsync(unitid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchUnit(string searchTerm, string selectedvalue, CancellationToken token)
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
                var grades = await _unitOfWork.unitRepository.GetAllUnit(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(grades);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveBank([FromBody] Bank model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Bank data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Validate uniqueness of BranchName under the same CompanyId
                var existingBank = await _unitOfWork.bankRepository.SingleOrDefaultAsync(
                    b => b,
                    token,
                    predicate: b =>
                        b.CompanyId == companyId &&
                        b.BankName.ToLower() == model.BankName.ToLower() &&
                        b.Id != model.Id // Exclude the current bank when updating
                );

                if (existingBank != null)
                {
                    return BadRequest(new { error = true, message = "A Bank with this name already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.bankRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully", id = model.Id });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.bankRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully", id = model.Id });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetBankList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var bankList = await _unitOfWork.bankRepository.GetBankListAsync(searchquery, companyId, token, page, (int)size);

                if (bankList == null || !bankList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.bankRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = bankList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteBank(string bankid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.bankRepository.SoftDeleteAsync(bankid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchBank(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var banks = await _unitOfWork.bankRepository.GetAllBank(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(banks);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchBankBranch(string searchTerm, string selectedvalue, CancellationToken token)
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
                var bankBranches = await _unitOfWork.bankbranchRepository.GetAllBankBranches(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(bankBranches);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveBankbranch([FromBody] Bankbranch model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Bank branch data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Validate uniqueness of BranchName under the same BankId and CompanyId
                var existingBranch = await _unitOfWork.bankbranchRepository.SingleOrDefaultAsync(
                    b => b,
                    token,
                    predicate: b =>
                        b.CompanyId == companyId && // Ensure it's within the same company
                        b.BankId == model.BankId && // Ensure it's under the same bank
                        b.BranchName.ToLower() == model.BranchName.ToLower() && // Match branch name case-insensitively
                        b.Id != model.Id // Exclude the current branch when updating
                );

                if (existingBranch != null)
                {
                    return BadRequest(new { error = true, message = "A branch with this name already exists under the selected bank in the same company." });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.bankbranchRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully", id = model.Id });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.bankbranchRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully", id = model.Id, branchName = model.BranchName });
                }
            }
            catch (Exception ex)
            {
                // Log the exception (if logging is set up)
                return StatusCode(500, new { error = true, message = "An error occurred while saving the bank branch." });
            }
        }


        [AllowAnonymous]
        public async Task<JsonResult> GetBankbranchList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var bankList = await _unitOfWork.bankbranchRepository.GetBankbranchListAsync(searchquery, companyId, token, page, (int)size);

                if (bankList == null || !bankList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.bankbranchRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = bankList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteBankbranch(string bankbranchid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.bankbranchRepository.SoftDeleteAsync(bankbranchid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveStamp([FromBody] Stamp model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Stamp data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();



                // Validate uniqueness of Stamp under the same CompanyId and PaymodeType
                var existingStamp = await _unitOfWork.stampRepository.SingleOrDefaultAsync(
                    s => s,
                    token,
                    predicate: s =>
                        s.CompanyId == companyId &&
                        s.PaymodeType == model.PaymodeType &&
                        s.StampName.ToLower() == model.StampName.ToLower() &&
                        s.Id != model.Id // Exclude the current stamp when updating
                );

                if (existingStamp != null)
                {
                    return BadRequest(new { error = true, message = "A stamp with this name already exists for the same company and paymode type" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.stampRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.stampRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred: " + ex.Message });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetStampList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var bankList = await _unitOfWork.stampRepository.GetStampListAsync(searchquery, companyId, token, page, (int)size);

                if (bankList == null || !bankList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.stampRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = bankList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteStamp(string stampid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.stampRepository.SoftDeleteAsync(stampid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchStamp(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var banks = await _unitOfWork.stampRepository.GetAllStamp(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(banks);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveSubSection([FromBody] SubSection model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid SubSection data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                // Validate uniqueness within the same Department, Section, and Company
                var existingSubSection = await _unitOfWork.subSectionRepository.SingleOrDefaultAsync(
                    ss => ss,
                    token,
                    predicate: ss =>
                        ss.CompanyId == companyId &&
                        ss.SectionId == model.SectionId &&
                        ss.SubSectionName.ToLower() == model.SubSectionName.ToLower() &&
                        ss.Id != model.Id // Exclude the current sub-section when updating
                );

                if (existingSubSection != null)
                {
                    return BadRequest(new { error = true, message = "A sub-section with this name already exists under the same section, and company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.subSectionRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.subSectionRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetSubSectionList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var sectionlist = await _unitOfWork.subSectionRepository.GetSubSectionListAsync(searchquery, companyId, token, page, (int)size);

                if (sectionlist == null || !sectionlist.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.subSectionRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = sectionlist,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetSubsectionSLNo(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var Sl = await _unitOfWork.subSectionRepository.GetSLNo(companyId, token);

                return Ok(Sl);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteSubSection(string subsectionid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.subSectionRepository.SoftDeleteAsync(subsectionid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchSubSection(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var SubSection = await _unitOfWork.subSectionRepository.GetAllSubSection(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(SubSection);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchSubSectionBySection(string searchTerm, string sectionId, string selectedvalue, CancellationToken token)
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

                var subSections = await _unitOfWork.subSectionRepository.GetAllSubSectionBySection(searchTerm, sectionId, companyId, selectedvalue, token);

                // Return the filtered result in the response
                return Ok(subSections);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveEmployeeChecklistAdmin([FromBody] EmployeeChecklistRequest request, CancellationToken token)
        {
            if (request == null || string.IsNullOrEmpty(request.DesignationId) || request.Checklists == null || !request.Checklists.Any())
            {
                return BadRequest(new { error = true, message = "Invalid or empty Checklist data" });
            }

            try
            {
                var companyId = request.CompanyId;  // Get CompanyId from the request
                var userId = request.UserId;        // Get CreatedByUserId from the request

                // ✅ Check if template already exists for the same designation in the same company
                var exists = await _unitOfWork.empChecklistAdminRepository
                    .AnyAsync(x => x.DesignationId == request.DesignationId && x.CompanyId == companyId, token);

                if (exists)
                {
                    return Conflict(new
                    {
                        error = true,
                        message = "A checklist template already exists for the selected designation."
                    });
                }

                var models = new List<EmployeeChecklistAdmin>();

                foreach (var checklist in request.Checklists)
                {
                    foreach (var task in checklist.Tasks)
                    {
                        models.Add(new EmployeeChecklistAdmin
                        {
                            Id = Guid.NewGuid().ToString(), // Generate a new ID
                            Title = checklist.Title,
                            InDays = checklist.InDays,
                            Task = task,
                            DesignationId = request.DesignationId,
                            CompanyId = companyId,  // Save CompanyId
                            CreatedByUserId = userId,        // Save CreatedByUserId
                            Notes = checklist.Notes,
                            PointofContact = checklist.PointofContact,
                            PocEmail = checklist.PocEmail
                        });
                    }
                }

                // Add all the new models to the repository
                await _unitOfWork.empChecklistAdminRepository.AddRangeAsync(models);

                // Save all changes to the database
                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Tasks saved successfully" });
            }
            catch (Exception ex)
            {
                // Log exception details for debugging
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployeeChecklistAdmin([FromBody] UpdateEmployeeChecklistRequest request, CancellationToken token)
        {
            if (request == null || string.IsNullOrEmpty(request.DesignationId) || request.Checklists == null || !request.Checklists.Any())
            {
                return BadRequest(new { error = true, message = "Invalid or empty Checklist data" });
            }

            try
            {
                foreach (var checklist in request.Checklists)
                {
                    if (string.IsNullOrEmpty(checklist.Id) || checklist.Id == "0") // Add new checklist
                    {
                        var newChecklist = new EmployeeChecklistAdmin
                        {
                            Id = Guid.NewGuid().ToString(),
                            Title = checklist.Title,
                            Task = checklist.Tasks,
                            Notes = checklist.Notes,
                            PointofContact = checklist.PointofContact,
                            PocEmail = checklist.PocEmail,
                            InDays = checklist.InDays,
                            DesignationId = request.DesignationId,
                            CompanyId = request.CompanyId,
                            CreatedByUserId = request.UserId
                        };
                        await _unitOfWork.empChecklistAdminRepository.AddAsync(newChecklist);
                    }
                    else // Update existing checklist
                    {
                        var existingItem = await _unitOfWork.empChecklistAdminRepository.GetByIdAsync(checklist.Id, token);
                        if (existingItem != null)
                        {
                            existingItem.Title = checklist.Title;
                            existingItem.Task = checklist.Tasks;
                            existingItem.Notes = checklist.Notes;
                            existingItem.PointofContact = checklist.PointofContact;
                            existingItem.PocEmail = checklist.PocEmail;
                            existingItem.InDays = checklist.InDays;

                            await _unitOfWork.empChecklistAdminRepository.EditAsync(existingItem);
                        }
                        else
                        {
                            return NotFound(new { error = true, message = $"Item with ID {checklist.Id} not found" });
                        }
                    }
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Tasks updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }
        [AllowAnonymous]
        public async Task<JsonResult> GetCheckList(CancellationToken token, string searchquery = "", int page = 1, int size = 5, string fromDate = "", string toDate = "")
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

                await _unitOfWork.empChecklistAdminRepository.TemplateUpdate(companyId, token);
                await _unitOfWork.SaveAsync(token);

                var checklistsGrouped = await _unitOfWork.empChecklistAdminRepository.GetCheckListAsync(searchquery, companyId, token, page, (int)size);

                if (checklistsGrouped == null || !checklistsGrouped.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No checklist templates found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.empChecklistAdminRepository.GetTotalCheckListRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = checklistsGrouped,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        //[AllowAnonymous]
        //public async Task<JsonResult> GetCheckList(CancellationToken token, string fromDate = "", string toDate = "", string searchquery = "")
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
        //        await _unitOfWork.empChecklistAdminRepository.TemplateUpdate(companyId, token);
        //        await _unitOfWork.SaveAsync(token);
        //        var checklistsGrouped = await _unitOfWork.empChecklistAdminRepository.GetCheckListAsync(searchquery, companyId, token);
        //        if (checklistsGrouped == null || !checklistsGrouped.Any())
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No checklists found for the specified Company ID."
        //            });
        //        }

        //        return Json(new
        //        {
        //            success = true,
        //            data = checklistsGrouped
        //        });
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        [AllowAnonymous]
        public async Task<JsonResult> GetDesignationChecklist(string designationId, string companyId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(designationId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Designation or company ID."
                    });
                }

                var designationChecklist = await _unitOfWork.empChecklistAdminRepository.GetDesignationCheckListAsync(designationId, companyId, token);

                if (designationChecklist == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "No checklist found for the specified Designation ID."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = designationChecklist
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteDepartmentCheckList(string deptchecklist, CancellationToken token)
        {
            try
            {
                // Ensure the department ID is valid and provided
                if (string.IsNullOrEmpty(deptchecklist))
                {
                    return BadRequest(new { success = false, msg = "Department ID is required" });
                }

                // Get all tasks for the given departmentId (deptchecklist in this case)
                var departmentChecklist = await _unitOfWork.empChecklistAdminRepository.GetAllByDepartmentIdAsync(deptchecklist, token);

                // If no tasks are found for the department, return an error message
                if (departmentChecklist == null || !departmentChecklist.Any())
                {
                    return NotFound(new { success = false, msg = "No tasks found for the specified department" });
                }

                // Remove the department's checklist (all related tasks)
                await _unitOfWork.empChecklistAdminRepository.RemoveRangeAsync(departmentChecklist);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, msg = "All tasks under the department have been deleted successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception (for debugging purposes) and return a generic error message
                // You can log the exception to your log system here
                return StatusCode(500, new { success = false, msg = "An error occurred while deleting the tasks", error = ex.Message });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteChecklistTasks([FromBody] List<string> checklistIds, CancellationToken token)
        {
            if (checklistIds == null || !checklistIds.Any())
            {
                return BadRequest(new { success = "0", msg = "No IDs provided for deletion" });
            }

            try
            {
                foreach (var checklistId in checklistIds)
                {
                    await _unitOfWork.empChecklistAdminRepository.RemoveAsync(checklistId);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                return StatusCode(500, new { success = "0", msg = "An error occurred while deleting tasks", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveDistrict([FromBody] District model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Stamp data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                // Validate uniqueness of District name under the same CompanyId
                var existingDistrict = await _unitOfWork.districtRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.CompanyId == companyId &&
                        d.Name.ToLower() == model.Name.ToLower() &&
                        d.Id != model.Id // Exclude the current district when updating
                );

                if (existingDistrict != null)
                {
                    return BadRequest(new { error = true, message = "A district with this name already exists under the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.districtRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.districtRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetDistrictList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var districtList = await _unitOfWork.districtRepository.GetDistrictListAsync(searchquery, companyId, token, page, (int)size);

                if (districtList == null || !districtList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.districtRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = districtList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteDistrict(string districtid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.districtRepository.SoftDeleteAsync(districtid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchDistrict(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var district = await _unitOfWork.districtRepository.GetAllDistrict(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(district);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SavePoliceStation([FromBody] PoliceStation model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Stamp data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                // Validate uniqueness of Police Station name under the same DistrictId
                var existingPoliceStation = await _unitOfWork.policeStationRepository.SingleOrDefaultAsync(
                    ps => ps,
                    token,
                    predicate: ps =>
                        ps.DistrictId == model.DistrictId &&
                        ps.Name.ToLower() == model.Name.ToLower() &&
                        ps.Id != model.Id // Exclude the current police station when updating
                );

                if (existingPoliceStation != null)
                {
                    return BadRequest(new { error = true, message = "A police station with this name already exists under the same district" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.policeStationRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.policeStationRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetPoliceStationList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var policeStationList = await _unitOfWork.policeStationRepository.GetPoliceStationAsync(searchquery, companyId, token, page, (int)size);

                if (policeStationList == null || !policeStationList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.policeStationRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = policeStationList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeletePoliceStation(string policeStationid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.policeStationRepository.SoftDeleteAsync(policeStationid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchPoliceStation(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var district = await _unitOfWork.policeStationRepository.GetAllPoliceStation(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(district);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SavePostOffice([FromBody] PostOffice model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Stamp data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                // Validate uniqueness of Post Office under the same DistrictId and PoliceStationId for the company
                var existingPostOffice = await _unitOfWork.postOfficeRepository.SingleOrDefaultAsync(
                    po => po,
                    token,
                    predicate: po =>
                        po.DistrictId == model.DistrictId &&
                        po.PoliceStationId == model.PoliceStationId &&
                        po.CompanyId == companyId &&
                        po.Id != model.Id // Exclude the current post office when updating
                );

                if (existingPostOffice != null)
                {
                    return BadRequest(new { error = true, message = "A post office with the same District and Police Station already exists under this company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.postOfficeRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.postOfficeRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetPostOfficeList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var policeStationList = await _unitOfWork.postOfficeRepository.GetPostOfficeAsync(searchquery, companyId, token, page, (int)size);

                if (policeStationList == null || !policeStationList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.postOfficeRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = policeStationList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeletePostOffice(string postofficeid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.postOfficeRepository.SoftDeleteAsync(postofficeid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchPostOffice(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var district = await _unitOfWork.postOfficeRepository.GetAllPostOffice(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(district);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchCountry(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                var countries = await _unitOfWork.countryRepository
                    .GetAllCountry(searchTerm, selectedvalue, companyId, token);

                return Ok(countries);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveVerification([FromBody] List<Verification> models, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return BadRequest(new { error = true, message = "Invalid Stamp data" });
            }

            try
            {
                ViewBag.CompanyId = User.GetCompanyId(); ;
                ViewBag.UserId = User.GetUserId();

                foreach (var model in models)
                {
                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        // Update existing entry
                        await _unitOfWork.verificationRepository.EditAsync(model);
                    }
                    else
                    {
                        // Create new entry
                        model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                        await _unitOfWork.verificationRepository.AddAsync(model);
                    }
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Saved successfully" });
            }
            catch (Exception ex)
            {
                // Handle exceptions accordingly
                return StatusCode(500, new { error = true, message = "An error occurred while saving data" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetVerifications(string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { error = true, message = "Company ID is required." });
            }

            try
            {
                var verifications = await _unitOfWork.verificationRepository.GetVerificationsByCompanyIdAsync(companyId, token);
                if (verifications == null || !verifications.Any())
                {
                    return NotFound(new { error = true, message = "No verifications found for the given company ID." });
                }
                return Ok(verifications);
            }
            catch (Exception ex)
            {
                // Handle exceptions accordingly
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteVerification(string verificationid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.verificationRepository.SoftDeleteAsync(verificationid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveAllowances([FromBody] List<AllowanceTemplate> models, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return BadRequest(new { error = true, message = "Invalid allowance data" });
            }

            try
            {
                // Retrieve company and user information
                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();

                foreach (var model in models)
                {
                    // Validate the required fields
                    if (string.IsNullOrEmpty(model.TemplateName) || string.IsNullOrEmpty(model.AllowanceId))
                    {
                        return BadRequest(new { error = true, message = "Template Name and Allowance ID are required." });
                    }

                    // Check for duplicate AllowanceName within the same TemplateName
                    bool allowanceExists = await _unitOfWork.allowanceRepository.Exists(
                        x => x.TemplateName == model.TemplateName &&
                             x.AllowanceId == model.AllowanceId &&
                             x.CompanyId == companyId);

                    if (allowanceExists)
                    {
                        return BadRequest(new { error = true, message = $"Duplicate allowance '{model.AllowanceId}' found under template '{model.TemplateName}'" });
                    }

                    // Set new Id for the model if it's a new entry
                    model.Id = Guid.NewGuid().ToString();

                    // Save the model to the database
                    await _unitOfWork.allowanceRepository.AddAsync(model);
                }

                // Save changes to the database
                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "All allowances added successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception here if necessary
                return StatusCode(500, new { error = true, message = "An error occurred while processing allowances" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditAllowances([FromBody] List<AllowanceTemplate> models, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return BadRequest(new { error = true, message = "Invalid allowance data" });
            }
            try
            {
                // Retrieve company and user information
                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();

                foreach (var model in models)
                {
                    // Ensure the model has the correct CompanyId and CreatedByUserId
                    model.CompanyId = companyId;
                    model.CreatedByUserId = userId;

                    bool isNewRecord = string.IsNullOrEmpty(model.Id);

                    // Generate GUID for new records
                    if (isNewRecord)
                    {
                        model.Id = Guid.NewGuid().ToString();
                    }

                    // Check if another allowance with the same TemplateName and AllowanceId exists
                    bool allowanceExists = await _unitOfWork.allowanceRepository.Exists(
                        x => x.Id != model.Id && // Exclude current model to allow self-updates
                             x.TemplateName == model.TemplateName &&
                             x.AllowanceId == model.AllowanceId &&
                             x.CompanyId == companyId);

                    if (allowanceExists)
                    {
                        return BadRequest(new { error = true, message = $"Duplicate allowance name found under template '{model.TemplateName}'" });
                    }

                    if (isNewRecord)
                    {
                        // Add the new allowance
                        await _unitOfWork.allowanceRepository.AddAsync(model);
                    }
                    else
                    {
                        // Update existing record
                        await _unitOfWork.allowanceRepository.EditAsync(model);
                    }
                }

                // Save changes to the database
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "All allowances updated successfully" });
            }
            catch (Exception ex)
            {
                // Log exception here if necessary
                return StatusCode(500, new { error = true, message = "An error occurred while updating allowances: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAllowance(string Id, CancellationToken token)
        {
            try
            {
                await _unitOfWork.allowanceRepository.RemoveAsync(Id);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                return StatusCode(500, new { success = "0", msg = "An error occurred while deleting tasks", error = ex.Message });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetAllowanceTemplateList(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "No Company ID found for the current user." });
                }

                var groupedAllowanceTemplateList = await _unitOfWork.allowanceRepository.GetAllowanceTemplateAsync(companyId, token);

                if (groupedAllowanceTemplateList == null || !groupedAllowanceTemplateList.Any())
                {
                    return Json(new { success = false, message = "No allowance templates found for the specified Company ID." });
                }

                var result = groupedAllowanceTemplateList.Select(group => new AllowanceGroupedByTemplateDTO
                {
                    TemplateName = group.TemplateName,
                    IsTemplateActive = group.Allowances.FirstOrDefault()?.IsTemplateActive ?? false,
                    Allowances = group.Allowances.Select(template => new AllowanceDTO
                    {
                        AllowanceName = template.Allowance?.Name ?? "N/A", // Handle null values
                        StaffShortName = template.Allowance?.ShortName ?? "N/A", // Handle null values
                        HasAllowance = template.HasAllowance,
                        Description = template.Description,
                        IsFixed = template.IsFixed,
                        Amount = template.Amount ?? 0,
                        Formula = template.Formula,
                        ActivationDate = template.ActivationDate,
                        DeactivationDate = template.DeactivationDate
                    }).ToList()
                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (OperationCanceledException ex)
            {
                return Json(new { success = false, message = $"Operation canceled: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetAllowanceTemplateByTemplateName(string templateName, CancellationToken token)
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

                // Fetch allowance templates filtered by TemplateName
                var allowanceTemplates = await _unitOfWork.allowanceRepository.GetAllowanceByTemplateNameAsync(companyId, templateName, token);

                if (allowanceTemplates == null || !allowanceTemplates.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = $"No allowance templates found for template name '{templateName}' under Company ID '{companyId}'."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = allowanceTemplates
                });
            }
            catch (OperationCanceledException ex)
            {
                return Json(new { success = false, message = $"Operation canceled: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }

        public IActionResult EmailConfiguration()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }

        public IActionResult ApprovingList2nd()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }

        //https://localhost:7044/Administration/ApprovingList?type=Employee%20Course&associateName=Department&associateId=79910df6-c483-4ec7-aa32-507e21b5b213
        public IActionResult ApprovingList(string? type = null)
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var employeeId = Request.GetEmployeeId();

            if (companyId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.EmployeeId = employeeId;
            ViewBag.CompanyId = User.GetCompanyId();
            ViewBag.UserId = User.GetUserId();

            ViewBag.Type = type;

            return View();
        }



        [HttpPost]
        public async Task<IActionResult> SaveEmailConfig([FromBody] EmailConfig model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Email Config data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                // Validate uniqueness of District name under the same CompanyId
                var existingDistrict = await _unitOfWork.emailConfigRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.CompanyId == companyId &&
                        d.UserName.ToLower() == model.UserName.ToLower() &&
                        d.Id != model.Id // Exclude the current district when updating
                );

                if (existingDistrict != null)
                {
                    return BadRequest(new { error = true, message = "A UserName with this name already exists under the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.emailConfigRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.emailConfigRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetEmailConfig(CancellationToken token)
        {
            try
            {
                // Retrieve the Company ID from user claims
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Get a single email configuration for the specified company ID
                var emailConfig = await _unitOfWork.emailConfigRepository.GetEmailConfigAsync(companyId, token);

                if (emailConfig == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "No email configuration found for the specified Company ID."
                    });
                }

                // Return the email configuration
                return Json(new
                {
                    success = true,
                    data = emailConfig
                });
            }
            catch (OperationCanceledException ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Request was canceled.",
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while processing the request.",
                    error = ex.Message
                });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> SaveApprovalLevels([FromBody] List<ApprovalLevel> models, CancellationToken token)
        //{
        //    if (models == null || !models.Any())
        //    {
        //        return BadRequest(new { error = true, message = "Invalid approval levels data." });
        //    }

        //    try
        //    {
        //        var newRecords = models.Where(model => string.IsNullOrWhiteSpace(model.Id)).ToList();

        //        if (!newRecords.Any())
        //        {
        //            return Ok(new { error = false, message = "No new approval levels to save." });
        //        }

        //        foreach (var model in newRecords)
        //        {
        //            if (string.IsNullOrWhiteSpace(model.CompanyId) || string.IsNullOrWhiteSpace(model.CreatedByUserId))
        //            {
        //                return BadRequest(new { error = true, message = "CompanyId and CreatedByUserId are required for all records." });
        //            }
        //        }

        //        // Fetch existing approval levels from the database
        //        var companyId = newRecords.First().CompanyId;
        //        var approvalType = newRecords.First().ApprovalType;

        //        var existingRecords = await _unitOfWork.approvalLevelRepository.GetAllAsync(token);

        //        var filteredRecords = existingRecords
        //            .Where(a => a.CompanyId == companyId && a.ApprovalType == approvalType)
        //            .ToList();

        //        var allRecords = filteredRecords.Concat(newRecords).ToList();

        //        // Rule 1: Ensure only one AssociatedType per CompanyId and ApprovalType
        //        var distinctAssociatedTypes = allRecords.Select(a => a.AssociatedType).Distinct().ToList();
        //        if (distinctAssociatedTypes.Count > 1)
        //        {
        //            return BadRequest(new { error = true, message = "AssociatedType must be the same for the Company with Given ApprovalType." });
        //        }

        //        // Rule 2: Ensure no duplicate LevelOrder within the same AssociatedId
        //        var duplicateLevelOrders = allRecords
        //            .GroupBy(a => new { a.AssociatedId, a.LevelOrder })
        //            .Where(g => g.Count() > 1)
        //            .Select(g => g.Key.LevelOrder)
        //            .ToList();

        //        if (duplicateLevelOrders.Any())
        //        {
        //            return BadRequest(new { error = true, message = $"Duplicate LevelOrder found for AssociatedId. Conflicting levels: {string.Join(", ", duplicateLevelOrders)}" });
        //        }

        //        // Rule 3: Ensure no gaps in LevelOrder for each AssociatedId
        //        var groupedByAssociatedId = allRecords.GroupBy(a => a.AssociatedId);
        //        foreach (var group in groupedByAssociatedId)
        //        {
        //            var orderedLevels = group.Select(a => a.LevelOrder).OrderBy(x => x).ToList();
        //            for (int i = 0; i < orderedLevels.Count; i++)
        //            {
        //                if (orderedLevels[i] != i + 1)
        //                {
        //                    return BadRequest(new { error = true, message = $"LevelOrder must be continuous without gaps for AssociatedId {group.Key}." });
        //                }
        //            }
        //        }

        //        // Assign new IDs and save valid records
        //        foreach (var model in newRecords)
        //        {
        //            model.Id = Guid.NewGuid().ToString();
        //            await _unitOfWork.approvalLevelRepository.AddAsync(model);
        //        }

        //        await _unitOfWork.SaveAsync(token); // Save all changesInviteUser
        //        return Ok(new { error = false, message = "New approval levels saved successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = true, message = $"An error occurred while saving approval levels: {ex.Message}" });
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> SaveApprovalLevels([FromBody] List<ApprovalLevel> models, CancellationToken token)
        {
            if (models == null || !models.Any())
                return BadRequest(new { error = true, message = "Invalid approval levels data." });

            try
            {
                var newRecords = models.Where(model => string.IsNullOrWhiteSpace(model.Id)).ToList();

                if (!newRecords.Any())
                    return Ok(new { error = false, message = "No new approval levels to save." });

                // ✅ Validate required fields
                foreach (var model in newRecords)
                {
                    if (string.IsNullOrWhiteSpace(model.CompanyId) || string.IsNullOrWhiteSpace(model.CreatedByUserId))
                        return BadRequest(new { error = true, message = "CompanyId and UserId are required for all records." });
                }

                // ✅ Fetch existing approval levels
                var companyId = newRecords.First().CompanyId;
                var approvalType = newRecords.First().ApprovalType;

                var existingRecords = await _unitOfWork.approvalLevelRepository.GetAllAsync(token);
                var filteredRecords = existingRecords
                    .Where(a => a.CompanyId == companyId && a.ApprovalType == approvalType)
                    .ToList();

                var allRecords = filteredRecords.Concat(newRecords).ToList();

                // ✅ Rule 1: No duplicate LevelOrder within the same AssociatedId
                var duplicateLevelOrders = allRecords
                    .GroupBy(a => new { a.AssociatedId, a.LevelOrder })
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key.LevelOrder)
                    .ToList();

                if (duplicateLevelOrders.Any())
                    return BadRequest(new { error = true, message = $"Duplicate LevelOrder found for AssociatedId. Conflicting levels: {string.Join(", ", duplicateLevelOrders)}" });

                // ✅ Rule 2: Ensure no gaps in LevelOrder
                var groupedByAssociatedId = allRecords.GroupBy(a => a.AssociatedId);
                foreach (var group in groupedByAssociatedId)
                {
                    var orderedLevels = group.Select(a => a.LevelOrder).OrderBy(x => x).ToList();
                    for (int i = 0; i < orderedLevels.Count; i++)
                    {
                        if (orderedLevels[i] != i + 1)
                            return BadRequest(new { error = true, message = $"LevelOrder must be continuous without gaps for Associated {group.First().AssociatedType}." });
                    }
                }

                // ✅ Process each new record
                foreach (var model in newRecords)
                {
                    List<string> employees;

                    // 🔹 Resolve employees based on criteria
                    if (model.AssociatedType == "All")
                    {
                        employees = await _unitOfWork.employeeRepository
                            .GetEmployeesByCriteriaAsync("All", model.CompanyId, token);
                    }
                    else
                    {
                        employees = await _unitOfWork.employeeRepository
                            .GetEmployeesByCriteriaAsync(model.AssociatedType, model.AssociatedId, token);
                    }

                    if (!employees.Any())
                        continue;

                    if (model.LevelOrder == 1)
                    {
                        if (model.AssociatedType == "All")
                        {
                            // 🔹 Wipe ALL SubApprovalLevels for this ApprovalType + Company
                            var toRemoveSubs = await _unitOfWork.subapprovalLevelRepository
                                .GetByApprovalTypeAsync(model.ApprovalType, model.CompanyId, token);

                            foreach (var sub in toRemoveSubs)
                                await _unitOfWork.subapprovalLevelRepository.RemoveAsync(sub);

                            // 🔹 Wipe ALL ApprovalLevels for this ApprovalType + Company
                            var approvalsToDeleteAll = filteredRecords
                                .Where(a => a.ApprovalType == model.ApprovalType &&
                                            a.CompanyId == model.CompanyId)
                                .ToList();

                            foreach (var approval in approvalsToDeleteAll)
                                await _unitOfWork.approvalLevelRepository.RemoveAsync(approval);
                        }
                        else
                        {
                            // 🔹 Full reset for only these employees (Employee, Dept, Unit, etc.)
                            var toRemoveSubs = await _unitOfWork.subapprovalLevelRepository
                                .GetByApprovalTypeAsync(model.ApprovalType, model.CompanyId, token);

                            var subsToDelete = toRemoveSubs
                                .Where(s => employees.Contains(s.EmployeeId))
                                .ToList();

                            foreach (var sub in subsToDelete)
                                await _unitOfWork.subapprovalLevelRepository.RemoveAsync(sub);

                            var approvalsToDelete = filteredRecords
                                .Where(a => employees.Contains(a.AssociatedId) &&
                                            a.ApprovalType == model.ApprovalType &&
                                            a.CompanyId == model.CompanyId)
                                .ToList();

                            foreach (var approval in approvalsToDelete)
                                await _unitOfWork.approvalLevelRepository.RemoveAsync(approval);
                        }
                    }
                    else
                    {
                        // 🔹 Append mode → only remove conflicts for these employees + LevelOrder
                        var toDeleteSubs = await _unitOfWork.subapprovalLevelRepository
                            .GetByEmployeesAndApprovalTypeAsync(employees, model.ApprovalType, model.CompanyId, token);

                        var conflictingSubs = toDeleteSubs
                            .Where(x => x.LevelOrder == model.LevelOrder)
                            .ToList();

                        foreach (var del in conflictingSubs)
                            await _unitOfWork.subapprovalLevelRepository.RemoveAsync(del);

                        var toDeleteApprovals = filteredRecords
                            .Where(a => employees.Contains(a.AssociatedId) &&
                                        a.ApprovalType == model.ApprovalType &&
                                        a.CompanyId == model.CompanyId)
                            .ToList();

                        foreach (var approval in toDeleteApprovals)
                            await _unitOfWork.approvalLevelRepository.RemoveAsync(approval);
                    }

                    // ✅ Add new SubApprovalLevels
                    foreach (var employeeId in employees)
                    {
                        var subApprovalLevel = new SubApprovalLevel
                        {
                            Id = Guid.NewGuid().ToString(),
                            ApprovalType = model.ApprovalType,
                            ApproverId = model.ApproverId,
                            EmployeeId = employeeId,
                            CompanyId = model.CompanyId,
                            LevelOrder = model.LevelOrder,
                            AssociatedId = model.AssociatedId,
                            ApprovalStepName = model.ApprovalStepName,
                            AssociatedType = model.AssociatedType,
                        };
                        await _unitOfWork.subapprovalLevelRepository.AddAsync(subApprovalLevel);
                    }

                    // ✅ Add approval level itself
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.approvalLevelRepository.AddAsync(model);
                }

                // ✅ Save changes once
                await _unitOfWork.SaveAsync(token);

                // ✅ Process any pending recruitment approvals if this is a recruitment approval type
                int processedCount = 0;
                if (approvalType == "Recruitment")
                {
                    processedCount = await _unitOfWork.approvalLevelRepository.ProcessPendingRecruitmentApprovals(
                        companyId,
                        User.GetUserId(),
                        token);
                    await _unitOfWork.SaveAsync(token);
                }

                return Ok(new
                {
                    error = false,
                    message = "Approval levels and sub-approvals saved successfully.",
                    processedPendingApprovals = processedCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = $"An error occurred while saving approval levels: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveBusStop([FromBody] Busstop model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Bus Stop data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Check for duplicate BusStopName within the same company
                var existingBusstop = await _unitOfWork.busstopRepository.SingleOrDefaultAsync(
                    b => b,
                    token,
                    predicate: b =>
                        b.CompanyId == companyId &&
                        b.BusStopName.ToLower() == model.BusStopName.ToLower() &&
                        b.Id != model.Id // Exclude the current bus stop when updating
                );

                if (existingBusstop != null)
                {
                    return BadRequest(new { error = true, message = "A bus stop with this name already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.busstopRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.busstopRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetBusStopList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var busStopList = await _unitOfWork.busstopRepository.GetBusStopListAsync(searchquery, companyId, token, page, (int)size);

                if (busStopList == null || !busStopList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No bus stops found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.busstopRepository.GetTotalBusStopCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = busStopList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteBusStop(string busstopid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.busstopRepository.SoftDeleteAsync(busstopid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveProcesslock([FromBody] Processlock model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Process lock data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Check for duplicate LockType with the same LockDate within the same company
                var existingProcesslock = await _unitOfWork.processLockRepository.SingleOrDefaultAsync(
                    p => p,
                    token,
                    predicate: p =>
                        p.CompanyId == companyId &&
                        p.LockType.ToLower() == model.LockType.ToLower() &&
                        p.LockDate == model.LockDate && // Ensure the LockDate matches
                        p.Id != model.Id // Exclude the current lock when updating
                );

                if (existingProcesslock != null)
                {
                    return BadRequest(new { error = true, message = "A process lock with this type and date already exists in the company." });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.processLockRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.processLockRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetProcessLockList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var processLockList = await _unitOfWork.processLockRepository.GetProcessLockListAsync(searchquery, companyId, token, page, (int)size, fromDate, toDate);

                if (processLockList == null || !processLockList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No process locks found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.processLockRepository.GetTotalProcessLockCountAsync(searchquery, companyId, token, fromDate, toDate);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = processLockList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteProcessLock(string processlockid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.processLockRepository.SoftDeleteAsync(processlockid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveFiscalDay([FromBody] FiscalDay model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Fiscal Day data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.fiscalDayRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Fiscal Day updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.fiscalDayRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Fiscal Day saved successfully" });
                }
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveFiscalMonth([FromBody] FiscalMonth model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Fiscal Month data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.fiscalMonthRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Fiscal Month updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.fiscalMonthRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Fiscal Month saved successfully" });
                }
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetFiscalDayByCompanyId(CancellationToken token)
        {
            try
            {
                // Get CompanyId from claims
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Fetch the FiscalDay data for the company
                var fiscalDay = await _unitOfWork.fiscalDayRepository.GetFiscalDayByCompanyIdAsync(companyId, token);
                if (fiscalDay == null)
                {
                    return NotFound(new { error = true, message = "Fiscal Day not found for the specified CompanyId" });
                }

                return Ok(new { error = false, fiscalDay });
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetFiscalMonthByCompanyId(CancellationToken token)
        {
            try
            {
                // Get CompanyId from claims
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Fetch the FiscalMonth data for the company
                var fiscalMonth = await _unitOfWork.fiscalMonthRepository.GetFiscalMonthByCompanyIdAsync(companyId, token);
                if (fiscalMonth == null)
                {
                    return NotFound(new { error = true, message = "Fiscal Month not found for the specified CompanyId" });
                }

                return Ok(new { error = false, fiscalMonth });
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
            }
        }

        //public async Task<JsonResult> GetApprvaerDataList(CancellationToken token, string approvalType = "", string associatedType = "", string associatedId = "", string searchquery = "")
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        var approverID = Request.GetEmployeeId();

        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }

        //        // Get approver level order with associatedId
        //        var approverLevelOrder = await _unitOfWork.approvalLevelRepository.GetApprovalLevelOrderAsync(
        //            approverID, approvalType, associatedId, token);

        //        if (!approverLevelOrder.HasValue)
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "You are not authorized to approve this type of request."
        //            });
        //        }

        //        // Get approval list
        //        var approvalList = await _unitOfWork.approvalDataReposiotry.GetApprovallistAsync(
        //            searchquery, companyId, approverID, approvalType, token);

        //        if (approvalList == null || !approvalList.Any())
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No pending approval data found for the specified criteria."
        //            });
        //        }

        //        // Process approvals based on approval type
        //        if (approvalType == "Leave Request")
        //        {
        //            var leaveRequests = new List<EmpLeaveAvailDto>();

        //            foreach (var approval in approvalList)
        //            {
        //                // Fetch leave data once
        //                var leaveAvail = await _unitOfWork.empLeaveableRepository.GetEmployeeLeaveAvailByIdAsync(approval.tblvalueid, token);
        //                if (leaveAvail == null)
        //                {
        //                    continue; // Skip if leave details are not found
        //                }

        //                // Only check associated IDs if associatedType is not "All"
        //                bool isAssociatedIdValid = true;
        //                if (associatedType != "All")
        //                {
        //                    // Check associated IDs (department, designation, unit, line, floor)
        //                    var associatedIds = new List<string?>
        //            {
        //                leaveAvail.DepartmentId,
        //                leaveAvail.DesignationId,
        //                leaveAvail.UnitId,
        //                leaveAvail.LineId,
        //                leaveAvail.FloorId
        //            }.Where(id => !string.IsNullOrEmpty(id)).ToList();

        //                    // Skip if the provided associatedId doesn't match
        //                    isAssociatedIdValid = associatedIds.Any() && associatedIds.Contains(associatedId);
        //                }

        //                if (!isAssociatedIdValid)
        //                {
        //                    continue;
        //                }

        //                bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
        //                    approval.tblvalueid,
        //                    approverLevelOrder.Value,
        //                    approvalType,
        //                    approverID,
        //                    companyId,
        //                    associatedType != "All" ? associatedId : null,
        //                    token);

        //                if (isPreviousLevelsCompleted)
        //                {
        //                    leaveRequests.Add(leaveAvail);
        //                }
        //            }

        //            if (!leaveRequests.Any())
        //            {
        //                return Json(new
        //                {
        //                    success = false,
        //                    message = "No approvals available as all previous levels are not completed or no matching associated IDs."
        //                });
        //            }

        //            return Json(new
        //            {
        //                success = true,
        //                data = leaveRequests
        //            });
        //        }
        //        else if (approvalType == "Recruitment")
        //        {
        //            var jobApplications = new List<JobApplication>();

        //            foreach (var approval in approvalList)
        //            {
        //                // Fetch job application data
        //                var jobApplication = await _unitOfWork.applicantRepository.GetJobApplicationById(approval.tblvalueid, token);
        //                if (jobApplication == null)
        //                {
        //                    continue; // Skip if job application details are not found
        //                }

        //                // Only check associated IDs if associatedType is not "All"
        //                bool isAssociatedIdValid = true;
        //                if (associatedType != "All")
        //                {
        //                    // Check associated IDs (department, designation)
        //                    var associatedIds = new List<string?>
        //            {
        //                jobApplication.JobPost?.Designation?.DepartmentId,
        //                jobApplication.JobPost?.DesignationId
        //            }.Where(id => !string.IsNullOrEmpty(id)).ToList();

        //                    // Skip if the provided associatedId doesn't match
        //                    isAssociatedIdValid = associatedIds.Any() && associatedIds.Contains(associatedId);
        //                }

        //                if (!isAssociatedIdValid)
        //                {
        //                    continue;
        //                }

        //                bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
        //                    approval.tblvalueid,
        //                    approverLevelOrder.Value,
        //                    approvalType,
        //                    approverID,
        //                    companyId,
        //                    associatedType != "All" ? associatedId : null,
        //                    token);

        //                if (isPreviousLevelsCompleted)
        //                {
        //                    // Format ResponseDate
        //                    jobApplication.AnySuggestion = jobApplication.ResponseDate.HasValue
        //                        ? jobApplication.ResponseDate.Value.ToString("dd-MMM-yyyy")
        //                        : null;

        //                    // Format OfferLetter date if present
        //                    if (!string.IsNullOrEmpty(jobApplication.OfferLetter))
        //                    {
        //                        string pattern = @"\b(\d{1,2}[-/.]\d{1,2}[-/.]\d{4}|\d{4}[-/.]\d{2}[-/.]\d{2}|\d{1,2}-[A-Za-z]{3}-\d{4}|\b[A-Za-z]{3} \d{1,2}, \d{4}|\d{1,2} [A-Za-z]+ \d{4})\b";
        //                        Match match = Regex.Match(jobApplication.OfferLetter, pattern);

        //                        if (match.Success)
        //                        {
        //                            string dateStr = match.Value;
        //                            DateTime extractedDate;

        //                            string[] formats = {
        //                        "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd", "dd-MMM-yyyy", "MMM dd, yyyy",
        //                        "dd.MM.yyyy", "dd MMM yyyy", "yyyy/MM/dd", "dd-MMMM-yyyy"
        //                    };

        //                            if (DateTime.TryParseExact(dateStr, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out extractedDate) ||
        //                                DateTime.TryParse(dateStr, out extractedDate))
        //                            {
        //                                jobApplication.OfferLetter = extractedDate.ToString("dd-MMM-yyyy");
        //                            }
        //                        }
        //                    }

        //                    jobApplications.Add(jobApplication);
        //                }
        //            }

        //            if (!jobApplications.Any())
        //            {
        //                return Json(new
        //                {
        //                    success = false,
        //                    message = "No approvals available as all previous levels are not completed or no matching associated IDs."
        //                });
        //            }

        //            return Json(new
        //            {
        //                success = true,
        //                data = jobApplications
        //            });
        //        }
        //        else if (approvalType == "Employee Course")
        //        {
        //            var courseRequests = new List<CourseApprovalDetails>();

        //            foreach (var approval in approvalList)
        //            {
        //                // Fetch course data
        //                var courseDetails = await _unitOfWork.employeeCourseRepository.GetEmployeeCourseDetailsForApprovalAsync(approval.tblvalueid, token);

        //                if (courseDetails == null)
        //                {
        //                    continue; // Skip if course details are not found
        //                }

        //                // Only check associated IDs if associatedType is not "All"
        //                bool isAssociatedIdValid = true;
        //                if (associatedType != "All")
        //                {
        //                    // Check associated IDs (department, designation, unit, line, floor)
        //                    var associatedIds = new List<string?>
        //            {
        //                courseDetails.Employee.DepartmentId,
        //                courseDetails.Employee.DesignationId,
        //                courseDetails.Employee.UnitId,
        //                courseDetails.Employee.LineId,
        //                courseDetails.Employee.FloorId
        //            }.Where(id => !string.IsNullOrEmpty(id)).ToList();

        //                    // Skip if the provided associatedId doesn't match
        //                    isAssociatedIdValid = associatedIds.Any() && associatedIds.Contains(associatedId);
        //                }

        //                if (!isAssociatedIdValid)
        //                {
        //                    continue;
        //                }

        //                bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
        //                    approval.tblvalueid,
        //                    approverLevelOrder.Value,
        //                    approvalType,
        //                    approverID,
        //                    companyId,
        //                    associatedType != "All" ? associatedId : null,
        //                    token);

        //                if (isPreviousLevelsCompleted)
        //                {
        //                    courseRequests.Add(courseDetails);
        //                }
        //            }

        //            if (!courseRequests.Any())
        //            {
        //                return Json(new
        //                {
        //                    success = false,
        //                    message = "No approvals available as all previous levels are not completed or no matching associated IDs."
        //                });
        //            }

        //            return Json(new
        //            {
        //                success = true,
        //                data = courseRequests
        //            });
        //        }
        //        else if (approvalType == "CareerPath Task Request")
        //        {
        //            var careerPathRequests = new List<CareerPathApprovalDetails>();

        //            foreach (var approval in approvalList)
        //            {
        //                // Fetch career path data
        //                var careerPathDetails = await _unitOfWork.careerProgressRepository.GetEmployeeCareerPathDetailsForApprovalAsync(approval.tblvalueid, token);
        //                if (careerPathDetails == null)
        //                {
        //                    continue; // Skip if career path details are not found
        //                }

        //                // Only check associated IDs if associatedType is not "All"
        //                bool isAssociatedIdValid = true;
        //                if (associatedType != "All")
        //                {
        //                    // Check associated IDs (department, designation, unit, line, floor)
        //                    var associatedIds = new List<string?>
        //            {
        //                careerPathDetails.Employee.DepartmentId,
        //                careerPathDetails.Employee.DesignationId,
        //                careerPathDetails.Employee.UnitId,
        //                careerPathDetails.Employee.LineId,
        //                careerPathDetails.Employee.FloorId
        //            }.Where(id => !string.IsNullOrEmpty(id)).ToList();

        //                    // Skip if the provided associatedId doesn't match
        //                    isAssociatedIdValid = associatedIds.Any() && associatedIds.Contains(associatedId);
        //                }

        //                if (!isAssociatedIdValid)
        //                {
        //                    continue;
        //                }

        //                bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
        //                    approval.tblvalueid,
        //                    approverLevelOrder.Value,
        //                    approvalType,
        //                    approverID,
        //                    companyId,
        //                    associatedType != "All" ? associatedId : null,
        //                    token);

        //                if (isPreviousLevelsCompleted)
        //                {
        //                    careerPathRequests.Add(careerPathDetails);
        //                }
        //            }

        //            if (!careerPathRequests.Any())
        //            {
        //                return Json(new
        //                {
        //                    success = false,
        //                    message = "No approvals available as all previous levels are not completed or no matching associated IDs."
        //                });
        //            }

        //            return Json(new
        //            {
        //                success = true,
        //                data = careerPathRequests
        //            });
        //        }
        //        else if (approvalType == "Resign Request")
        //        {
        //            var resignationRequests = new List<ResignRequestDetailsDTO>();

        //            foreach (var approval in approvalList)
        //            {
        //                // Fetch resignation request data
        //                var resignationDetails = await _unitOfWork.resignRequestRepository.GetResignRequestsDetailsEmployee(approval.tblvalueid, companyId);
        //                if (resignationDetails == null || !resignationDetails.Any())
        //                {
        //                    continue; // Skip if resignation details are not found
        //                }

        //                var resignationDetail = resignationDetails.FirstOrDefault();

        //                // Only check associated IDs if associatedType is not "All"
        //                bool isAssociatedIdValid = true;
        //                if (associatedType != "All")
        //                {
        //                    // Check associated IDs (department, designation, unit, line, floor)
        //                    var associatedIds = new List<string?>
        //            {
        //                resignationDetail?.DepartmentId,
        //                resignationDetail?.DesignationId,
        //                resignationDetail?.UnitId,
        //                resignationDetail?.LineId,
        //                resignationDetail?.FloorId
        //            }.Where(id => !string.IsNullOrEmpty(id)).ToList();

        //                    // Skip if the provided associatedId doesn't match
        //                    isAssociatedIdValid = associatedIds.Any() && associatedIds.Contains(associatedId);
        //                }

        //                if (!isAssociatedIdValid)
        //                {
        //                    continue;
        //                }

        //                bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
        //                    approval.tblvalueid,
        //                    approverLevelOrder.Value,
        //                    approvalType,
        //                    approverID,
        //                    companyId,
        //                    associatedType != "All" ? associatedId : null,
        //                    token);

        //                if (isPreviousLevelsCompleted)
        //                {
        //                    resignationRequests.Add(resignationDetail);
        //                }
        //            }

        //            if (!resignationRequests.Any())
        //            {
        //                return Json(new
        //                {
        //                    success = false,
        //                    message = "No approvals available as all previous levels are not completed or no matching associated IDs."
        //                });
        //            }

        //            return Json(new
        //            {
        //                success = true,
        //                data = resignationRequests
        //            });
        //        }

        //        else if (approvalType == "Loan Request")
        //        {
        //            var loanRequests = new List<LoanRequestDetailsDTO>();

        //            foreach (var approval in approvalList)
        //            {
        //                // Fetch loan request data
        //                var loanDetails = await _unitOfWork.loanManagementRepository.GetLoanRequestsDetails(approval.tblvalueid, companyId, token);
        //                if (loanDetails == null || !loanDetails.Any())
        //                {
        //                    continue; // Skip if loan details are not found
        //                }

        //                var loanDetail = loanDetails.FirstOrDefault();

        //                // Only check associated IDs if associatedType is not "All"
        //                bool isAssociatedIdValid = true;
        //                if (associatedType != "All")
        //                {
        //                    // Check associated IDs (department, designation, unit, line, floor)
        //                    var associatedIds = new List<string?>
        //            {
        //                loanDetail?.DepartmentId,
        //                loanDetail?.DesignationId,
        //                loanDetail?.UnitId,
        //                loanDetail?.LineId,
        //                loanDetail?.FloorId
        //            }.Where(id => !string.IsNullOrEmpty(id)).ToList();

        //                    // Skip if the provided associatedId doesn't match
        //                    isAssociatedIdValid = associatedIds.Any() && associatedIds.Contains(associatedId);
        //                }

        //                if (!isAssociatedIdValid)
        //                {
        //                    continue;
        //                }

        //                bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
        //                    approval.tblvalueid,
        //                    approverLevelOrder.Value,
        //                    approvalType,
        //                    approverID,
        //                    companyId,
        //                    associatedType != "All" ? associatedId : null,
        //                    token);

        //                if (isPreviousLevelsCompleted)
        //                {
        //                    loanRequests.Add(loanDetail);
        //                }
        //            }

        //            if (!loanRequests.Any())
        //            {
        //                return Json(new
        //                {
        //                    success = false,
        //                    message = "No approvals available as all previous levels are not completed or no matching associated IDs."
        //                });
        //            }

        //            return Json(new
        //            {
        //                success = true,
        //                data = loanRequests
        //            });
        //        }

        //        else if (approvalType == "Loan Halt Request")
        //        {
        //            var loanHaltRequests = new List<LoanHaltDetailsDTO>();

        //            foreach (var approval in approvalList)
        //            {
        //                // Fetch loan halt request data
        //                var loanHaltDetails = await _unitOfWork.loanManagementRepository.GetLoanHaltDetails(approval.tblvalueid, companyId, token);
        //                if (loanHaltDetails == null || !loanHaltDetails.Any())
        //                {
        //                    continue; // Skip if loan halt details are not found
        //                }

        //                var loanHaltDetail = loanHaltDetails.FirstOrDefault();
        //                if (loanHaltDetail == null)
        //                {
        //                    continue;
        //                }

        //                // Only check associated IDs if associatedType is not "All"
        //                bool isAssociatedIdValid = true;
        //                if (associatedType != "All")
        //                {
        //                    // Check associated IDs (department, designation, unit, line, floor)
        //                    var associatedIds = new List<string?>
        //    {
        //        loanHaltDetail.DepartmentId,
        //        loanHaltDetail.DesignationId,
        //        loanHaltDetail.UnitId,
        //        loanHaltDetail.LineId,
        //        loanHaltDetail.FloorId
        //    }.Where(id => !string.IsNullOrEmpty(id)).ToList();

        //                    // Skip if the provided associatedId doesn't match
        //                    isAssociatedIdValid = associatedIds.Any() && associatedIds.Contains(associatedId);
        //                }

        //                if (!isAssociatedIdValid)
        //                {
        //                    continue;
        //                }

        //                // Check if previous approval levels are completed
        //                bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
        //                    approval.tblvalueid,
        //                    approverLevelOrder.Value,
        //                    approvalType,
        //                    approverID,
        //                    companyId,
        //                    associatedType != "All" ? associatedId : null,
        //                    token);

        //                if (isPreviousLevelsCompleted)
        //                {
        //                    loanHaltRequests.Add(loanHaltDetail);
        //                }
        //            }

        //            if (!loanHaltRequests.Any())
        //            {
        //                return Json(new
        //                {
        //                    success = false,
        //                    message = "No approvals available as all previous levels are not completed or no matching associated IDs."
        //                });
        //            }

        //            return Json(new
        //            {
        //                success = true,
        //                data = loanHaltRequests
        //            });
        //        }

        //        else if (approvalType == "Forecasting")
        //        {
        //            var forecastingRequests = new List<ForecastingApprovalDto>();

        //            foreach (var approval in approvalList)
        //            {
        //                // Fetch forecasting data
        //                var forecastingDetails = await _unitOfWork.forecastingRepository.GetForecastingDetailsForApprovalAsync(approval.tblvalueid, token);
        //                if (forecastingDetails == null)
        //                {
        //                    continue; // Skip if forecasting details are not found
        //                }

        //                bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
        //                    approval.tblvalueid,
        //                    approverLevelOrder.Value,
        //                    approvalType,
        //                    approverID,
        //                    companyId,
        //                    null, // No associatedId since associatedType is "All"
        //                    token);

        //                if (isPreviousLevelsCompleted)
        //                {
        //                    forecastingRequests.Add(forecastingDetails);
        //                }
        //            }

        //            if (!forecastingRequests.Any())
        //            {
        //                return Json(new
        //                {
        //                    success = false,
        //                    message = "No approvals available as all previous levels are not completed."
        //                });
        //            }

        //            return Json(new
        //            {
        //                success = true,
        //                data = forecastingRequests
        //            });
        //        }

        //        else if (approvalType == "Requisition")
        //        {
        //            var requisitionCreateRequests = new List<RequisitionDetailsViewModel>();

        //            foreach (var approval in approvalList)
        //            {
        //                // Fetch leave data once
        //                //var leaveAvail = await _unitOfWork.empLeaveableRepository.GetEmployeeLeaveAvailByIdAsync(approval.tblvalueid, token);
        //                var newRequisitions = await _unitOfWork.requisitionRepository.GetRequisitionDetailsByIdAsync(approval.tblvalueid, companyId);
        //                if (newRequisitions == null)
        //                {
        //                    continue; // Skip if leave details are not found
        //                }

        //                // Only check associated IDs if associatedType is not "All"
        //                bool isAssociatedIdValid = true;
        //                if (associatedType != "All")
        //                {
        //                    // Check associated IDs (department, designation, unit, line, floor)
        //                    var associatedIds = new List<string?>
        //                                        {
        //                                            newRequisitions.DepartmentId,
        //                                            newRequisitions.PositionId
        //                                        }.Where(id => !string.IsNullOrEmpty(id)).ToList();

        //                    // Skip if the provided associatedId doesn't match
        //                    isAssociatedIdValid = associatedIds.Any() && associatedIds.Contains(associatedId);
        //                }

        //                if (!isAssociatedIdValid)
        //                {
        //                    continue;
        //                }

        //                bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
        //                    approval.tblvalueid,
        //                    approverLevelOrder.Value,
        //                    approvalType,
        //                    approverID,
        //                    companyId,
        //                    associatedType != "All" ? associatedId : null,
        //                    token);

        //                if (isPreviousLevelsCompleted)
        //                {

        //                    var newRequisitionViewModel = newRequisitions.Adapt<RequisitionDetailsViewModel>(TypeAdapterConfig<Requisition, RequisitionDetailsViewModel>.NewConfig()
        //                        .Map(dest => dest.InternalBudget,
        //                            src => src.HiringBudget != null && src.HiringBudget.Any()
        //                                ? src.HiringBudget.First().InternalBudget
        //                                : 0)
        //                        .Map(dest => dest.ExternalBudget,
        //                            src => src.HiringBudget != null && src.HiringBudget.Any()
        //                                ? src.HiringBudget.First().ExternalBudget
        //                                : 0)
        //                        .Map(dest => dest.EventBudget,
        //                            src => src.HiringBudget != null && src.HiringBudget.Any()
        //                                ? src.HiringBudget.First().EventBudget
        //                                : 0)
        //                        .Map(dest => dest.QuestionAnswers,
        //                            src => src.Questions != null
        //                                ? src.Questions.ToDictionary(
        //                                    q => q.Question,
        //                                    q => q.Answer ?? string.Empty)
        //                                : new Dictionary<string, string>())
        //                        // Map the associated string value for the Enum Status
        //                        .Map(dest => dest.Status,
        //                            src => src.Status.ToString())
        //                    .Config);

        //                    requisitionCreateRequests.Add(newRequisitionViewModel);
        //                }
        //            }

        //            if (!requisitionCreateRequests.Any())
        //            {
        //                return Json(new
        //                {
        //                    success = false,
        //                    message = "No approvals available as all previous levels are not completed."
        //                });
        //            }

        //            return Json(new
        //            {
        //                success = true,
        //                data = requisitionCreateRequests
        //            });
        //        }

        //        // No other approval types exist, so return an error if approvalType is invalid
        //        return Json(new
        //        {
        //            success = false,
        //            message = "Invalid approval type specified."
        //        });
        //    }
        //    catch (OperationCanceledException ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = $"Operation canceled: {ex.Message}"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = $"An error occurred: {ex.Message}"
        //        });
        //    }
        //}


        public async Task<JsonResult> GetApprvaerDataList(CancellationToken token, string approvalType = "")
        {
            try
            {
                var companyId = User.GetCompanyId();
                var approverID = Request.GetEmployeeId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                if (string.IsNullOrEmpty(approvalType))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Approval type is required."
                    });
                }

                // Get approval list
                var approvalList = await _unitOfWork.approvalDataReposiotry.GetApprovallistAsync(
                    string.Empty, companyId, approverID, approvalType, token);

                if (approvalList == null || !approvalList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No pending approval data found for the specified criteria."
                    });
                }

                // Process approvals based on approval type
                if (approvalType == "Leave Request")
                {
                    var leaveRequests = new List<EmpLeaveAvailDto>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch leave data
                        var leaveAvail = await _unitOfWork.empLeaveableRepository.GetEmployeeLeaveAvailByIdAsync(approval.tblvalueid, token);
                        if (leaveAvail == null)
                        {
                            continue; // Skip if leave details are not found
                        }

                        leaveRequests.Add(leaveAvail);
                    }

                    if (!leaveRequests.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No leave request approvals available."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = leaveRequests
                    });
                }
                else if (approvalType == "Recruitment")
                {
                    var jobApplications = new List<JobApplication>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch job application data
                        var jobApplication = await _unitOfWork.applicantRepository.GetJobApplicationById(approval.tblvalueid, token);
                        if (jobApplication == null)
                        {
                            continue; // Skip if job application details are not found
                        }

                        // Format ResponseDate
                        jobApplication.AnySuggestion = jobApplication.ResponseDate.HasValue
                            ? jobApplication.ResponseDate.Value.ToString("dd-MMM-yyyy")
                            : null;

                        // Format OfferLetter date if present
                        if (!string.IsNullOrEmpty(jobApplication.OfferLetter))
                        {
                            string pattern = @"\b(\d{1,2}[-/.]\d{1,2}[-/.]\d{4}|\d{4}[-/.]\d{2}[-/.]\d{2}|\d{1,2}-[A-Za-z]{3}-\d{4}|\b[A-Za-z]{3} \d{1,2}, \d{4}|\d{1,2} [A-Za-z]+ \d{4})\b";
                            Match match = Regex.Match(jobApplication.OfferLetter, pattern);

                            if (match.Success)
                            {
                                string dateStr = match.Value;
                                DateTime extractedDate;

                                string[] formats = {
                            "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd", "dd-MMM-yyyy", "MMM dd, yyyy",
                            "dd.MM.yyyy", "dd MMM yyyy", "yyyy/MM/dd", "dd-MMMM-yyyy"
                        };

                                if (DateTime.TryParseExact(dateStr, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out extractedDate) ||
                                    DateTime.TryParse(dateStr, out extractedDate))
                                {
                                    jobApplication.OfferLetter = extractedDate.ToString("dd-MMM-yyyy");
                                }
                            }
                        }

                        jobApplications.Add(jobApplication);
                    }

                    if (!jobApplications.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No recruitment approvals available."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = jobApplications
                    });
                }
                else if (approvalType == "Employee Course")
                {
                    var courseRequests = new List<CourseApprovalDetails>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch course data
                        var courseDetails = await _unitOfWork.employeeCourseRepository.GetEmployeeCourseDetailsForApprovalAsync(approval.tblvalueid, token);
                        if (courseDetails == null)
                        {
                            continue; // Skip if course details are not found
                        }

                        courseRequests.Add(courseDetails);
                    }

                    if (!courseRequests.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No employee course approvals available."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = courseRequests
                    });
                }
                else if (approvalType == "CareerPath Task Request")
                {
                    var careerPathRequests = new List<CareerPathApprovalDetails>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch career path data
                        var careerPathDetails = await _unitOfWork.careerProgressRepository.GetEmployeeCareerPathDetailsForApprovalAsync(approval.tblvalueid, token);
                        if (careerPathDetails == null)
                        {
                            continue; // Skip if career path details are not found
                        }

                        careerPathRequests.Add(careerPathDetails);
                    }

                    if (!careerPathRequests.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No career path task approvals available."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = careerPathRequests
                    });
                }
                else if (approvalType == "Resign Request")
                {
                    var resignationRequests = new List<ResignRequestDetailsDTO>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch resignation request data
                        var resignationDetails = await _unitOfWork.resignRequestRepository.GetResignRequestsDetailsEmployee(approval.tblvalueid, companyId);
                        if (resignationDetails == null || !resignationDetails.Any())
                        {
                            continue; // Skip if resignation details are not found
                        }

                        var resignationDetail = resignationDetails.FirstOrDefault();
                        resignationRequests.Add(resignationDetail);
                    }

                    if (!resignationRequests.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No resignation request approvals available."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = resignationRequests
                    });
                }
                else if (approvalType == "Loan Request")
                {
                    var loanRequests = new List<LoanRequestDetailsDTO>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch loan request data
                        var loanDetails = await _unitOfWork.loanManagementRepository.GetLoanRequestsDetails(approval.tblvalueid, companyId, token);
                        if (loanDetails == null || !loanDetails.Any())
                        {
                            continue; // Skip if loan details are not found
                        }

                        var loanDetail = loanDetails.FirstOrDefault();
                        loanRequests.Add(loanDetail);
                    }

                    if (!loanRequests.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No loan request approvals available."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = loanRequests
                    });
                }
                else if (approvalType == "Loan Halt Request")
                {
                    var loanHaltRequests = new List<LoanHaltDetailsDTO>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch loan halt request data
                        var loanHaltDetails = await _unitOfWork.loanManagementRepository.GetLoanHaltDetails(approval.tblvalueid, companyId, token);
                        if (loanHaltDetails == null || !loanHaltDetails.Any())
                        {
                            continue; // Skip if loan halt details are not found
                        }

                        var loanHaltDetail = loanHaltDetails.FirstOrDefault();
                        if (loanHaltDetail == null)
                        {
                            continue;
                        }

                        loanHaltRequests.Add(loanHaltDetail);
                    }

                    if (!loanHaltRequests.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No loan halt request approvals available."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = loanHaltRequests
                    });
                }
                else if (approvalType == "Forecasting")
                {
                    var forecastingRequests = new List<ForecastingApprovalDto>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch forecasting data
                        var forecastingDetails = await _unitOfWork.forecastingRepository.GetForecastingDetailsForApprovalAsync(approval.tblvalueid, token);
                        if (forecastingDetails == null)
                        {
                            continue; // Skip if forecasting details are not found
                        }

                        forecastingRequests.Add(forecastingDetails);
                    }

                    if (!forecastingRequests.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No forecasting approvals available."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = forecastingRequests
                    });
                }
                else if (approvalType == "Requisition")
                {
                    var requisitionCreateRequests = new List<RequisitionDetailsViewModel>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch requisition data
                        var newRequisitions = await _unitOfWork.requisitionRepository.GetRequisitionDetailsByIdAsync(approval.tblvalueid, companyId);
                        if (newRequisitions == null)
                        {
                            continue; // Skip if requisition details are not found
                        }

                        var newRequisitionViewModel = newRequisitions.Adapt<RequisitionDetailsViewModel>(TypeAdapterConfig<Requisition, RequisitionDetailsViewModel>.NewConfig()
                            .Map(dest => dest.InternalBudget,
                                src => src.HiringBudget != null && src.HiringBudget.Any()
                                    ? src.HiringBudget.First().InternalBudget
                                    : 0)
                            .Map(dest => dest.ExternalBudget,
                                src => src.HiringBudget != null && src.HiringBudget.Any()
                                    ? src.HiringBudget.First().ExternalBudget
                                    : 0)
                            .Map(dest => dest.EventBudget,
                                src => src.HiringBudget != null && src.HiringBudget.Any()
                                    ? src.HiringBudget.First().EventBudget
                                    : 0)
                            .Map(dest => dest.QuestionAnswers,
                                src => src.Questions != null
                                    ? src.Questions.ToDictionary(
                                        q => q.Question,
                                        q => q.Answer ?? string.Empty)
                                    : new Dictionary<string, string>())
                            .Map(dest => dest.Status,
                                src => src.Status.ToString())
                            .Config);

                        requisitionCreateRequests.Add(newRequisitionViewModel);
                    }

                    if (!requisitionCreateRequests.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No requisition approvals available."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = requisitionCreateRequests
                    });
                }

                // No other approval types exist, so return an error if approvalType is invalid
                return Json(new
                {
                    success = false,
                    message = "Invalid approval type specified."
                });
            }
            catch (OperationCanceledException ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Operation canceled: {ex.Message}"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"An error occurred: {ex.Message}"
                });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetApprovalLevelList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "", string associatedType = "")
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

                var approvalLevelList = await _unitOfWork.approvalLevelRepository
                    .GetApprovalLevelListAsync(searchquery, companyId, associatedType, token, page, (int)size);

                if (approvalLevelList == null || !approvalLevelList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No approval levels found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.approvalLevelRepository
                    .GetTotalApprovalLevelCountAsync(searchquery, companyId, associatedType, token);

                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = approvalLevelList,
                    totalRecordCount,
                    pageCount
                });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanyStats()
        {
            var companyId = User.GetCompanyId();
            var employeeId = Request.GetEmployeeId();

            // Use GetCountAsync to directly get the count of each entity for the company
            var departmentCount = await _unitOfWork.departmentRepository.GetCountAsync(d => d.CompanyId == companyId);
            var designationCount = await _unitOfWork.designationRepository.GetCountAsync(d => d.CompanyId == companyId);
            var gradeCount = await _unitOfWork.gradeRepostiory.GetCountAsync(g => g.CompanyId == companyId);
            var unitCount = await _unitOfWork.unitRepository.GetCountAsync(u => u.CompanyId == companyId);
            var lineCount = await _unitOfWork.lineRepository.GetCountAsync(l => l.CompanyId == companyId);
            var floorCount = await _unitOfWork.floorRepository.GetCountAsync(f => f.CompanyId == companyId);
            var sectionCount = await _unitOfWork.sectionRepository.GetCountAsync(s => s.CompanyId == companyId);
            var subSectionCount = await _unitOfWork.subSectionRepository.GetCountAsync(ss => ss.CompanyId == companyId);
            var bankCount = await _unitOfWork.bankRepository.GetCountAsync(b => b.CompanyId == companyId);
            var bankBranchCount = await _unitOfWork.bankbranchRepository.GetCountAsync(bb => bb.CompanyId == companyId);
            var stampCount = await _unitOfWork.stampRepository.GetCountAsync(st => st.CompanyId == companyId);
            var busStopCount = await _unitOfWork.busstopRepository.GetCountAsync(bs => bs.CompanyId == companyId);
            var processLockCount = await _unitOfWork.processLockRepository.GetCountAsync(pl => pl.CompanyId == companyId);
            var districtCount = await _unitOfWork.districtRepository.GetCountAsync(d => d.CompanyId == companyId);
            var postOfficeCount = await _unitOfWork.postOfficeRepository.GetCountAsync(po => po.CompanyId == companyId);
            var policeStationCount = await _unitOfWork.policeStationRepository.GetCountAsync(ps => ps.CompanyId == companyId);
            var verificationCount = await _unitOfWork.verificationRepository.GetCountAsync(v => v.CompanyId == companyId);
            var commonDataCount = await _unitOfWork.variableRepository.GetCountAsync(c => c.CompanyId == companyId);
            var emailCount = await _unitOfWork.emailConfigRepository.GetCountAsync(e => e.CompanyId == companyId);
            var documentPrefixCount = await _unitOfWork.documentPrefixRepository.GetCountAsync(dp => dp.CompanyId == companyId);
            var salarysetupCount = await _unitOfWork.salarySetupRepository.GetCountAsync(dp => dp.CompanyId == companyId);
            var approvallevelCount = await _unitOfWork.approvalLevelRepository.GetCountAsync(dp => dp.CompanyId == companyId);
            var approvaldataCount = await _unitOfWork.approvalDataReposiotry
                .GetCountAsync(dp => dp.ApprovaerID == employeeId && dp.Status == Status.Pending);

            var checklistCountQuery = await _unitOfWork.empChecklistAdminRepository
                .Where(e => e.DesignationId != null && e.Designation.CompanyId == companyId);
            var checklistCount = await checklistCountQuery
                .Select(e => e.DesignationId)
                .Distinct()
                .CountAsync();

            var offboardingchecklistCountQuery = await _unitOfWork.OffboardingChecklistRepository
               .Where(e => e.DesignationId != null && e.Designation.CompanyId == companyId);
            var offboardingchecklistCount = await offboardingchecklistCountQuery
                .Select(e => e.DesignationId)
                .Distinct()
                .CountAsync();

            // For ResourceCount (replace with actual condition to filter by companyId)
            var resourceCountQuery = await _unitOfWork.resourceTemplatesRepository
                .Where(r => r.CompanyId == companyId);
            var resourceCount = await resourceCountQuery
                .Select(r => r.DesignationId)  // Assuming ResourceId is the unique identifier
                .Distinct()
                .CountAsync();

            // For AllowanceCount (replace with actual condition to filter by companyId)
            var allowanceCountQuery = await _unitOfWork.allowanceRepository
                .Where(a => a.CompanyId == companyId);
            var allowanceCount = await allowanceCountQuery
                .Select(a => a.TemplateName)  // Assuming AllowanceId is the unique identifier
                .Distinct()
                .CountAsync();

            // For DocumentCount (replace with actual condition to filter by companyId)
            var documentCountQuery = await _unitOfWork.documentTemplateRepository
                .Where(d => d.CompanyId == companyId);
            var documentCount = await documentCountQuery
                .Select(d => d.DesignationId)  // Assuming DocumentId is the unique identifier
                .Distinct()
                .CountAsync();

            var fiscalDayExists = await _unitOfWork.fiscalDayRepository
                       .AnyAsync(fd => fd.CompanyId == companyId);

            var fiscalMonthExists = await _unitOfWork.fiscalMonthRepository
                .AnyAsync(fm => fm.CompanyId == companyId);

            var fiscalCount = (fiscalDayExists && fiscalMonthExists) ? 1 : 0;

            // Create the DTO with the counts
            var companyStats = new CompanyStatsDto
            {
                DepartmentCount = departmentCount,
                DesignationCount = designationCount,
                GradeCount = gradeCount,
                UnitCount = unitCount,
                LineCount = lineCount,
                FloorCount = floorCount,
                SectionCount = sectionCount,
                SubSectionCount = subSectionCount,
                BankCount = bankCount,
                BankBranchCount = bankBranchCount,
                StampCount = stampCount,
                BusStopCount = busStopCount,
                ProcessLockCount = processLockCount,
                DistrictCount = districtCount,
                PostOfficeCount = postOfficeCount,
                PoliceStationCount = policeStationCount,
                ChecklistCount = checklistCount,
                ResourceCount = resourceCount,
                AllowanceCount = allowanceCount,
                DocumentCount = documentCount,
                VerificationCount = verificationCount,
                CommonDataCount = commonDataCount,
                EmailCount = emailCount,
                DocumentPrefixCount = documentPrefixCount,
                FiscalCount = fiscalCount,
                SalarySetupCount = salarysetupCount,
                ApprovallevelCount = approvallevelCount,
                ApprovalDataCount = approvaldataCount,
                OffboardignChecklist = offboardingchecklistCount
            };

            // Return the result as a JSON response or any other format you prefer
            return Json(companyStats);
        }
        [HttpPost]
        public async Task<IActionResult> ApproveOrRejectRequisition([FromBody] ApprovalActionRequest request, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                // Get the approverId
                var approverId = Request.GetEmployeeId();
                if (string.IsNullOrEmpty(approverId))
                {
                    return BadRequest(new { success = false, message = "Approver not found" });
                }

                // Validate status
                if (request.Status != 2 && request.Status != 3)
                {
                    return BadRequest(new { success = false, message = "Invalid status value" });
                }

                // Fetch all approvals related to the TableValueId
                var approvalRecords = await _unitOfWork.approvalDataReposiotry
                    .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                if (approvalRecords == null || !approvalRecords.Any())
                {
                    return NotFound(new { success = false, message = "Approval records not found" });
                }

                // Get the approver's specific record
                var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);
                if (currentApproval == null)
                {
                    return Unauthorized(new { success = false, message = "You are not authorized to approve/reject this request" });
                }

                // Fetch the main table record for requisition details
                var mainTableRecord = await _unitOfWork.requisitionRepository.GetRequisitionDetailsByIdAsync(request.TableValueId, companyId);
                if (mainTableRecord == null)
                {
                    return NotFound(new { success = false, message = "Requisition record not found" });
                }

                if (string.IsNullOrEmpty(companyId))
                {
                    Console.WriteLine("❌ Company ID not found.");
                    return BadRequest(new { success = false, message = "Company ID not found" });
                }

                // Fetch department and designation for emails
                var department = await _unitOfWork.departmentRepository.GetByIdAsync(mainTableRecord.DepartmentId, token);
                var designation = await _unitOfWork.designationRepository.GetByIdAsync(mainTableRecord.PositionId, token);
                //var leaveType = await _unitOfWork.leaveRepository.GetByIdAsync(mainTableRecord.LeaveTypeId, token);

                // If rejected, mark all remaining approvals as rejected
                if (request.Status == 3)
                {
                    foreach (var record in approvalRecords)
                    {
                        record.Status = Core.Enums.Status.Rejected;

                    }

                    await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

                    mainTableRecord.Status = Core.Enums.Status.Rejected;
                    // Save remarks if provided
                    if (!string.IsNullOrEmpty(request.Remarks))
                    {
                        //mainTableRecord.Remarks = request.Remarks;
                    }
                    await _unitOfWork.requisitionRepository.EditAsync(mainTableRecord);

                    //// Send email to HRs for rejection
                    //await SendHrEmailAsync(employeeDetails, mainTableRecord, department, designation, leaveType, "rejected", companyId, token);

                    await _unitOfWork.SaveAsync(token);
                }

                // If approved, check if this is the last approver
                if (request.Status == 2)
                {
                    // Update the current approver's status
                    currentApproval.Status = Core.Enums.Status.Completed;
                    await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
                    await _unitOfWork.SaveAsync(token);

                    // Re-fetch approval records to check completion status
                    var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                        .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                    bool allCompleted = updatedApprovalRecords.All(a => a.Status == Core.Enums.Status.Completed);

                    if (allCompleted)
                    {
                        mainTableRecord.Status = Core.Enums.Status.Approved;
                        await _unitOfWork.requisitionRepository.EditAsync(mainTableRecord);

                        //// Send email to HRs for approval
                        //await SendHrEmailAsync(employeeDetails, mainTableRecord, department, designation, leaveType, "approved", companyId, token);
                        await _unitOfWork.SaveAsync(token);
                    }
                    else
                    {
                        // Fetch approval levels to determine the next approver
                        var approvalLevels = await _unitOfWork.approvalLevelRepository
                            .GetApprovalLevelsByTypeAndCompanyId("Leave Request", companyId, token);

                        // Get the current approver's level order
                        var currentLevel = approvalLevels.FirstOrDefault(al => al.ApproverId == approverId)?.LevelOrder ?? 0;
                        var nextLevel = currentLevel + 1;

                        // Find the next approver(s)
                        var nextApprovals = updatedApprovalRecords
                            .Join(approvalLevels,
                                ad => ad.ApprovaerID,
                                al => al.ApproverId,
                                (ad, al) => new { ApprovalData = ad, ApprovalLevel = al })
                            .Where(x => x.ApprovalLevel.LevelOrder == nextLevel && x.ApprovalData.Status == Core.Enums.Status.Pending)
                            .Select(x => x.ApprovalData);

                        if (nextApprovals.Any())
                        {
                            //    // Send email to the next approver(s)
                            //    await SendNextApproverEmailAsync(nextApprovals, mainTableRecord, employeeDetails, companyId, token);
                        }

                        await _unitOfWork.SaveAsync(token);
                    }
                }

                return Ok(new { success = true, message = "Approval status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> ApproveOrReject([FromBody] List<ApprovalActionRequest> requests, CancellationToken token)
        {
            try
            {
                if (requests == null || !requests.Any())
                {
                    return BadRequest(new { success = false, message = "No requests provided" });
                }

                var approverId = Request.GetEmployeeId();
                if (string.IsNullOrEmpty(approverId))
                {
                    return BadRequest(new { success = false, message = "Approver not found" });
                }

                var results = new List<object>();

                foreach (var request in requests)
                {
                    if (request.Status != 2 && request.Status != 3)
                    {
                        results.Add(new { success = false, tableValueId = request.TableValueId, message = "Invalid status value" });
                        continue;
                    }

                    var approvalRecords = await _unitOfWork.approvalDataReposiotry
                        .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                    if (approvalRecords == null || !approvalRecords.Any())
                    {
                        results.Add(new { success = false, tableValueId = request.TableValueId, message = "Approval records not found" });
                        continue;
                    }

                    var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);
                    if (currentApproval == null)
                    {
                        results.Add(new { success = false, tableValueId = request.TableValueId, message = "You are not authorized to approve/reject this request" });
                        continue;
                    }

                    var mainTableRecord = await _unitOfWork.empLeaveableRepository.GetByTableValueIdAsync(request.TableValueId, token);
                    if (mainTableRecord == null)
                    {
                        results.Add(new { success = false, tableValueId = request.TableValueId, message = "Leave record not found" });
                        continue;
                    }

                    var employeeDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(mainTableRecord.EmployeeId, token);
                    if (employeeDetails == null)
                    {
                        results.Add(new { success = false, tableValueId = request.TableValueId, message = "Employee not found" });
                        continue;
                    }

                    var companyId = mainTableRecord.CompanyId;
                    if (string.IsNullOrEmpty(companyId))
                    {
                        results.Add(new { success = false, tableValueId = request.TableValueId, message = "Company ID not found" });
                        continue;
                    }

                    var department = await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, token);
                    var designation = await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, token);
                    var leaveType = await _unitOfWork.leaveRepository.GetByIdAsync(mainTableRecord.LeaveTypeId, token);

                    // NEW: Variable to hold who rejected (only used when rejecting)
                    string rejectedBy = null;

                    // --------------------
                    // If REJECTED
                    // --------------------
                    if (request.Status == 3)
                    {
                        // Fetch the person who is rejecting (current approver)
                        var rejectorDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(approverId, token);
                        if (rejectorDetails != null)
                        {
                            rejectedBy = $"{rejectorDetails.FirstName} {rejectorDetails.LastName} ({rejectorDetails.EmployeeCode})";
                        }
                        else
                        {
                            rejectedBy = "Approver";
                        }

                        foreach (var record in approvalRecords)
                        {
                            record.Status = Core.Enums.Status.Rejected;
                        }
                        await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

                        mainTableRecord.LeaveStatus = Core.Enums.Status.Rejected;
                        if (!string.IsNullOrEmpty(request.Remarks))
                        {
                            mainTableRecord.Remarks = request.Remarks;
                        }
                        await _unitOfWork.empLeaveableRepository.EditAsync(mainTableRecord);

                        // Emails with rejectedBy info
                        await SendEmployeeEmailAsync(employeeDetails, mainTableRecord, "rejected", companyId, rejectedBy, token);
                        await SendHrEmailAsync(employeeDetails, mainTableRecord, department, designation, leaveType, "rejected", companyId, rejectedBy, token);

                        await _unitOfWork.SaveAsync(token);
                        results.Add(new { success = true, tableValueId = request.TableValueId, message = "Request rejected successfully" });
                        continue;
                    }

                    // --------------------
                    // If APPROVED
                    // --------------------
                    if (request.Status == 2)
                    {
                        currentApproval.Status = Core.Enums.Status.Completed;
                        await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
                        await _unitOfWork.SaveAsync(token);

                        var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                            .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                        bool allCompleted = updatedApprovalRecords.All(a => a.Status == Core.Enums.Status.Completed);

                        if (allCompleted)
                        {
                            mainTableRecord.LeaveStatus = Core.Enums.Status.Approved;
                            await _unitOfWork.empLeaveableRepository.EditAsync(mainTableRecord);

                            if (leaveType?.IsLieuType != true)
                            {
                                var leaveBalance = _unitOfWork.empLeaveBalanceRepository.FindWhere(
                                    u => u.EmpId == mainTableRecord.EmployeeId &&
                                         u.LeaveTypeId == mainTableRecord.LeaveTypeId &&
                                         u.CompanyId == mainTableRecord.CompanyId);

                                if (leaveBalance != null)
                                {
                                    if (mainTableRecord.TotalDays > leaveBalance.Available)
                                    {
                                        results.Add(new { success = false, tableValueId = request.TableValueId, message = "Not enough available balance." });
                                        continue;
                                    }
                                    leaveBalance.Available -= mainTableRecord.TotalDays;
                                    leaveBalance.Used += mainTableRecord.TotalDays;
                                    await _unitOfWork.empLeaveBalanceRepository.EditAsync(leaveBalance);
                                }
                            }

                            await SendEmployeeEmailAsync(employeeDetails, mainTableRecord, "approved", companyId, null, token);
                            await SendHrEmailAsync(employeeDetails, mainTableRecord, department, designation, leaveType, "approved", companyId, null, token);

                            if (!string.IsNullOrEmpty(mainTableRecord.DeskLookByEmployeeId))
                            {
                                var deskLookAfterDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(mainTableRecord.DeskLookByEmployeeId, token);
                                if (deskLookAfterDetails != null)
                                {
                                    await SendDeskLookAfterEmailAsync(deskLookAfterDetails, employeeDetails, mainTableRecord, companyId, token);
                                }
                            }
                            await _unitOfWork.SaveAsync(token);
                        }
                        else
                        {
                            var nextApprovers = await _unitOfWork.approvalDataReposiotry.GetNextApproversAsync(
                                request.TableValueId, "Leave Request", companyId, approverId, token);

                            if (nextApprovers.Any())
                            {
                                await SendNextApproverEmailAsync(nextApprovers, mainTableRecord, employeeDetails, companyId, token);
                            }
                            await _unitOfWork.SaveAsync(token);
                        }

                        results.Add(new { success = true, tableValueId = request.TableValueId, message = "Approval status updated successfully" });
                    }
                }

                return Ok(new { success = true, results });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }

        private async Task SendEmployeeEmailAsync(
            EmpListResponseDTO employee,
            EmpLeaveAvail leave,
            string action,
            string companyId,
            string rejectedBy = null,  // New parameter
            CancellationToken token = default)
        {
            if (string.IsNullOrEmpty(employee.PrimaryEmail))
            {
                Console.WriteLine($"Employee {employee.FirstName} {employee.LastName} has no primary email.");
                return;
            }

            var leaveType = await _unitOfWork.leaveRepository.GetByIdAsync(leave.LeaveTypeId, token);

            string deskLookAfterInfo = "None";
            if (!string.IsNullOrEmpty(leave.DeskLookByEmployeeId))
            {
                var deskLookAfterDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leave.DeskLookByEmployeeId, token);
                if (deskLookAfterDetails != null)
                {
                    deskLookAfterInfo = $"{deskLookAfterDetails.FirstName} {deskLookAfterDetails.LastName} ({deskLookAfterDetails.EmployeeCode})";
                }
            }

            string subject = $"Your Leave Request Has Been {action.ToUpper()}";

            var messageBuilder = new StringBuilder();
            messageBuilder.AppendLine("<div style='font-family: Arial, sans-serif; line-height: 1.6;'>");
            messageBuilder.AppendLine($"<p>Dear {employee.FirstName},</p>");

            if (action == "approved")
            {
                messageBuilder.AppendLine("<p>Congratulations! Your leave request has been <strong>approved</strong>.</p>");
            }
            else if (action == "rejected")
            {
                messageBuilder.AppendLine("<p>We regret to inform you that your leave request has been <strong>rejected</strong>.</p>");
                messageBuilder.AppendLine($"<p style='color: #d32f2f; font-weight: bold;'>Rejected by: {rejectedBy ?? "Approver"}</p>");

                if (!string.IsNullOrEmpty(leave.Remarks))
                {
                    messageBuilder.AppendLine($"<p><strong>Reason:</strong> {System.Web.HttpUtility.HtmlEncode(leave.Remarks)}</p>");
                }
            }

            messageBuilder.AppendLine("<p><strong>Leave Details:</strong></p>");
            messageBuilder.AppendLine("<ul style='padding-left: 20px;'>");
            messageBuilder.AppendLine($"<li><strong>Leave Type:</strong> {leaveType?.LeaveName ?? "N/A"}</li>");
            messageBuilder.AppendLine($"<li><strong>From Date:</strong> {leave.FromDate:dd MMM yyyy}</li>");
            messageBuilder.AppendLine($"<li><strong>To Date:</strong> {leave.ToDate:dd MMM yyyy}</li>");
            messageBuilder.AppendLine($"<li><strong>Total Days:</strong> {leave.TotalDays}</li>");
            messageBuilder.AppendLine($"<li><strong>Desk Look-After:</strong> {deskLookAfterInfo}</li>");
            if (action != "rejected" && !string.IsNullOrEmpty(leave.Remarks))
            {
                messageBuilder.AppendLine($"<li><strong>Remarks:</strong> {System.Web.HttpUtility.HtmlEncode(leave.Remarks)}</li>");
            }
            messageBuilder.AppendLine("</ul>");

            messageBuilder.AppendLine("<hr style='border: 1px solid #eee; margin: 20px 0;' />");
            messageBuilder.AppendLine("<p style='color: #666; font-size: 12px;'>This is a system-generated email. For queries, contact your manager or HR.</p>");
            messageBuilder.AppendLine("</div>");

            string emailBody = messageBuilder.ToString();

            try
            {
                await _emailComService.SendEmailFromCompanyAsync(companyId, employee.PrimaryEmail, subject, emailBody);
                Console.WriteLine($"Email sent to employee {employee.FirstName} {employee.LastName} - Leave {action}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send email to employee: {ex.Message}");
            }
        }

        private async Task SendNextApproverEmailAsync(IEnumerable<ApprovalData> nextApprovals, EmpLeaveAvail leave, EmpListResponseDTO employee, string companyId, CancellationToken token)
        {
            // Fetch employee department and designation
            var department = await _unitOfWork.departmentRepository.GetByIdAsync(employee.DepartmentId, token);
            var designation = await _unitOfWork.designationRepository.GetByIdAsync(employee.DesignationId, token);
            var leaveType = await _unitOfWork.leaveRepository.GetByIdAsync(leave.LeaveTypeId, token);

            // Fetch desk look-after employee details, if specified
            string deskLookAfterInfo = "None";
            if (!string.IsNullOrEmpty(leave.DeskLookByEmployeeId))
            {
                var deskLookAfterDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leave.DeskLookByEmployeeId, token);
                if (deskLookAfterDetails != null)
                {
                    deskLookAfterInfo = $"{deskLookAfterDetails.FirstName} {deskLookAfterDetails.LastName} ({deskLookAfterDetails.EmployeeCode})";
                }
                else
                {
                    Console.WriteLine($"❌ Failed to fetch desk look-after employee details for ID: {leave.DeskLookByEmployeeId}");
                }
            }

            // Generate base URL dynamically
            string baseUrl = $"{Request.Scheme}://{Request.Host}";

            foreach (var approval in nextApprovals)
            {
                var approverDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(approval.ApprovaerID, token);
                if (approverDetails == null)
                {
                    Console.WriteLine($"❌ Failed to fetch approver details for ID: {approval.ApprovaerID}");
                    continue;
                }

                if (string.IsNullOrEmpty(approverDetails.PrimaryEmail))
                {
                    Console.WriteLine($"❌ Approver {approverDetails.FirstName} {approverDetails.LastName} has no primary email.");
                    continue;
                }

                // Fetch approval level for query parameters
                var approvalLevel = await _unitOfWork.approvalLevelRepository
                    .GetApprovalLevelsByTypeAndCompanyId("Leave Request", companyId, token)
                    .ContinueWith(t => t.Result.FirstOrDefault(al => al.ApproverId == approval.ApprovaerID), token);

                if (approvalLevel == null)
                {
                    Console.WriteLine($"❌ Approval level not found for approver ID: {approval.ApprovaerID}");
                    continue;
                }

                // Generate approval link
                string approverLink = Url.Action("ApprovingList", "Administration", new
                {
                    type = approvalLevel.ApprovalType,
                    associateType = approvalLevel.AssociatedType,
                    associateId = approvalLevel.AssociatedId,
                    associateName = approvalLevel.AssociatedName
                }, protocol: null);

                approverLink = $"{baseUrl.TrimEnd('/')}{approverLink}";

                string subject = "Leave Approval Request - Action Required";
                StringBuilder messageBuilder = new StringBuilder();
                messageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
                messageBuilder.AppendLine($"<p>Dear {approverDetails.FirstName},</p>");
                messageBuilder.AppendLine("<p>The following leave request requires your approval:</p>");
                messageBuilder.AppendLine("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse;'>");
                messageBuilder.AppendLine("<tr>");
                messageBuilder.AppendLine("<th>Employee</th><th>Department</th><th>Designation</th><th>Leave Type</th><th>From Date</th><th>To Date</th><th>Days</th><th>Desk Look-After</th><th>Remarks</th>");
                messageBuilder.AppendLine("</tr>");
                messageBuilder.AppendLine("<tr>");
                messageBuilder.AppendLine($"<td>{employee.FirstName} {employee.LastName} ({employee.EmployeeCode})</td>");
                messageBuilder.AppendLine($"<td>{department?.DeptName ?? "N/A"}</td>");
                messageBuilder.AppendLine($"<td>{designation?.DesigName ?? "N/A"}</td>");
                messageBuilder.AppendLine($"<td>{leaveType?.LeaveName ?? "N/A"}</td>");
                messageBuilder.AppendLine($"<td>{leave.FromDate:dd MMM yyyy}</td>");
                messageBuilder.AppendLine($"<td>{leave.ToDate:dd MMM yyyy}</td>");
                messageBuilder.AppendLine($"<td>{leave.TotalDays}</td>");
                messageBuilder.AppendLine($"<td>{deskLookAfterInfo}</td>");
                messageBuilder.AppendLine($"<td>{leave.Remarks ?? "None"}</td>");
                messageBuilder.AppendLine("</tr>");
                messageBuilder.AppendLine("</table>");
                messageBuilder.AppendLine("<p><strong>Action Required:</strong> Please log in to the System to approve or reject this request.</p>");
                messageBuilder.AppendLine($"<p><a href='{approverLink}'>Approve or Reject</a></p>");
                messageBuilder.AppendLine("<p>This is a system generated email. Please contact your reporting manager or HR team for any questions</p>");
                messageBuilder.AppendLine("</div>");

                string emailBody = messageBuilder.ToString();

                try
                {
                    await _emailComService.SendEmailFromCompanyAsync(companyId, approverDetails.PrimaryEmail, subject, emailBody);
                    Console.WriteLine($"✅ Email sent to approver {approverDetails.FirstName} {approverDetails.LastName} for leave request.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to send email to approver {approverDetails.FirstName} {approverDetails.LastName}: {ex.Message}");
                }
            }
        }

        private async Task SendDeskLookAfterEmailAsync(EmpListResponseDTO deskLookAfter, EmpListResponseDTO employee, EmpLeaveAvail leave, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(deskLookAfter.PrimaryEmail))
            {
                Console.WriteLine($"❌ Desk Look After {deskLookAfter.FirstName} {deskLookAfter.LastName} has no primary email.");
                return;
            }

            // Fetch leave type
            var leaveType = await _unitOfWork.leaveRepository.GetByIdAsync(leave.LeaveTypeId, token);

            // Fetch department and designation for the employee
            var department = await _unitOfWork.departmentRepository.GetByIdAsync(employee.DepartmentId, token);
            var designation = await _unitOfWork.designationRepository.GetByIdAsync(employee.DesignationId, token);

            string subject = "Desk Look After Responsibility Notification";
            StringBuilder messageBuilder = new StringBuilder();
            messageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
            messageBuilder.AppendLine($"<p>Dear {deskLookAfter.FirstName},</p>");
            messageBuilder.AppendLine($"<p>You have been assigned to look after the desk of {employee.FirstName} {employee.LastName} during their approved leave.</p>");
            messageBuilder.AppendLine("<p><strong>Leave Details:</strong></p>");
            messageBuilder.AppendLine("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse;'>");
            messageBuilder.AppendLine("<tr>");
            messageBuilder.AppendLine("<th>Employee</th><th>Department</th><th>Designation</th><th>Leave Type</th><th>From Date</th><th>To Date</th><th>Days</th><th>Remarks</th>");
            messageBuilder.AppendLine("</tr>");
            messageBuilder.AppendLine("<tr>");
            messageBuilder.AppendLine($"<td>{employee.FirstName} {employee.LastName} ({employee.EmployeeCode})</td>");
            messageBuilder.AppendLine($"<td>{department?.DeptName ?? "N/A"}</td>");
            messageBuilder.AppendLine($"<td>{designation?.DesigName ?? "N/A"}</td>");
            messageBuilder.AppendLine($"<td>{leaveType?.LeaveName ?? "N/A"}</td>");
            messageBuilder.AppendLine($"<td>{leave.FromDate:dd MMM yyyy}</td>");
            messageBuilder.AppendLine($"<td>{leave.ToDate:dd MMM yyyy}</td>");
            messageBuilder.AppendLine($"<td>{leave.TotalDays}</td>");
            messageBuilder.AppendLine($"<td>{leave.Remarks ?? "None"}</td>");
            messageBuilder.AppendLine("</tr>");
            messageBuilder.AppendLine("</table>");
            messageBuilder.AppendLine("<p><strong>Action Required:</strong> Please ensure you cover the responsibilities of the employee during their absence.</p>");
            messageBuilder.AppendLine("<p>This is a system generated email. Please contact your reporting manager or HR team for any questions</p>");
            messageBuilder.AppendLine("</div>");

            string emailBody = messageBuilder.ToString();

            try
            {
                await _emailComService.SendEmailFromCompanyAsync(companyId, deskLookAfter.PrimaryEmail, subject, emailBody);
                Console.WriteLine($"✅ Email sent to desk look after {deskLookAfter.FirstName} {deskLookAfter.LastName} for leave request.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to send email to desk look after {deskLookAfter.FirstName} {deskLookAfter.LastName}: {ex.Message}");
            }
        }

        private async Task SendHrEmailAsync(
            EmpListResponseDTO employee,
            EmpLeaveAvail leave,
            Department department,
            Designation designation,
            Leave leaveType,
            string action,
            string companyId,
            string rejectedBy = null,  // New parameter
            CancellationToken token = default)
        {
            var hrMappings = await _unitOfWork.empHrMailRepository.GetByEmployeeIdAsync(employee.Id, token);
            if (hrMappings == null || !hrMappings.Any())
            {
                Console.WriteLine($"No HRs found for employee ID: {employee.Id}");
                return;
            }

            string deskLookAfterInfo = "None";
            if (!string.IsNullOrEmpty(leave.DeskLookByEmployeeId))
            {
                var deskLookAfterDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leave.DeskLookByEmployeeId, token);
                if (deskLookAfterDetails != null)
                {
                    deskLookAfterInfo = $"{deskLookAfterDetails.FirstName} {deskLookAfterDetails.LastName} ({deskLookAfterDetails.EmployeeCode})";
                }
            }

            string subject = $"Leave Request {action.ToUpper()} - {employee.FirstName} {employee.LastName} ({employee.EmployeeCode})";

            foreach (var hrMapping in hrMappings)
            {
                var hrDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(hrMapping.HRId, token);
                if (hrDetails == null || string.IsNullOrEmpty(hrDetails.PrimaryEmail)) continue;

                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine("<div style='font-family: Arial, sans-serif; line-height: 1.6;'>");
                messageBuilder.AppendLine($"<p>Dear {hrDetails.FirstName},</p>");
                messageBuilder.AppendLine($"<p>A leave request has been <strong>{action}</strong>:</p>");

                if (action == "rejected" && !string.IsNullOrEmpty(rejectedBy))
                {
                    messageBuilder.AppendLine($"<p style='background:#ffebee; padding:10px; border-left:4px solid #d32f2f;'><strong>Rejected by:</strong> {rejectedBy}</p>");
                }

                messageBuilder.AppendLine("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse: collapse; width:100%; font-size:14px;'>");
                messageBuilder.AppendLine("<tr style='background:#f5f5f5;'><th style='padding:10px;'>Field</th><th style='padding:10px;'>Details</th></tr>");
                messageBuilder.AppendLine($"<tr><td><strong>Employee</strong></td><td>{employee.FirstName} {employee.LastName} ({employee.EmployeeCode})</td></tr>");
                messageBuilder.AppendLine($"<tr><td><strong>Department</strong></td><td>{department?.DeptName ?? "N/A"}</td></tr>");
                messageBuilder.AppendLine($"<tr><td><strong>Designation</strong></td><td>{designation?.DesigName ?? "N/A"}</td></tr>");
                messageBuilder.AppendLine($"<tr><td><strong>Leave Type</strong></td><td>{leaveType?.LeaveName ?? "N/A"}</td></tr>");
                messageBuilder.AppendLine($"<tr><td><strong>From</strong></td><td>{leave.FromDate:dd MMM yyyy}</td></tr>");
                messageBuilder.AppendLine($"<tr><td><strong>To</strong></td><td>{leave.ToDate:dd MMM yyyy}</td></tr>");
                messageBuilder.AppendLine($"<tr><td><strong>Days</strong></td><td>{leave.TotalDays}</td></tr>");
                messageBuilder.AppendLine($"<tr><td><strong>Desk Look-After</strong></td><td>{deskLookAfterInfo}</td></tr>");
                if (!string.IsNullOrEmpty(leave.Remarks))
                {
                    messageBuilder.AppendLine($"<tr><td><strong>Remarks</strong></td><td>{System.Web.HttpUtility.HtmlEncode(leave.Remarks)}</td></tr>");
                }
                messageBuilder.AppendLine("</table><br/>");

                messageBuilder.AppendLine("<p style='color:#666; font-size:12px;'>This is a system-generated notification. No action required.</p>");
                messageBuilder.AppendLine("</div>");

                try
                {
                    await _emailComService.SendEmailFromCompanyAsync(companyId, hrDetails.PrimaryEmail, subject, messageBuilder.ToString());
                    Console.WriteLine($"HR email sent to {hrDetails.FirstName} {hrDetails.LastName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to send HR email: {ex.Message}");
                }
            }
        }
        //[HttpPost]
        //public async Task<IActionResult> SaveCommonData([FromBody] VariableData model, CancellationToken token)
        //{
        //    if (model == null)
        //    {
        //        return BadRequest(new { error = true, message = "Invalid Common data" });
        //    }

        //    try
        //    {
        //        // Get CompanyId and CreatedByUserId from claims
        //        var companyId = User.GetCompanyId();
        //        var userId = User.GetUserId();

        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return BadRequest(new { error = true, message = "CompanyId is missing" });
        //        }

        //        // Check if the Type is not "Overtime Range"
        //        if (model.Type.ToLower() != "overtime range")
        //        {
        //            var existingGrade = await _unitOfWork.variableRepository.SingleOrDefaultAsync(
        //                g => g,
        //                token,
        //                predicate: g =>
        //                    g.CompanyId == companyId &&
        //                    g.Type.ToLower() == model.Type.ToLower() &&  // Check for the same Type
        //                    g.Value.ToLower() == model.Value.ToLower() && // Check for the same Value
        //                    g.Id != model.Id // Exclude the current grade when updating
        //            );

        //            if (existingGrade != null)
        //            {
        //                return BadRequest(new { error = true, message = "A Value with this Type already exists in the company" });
        //            }
        //        }

        //        // Set CompanyId and CreatedByUserId
        //        model.CompanyId = companyId;

        //        if (!string.IsNullOrEmpty(model.Id))
        //        {
        //            // Update existing entry
        //            await _unitOfWork.variableRepository.EditAsync(model);
        //            await _unitOfWork.SaveAsync(token);
        //            return Ok(new { error = false, message = "Updated successfully", value = model.Value, id = model.Id });
        //        }
        //        else
        //        {
        //            // Create new entry
        //            model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
        //            await _unitOfWork.variableRepository.AddAsync(model);
        //            await _unitOfWork.SaveAsync(token);
        //            return Ok(new { error = false, message = "Saved successfully", value = model.Value, id = model.Id });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception and handle it as necessary
        //        return StatusCode(500, new { error = true, message = "An error occurred while processing your request." });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> SaveCommonData([FromBody] VariableData model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Common data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Audit logging setup
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = !string.IsNullOrWhiteSpace(model.Id) && model.Id != "0" && model.Id != Guid.Empty.ToString();

                VariableData entityToSave;

                if (isUpdate)
                {
                    entityToSave = await _unitOfWork.variableRepository.GetByIdAsync(model.Id, token);
                    if (entityToSave == null)
                    {
                        return NotFound(new { error = true, message = "Record not found" });
                    }

                    oldDetached = System.Text.Json.JsonSerializer.Deserialize<VariableData>(
                        System.Text.Json.JsonSerializer.Serialize(entityToSave, jsonOptions), jsonOptions
                    );


                    entityToSave.Type = model.Type;
                    entityToSave.Value = model.Value;
                    entityToSave.Value1 = model.Value1;
                    entityToSave.Value2 = model.Value2;
                    entityToSave.Value3 = model.Value3;
                    entityToSave.Value4 = model.Value4;
                    entityToSave.Value5 = model.Value5;
                    entityToSave.Value6 = model.Value6;
                    entityToSave.Value7 = model.Value7;
                    entityToSave.Value8 = model.Value8;
                    entityToSave.LocalName = model.LocalName;
                    entityToSave.Order = model.Order;
                    entityToSave.CountryId = model.CountryId;
                    entityToSave.DateUpdated = DateTime.UtcNow;

                }
                else
                {
                    model.Id = Guid.NewGuid().ToString();
                    entityToSave = model;
                }

                // Check if the Type is not "Overtime Range"
                if (entityToSave.Type.ToLower() != "overtime range")
                {
                    var existingGrade = await _unitOfWork.variableRepository.SingleOrDefaultAsync(
                        g => g,
                        token,
                        predicate: g =>
                            g.CompanyId == companyId &&
                            g.Type.ToLower() == entityToSave.Type.ToLower() &&
                            g.Value.ToLower() == entityToSave.Value.ToLower() &&
                            g.Id != entityToSave.Id
                    );

                    if (existingGrade != null)
                    {
                        return BadRequest(new { error = true, message = "A Value with this Type already exists in the company" });
                    }
                }

                entityToSave.CompanyId = companyId;

                if (isUpdate)
                {
                    await _unitOfWork.variableRepository.EditAsync(entityToSave);
                }
                else
                {
                    await _unitOfWork.variableRepository.AddAsync(entityToSave);
                }

                await _unitOfWork.SaveAsync(token);


                var newDetached = System.Text.Json.JsonSerializer.Deserialize<VariableData>(
                    System.Text.Json.JsonSerializer.Serialize(entityToSave, jsonOptions), jsonOptions
                );

                // Audit log insert
                await InsertIntoAuditLog(
                    tableName: "VariableData",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"Type: {entityToSave.Type ?? "N/A"} | Value: {entityToSave.Value ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
                );

                return Ok(new { error = false, message = isUpdate ? "Updated successfully" : "Saved successfully", value = entityToSave.Value, id = entityToSave.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while processing your request.", detail = ex.Message });
            }
        }
        [AllowAnonymous]
        public async Task<JsonResult> GetCommonData(
     CancellationToken token,
     string fromDate = "",
     string toDate = "",
     int page = 1,
     decimal size = 5,
     string searchquery = "",
     string type = "") // New parameter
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

                var gradeList = await _unitOfWork.variableRepository.GetCommonDataListAsync(
                    searchquery, companyId, token, page, (int)size, type);

                if (gradeList == null || !gradeList.Any())
                {
                    return Json(new
                    {
                        success = true,
                        data = new List<object>(),
                        totalRecordCount = 0,
                        pageCount = 0
                    });
                }

                var totalRecordCount = await _unitOfWork.variableRepository.GetTotalRecordCountAsync(
                    searchquery, companyId, token, type);

                var pageCount = size <= 0 ? 1 : (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = gradeList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (OperationCanceledException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                return Json(new { success = false, message = "An error occurred while fetching data." });
            }
        }

        //[HttpGet]
        //[AllowAnonymous]
        //public async Task<IActionResult> DeleteCommonData(string commondataid, CancellationToken token)
        //{
        //    try
        //    {
        //        await _unitOfWork.variableRepository.RemoveAsync(commondataid);
        //        await _unitOfWork.SaveAsync(token);
        //        return Ok(new { success = "1", msg = "Deleted Successfully" });
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteCommonData(string commondataid, CancellationToken token)
        {
            try
            {
                // Fetch the existing common data for audit
                var existingData = await _unitOfWork.variableRepository.GetByIdAsync(commondataid, token);
                if (existingData == null)
                {
                    return NotFound(new { success = "0", msg = "Common data not found" });
                }

                // Audit logging setup 
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = System.Text.Json.JsonSerializer.Deserialize<VariableData>(
                    System.Text.Json.JsonSerializer.Serialize(existingData, jsonOptions), jsonOptions
                );


                await _unitOfWork.variableRepository.RemoveAsync(commondataid);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "VariableData",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"CommonDataId: {commondataid} | Type: {existingData.Type ?? "N/A"} | Value: {existingData.Value ?? "N/A"}"
                );

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchBankBranchByBank(string searchTerm, string bankId, string selectedValue, CancellationToken token)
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

                // If bankId is null or empty, return an empty list
                if (string.IsNullOrEmpty(bankId))
                {
                    return Json(new
                    {
                        success = true,
                        message = "No Option Is Available."
                    });
                }

                var bankBranches = await _unitOfWork.bankbranchRepository.GetAllBankBranchByBank(searchTerm, bankId, companyId, selectedValue, token);

                return Ok(bankBranches);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteApprovallevel(
            string approvallevelid,
            string approvalType,
            string associatedType,
            string associatedId,
            int levelOrder,
            CancellationToken token)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(approvallevelid) || string.IsNullOrEmpty(approvalType) || string.IsNullOrEmpty(associatedType))
                {
                    return BadRequest(new { success = "0", msg = "Invalid input parameters" });
                }

                // Get CompanyId from user claims
                var companyId = User.FindFirst("CompanyId")?.Value;
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = "0", msg = "Company ID is required" });
                }

                // Get the approval level record
                var approvalLevel = await _unitOfWork.approvalLevelRepository.GetByIdAsync(approvallevelid, token);
                if (approvalLevel == null)
                {
                    return NotFound(new { success = "0", msg = "Approval level not found" });
                }

                // Check if higher levels exist (top-down deletion)
                var hasHigherApprovalLevel = await _unitOfWork.approvalLevelRepository.AnyAsync(
                    al => al.ApprovalType == approvalType
                        && al.AssociatedType == associatedType
                        && (associatedId == null || al.AssociatedId == associatedId)
                        && al.CompanyId == companyId
                        && al.LevelOrder > levelOrder,
                    token);

                if (hasHigherApprovalLevel)
                {
                    return BadRequest(new { success = "0", msg = "Cannot delete: Lower approval levels exist. Delete them first." });
                }

                var hasHigherSubApprovalLevel = await _unitOfWork.subapprovalLevelRepository.AnyAsync(
                    sal => sal.ApprovalType == approvalType
                        && sal.AssociatedType == associatedType
                        && (associatedId == null || sal.AssociatedId == associatedId)
                        && sal.CompanyId == companyId
                        && sal.LevelOrder > levelOrder,
                    token);

                if (hasHigherSubApprovalLevel)
                {
                    return BadRequest(new { success = "0", msg = "Cannot delete: Higher sub-approval levels exist. Delete them first." });
                }

                // Delete matching ApprovalLevel records
                var approvalLevels = await _unitOfWork.approvalLevelRepository.GetByConditionAsync(
                    al => al.Id == approvallevelid
                        && al.ApprovalType == approvalType
                        && al.AssociatedType == associatedType
                        && (associatedId == null || al.AssociatedId == associatedId)
                        && al.CompanyId == companyId
                        && al.ApproverId == approvalLevel.ApproverId
                        && al.LevelOrder == levelOrder,
                    token);

                foreach (var level in approvalLevels)
                {
                    await _unitOfWork.approvalLevelRepository.RemoveAsync(level.Id);
                }

                // Delete matching SubApprovalLevel records
                var subApprovalLevels = await _unitOfWork.subapprovalLevelRepository.GetByConditionAsync(
                    sal => sal.ApprovalType == approvalType
                        && sal.AssociatedType == associatedType
                        && (associatedId == null || sal.AssociatedId == associatedId)
                        && sal.CompanyId == companyId
                        && sal.ApproverId == approvalLevel.ApproverId
                        && sal.LevelOrder == levelOrder,
                    token);

                foreach (var subLevel in subApprovalLevels)
                {
                    await _unitOfWork.subapprovalLevelRepository.RemoveAsync(subLevel.Id);
                }

                // Save changes
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = "0", msg = "An error occurred while deleting the approval level: " + ex.Message });
            }
        }



        [HttpPost]
        public async Task<IActionResult> SaveResourceTemplates([FromForm] List<ResourceTemplateDto> models, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return BadRequest(new { error = true, message = "Invalid resource template data" });
            }

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { error = true, message = "Company or user information is missing" });
            }

            try
            {
                // Process and validate files
                foreach (var model in models)
                {
                    if (string.IsNullOrEmpty(model.ResourceName))
                    {
                        return BadRequest(new { error = true, message = "Resource Name is required" });
                    }

                    // Only require file for new templates
                    if (string.IsNullOrEmpty(model.Id) && model.File == null)
                    {
                        return BadRequest(new { error = true, message = "Document is required for new templates" });
                    }

                    // Process file if provided
                    if (model.File != null)
                    {
                        string folder = "Media/ResourceTemplates";
                        model.DocumentFilePath = _fileService.FileUploadProcessing(model.File, folder);
                    }
                }

                await _unitOfWork.resourceTemplatesRepository.AddOrUpdateRangeAsync(models, companyId, userId, token);

                return Ok(new { error = false, message = "Resource templates saved successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = true, message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { error = true, message = "An error occurred while saving resource templates" });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeletEmpResource(string resourceid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.empResourcesRepository.SoftDeleteAsync(resourceid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetResourceTemplatesByDesignation(CancellationToken token, string searchquery = "", int page = 1, decimal size = 5)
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

                var resourceTemplatesGrouped = await _unitOfWork.resourceTemplatesRepository.GetResourceTemplatesByDesignationAsync(searchquery, companyId, token, page, (int)size);

                if (resourceTemplatesGrouped == null || !resourceTemplatesGrouped.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No resource templates found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.resourceTemplatesRepository.GetTotalResourceRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = resourceTemplatesGrouped,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        //[AllowAnonymous]
        //public async Task<JsonResult> GetResourceTemplatesByDesignation(CancellationToken token, string searchquery = "")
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

        //        var resourceTemplatesGrouped = await _unitOfWork.resourceTemplatesRepository.GetResourceTemplatesByDesignationAsync(searchquery, companyId, token);

        //        if (resourceTemplatesGrouped == null || !resourceTemplatesGrouped.Any())
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No resource templates found for the specified Company ID."
        //            });
        //        }

        //        return Json(new
        //        {
        //            success = true,
        //            data = resourceTemplatesGrouped
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //}

        [AllowAnonymous]
        public async Task<JsonResult> GetResourceTemplates(string designationId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(designationId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Designation ID."
                    });
                }

                var resourceTemplates = await _unitOfWork.resourceTemplatesRepository.GetResourceTemplatesAsync(designationId, token);

                if (resourceTemplates == null || !resourceTemplates.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No resource templates found for the specified Designation ID."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = resourceTemplates
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteResourceTemplatesByDesignationId(string designationId, CancellationToken token)
        {
            try
            {
                // Ensure the designation ID is valid and provided
                if (string.IsNullOrEmpty(designationId))
                {
                    return BadRequest(new { success = false, msg = "Designation ID is required" });
                }

                // Get all resource templates for the given designationId
                var resourceTemplates = await _unitOfWork.resourceTemplatesRepository.GetResourceTemplatesByDesignationIdAsync(designationId, token);

                // If no resource templates are found, return an error message
                if (resourceTemplates == null || !resourceTemplates.Any())
                {
                    return NotFound(new { success = false, msg = "No resource templates found for the specified designation" });
                }

                // Remove all resource templates for the given designationId
                await _unitOfWork.resourceTemplatesRepository.RemoveRangeAsync(resourceTemplates);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, msg = "All resource templates under the designation have been deleted successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception (for debugging purposes) and return a generic error message
                // You can log the exception to your log system here
                return StatusCode(500, new { success = false, msg = "An error occurred while deleting the resource templates", error = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteAllowanceTemplatesByTemplateName(string templateName, CancellationToken token)
        {
            try
            {
                // Ensure the template name is valid and provided
                if (string.IsNullOrEmpty(templateName))
                {
                    return BadRequest(new { success = false, msg = "Template Name is required" });
                }

                // Get all allowance templates for the given template name
                var allowanceTemplates = await _unitOfWork.allowanceRepository.GetAllowanceTemplatesByTemplateNameAsync(templateName, token);

                // If no allowance templates are found, return an error message
                if (allowanceTemplates == null || !allowanceTemplates.Any())
                {
                    return NotFound(new { success = false, msg = "No allowance templates found for the specified template name" });
                }

                // Remove all allowance templates with the given template name
                await _unitOfWork.allowanceRepository.RemoveRangeAsync(allowanceTemplates);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, msg = "All allowance templates with the specified name have been deleted successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception and return a generic error message
                return StatusCode(500, new { success = false, msg = "An error occurred while deleting the allowance templates", error = ex.Message });
            }
        }

        public IActionResult DocPrefix()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }


        [AllowAnonymous]
        [HttpGet]
        public IActionResult DocPrefixCreation(int id = 0)
        {
            if (id == 0)
            {
                ViewBag.ActionType = "Create";
            }
            else
            {
                ViewBag.ActionType = "Edit";
            }

            ViewBag.Id = id;

            var dateformat = new List<SelectListItem>
            {
                new SelectListItem { Text = "dd/MM/yyyy", Value = "dd/MM/yyyy" },
                //new SelectListItem { Text = "DD/MM/YY", Value = "DD/MM/YY" },
                new SelectListItem { Text = "dd/MMM/yy", Value = "dd/MMM/yy" }
            };

            var dateformatList = new SelectList(dateformat, "Value", "Text");
            ViewData["dateformat"] = dateformatList;

            var monthformat = new List<SelectListItem>
            {
                new SelectListItem { Text = "MM/yyyy", Value = "MM/yyyy" },
                new SelectListItem { Text = "MM/yy", Value = "MM/yy" },
                //new SelectListItem { Text = "MMM/yy", Value = "MMM/yy" }
            };

            var monthformatList = new SelectList(monthformat, "Value", "Text");
            ViewData["monthformat"] = monthformatList;

            var yearformat = new List<SelectListItem>
            {
                new SelectListItem { Text = "yyyy", Value = "yyyy" },
                new SelectListItem { Text = "yy", Value = "yy" }
            };

            var yearformatList = new SelectList(yearformat, "Value", "Text");
            ViewData["yearformat"] = yearformatList;

            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult EditDocPrefix(string id)
        {
            ViewBag.ActionType = "Edit";

            ViewBag.Id = id;

            var dateformat = new List<SelectListItem>
            {
                new SelectListItem { Text = "dd/MM/yyyy", Value = "dd/MM/yyyy" },
                //new SelectListItem { Text = "DD/MM/YY", Value = "DD/MM/YY" },
                new SelectListItem { Text = "dd/MMM/yy", Value = "dd/MMM/yy" }
            };

            var dateformatList = new SelectList(dateformat, "Value", "Text");
            ViewData["dateformat"] = dateformatList;

            var monthformat = new List<SelectListItem>
            {
                new SelectListItem { Text = "MM/yyyy", Value = "MM/yyyy" },
                new SelectListItem { Text = "MM/yy", Value = "MM/yy" },
                //new SelectListItem { Text = "MMM/yy", Value = "MMM/yy" }
            };

            var monthformatList = new SelectList(monthformat, "Value", "Text");
            ViewData["monthformat"] = monthformatList;

            var yearformat = new List<SelectListItem>
            {
                new SelectListItem { Text = "yyyy", Value = "yyyy" },
                new SelectListItem { Text = "yy", Value = "yy" }
            };

            var yearformatList = new SelectList(yearformat, "Value", "Text");
            ViewData["yearformat"] = yearformatList;

            return View("DocPrefixCreation");
        }

        [AllowAnonymous]
        public JsonResult GetDocType()
        {
            var companyId = User.GetCompanyId();
            ViewBag.CompanyId = companyId;

            var doctype = _unitOfWork.docTypeRepository.GetAll()
                .Select(x => new
                {
                    x.Id,
                    x.DocType
                });
            return Json(doctype);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> DocumentPrefixCreation([FromBody] DocPrefixModel model, CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            ViewBag.CompanyId = companyId;
            var userId = User.GetUserId();
            ViewBag.UserId = userId;

            model.CompanyId = companyId;

            if (model.Id == null)
            {
                try
                {
                    model.Id = Guid.NewGuid().ToString();
                    model.CreatedByUserId = userId;
                    await _unitOfWork.documentPrefixRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);

                    return Json(new { error = false, message = "Document prefix saved successfully" });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, values = ex.Message.ToString() });
                }
            }
            else
            {
                model.UpdateByUserId = userId;
                DocPrefixModel? oldData = _unitOfWork.documentPrefixRepository
                    .GetAll()
                    .Where(x => x.Id == model.Id)
                    .AsNoTracking()
                    .FirstOrDefault();

                if (oldData == null)
                {
                    return Json(new { error = true, message = "Document prefix not found in the database" });
                }
                model.CreatedByUserId = oldData.CreatedByUserId;
                model.FirstDocNo = oldData.FirstDocNo;
                if (model.Format == oldData.Format)
                {
                    model.LastGeneratedCode = oldData.LastGeneratedCode;
                }
                else
                {
                    model.LastGeneratedCode = null;
                }
                await _unitOfWork.documentPrefixRepository.EditAsync(model);
                await _unitOfWork.SaveAsync(token);

                return Json(new { error = false, message = "Document prefix Updated successfully" });
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult GetDocPrefixDetails(string id)
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                var data = _unitOfWork.documentPrefixRepository.GetAll()
                                                        .AsQueryable()
                                                        .Where(x => x.CompanyId == companyId && x.Id == id && x.IsDelete == false)
                                                        .Include(x => x.vDocTypes)
                                                        .Select(x => new
                                                        {
                                                            Id = x.Id,
                                                            x.DocTypeId,
                                                            x.LastDocNo,
                                                            x.YearSuffix,
                                                            x.MonthSuffix,
                                                            x.DateSuffix,
                                                            x.Format,
                                                            x.DocPrefix,
                                                            x.IsManual
                                                        })
                                                        .FirstOrDefault();

                return Json(new { Success = 1, error = false, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { Success = 0, ex = ex.InnerException?.InnerException?.Message ?? ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult GetDocPrefixList()
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;

                var data = _unitOfWork.documentPrefixRepository.GetAll()
                                                        .Where(x => x.CompanyId == companyId)
                                                        .Include(x => x.vDocTypes)
                                                        .Select(x => new
                                                        {
                                                            Id = x.Id,
                                                            DocPrefix = x.DocPrefix,
                                                            DocType = x.vDocTypes.DocType,
                                                            LastDocNo = x.LastDocNo
                                                        }).OrderByDescending(x => x.Id)
                                                        .ToList();

                return Json(new { Success = 1, error = false, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { Success = 0, ex = ex.InnerException?.InnerException?.Message ?? ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> InactiveDocPrefix(string Id, CancellationToken token)
        {
            try
            {
                var data = _unitOfWork.documentPrefixRepository.GetAll().Where(x => x.Id == Id).FirstOrDefault();

                await _unitOfWork.documentPrefixRepository.RemoveAsync(data);
                await _unitOfWork.SaveAsync(token);

                return Json(new { success = "1", msg = "Deleted Successfully" });
            }
            catch
            {
                return Json(new { success = "0", msg = "Occuring error while deleting" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchAllowanceTemplate(string searchTerm, string selectedValue, CancellationToken token)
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

                // Fetch unique Allowance Templates
                var allowanceTemplates = await _unitOfWork.allowanceRepository.GetUniqueAllowanceTemplates(searchTerm, companyId, selectedValue, token);

                return Ok(allowanceTemplates);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        //Turag

        [HttpPost]
        public async Task<IActionResult> SaveDocumentTemplates([FromBody] List<DocumentTemplate> models, CancellationToken token)
        {
            if (models == null || !models.Any() || models.Any(m => string.IsNullOrEmpty(m.DesignationId) || m.DocumentName == null || !m.DocumentName.Any()))
            {
                return BadRequest(new { error = true, message = "Invalid Document Template data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                foreach (var model in models)
                {
                    // Set CompanyId and CreatedByUserId for each template
                    model.CompanyId = companyId;
                    model.CreatedByUserId = userId;

                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        // Update existing entry
                        await _unitOfWork.documentTemplateRepository.EditAsync(model);
                    }
                    else
                    {
                        // Create new entry
                        model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                        await _unitOfWork.documentTemplateRepository.AddAsync(model);
                    }
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Templates saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while processing the request." });
            }
        }

        [AllowAnonymous]
        public async Task<IActionResult> GetDocumentTemplateList(CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            // Validate input
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Invalid company ID." });
            }

            // Fetch all document templates by company
            var documentTemplates = await _unitOfWork.documentTemplateRepository
                .GetAllDocumentTemplatesByCompanyAsync(companyId, token);

            if (documentTemplates == null || !documentTemplates.Any())
            {
                return Json(new { success = false, message = "No document templates found for the specified company." });
            }

            // Map data to DTO
            var result = documentTemplates.Select(group => new DocumentGroupedByTemplateDTO
            {
                DesignationId = group.DesignationId,
                DesignationName = group.DesignationName, // Include DesignationName
                IsRequired = group.DocumentTemplates.Any(d => d.IsRequired),
                DocumentTemplates = group.DocumentTemplates
                    .Select(template => new DocumentDTO
                    {
                        DocumentName = template.DocumentName,
                        IsRequired = template.IsRequired
                    }).ToList()
            }).ToList();

            return Json(new { success = true, data = result });
        }

        [AllowAnonymous]
        public async Task<IActionResult> GetDocumentTemplatesByDesignation(string designationId, CancellationToken token)
        {
            var companyId = User.GetCompanyId();

            // Validate inputs
            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(designationId))
            {
                return Json(new { success = false, message = "Invalid company ID or designation ID." });
            }

            // Fetch document templates by company and designation
            var documentTemplates = await _unitOfWork.documentTemplateRepository
                .GetDocumentTemplatesByCompanyAndDesignationAsync(companyId, designationId, token);

            if (documentTemplates == null || !documentTemplates.Any())
            {
                return Json(new { success = false, message = "No document templates found for the specified designation." });
            }

            // Map data to DTO
            var result = new DocumentGroupedByDesignationDTO
            {
                DesignationId = documentTemplates.First().DesignationId,
                DesignationName = documentTemplates.First().Designation?.DesigName,
                IsRequired = documentTemplates.Any(d => d.IsRequired),
                DocumentTemplates = documentTemplates.Select(template => new DocumentDTO
                {
                    Id = template.Id,
                    DocumentName = template.DocumentName,
                    IsRequired = template.IsRequired
                }).ToList()
            };

            return Json(new { success = true, data = result });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteDocumentTemplatesByDesignationId(string designationId, CancellationToken token)
        {
            try
            {
                // Ensure the designation ID is valid
                if (string.IsNullOrEmpty(designationId))
                {
                    return BadRequest(new { success = false, msg = "Designation ID is required" });
                }

                // Get all document templates for the given designationId
                var documentTemplates = await _unitOfWork.documentTemplateRepository
                    .GetDocumentTemplatesByDesignationIdAsync(designationId, token);

                // If no document templates are found, return an error message
                if (documentTemplates == null || !documentTemplates.Any())
                {
                    return NotFound(new { success = false, msg = "No document templates found for the specified designation" });
                }

                // Remove all document templates for the given designationId
                await _unitOfWork.documentTemplateRepository.RemoveRangeAsync(documentTemplates);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, msg = "All document templates under the designation have been deleted successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception and return a generic error message
                return StatusCode(500, new { success = false, msg = "An error occurred while deleting the document templates", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSalarySetupByCompanyId(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                var salarySetup = await _unitOfWork.salarySetupRepository.GetByConditionAsync(s => s.CompanyId == companyId, token);
                if (salarySetup == null || !salarySetup.Any())
                {
                    return NotFound(new { error = true, message = "Salary setup not found" });
                }

                return Ok(new { error = false, salarySetup = salarySetup.FirstOrDefault() });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred" });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetCountryCurrencies()
        {
            var countriesQuery = await _unitOfWork.countryRepository.Where(c => c.IsActive);
            var currencies = countriesQuery
                .Select(c => new
                {
                    c.CurrencyName,
                    c.CurrencySymbol,
                    c.CurrencyShortName
                })
                .ToList();

            return Json(currencies);
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrencySymbol(string currencyName, CancellationToken token)
        {
            if (string.IsNullOrEmpty(currencyName))
            {
                return BadRequest(new { error = true, message = "Currency name is required" });
            }

            try
            {
                var currencyData = await _unitOfWork.countryRepository.SingleOrDefaultAsync(
                    c => new { Symbol = c.CurrencySymbol, Name = c.CurrencyName, ShortName = c.CurrencyShortName },
                    token,
                    predicate: c => c.IsActive && c.CurrencyName == currencyName
                );

                if (currencyData == null)
                {
                    return NotFound(new { error = true, message = "Currency not found" });
                }

                return Ok(new
                {
                    error = false,
                    symbol = currencyData.Symbol ?? "",
                    currencyName = currencyData.Name,
                    shortName = currencyData.ShortName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while retrieving currency data" });
            }
        }





        [HttpPost]
        public async Task<IActionResult> SaveSalarySetup([FromBody] SalarySetup model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid salary setup data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    model.DateUpdated = DateTime.UtcNow;
                    await _unitOfWork.salarySetupRepository.EditAsync(model);
                }
                else
                {
                    model.Id = Guid.NewGuid().ToString();
                    model.DateAdded = DateTime.UtcNow;
                    await _unitOfWork.salarySetupRepository.AddAsync(model);
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Salary setup saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveOffboardingChecklistAdmin([FromBody] OffboardingChecklistRequest request, CancellationToken token)
        {
            if (request == null || string.IsNullOrEmpty(request.DesignationId) || request.Checklists == null || !request.Checklists.Any())
            {
                return BadRequest(new { error = true, message = "Invalid or empty Checklist data" });
            }

            try
            {
                var companyId = request.CompanyId;  // Get CompanyId from the request
                var userId = request.UserId;        // Get CreatedByUserId from the request

                var models = new List<OffboardingChecklist>();

                foreach (var checklist in request.Checklists)
                {
                    foreach (var task in checklist.Tasks)
                    {
                        models.Add(new OffboardingChecklist
                        {
                            Id = Guid.NewGuid().ToString(), // Generate a new ID
                            Title = checklist.Title,
                            Task = task,
                            DesignationId = request.DesignationId,
                            CompanyId = companyId,  // Save CompanyId
                            CreatedByUserId = userId,        // Save CreatedByUserId
                            Notes = checklist.Notes,  // Save Notes
                            PointofContact = checklist.PointofContact,  // Save Point of Contact
                            PocEmail = checklist.PocEmail  // Save POC Email
                        });
                    }
                }

                // Add all the new models to the repository
                await _unitOfWork.OffboardingChecklistRepository.AddRangeAsync(models);

                // Save all changes to the database
                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Tasks saved successfully" });
            }
            catch (Exception ex)
            {
                // Log exception details for debugging
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetOffboardingCheckList(CancellationToken token, string fromDate = "", string toDate = "", string searchquery = "")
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

                var checklistsGrouped = await _unitOfWork.OffboardingChecklistRepository.GetOffBoardingCheckListAsync(searchquery, companyId, token);

                if (checklistsGrouped == null || !checklistsGrouped.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No checklists found for the specified Company ID."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = checklistsGrouped
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteDepartmentOffBoardingCheckList(string deptchecklist, CancellationToken token)
        {
            try
            {
                // Ensure the department ID is valid and provided
                if (string.IsNullOrEmpty(deptchecklist))
                {
                    return BadRequest(new { success = false, msg = "Department ID is required" });
                }

                // Get all tasks for the given departmentId (deptchecklist in this case)
                var departmentChecklist = await _unitOfWork.OffboardingChecklistRepository.GetAllByDepartmentIdAsync(deptchecklist, token);

                // If no tasks are found for the department, return an error message
                if (departmentChecklist == null || !departmentChecklist.Any())
                {
                    return NotFound(new { success = false, msg = "No tasks found for the specified department" });
                }

                // Remove the department's checklist (all related tasks)
                await _unitOfWork.OffboardingChecklistRepository.RemoveRangeAsync(departmentChecklist);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, msg = "All tasks under the department have been deleted successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception (for debugging purposes) and return a generic error message
                // You can log the exception to your log system here
                return StatusCode(500, new { success = false, msg = "An error occurred while deleting the tasks", error = ex.Message });
            }
        }

        public async Task<IActionResult> DepartmentOffboardingChecklistCheckList(string designationId, string companyId)
        {
            ViewBag.UserId = User.GetUserId();
            // Validate the inputs
            if (string.IsNullOrEmpty(designationId) || string.IsNullOrEmpty(companyId))
            {
                // Return a JSON response with an error message (useful for debugging, but typically not displayed to the user)
                return Json(new { success = false, message = "Invalid department or company ID." });
            }

            // Get the department checklist from your repository
            var departmentChecklist = await _unitOfWork.OffboardingChecklistRepository.GetDesignationOffboardingCheckListAsync(designationId, companyId, CancellationToken.None);

            // Check if the checklist is null
            if (departmentChecklist == null)
            {
                // Return a JSON response with an error message if no checklist is found
                return Json(new { success = false, message = "No checklist found for the specified Department." });
            }

            // If data exists, return the view and pass the checklist data to the view
            return View(departmentChecklist);
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetDesignationOffboardingChecklist(string designationId, string companyId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(designationId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Designation or company ID."
                    });
                }

                var designationChecklist = await _unitOfWork.OffboardingChecklistRepository.GetDesignationOffboardingCheckListAsync(designationId, companyId, token);

                if (designationChecklist == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "No checklist found for the specified Designation ID."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = designationChecklist
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteOffboardingChecklistTasks([FromBody] List<string> checklistIds, CancellationToken token)
        {
            if (checklistIds == null || !checklistIds.Any())
            {
                return BadRequest(new { success = "0", msg = "No IDs provided for deletion" });
            }

            try
            {
                foreach (var checklistId in checklistIds)
                {
                    await _unitOfWork.OffboardingChecklistRepository.RemoveAsync(checklistId);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                return StatusCode(500, new { success = "0", msg = "An error occurred while deleting tasks", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployeeOffboardingChecklistAdmin([FromBody] UpdateEmployeeOffboardingChecklistRequest request, CancellationToken token)
        {
            if (request == null || string.IsNullOrEmpty(request.DesignationId) || request.Checklists == null || !request.Checklists.Any())
            {
                return BadRequest(new { error = true, message = "Invalid or empty Checklist data" });
            }

            try
            {
                foreach (var checklist in request.Checklists)
                {
                    if (string.IsNullOrEmpty(checklist.Id) || checklist.Id == "0") // Add new checklist
                    {
                        var newChecklist = new OffboardingChecklist
                        {
                            Id = Guid.NewGuid().ToString(),
                            Title = checklist.Title,
                            Task = checklist.Tasks,
                            Notes = checklist.Notes,
                            PointofContact = checklist.PointofContact,
                            PocEmail = checklist.PocEmail,
                            DesignationId = request.DesignationId,
                            CompanyId = request.CompanyId,
                            CreatedByUserId = request.UserId
                        };

                        await _unitOfWork.OffboardingChecklistRepository.AddAsync(newChecklist);
                    }
                    else // Update existing checklist
                    {
                        var existingItem = await _unitOfWork.OffboardingChecklistRepository
                            .GetByIdAsync(checklist.Id, token);

                        if (existingItem != null)
                        {
                            existingItem.Title = checklist.Title;
                            existingItem.Task = checklist.Tasks;
                            existingItem.Notes = checklist.Notes;
                            existingItem.PointofContact = checklist.PointofContact;
                            existingItem.PocEmail = checklist.PocEmail;

                            await _unitOfWork.OffboardingChecklistRepository.EditAsync(existingItem);
                        }
                        else
                        {
                            return NotFound(new { error = true, message = $"Item with ID {checklist.Id} not found" });
                        }
                    }
                }

                // Save all changes
                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Tasks updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteAllowanceVariable(string allowancevariableid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.allowanceVariableRepository.RemoveAsync(allowancevariableid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetNextAllowanceSerial(string allowanceType, string basedOn, CancellationToken token = default)
        {
            try
            {
                int type = int.Parse(allowanceType);
                int basedOnValue = int.Parse(basedOn);

                // Get current company ID
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { error = true, message = "Company ID not found" });
                }

                // Define range based on both allowanceType and basedOn
                int startRange, endRange;

                if (basedOnValue == 0) // Salary
                {
                    startRange = type == 0 ? 1 : 11;  // Addition: 1-10, Deduction: 11-20
                    endRange = type == 0 ? 10 : 20;
                }
                else // Attendance
                {
                    startRange = type == 0 ? 21 : 31; // Addition: 21-30, Deduction: 31-40
                    endRange = type == 0 ? 30 : 40;
                }

                // Filter by company ID in addition to other criteria
                var usedSerials = (await _unitOfWork.allowanceVariableRepository
                .Where(a => a.CompanyId == companyId &&
                            a.AType == (AllowanceType)type &&
                            a.BasedOn == (BasedOn)basedOnValue &&
                            a.Serial >= startRange &&
                            a.Serial <= endRange))
                .Select(a => a.Serial)
                .ToList();

                // Find the first gap in the sequence
                int nextSerial = startRange;
                while (nextSerial <= endRange)
                {
                    if (!usedSerials.Contains(nextSerial))
                    {
                        // Found a gap
                        break;
                    }
                    nextSerial++;
                }

                // If we've reached the end of the range without finding a gap,
                // we'll use the start of the range
                if (nextSerial > endRange)
                {
                    nextSerial = startRange;
                }

                return Json(new { serialNumber = nextSerial });
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = $"An error occurred: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveAllowanceVariable([FromBody] AllowanceVariable model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid AllowanceVariable data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Check for duplicate Name or Serial within the same company
                var existingAllowanceVariable = await _unitOfWork.allowanceVariableRepository.SingleOrDefaultAsync(
                    a => a,
                    token,
                    predicate: a =>
                        a.CompanyId == companyId &&
                        (a.Name.ToLower() == model.Name.ToLower() || a.Serial == model.Serial) &&
                        a.Id != model.Id // Exclude the current record when updating
                );

                if (existingAllowanceVariable != null)
                {
                    return BadRequest(new { error = true, message = "An AllowanceVariable with the same Name or Serial already exists in this company." });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.allowanceVariableRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.allowanceVariableRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return StatusCode(500, new { error = true, message = "An error occurred while processing the request." });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetAllowanceVariableList(CancellationToken token, string searchQuery = "", int page = 1, decimal size = 5)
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

                var allowanceVariableList = await _unitOfWork.allowanceVariableRepository.GetAllowanceVariableListAsync(searchQuery, companyId, token, page, (int)size);

                if (allowanceVariableList == null || !allowanceVariableList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No allowance variables found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.allowanceVariableRepository.GetTotalRecordCountAsync(searchQuery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the allowance variable list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = allowanceVariableList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetDeductionAllowance(CancellationToken token, string searchQuery = "")
        {
            try
            {
                var companyId = User.GetCompanyId();
                //companyId = "e9f5604f-9829-4399-9b0d-fec74950b328";
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var allAllowanceVariables = await _unitOfWork.allowanceVariableRepository.GetAllowanceVariableListAsync(searchQuery, companyId, token, 1, int.MaxValue);

                // Filter for deductions and transform the data
                var deductionAllowances = allAllowanceVariables
                    .Where(x => x.AType == AllowanceType.deductions)
                    .Select(allowance => new
                    {
                        Name = allowance.Name,
                        ShortName = allowance.ShortName,
                        Type = allowance.AType,
                        Column = GetDeductionalFieldName(allowance.Serial ?? 0)
                    })
                    .ToList();

                if (!deductionAllowances.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No deduction allowances found."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = deductionAllowances
                });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetAdditionAllowance(CancellationToken token, string searchQuery = "")
        {
            try
            {
                var companyId = User.GetCompanyId();
                //companyId = "e9f5604f-9829-4399-9b0d-fec74950b328";
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var allAllowanceVariables = await _unitOfWork.allowanceVariableRepository.GetAllowanceVariableListAsync(searchQuery, companyId, token, 1, int.MaxValue);

                // Filter for deductions and transform the data
                var additionAllowances = allAllowanceVariables
                    .Where(x => x.AType == AllowanceType.additions)
                    .Select(allowance => new
                    {
                        Name = allowance.Name,
                        ShortName = allowance.ShortName,
                        Type = allowance.AType,
                        Column = GetAdditionalFieldName(allowance.Serial ?? 0)
                    })
                    .ToList();

                if (!additionAllowances.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No deduction allowances found."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = additionAllowances
                });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string GetDeductionalFieldName(int serial)
        {
            if (serial >= 11 && serial <= 20)
            {
                int fieldNumber = serial - 10; // 11 becomes 1, 12 becomes 2, etc.
                return $"allowded{fieldNumber}";
            }
            else if (serial >= 31 && serial <= 40)
            {
                int fieldNumber = serial - 30; // 31 becomes 1, 32 becomes 2, etc.
                return $"attnallowded{fieldNumber}";
            }

            return string.Empty;
        }

        private string GetAdditionalFieldName(int serial)
        {
            if (serial >= 1 && serial <= 10)
            {
                int fieldNumber = serial; // 1 becomes 1, 2 becomes 2, etc.
                return $"allowadd{fieldNumber}";
            }
            else if (serial >= 21 && serial <= 30)
            {
                int fieldNumber = serial - 20; // 31 becomes 1, 22 becomes 2, etc.
                return $"attnallowadd{fieldNumber}";
            }

            return string.Empty;
        }

        [HttpGet]
        public async Task<IActionResult> SearchAllowanceVariable(string searchTerm, string selectedvalue, CancellationToken token)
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

                var allowances = await _unitOfWork.allowanceVariableRepository.GetAllAllowanceVariables(searchTerm, companyId, selectedvalue, token);

                return Ok(allowances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchEmployeeChecklistAdmin(string searchTerm, string selectedvalue, CancellationToken token)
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

                var checklistAdmins = await _unitOfWork.empChecklistAdminRepository
                    .GetAllEmployeeChecklistAdmins(searchTerm, companyId, selectedvalue, token);

                return Ok(checklistAdmins);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> SearchResourceTemplates(string searchTerm, string selectedValue, CancellationToken token)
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

                var resourceTemplates = await _unitOfWork.resourceTemplatesRepository
                    .GetAllResourceTemplates(searchTerm, companyId, selectedValue, token);

                return Ok(resourceTemplates);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> RecruitmentApproveOrReject([FromBody] List<ApprovalActionRequest> requests, CancellationToken token)
        {
            try
            {
                // Get the approverId
                var approverId = Request.GetEmployeeId();
                var comId = User.GetCompanyId();
                if (string.IsNullOrEmpty(approverId))
                {
                    return BadRequest(new { success = false, message = "Approver not found" });
                }

                var results = new List<object>(); // To store the result of each request processing

                foreach (var request in requests)
                {
                    try
                    {
                        // Fetch all approvals related to the TableValueId
                        var approvalRecords = await _unitOfWork.approvalDataReposiotry
                            .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                        if (approvalRecords == null || !approvalRecords.Any())
                        {
                            results.Add(new { tableValueId = request.TableValueId, success = false, message = "Approval records not found" });
                            continue;
                        }

                        // Get the approver's specific record
                        var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);

                        if (currentApproval == null)
                        {
                            results.Add(new { tableValueId = request.TableValueId, success = false, message = "You are not authorized to approve/reject this request" });
                            continue;
                        }

                        // Update the status of the approver
                        currentApproval.Status = (Status)request.Status;
                        await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);

                        var offerLetterId = await _unitOfWork.recruitmentVariableRepository.SingleOrDefaultAsync(
                            selector: u => u.Id, token, predicate: u => u.Type == "Offerletter");

                        var offerLetterStatus = new ApplicantApplicationStatus();

                        var application = await _unitOfWork.applicantRepository.GetJobApplicationById(request.TableValueId, token);
                        if (application != null)
                        {
                            offerLetterStatus = await _unitOfWork.applicantApplicationRepository.SingleOrDefaultAsync(
                                selector: u => u,
                                token,
                                predicate: u => u.ApplicantId == application.ApplicantId && u.RecruitmentVarId == offerLetterId && u.JobPostId == application.JobPostId);

                        }

                        // If rejected, mark all remaining approvals as rejected
                        if (request.Status == 3)
                        {
                            foreach (var record in approvalRecords)
                            {
                                record.Status = Status.Rejected;
                            }

                            await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

                            if (offerLetterStatus != null)
                            {
                                offerLetterStatus.Status = Status.Rejected;
                            }

                            results.Add(new { tableValueId = request.TableValueId, success = true, message = "Request rejected successfully" });
                        }
                        // If approved, check if this is the last approver
                        else if (request.Status == 2)
                        {
                            currentApproval.Status = Status.Completed;
                            await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);


                            var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                                .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                            bool allCompleted = updatedApprovalRecords.All(a => a.Status == Status.Completed);

                            if (allCompleted)
                            {

                                if (offerLetterStatus != null)
                                {
                                    offerLetterStatus.Status = Status.Completed;
                                }
                                var emp = new Employee();
                                emp.Id = Guid.NewGuid().ToString();

                                string pattern = @"\b(\d{1,2}[-/.]\d{1,2}[-/.]\d{4}|\d{4}[-/.]\d{2}[-/.]\d{2}|\d{1,2}-[A-Za-z]{3}-\d{4}|\b[A-Za-z]{3} \d{1,2}, \d{4}|\d{1,2} [A-Za-z]+ \d{4})\b";
                                Match match = Regex.Match(application?.OfferLetter, pattern);

                                if (match.Success)
                                {
                                    string dateStr = match.Value;
                                    DateTime extractedDate;

                                    string[] formats = {
        "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd", "dd-MMM-yyyy", "MMM dd, yyyy",
        "dd.MM.yyyy", "dd MMM yyyy", "yyyy/MM/dd", "dd-MMMM-yyyy"
    };

                                    if (DateTime.TryParseExact(dateStr, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out extractedDate) ||
                                        DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out extractedDate))
                                    {
                                        emp.JoiningDate = extractedDate.ToUniversalTime();
                                    }
                                }


                                emp.FirstName = application.Name;
                                emp.PrimaryEmail = application.Email;
                                emp.PrimaryMNo = application.PhoneNumber;
                                emp.CompanyId = comId;
                                emp.EmpUserId = application.ApplicantId;
                                emp.EmpSkill = application.Skills;
                                emp.PhotoPath = application.PhotoPath;
                                emp.JobTitle = application.ApplyingPosition;
                                emp.IsActive = true;
                                emp.IsDelete = false;
                                emp.DateAdded = DateTime.UtcNow;
                                emp.CreatedByUserId = approverId;
                                emp.DesignationId = application?.JobPost?.DesignationId;
                                emp.DepartmentId = application?.JobPost?.Designation?.DepartmentId;

                                await _unitOfWork.employeeRepository.AddAsync(emp);

                                var milestones = await _unitOfWork.applicantApplicationRepository.GetByConditionAsync(
                                    u => u.ApplicantId == application.ApplicantId && u.JobPostId == application.JobPostId, token);
                                foreach (var milestone in milestones)
                                {
                                    milestone.Status = Status.Approved;
                                    await _unitOfWork.applicantApplicationRepository.EditAsync(milestone);
                                }

                            }



                            results.Add(new { tableValueId = request.TableValueId, success = true, message = "Approval status updated successfully" });
                        }
                        else
                        {
                            results.Add(new { tableValueId = request.TableValueId, success = true, message = "Approval status updated successfully" });
                        }
                    }
                    catch (Exception ex)
                    {
                        results.Add(new { tableValueId = request.TableValueId, success = false, message = $"Error processing request: {ex.Message}" });
                    }
                }
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = true, results = results });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAttendanceLeaveSetupByCompanyId(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                var setupList = await _unitOfWork.attendanceAndLeaveSetupRepository.GetByConditionAsync(s => s.CompanyId == companyId, token);

                if (setupList == null || !setupList.Any())
                {
                    return NotFound(new { error = true, message = "Attendance setup not found" });
                }

                return Ok(new { error = false, data = setupList.FirstOrDefault() });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveAttendanceLeaveSetup([FromBody] AttendanceAndLeaveSetup model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid attendance setup data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Validation
                if (model.IsELAllowed && (!model.ElTimeFrame.HasValue || model.ElTimeFrame <= 0))
                {
                    return BadRequest(new { error = true, message = "Earned Leave Time Frame must be a positive number of days." });
                }

                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    model.DateUpdated = DateTime.UtcNow;
                    await _unitOfWork.attendanceAndLeaveSetupRepository.EditAsync(model);
                }
                else
                {
                    model.Id = Guid.NewGuid().ToString();
                    model.DateAdded = DateTime.UtcNow;
                    await _unitOfWork.attendanceAndLeaveSetupRepository.AddAsync(model);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Attendance setup saved successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> GetAttendanceStatusVariableData(CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            try
            {
                var data = await _unitOfWork.variableRepository.GetAttendanceStatusDataAsync(companyId);

                return Json(new { error = false, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateVariableData([FromBody] VariableData model)
        {
            try
            {
                bool success = await _unitOfWork.variableRepository.UpdateVariableDataAsync(model);

                if (!success)
                {
                    return Json(new { error = true, message = "Record not found" });
                }

                return Json(new { error = false, message = "Updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddVariableData([FromBody] VariableData model)
        {
            try
            {
                bool success = await _unitOfWork.variableRepository.AddVariableDataAsync(model);

                if (!success)
                {
                    return Json(new { error = true, message = "Record already exists" });
                }

                return Json(new { error = false, message = "Added successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetOvertimeSettingsSetupByCompanyId(string searchterm, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                var setupList = await _unitOfWork.overtimeSettingsRepository.GetByConditionAsync(s => s.CompanyId == companyId, token);

                // if (setupList == null || !setupList.Any())
                // {
                //     return NotFound(new { error = true, message = "Attendance setup not found" });
                // }

                return Ok(new { error = false, data = setupList.FirstOrDefault() });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveOvertimeSettings([FromBody] OvertimeSettings model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid attendance setup data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                // Fetch existing settings if available
                OvertimeSettings existingSettings = await _unitOfWork.overtimeSettingsRepository.GetOvertimeSettingsAsync(companyId);

                if (existingSettings != null)
                {
                    model.Id = existingSettings.Id;
                    model.DateUpdated = DateTime.UtcNow;
                    await _unitOfWork.overtimeSettingsRepository.EditAsync(model);
                }
                else
                {
                    model.DateAdded = DateTime.UtcNow;
                    await _unitOfWork.overtimeSettingsRepository.AddAsync(model);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Attendance setup saved successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        /// modification to employee assignation to overtime settings
        [HttpPost]
        public async Task<IActionResult> AssignMultipleEmployeeOvertime([FromForm] AssignMultipleOvertimeRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "Invalid data provided", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
                }

                if (string.IsNullOrEmpty(request.EmployeeIds) || string.IsNullOrEmpty(request.OvertimeData))
                {
                    return BadRequest(new { success = false, message = "Employee IDs and overtime data are required" });
                }

                // Deserialize using Newtonsoft.Json
                var employeeIds = JsonConvert.DeserializeObject<List<string>>(request.EmployeeIds);
                var overtimeData = JsonConvert.DeserializeObject<EmpOvertime>(request.OvertimeData);

                if (employeeIds == null || !employeeIds.Any())
                {
                    return BadRequest(new { success = false, message = "No employees selected" });
                }

                if (overtimeData == null)
                {
                    return BadRequest(new { success = false, message = "Invalid overtime data" });
                }

                var processedOvertimes = new List<EmpOvertime>();

                // Process each employee ID
                foreach (var employeeId in employeeIds)
                {
                    var existingOvertime = await _unitOfWork.overtimeSettingsRepository.GetEmpOvertimeByEmployeeIdAsync(employeeId);

                    if (existingOvertime != null)
                    {
                        // Update existing record
                        existingOvertime.CompanyId = User.GetCompanyId();
                        existingOvertime.UpdateByUserId = User.GetUserId();
                        existingOvertime.IsFixed = overtimeData.IsFixed;
                        existingOvertime.OtAmount = overtimeData.OtAmount;
                        existingOvertime.OtFormula = overtimeData.OtFormula;
                        existingOvertime.OtColumnFormula = overtimeData.OtColumnFormula;
                        existingOvertime.EffectiveActiveDate = overtimeData.IsOtActive ? overtimeData.EffectiveActiveDate : null;
                        existingOvertime.EffectiveInactiveDate = !overtimeData.IsOtActive ? overtimeData.EffectiveInactiveDate : null;
                        existingOvertime.IsOtActive = overtimeData.IsOtActive;
                        var updatedOvertime = await _unitOfWork.overtimeSettingsRepository.UpdateEmpOvertimeAsync(existingOvertime);
                        processedOvertimes.Add(updatedOvertime);
                    }
                    else
                    {
                        // Create new record
                        var newOvertime = new EmpOvertime
                        {
                            EmployeeId = employeeId,
                            IsFixed = overtimeData.IsFixed,
                            OtAmount = overtimeData.OtAmount,
                            OtFormula = overtimeData.OtFormula,
                            OtColumnFormula = overtimeData.OtColumnFormula,
                            EffectiveActiveDate = overtimeData.IsOtActive ? overtimeData.EffectiveActiveDate : null,
                            EffectiveInactiveDate = !overtimeData.IsOtActive ? overtimeData.EffectiveInactiveDate : null,
                            IsOtActive = overtimeData.IsOtActive,
                            CompanyId = User.GetCompanyId(),
                            CreatedByUserId = User.GetUserId()
                        };
                        var createdOvertime = await _unitOfWork.overtimeSettingsRepository.CreateEmpOvertimeAsync(newOvertime);
                        processedOvertimes.Add(createdOvertime);
                    }
                }

                return Ok(new { success = true, message = "Overtime assigned successfully to employees", data = processedOvertimes });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error assigning overtime: {ex.Message}" });
            }
        }

        public async Task<IActionResult> GetOvertimeSettingsForEmploees(CancellationToken token)
        {
            try
            {
                var Companyid = User.GetCompanyId();
                var overtimeSettings = await _unitOfWork.overtimeSettingsRepository.GetEmpOvertimeListAsync(Companyid);
                if (overtimeSettings == null)
                {
                    return NotFound(new { error = true, message = "Overtime settings not found for the specified employee" });
                }
                return Ok(new { error = false, data = overtimeSettings });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
            }
        }

        public async Task<IActionResult> SendCourseApprovalEmail(string courseId, string tableValueId, string mail)
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var employeeDetails = _unitOfWork.employeeRepository.GetById(employeeId);
            var courseDetails = _unitOfWork.courseRepository.GetById(courseId);

            if (employeeDetails == null || courseDetails == null)
            {
                return NotFound("Employee or Course details not found.");
            }

            string subject = "Course Approval Request";
            string link = Url.Action("ApprovingList", "Administration", null, Request.Scheme);

            string htmlMessage = $@"
<p>Hello,</p>
<p>A new course requires your approval.</p>
<p><strong>Course Name:</strong> {courseDetails?.Title}</p>
<p><strong>Student Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Dept.:</strong> {employeeDetails?.Department} <strong>Designation:</strong> {employeeDetails?.Designation}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode}</p>

<p>You can also view the request form <a href='{link}'>Approve or Reject</a>.</p>

<p>Thank you,<br/>Halda Team</p>";

            try
            {
                //await _emailService.SendEmailAsync(mail, subject, htmlMessage);
                return Ok("Course approval request email sent successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error sending email: {ex.Message}");
            }
        }



        [HttpPost]
        public async Task<IActionResult> ApproveOrRejectCourse([FromBody] ApprovalActionRequest request, CancellationToken token)
        {
            try
            {
                // Get the approverId
                var approverId = Request.GetEmployeeId();
                if (string.IsNullOrEmpty(approverId))
                {
                    return BadRequest(new { success = false, message = "Approver not found" });
                }

                // Validate status
                if (request.Status != 2 && request.Status != 3)
                {
                    return BadRequest(new { success = false, message = "Invalid status value" });
                }

                // Fetch all approvals related to the TableValueId
                var approvalRecords = await _unitOfWork.approvalDataReposiotry
                    .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                if (approvalRecords == null || !approvalRecords.Any())
                {
                    return NotFound(new { success = false, message = "Approval records not found" });
                }

                // Get the approver's specific record
                var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);

                if (currentApproval == null)
                {
                    return Unauthorized(new { success = false, message = "You are not authorized to approve/reject this request" });
                }

                // Update the status of the approver
                currentApproval.Status = (Status)request.Status;
                await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);



                var employeecourse = _unitOfWork.employeeCourseRepository.GetById(request.TableValueId);
                var employeeDetails = _unitOfWork.employeeRepository.GetById(employeecourse.Employee_id);
                var courseDetails = _unitOfWork.courseRepository.GetById(employeecourse.Course_id);
                var employeedept = _unitOfWork.departmentRepository.GetById(employeeDetails.DepartmentId);
                var employeedeig = _unitOfWork.designationRepository.GetById(employeeDetails.DesignationId);
                var result = await _unitOfWork.employeeCourseRepository.EmployeeCourseProcessApprovalDataSingleAsync(employeecourse.Id);
                // If rejected, mark all remaining approvals as rejected
                if (request.Status == 3)
                {
                    foreach (var record in approvalRecords)
                    {
                        record.Status = Status.Rejected;
                    }

                    await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

                    // ? Fetch the main table record and update its status to "Rejected"
                    var mainTableRecord = await _unitOfWork.empLeaveableRepository.GetByTableValueIdAsync(request.TableValueId, token);

                    if (mainTableRecord != null)
                    {
                        mainTableRecord.LeaveStatus = Status.Rejected;
                        await _unitOfWork.empLeaveableRepository.EditAsync(mainTableRecord);
                        await _unitOfWork.SaveAsync(token); // ? Ensure the main table update is saved
                    }

                    //Mail
                    string subject = "Course Request Rejected";

                    string htmlMessage = $@"
                    <p>Hello,</p>
                  <p>Sorry! Your course certification request has been rejected. Please go through the course materials again and reattempt the final assessment.</p>
                    <p><strong>Course Name:</strong> {courseDetails?.Title}</p>
                    <p><strong>Student Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
                     <p><strong>Dept.:</strong> {employeedept?.DeptName}</p>
                     <p><strong>Designation:</strong> {employeedeig?.DesigName}</p>
                    <p><strong>ID:</strong> {employeeDetails?.EmployeeCode}</p>

                    <p>Thank you,<br/>Halda Team</p>";


                    try
                    {
                        await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                        Console.WriteLine("✅ Email sent successfully.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                    }
                }

                // If approved, check if this is the last approver
                if (request.Status == 2) // If the current action is "Approve"
                {
                    // Update the current approver's status first
                    currentApproval.Status = Status.Completed; // ? Change status to Completed
                    await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
                    await _unitOfWork.SaveAsync(token); // Ensure it's saved before checking others

                    // Re-fetch all approval records after updating the status
                    var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                        .GetApprovalsByTableValueIdAsync(request.TableValueId, token);














                    // ? Correct allCompleted check
                    bool allCompleted = updatedApprovalRecords.All(a => a.Status == Status.Completed);

                    if (allCompleted)
                    {
                        //Mail
                        string subject = "Course Request Approved";

                        string htmlMessage = $@"
                    <p>Hello,</p>
                  <p>Congratulations! Your course certification request has been approved.</p>

                    <p><strong>Course Name:</strong> {courseDetails?.Title}</p>
                    <p><strong>Student Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
                     <p><strong>Dept.:</strong> {employeedept?.DeptName}</p>
                     <p><strong>Designation:</strong> {employeedeig?.DesigName}</p>
                    <p><strong>ID:</strong> {employeeDetails?.EmployeeCode}</p>

                    <p>Thank you,<br/>Halda Team</p>";


                        try
                        {
                            await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                            Console.WriteLine("✅ Email sent successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                        }

                    }
                    else
                    {
                        //Mail



                        var nextapprover = await _unitOfWork.approvalLevelRepository.GetNextApproverDataAsync(currentApproval.ApprovaerID, currentApproval.ApprovalType);
                        var approvaldetails = _unitOfWork.employeeRepository.GetById(nextapprover.ApproverId);

                        string subject = "Course Approval Request";
                        string link = Url.Action("ApprovingList", "Administration", new
                        {
                            type = nextapprover.ApprovalType,
                            associateType = nextapprover.AssociatedType,
                            associateId = nextapprover.AssociatedId,
                            associateName = nextapprover.AssociatedName,
                        }, Request.Scheme);


                        string htmlMessage = $@"
                    <p>Hello,</p>
                    <p>A new course requires your approval.</p>
                    <p><strong>Course Name:</strong> {courseDetails?.Title}</p>
                    <p><strong>Student Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
                     <p><strong>Dept.:</strong> {employeedept?.DeptName}</p>
                     <p><strong>Designation:</strong> {employeedeig?.DesigName}</p>
                    <p><strong>ID:</strong> {employeeDetails?.EmployeeCode}</p>

                    <p>Please choose one of the options for Approve or Reject.</p>
                  
                      <p>You can view the request form <a href='{link}'>Approve or Reject</a>.</p>

                    <p>Thank you,<br/>Halda Team</p>";


                        try
                        {
                            await _emailService.SendEmailAsync(approvaldetails.PrimaryEmail, subject, htmlMessage);
                            Console.WriteLine("✅ Email sent successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                        }

                    }
                }

                // Save changes
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Approval status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }



        [HttpPost]
        public async Task<IActionResult> ApproveOrRejectCareerPathTask([FromBody] ApprovalActionRequest request, CancellationToken token)
        {
            try
            {
                // Get the approverId
                var approverId = Request.GetEmployeeId();
                if (string.IsNullOrEmpty(approverId))
                {
                    return BadRequest(new { success = false, message = "Approver not found" });
                }

                // Validate status
                if (request.Status != 2 && request.Status != 3)
                {
                    return BadRequest(new { success = false, message = "Invalid status value" });
                }

                // Fetch all approvals related to the TableValueId
                var approvalRecords = await _unitOfWork.approvalDataReposiotry
                    .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                if (approvalRecords == null || !approvalRecords.Any())
                {
                    return NotFound(new { success = false, message = "Approval records not found" });
                }

                // Get the approver's specific record
                var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);

                if (currentApproval == null)
                {
                    return Unauthorized(new { success = false, message = "You are not authorized to approve/reject this request" });
                }

                // Update the status of the approver
                currentApproval.Status = (Status)request.Status;
                await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
                var pathemployeeId = await _unitOfWork.careerProgressRepository.GetPathEmployeeId(request.TableValueId);
                var employeeDetails = _unitOfWork.employeeRepository.GetById(pathemployeeId.EmployeeId);
                var careerpath = _unitOfWork.pathsRepository.GetById(pathemployeeId.PathId);
                var pathname = careerpath.PathName;
                var employeedept = _unitOfWork.departmentRepository.GetById(employeeDetails.DepartmentId);
                var employeedeig = _unitOfWork.designationRepository.GetById(employeeDetails.DesignationId);
                // If rejected, mark all remaining approvals as rejected
                if (request.Status == 3)
                {
                    foreach (var record in approvalRecords)
                    {
                        record.Status = Status.Rejected;
                    }

                    await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

                    // ? Fetch the main table record and update its status to "Rejected"
                    var mainTableRecord = await _unitOfWork.empLeaveableRepository.GetByTableValueIdAsync(request.TableValueId, token);

                    if (mainTableRecord != null)
                    {
                        mainTableRecord.LeaveStatus = Status.Rejected;
                        await _unitOfWork.empLeaveableRepository.EditAsync(mainTableRecord);
                        await _unitOfWork.SaveAsync(token); // ? Ensure the main table update is saved
                    }

                    //Mail
                    string subject = "CareerPath Task Rejected";

                    string htmlMessage = $@"
                    <p>Hello,</p>
                  <p>Sorry ! Your CareerPath Task request has been Rejected. Please Re-do the task again.</p>

                    <p><strong>CareerPath Task Name:</strong> {pathname}</p>
                    <p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
                     <p><strong>Dept.:</strong> {employeedept?.DeptName}</p>
                     <p><strong>Designation:</strong> {employeedeig?.DesigName}</p>
                    <p><strong>ID:</strong> {employeeDetails?.EmployeeCode}</p>

                    <p>Thank you,<br/>Halda Team</p>";


                    try
                    {
                        await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                        Console.WriteLine("✅ Email sent successfully.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                    }
                }

                // If approved, check if this is the last approver
                if (request.Status == 2) // If the current action is "Approve"
                {
                    // Update the current approver's status first
                    currentApproval.Status = Status.Completed; // ? Change status to Completed
                    await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
                    await _unitOfWork.SaveAsync(token); // Ensure it's saved before checking others

                    // Re-fetch all approval records after updating the status
                    var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                        .GetApprovalsByTableValueIdAsync(request.TableValueId, token);







                    // var result = await _unitOfWork.employeeCourseRepository.EmployeeCourseProcessApprovalDataSingleAsync(employeecourse.Id);

                    // ? Correct allCompleted check
                    bool allCompleted = updatedApprovalRecords.All(a => a.Status == Status.Completed);

                    if (allCompleted)
                    {
                        //Mail
                        string subject = "CareerPath Task Approved";

                        string htmlMessage = $@"
                    <p>Hello,</p>
                  <p>Congratulations! Your CareerPath Task request has been approved.</p>

                    <p><strong>CareerPath Task Name:</strong> {pathname}</p>
                    <p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
                     <p><strong>Dept.:</strong> {employeedept?.DeptName}</p>
                     <p><strong>Designation:</strong> {employeedeig?.DesigName}</p>
                    <p><strong>ID:</strong> {employeeDetails?.EmployeeCode}</p>

                    <p>Thank you,<br/>Halda Team</p>";


                        try
                        {
                            await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                            Console.WriteLine("✅ Email sent successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                        }

                    }
                    else
                    {
                        //Mail



                        var nextapprover = await _unitOfWork.approvalLevelRepository.GetNextApproverDataAsync(currentApproval.ApprovaerID, currentApproval.ApprovalType);
                        var approvaldetails = _unitOfWork.employeeRepository.GetById(nextapprover.ApproverId);

                        string subject = "CareerPath Task Approval Request";
                        string link = Url.Action("ApprovingList", "Administration", new
                        {
                            type = nextapprover.ApprovalType,
                            associateType = nextapprover.AssociatedType,
                            associateId = nextapprover.AssociatedId,
                            associateName = nextapprover.AssociatedName,
                        }, Request.Scheme);

                        string htmlMessage = $@"
                    <p>Hello,</p>
                    <p>A new CareerPath Task requires your approval.</p>
                    <p><strong>CareerPath Task Name:</strong> {pathname}</p>
                    <p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
                     <p><strong>Dept.:</strong> {employeedept?.DeptName}</p>
                     <p><strong>Designation:</strong> {employeedeig?.DesigName}</p>
                    <p><strong>ID:</strong> {employeeDetails?.EmployeeCode}</p>

                    <p>Please choose one of the options for Approve or Reject.</p>
                  
                      <p>You can view the request form <a href='{link}'>Approve or Reject</a>.</p>

                    <p>Thank you,<br/>Halda Team</p>";


                        try
                        {
                            await _emailService.SendEmailAsync(approvaldetails.PrimaryEmail, subject, htmlMessage);
                            Console.WriteLine("✅ Email sent successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                        }

                    }
                }

                // Save changes
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Approval status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchApprovalType(string searchTerm, CancellationToken token)
        {
            try
            {
                var approverId = Request.GetEmployeeId();

                if (string.IsNullOrEmpty(approverId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Approver ID found for the current request."
                    });
                }

                var approvalTypes = await _unitOfWork.approvalLevelRepository.GetAllApprovalTypes(searchTerm, approverId, token);

                // Return the search result in the response
                return Ok(approvalTypes);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchAssociatedType(string searchTerm, string approvalType, CancellationToken token)
        {
            try
            {
                var approverId = Request.GetEmployeeId();

                if (string.IsNullOrEmpty(approverId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Approver ID found for the current request."
                    });
                }

                if (string.IsNullOrEmpty(approvalType))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Approval Type is required."
                    });
                }

                var associatedTypes = await _unitOfWork.approvalLevelRepository.GetAllAssociatedTypesByApprovalType(searchTerm, approverId, approvalType, token);

                return Ok(associatedTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> SearchAssociatedName(string searchTerm, string approvalType, string associatedType, CancellationToken token)
        {
            try
            {
                var approverId = Request.GetEmployeeId();

                if (string.IsNullOrEmpty(approverId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Approver ID found for the current request."
                    });
                }

                if (string.IsNullOrEmpty(approvalType))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Approval Type is required."
                    });
                }

                if (string.IsNullOrEmpty(associatedType))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Associated Type is required."
                    });
                }

                var associatedNames = await _unitOfWork.approvalLevelRepository.GetAllAssociatedNamesByApprovalAndAssociatedType(searchTerm, approverId, approvalType, associatedType, token);

                return Ok(associatedNames);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }



        [HttpPost]
        public async Task<IActionResult> ApproveOrRejectResignation([FromBody] List<ApprovalActionRequest> requests, CancellationToken token)
        {
            try
            {
                // Validate that the request list is not null or empty
                if (requests == null || !requests.Any())
                {
                    return BadRequest(new { success = false, message = "No requests provided" });
                }

                // Get the approverId
                var approverId = Request.GetEmployeeId();
                if (string.IsNullOrEmpty(approverId))
                {
                    return BadRequest(new { success = false, message = "Approver not found" });
                }

                var results = new List<object>();

                foreach (var request in requests)
                {
                    try
                    {
                        // Validate status
                        if (request.Status != 2 && request.Status != 3)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Invalid status value" });
                            continue;
                        }

                        // Fetch all approvals related to the TableValueId
                        var approvalRecords = await _unitOfWork.approvalDataReposiotry
                            .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                        if (approvalRecords == null || !approvalRecords.Any())
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Approval records not found" });
                            continue;
                        }

                        // Get the approver's specific record
                        var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);
                        if (currentApproval == null)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "You are not authorized to approve/reject this request" });
                            continue;
                        }

                        // Fetch the resignation request record
                        var resignRequest = await _unitOfWork.resignRequestRepository
                            .GetByIdAsync(request.TableValueId, token);
                        if (resignRequest == null)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Resignation request not found" });
                            continue;
                        }

                        // Fetch employee details
                        var employeeDetails = await _unitOfWork.employeeRepository
                            .GetEmployeeDataAsync(resignRequest.EmpId, token);
                        if (employeeDetails == null)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Employee not found" });
                            continue;
                        }

                        // Fetch companyId from the resignation request
                        var companyId = resignRequest.CompanyId ?? User.GetCompanyId();
                        if (string.IsNullOrEmpty(companyId))
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Company ID not found" });
                            continue;
                        }

                        // Fetch department and designation for emails
                        var department = !string.IsNullOrEmpty(employeeDetails.DepartmentId)
                            ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, token)
                            : null;

                        var designation = !string.IsNullOrEmpty(employeeDetails.DesignationId)
                            ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, token)
                            : null;

                        // --------------------
                        // If REJECTED
                        // --------------------
                        if (request.Status == 3)
                        {
                            try
                            {
                                foreach (var record in approvalRecords)
                                {
                                    record.Status = Core.Enums.Status.Rejected;
                                }

                                await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

                                // Update resignation request status to Rejected with remarks
                                var updateSuccess = await _unitOfWork.resignRequestRepository
                                    .UpdateResignRequestStatusAsync(request.TableValueId, Core.Enums.Status.Rejected, request.Remarks);
                                if (!updateSuccess)
                                {
                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "Failed to update resignation request status" });
                                    continue;
                                }

                                // Fetch approver details who rejected
                                string rejectedByInfo = "<p><strong>Rejected By:</strong> N/A</p>";

                                try
                                {
                                    var approverDetails = await _unitOfWork.employeeRepository
                                        .GetEmployeeDataAsync(approverId, token);

                                    if (approverDetails != null)
                                    {
                                        string approverName = "N/A";
                                        string approverDept = "N/A";
                                        string approverDesig = "N/A";

                                        // Build approver name
                                        if (!string.IsNullOrEmpty(approverDetails.FirstName) || !string.IsNullOrEmpty(approverDetails.LastName))
                                        {
                                            approverName = $"{approverDetails.FirstName ?? ""} {approverDetails.LastName ?? ""}".Trim();
                                            if (string.IsNullOrEmpty(approverName))
                                            {
                                                approverName = "N/A";
                                            }
                                        }

                                        // Fetch approver department
                                        if (!string.IsNullOrEmpty(approverDetails.DepartmentId))
                                        {
                                            var approverDepartment = await _unitOfWork.departmentRepository
                                                .GetByIdAsync(approverDetails.DepartmentId, token);
                                            if (approverDepartment != null && !string.IsNullOrEmpty(approverDepartment.DeptName))
                                            {
                                                approverDept = approverDepartment.DeptName;
                                            }
                                        }

                                        // Fetch approver designation
                                        if (!string.IsNullOrEmpty(approverDetails.DesignationId))
                                        {
                                            var approverDesignation = await _unitOfWork.designationRepository
                                                .GetByIdAsync(approverDetails.DesignationId, token);
                                            if (approverDesignation != null && !string.IsNullOrEmpty(approverDesignation.DesigName))
                                            {
                                                approverDesig = approverDesignation.DesigName;
                                            }
                                        }

                                        rejectedByInfo = $"<p><strong>Rejected By:</strong> {approverName} ({approverDetails.EmployeeCode})</p>\n<p><strong>Department:</strong> {approverDept}</p>\n<p><strong>Designation:</strong> {approverDesig}</p>";
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"❌ Failed to fetch approver details: {ex.Message}");
                                    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                                }

                                // Build remarks section
                                string remarksSection = string.Empty;
                                if (!string.IsNullOrEmpty(request.Remarks))
                                {
                                    remarksSection = $"<p><strong>Remarks:</strong> {request.Remarks}</p>";
                                }

                                // Build employee info safely
                                string employeeCode = employeeDetails?.EmployeeCode ?? "N/A";
                                string employeeFirstName = employeeDetails?.FirstName ?? "";
                                string employeeLastName = employeeDetails?.LastName ?? "";
                                string employeeDept = department?.DeptName ?? "N/A";
                                string employeeDesig = designation?.DesigName ?? "N/A";
                                string resignDateStr = resignRequest.ResignDate.ToString("dd MMM yyyy");

                                // Send email to employee for rejection
                                string subject = "Resignation Request Rejected";
                                string htmlMessage = $"<p>Dear {employeeFirstName} {employeeLastName} ({employeeCode}),</p>\n<p><strong>Department:</strong> {employeeDept}</p>\n<p><strong>Designation:</strong> {employeeDesig}</p>\n<p>We regret to inform you that your resignation request has been rejected.</p>\n<h3>Request Details</h3>\n<p><strong>Resignation Date:</strong> {resignDateStr}</p>\n<h3>Rejection Details</h3>\n{rejectedByInfo}\n{remarksSection}\n<p>Thank you,<br>The Halda Team</p>";

                                try
                                {
                                    if (!string.IsNullOrEmpty(employeeDetails.PrimaryEmail))
                                    {
                                        await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                                        Console.WriteLine("✅ Email sent successfully.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("⚠️ Employee email is empty, skipping email.");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                                }

                                await _unitOfWork.SaveAsync(token);

                                results.Add(new { success = true, tableValueId = request.TableValueId, message = "Resignation rejected successfully" });
                            }
                            catch (Exception rejectionEx)
                            {
                                Console.WriteLine($"❌ Error in rejection process: {rejectionEx.Message}");
                                Console.WriteLine($"Stack Trace: {rejectionEx.StackTrace}");
                                results.Add(new { success = false, tableValueId = request.TableValueId, message = $"Failed to reject resignation: {rejectionEx.Message}" });
                            }
                            continue;
                        }

                        // --------------------
                        // If APPROVED
                        // --------------------
                        if (request.Status == 2)
                        {
                            // Update current approver
                            currentApproval.Status = Core.Enums.Status.Completed;
                            await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
                            await _unitOfWork.SaveAsync(token);

                            // Re-fetch to check progress
                            var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                                .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                            bool allCompleted = updatedApprovalRecords.All(a => a.Status == Core.Enums.Status.Completed);

                            if (allCompleted)
                            {
                                // Update resignation request status to Approved with remarks
                                var updateSuccess = await _unitOfWork.resignRequestRepository
                                    .UpdateResignRequestStatusAsync(request.TableValueId, Core.Enums.Status.Approved, request.Remarks);
                                if (!updateSuccess)
                                {
                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "Failed to update resignation request status" });
                                    continue;
                                }

                                // Create or update EmpRelease record
                                try
                                {
                                    var (exists, releaseId, isDeleted) = await _unitOfWork.empReleaseRepository
                                        .CheckEmployeeReleaseExistsAsync(resignRequest.EmpId);

                                    var empRelease = new EmpRelease
                                    {
                                        Id = exists && !isDeleted ? releaseId : Guid.NewGuid().ToString(),
                                        EmpId = resignRequest.EmpId,
                                        ReleaseDate = resignRequest.ResignDate,
                                        ReleaseType = resignRequest.ResignationReason ?? "Resignation",
                                        LastPresentDate = resignRequest.LastWorkDay,
                                        SubmitDate = resignRequest.SubmitDate,
                                        Remarks = resignRequest.Remarks ?? string.Empty,
                                        ResignLetter = resignRequest.ResignLetter != null
                                            ? (resignRequest.ResignLetter is string ? resignRequest.ResignLetter : string.Join(",", resignRequest.ResignLetter))
                                            : string.Empty,
                                        SupportingDocuments = resignRequest.DocumentPath != null
                                            ? (resignRequest.DocumentPath is string ? resignRequest.DocumentPath : string.Join(",", resignRequest.DocumentPath))
                                            : string.Empty,
                                        CompanyId = companyId,
                                        DateAdded = exists && !isDeleted ? (await _unitOfWork.empReleaseRepository.GetReleaseByIdAsync(releaseId)).DateAdded : DateTime.UtcNow,
                                        DateUpdated = DateTime.UtcNow,
                                        IsDelete = false
                                    };

                                    if (exists && !isDeleted)
                                    {
                                        await _unitOfWork.empReleaseRepository.UpdateReleaseAsync(empRelease);
                                    }
                                    else
                                    {
                                        await _unitOfWork.empReleaseRepository.AddReleaseAsync(empRelease);
                                    }

                                    // Ensure employee is marked inactive
                                    await _unitOfWork.empReleaseRepository.SetEmployeeInactiveAsync(resignRequest.EmpId, companyId);
                                }
                                catch (Exception ex)
                                {
                                    results.Add(new { success = true, tableValueId = request.TableValueId, message = "Approval status updated, but failed to save EmpRelease record" });
                                }

                                // Send email to employee for approval
                                string subject = "Resignation Request Approved";
                                string htmlMessage = $@"
<p>Dear  {employeeDetails?.FirstName} {employeeDetails?.LastName} ({employeeDetails?.EmployeeCode ?? "N/A"}),</p>
<p><strong>Department:</strong> {department?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {designation?.DesigName ?? "N/A"}</p>
<p>We wish to inform you that your resignation request has been approved.</p>
<h3>Request Details</h3>
<p><strong>Resignation Date:</strong> {resignRequest.ResignDate.ToString("dd MMM yyyy")}</p>
<p><strong>Last Working Day:</strong> {resignRequest.LastWorkDay.ToString("dd MMM yyyy")}</p>
<p>Thank you for your contributions to the organization.<br>Best regards,<br>The Halda Team</p>";

                                try
                                {
                                    await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                                    Console.WriteLine("✅ Email sent successfully.");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                                }
                            }
                            else
                            {
                                // Set status to InApproval instead of Pending during the approval process
                                var updateSuccess = await _unitOfWork.resignRequestRepository
                                    .UpdateResignRequestStatusAsync(request.TableValueId, Core.Enums.Status.InApproval, request.Remarks);
                                if (!updateSuccess)
                                {
                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "Failed to update resignation request status to InApproval" });
                                    continue;
                                }

                                // Find next approver(s) and notify them
                                var nextApprovers = await _unitOfWork.approvalDataReposiotry.GetNextApproversAsync(
                                    request.TableValueId,
                                    "Resign Request",
                                    companyId,
                                    approverId,
                                    token);

                                if (nextApprovers.Any())
                                {
                                    foreach (var nextApprover in nextApprovers)
                                    {
                                        var nextApproverDetails = await _unitOfWork.employeeRepository
                                            .GetEmployeeDataAsync(nextApprover.ApprovaerID, token);

                                        if (nextApproverDetails != null)
                                        {
                                            string subject = "Resignation Approval Request";
                                            string link = Url.Action("ApprovingList", "Administration", new
                                            {
                                                type = "Resign Request",
                                                associateType = "Employee",
                                                associateId = resignRequest.EmpId,
                                                associateName = $"{employeeDetails.FirstName} {employeeDetails.LastName}"
                                            }, Request.Scheme);

                                            string htmlMessage = $@"
<p>Dear {nextApproverDetails?.FirstName} {nextApproverDetails?.LastName} ({nextApproverDetails?.EmployeeCode}),</p>
<p>A new resignation request requires your approval.</p>
<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {department?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {designation?.DesigName ?? "N/A"}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
<p><strong>Resignation Date:</strong> {resignRequest.ResignDate.ToString("dd MMM yyyy")}</p>
<p><strong>Last Working Day:</strong> {resignRequest.LastWorkDay.ToString("dd MMM yyyy")}</p>
<p>Please choose one of the options for Approve or Reject.</p>
<p>You can view the request form <a href='{link}'>here</a>.</p>
<p>Thank you,<br/>Halda Team</p>";

                                            try
                                            {
                                                await _emailService.SendEmailAsync(nextApproverDetails.PrimaryEmail, subject, htmlMessage);
                                                Console.WriteLine("✅ Email sent successfully to next approver.");
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine($"❌ Failed to send email to next approver: {ex.Message}");
                                            }
                                        }
                                    }
                                }

                                await _unitOfWork.SaveAsync(token);
                            }

                            results.Add(new { success = true, tableValueId = request.TableValueId, message = "Approval status updated successfully" });
                        }
                    }
                    catch (Exception innerEx)
                    {
                        Console.WriteLine($"❌ Error processing request {request?.TableValueId}: {innerEx.Message}");
                        Console.WriteLine($"Stack Trace: {innerEx.StackTrace}");
                        results.Add(new { success = false, tableValueId = request?.TableValueId, message = $"Error: {innerEx.Message}" });
                    }
                }

                return Ok(new { success = true, results });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Main error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}", stackTrace = ex.StackTrace });
            }
        }

        //Turag work for Expat Document Template


        [HttpPost]
        public async Task<IActionResult> SaveExpatDocumentTemplates([FromBody] List<ExpatDocumentTemplate> models, CancellationToken token)
        {
            if (models == null || !models.Any() || models.Any(m => string.IsNullOrEmpty(m.DesignationId) || m.DocumentName == null || !m.DocumentName.Any()))
            {
                return BadRequest(new { error = true, message = "Invalid Document Template data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                foreach (var model in models)
                {
                    // Set CompanyId and CreatedByUserId for each template
                    model.CompanyId = companyId;
                    model.CreatedByUserId = userId;

                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        // Update existing entry
                        await _unitOfWork.expatDocTempRepository.EditAsync(model);
                    }
                    else
                    {
                        // Create new entry
                        model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                        await _unitOfWork.expatDocTempRepository.AddAsync(model);
                    }
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Templates saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while processing the request." });
            }
        }


        [AllowAnonymous]
        public async Task<IActionResult> GetExpatDocumentTemplateList(CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            // Validate input
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Invalid company ID." });
            }

            // Fetch all document templates by company
            var expatDocumentTemplates = await _unitOfWork.expatDocTempRepository
                .GetExpatAllDocumentTemplatesByCompanyAsync(companyId, token);

            if (expatDocumentTemplates == null || !expatDocumentTemplates.Any())
            {
                return Json(new { success = false, message = "No document templates found for the specified company." });
            }

            // Map data to DTO
            var result = expatDocumentTemplates.Select(group => new ExpatDocumentGroupedByTemplateDTO
            {
                DesignationId = group.DesignationId,
                DesignationName = group.DesignationName, // Include DesignationName
                IsRequired = group.DocumentTemplates.Any(d => d.IsRequired),
                DocumentTemplates = group.DocumentTemplates
                    .Select(template => new ExpatDocumentDTO
                    {
                        DocumentName = template.DocumentName,
                        IsRequired = template.IsRequired
                    }).ToList()
            }).ToList();

            return Json(new { success = true, data = result });
        }



        [AllowAnonymous]
        public async Task<IActionResult> GetExpatDocumentTemplatesByDesignation(string designationId, CancellationToken token)
        {
            var companyId = User.GetCompanyId();

            // Validate inputs
            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(designationId))
            {
                return Json(new { success = false, message = "Invalid company ID or designation ID." });
            }

            // Fetch document templates by company and designation
            var expatDocumentTemplates = await _unitOfWork.expatDocTempRepository
                .GetExpatDocumentTemplatesByCompanyAndDesignationAsync(companyId, designationId, token);

            if (expatDocumentTemplates == null || !expatDocumentTemplates.Any())
            {
                return Json(new { success = false, message = "No document templates found for the specified designation." });
            }

            // Map data to DTO
            var result = new ExpatDocumentGroupedByDesignationDTO
            {
                DesignationId = expatDocumentTemplates.First().DesignationId,
                DesignationName = expatDocumentTemplates.First().Designation?.DesigName,
                IsRequired = expatDocumentTemplates.Any(d => d.IsRequired),
                DocumentTemplates = expatDocumentTemplates.Select(template => new ExpatDocumentDTO
                {
                    Id = template.Id,
                    DocumentName = template.DocumentName,
                    IsRequired = template.IsRequired
                }).ToList()
            };

            return Json(new { success = true, data = result });
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteExpatDocumentTemplatesByDesignationId(string designationId, CancellationToken token)
        {
            try
            {
                // Ensure the designation ID is valid
                if (string.IsNullOrEmpty(designationId))
                {
                    return BadRequest(new { success = false, msg = "Designation ID is required" });
                }

                // Get all document templates for the given designationId
                var ExpatDocumentTemplate = await _unitOfWork.expatDocTempRepository
                    .GetExpatDocumentTemplatesByDesignationIdAsync(designationId, token);

                // If no document templates are found, return an error message
                if (ExpatDocumentTemplate == null || !ExpatDocumentTemplate.Any())
                {
                    return NotFound(new { success = false, msg = "No document templates found for the specified designation" });
                }

                // Remove all document templates for the given designationId
                await _unitOfWork.expatDocTempRepository.RemoveRangeAsync(ExpatDocumentTemplate);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, msg = "All document templates under the designation have been deleted successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception and return a generic error message
                return StatusCode(500, new { success = false, msg = "An error occurred while deleting the document templates", error = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> ForecastingApproveOrReject([FromBody] List<ApprovalActionRequest> requests, CancellationToken token)
        {
            try
            {
                // Get the approverId and companyId
                var approverId = Request.GetEmployeeId();
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(approverId))
                {
                    return BadRequest(new { success = false, message = "Approver not found" });
                }
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "Company ID not found" });
                }

                var results = new List<object>();

                foreach (var request in requests)
                {
                    try
                    {
                        // Validate status
                        if (request.Status != 2 && request.Status != 3)
                        {
                            results.Add(new { tableValueId = request.TableValueId, success = false, message = "Invalid status value" });
                            continue;
                        }

                        // Fetch all approvals related to the TableValueId (BatchId)
                        var approvalRecords = await _unitOfWork.approvalDataReposiotry
                            .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                        if (approvalRecords == null || !approvalRecords.Any())
                        {
                            results.Add(new { tableValueId = request.TableValueId, success = false, message = "Approval records not found" });
                            continue;
                        }

                        // Get the approver's specific record
                        var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);
                        if (currentApproval == null)
                        {
                            results.Add(new { tableValueId = request.TableValueId, success = false, message = "You are not authorized to approve/reject this request" });
                            continue;
                        }

                        // Fetch all forecasting records for the BatchId
                        var forecastingRecords = await _unitOfWork.forecastingRepository
                            .GetByConditionAsync(
                                predicate: u => u.BatchId == request.TableValueId,
                                token);

                        if (forecastingRecords == null || !forecastingRecords.Any())
                        {
                            results.Add(new { tableValueId = request.TableValueId, success = false, message = "Forecasting records not found" });
                            continue;
                        }

                        // If rejected, mark all remaining approvals and all forecasting records as rejected
                        if (request.Status == 3)
                        {
                            foreach (var record in approvalRecords)
                            {
                                record.Status = Status.Rejected;
                            }
                            await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

                            foreach (var forecastingRecord in forecastingRecords)
                            {
                                forecastingRecord.status = Status.Rejected;
                                await _unitOfWork.forecastingRepository.EditAsync(forecastingRecord);
                            }

                            results.Add(new { tableValueId = request.TableValueId, success = true, message = "Forecasting request rejected successfully" });
                        }
                        // If approved, check if this is the last approver
                        else if (request.Status == 2)
                        {
                            currentApproval.Status = Status.Completed;
                            await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);

                            // Re-fetch approval records to check completion status
                            var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                                .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                            bool allCompleted = updatedApprovalRecords.All(a => a.Status == Status.Completed);

                            if (allCompleted)
                            {
                                foreach (var forecastingRecord in forecastingRecords)
                                {
                                    forecastingRecord.status = Status.Approved;
                                    await _unitOfWork.forecastingRepository.EditAsync(forecastingRecord);
                                }
                            }

                            // Fetch approval levels to determine the next approver
                            var approvalLevels = await _unitOfWork.approvalLevelRepository
                                .GetApprovalLevelsByTypeAndCompanyId("Forecasting", companyId, token);

                            // Get the current approver's level order
                            var currentLevel = approvalLevels.FirstOrDefault(al => al.ApproverId == approverId)?.LevelOrder ?? 0;
                            var nextLevel = currentLevel + 1;

                            // Find the next approver(s)
                            var nextApprovals = updatedApprovalRecords
                                .Join(approvalLevels,
                                    ad => ad.ApprovaerID,
                                    al => al.ApproverId,
                                    (ad, al) => new { ApprovalData = ad, ApprovalLevel = al })
                                .Where(x => x.ApprovalLevel.LevelOrder == nextLevel && x.ApprovalData.Status == Status.Pending)
                                .Select(x => x.ApprovalData);

                            //if (nextApprovals.Any())
                            //{
                            //    // Fetch forecasting details for email (using first record for context)
                            //    var forecastingDetails = await _unitOfWork.forecastingRepository.GetForecastingDetailsForApprovalAsync(request.TableValueId, token);
                            //    if (forecastingDetails != null)
                            //    {
                            //        await SendNextApproverEmailAsync(nextApprovals, forecastingDetails, companyId, token);
                            //    }
                            //}

                            results.Add(new { tableValueId = request.TableValueId, success = true, message = "Approval status updated successfully" });
                        }
                    }
                    catch (Exception ex)
                    {
                        results.Add(new { tableValueId = request.TableValueId, success = false, message = $"Error processing request: {ex.Message}" });
                    }
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = true, results = results });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }

        public async Task<IActionResult> TemplateActivationUpdate([FromForm] TemplateActivationDTO templateActivationDTO, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId(); // Assuming you have a method to get the company ID
                if (templateActivationDTO?.File != null && templateActivationDTO.File.Length != 0)
                {
                    var existingFile = await _unitOfWork.empChecklistAdminRepository.SingleOrDefaultAsync(selector: u => u.Attachment, token, predicate: u => u.Id == templateActivationDTO.TemplateId);
                    if (!string.IsNullOrEmpty(existingFile))
                    {
                        _fileService.DeleteFile(existingFile);
                    }
                    var filePath = _fileService.FileUploadProcessing(templateActivationDTO?.File, "Media/JobTemplate");
                    templateActivationDTO.FilePath = filePath;
                }
                var result = await _unitOfWork.empChecklistAdminRepository.TemplateActivation(templateActivationDTO, token);
                await _unitOfWork.SaveAsync(token);
                return Ok();
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> ApproveOrRejectLoan([FromBody] List<ApprovalActionRequest> requests, CancellationToken token)
        {
            try
            {
                if (requests == null || !requests.Any())
                {
                    return BadRequest(new { success = false, message = "No requests provided" });
                }

                var approverId = Request.GetEmployeeId();
                if (string.IsNullOrEmpty(approverId))
                {
                    return BadRequest(new { success = false, message = "Approver not found" });
                }

                var results = new List<object>();
                var companyId = User.GetCompanyId();

                // Get currency symbol
                string currencySymbol = "$";
                try
                {
                    var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);
                    if (company != null && !string.IsNullOrEmpty(company.CountryId))
                    {
                        var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, token);
                        if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
                        {
                            currencySymbol = country.CurrencySymbol;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to retrieve currency symbol: {ex.Message}");
                }

                foreach (var request in requests)
                {
                    try
                    {
                        if (request.Status != 4 && request.Status != 3)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Invalid status value" });
                            continue;
                        }

                        var approvalRecords = await _unitOfWork.approvalDataReposiotry
                            .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                        if (approvalRecords == null || !approvalRecords.Any())
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Approval records not found" });
                            continue;
                        }

                        var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);
                        if (currentApproval == null)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "You are not authorized to approve/reject this request" });
                            continue;
                        }

                        var loanRequest = await _unitOfWork.loanManagementRepository
                            .GetLoanRequestByIdAndCompanyIdAsync(request.TableValueId, companyId, token);
                        if (loanRequest == null)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Loan request not found" });
                            continue;
                        }

                        // Handle remarks
                        if (!string.IsNullOrEmpty(request.Remarks))
                        {
                            var currentApproverDetails = await _unitOfWork.employeeRepository
                                .GetEmployeeDataAsync(approverId, token);
                            string approverName = currentApproverDetails != null
                                ? $"{currentApproverDetails.FirstName} {currentApproverDetails.LastName}"
                                : "Approver";

                            string newRemark = $"{approverName}: {request.Remarks}";

                            if (string.IsNullOrEmpty(loanRequest.Remarks))
                            {
                                loanRequest.Remarks = newRemark;
                            }
                            else if (!loanRequest.Remarks.Contains(request.Remarks))
                            {
                                loanRequest.Remarks = $"{loanRequest.Remarks}\n{newRemark}";
                            }

                            _unitOfWork.loanManagementRepository.UpdateLoanRequest(loanRequest);
                            await _unitOfWork.SaveAsync(token);
                        }

                        var employeeDetails = await _unitOfWork.employeeRepository
                            .GetEmployeeDataAsync(loanRequest.EmpId, token);
                        if (employeeDetails == null)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Employee not found" });
                            continue;
                        }

                        var employeeDept = await _unitOfWork.departmentRepository
                            .GetByIdAsync(employeeDetails.DepartmentId, token);
                        var employeeDesig = await _unitOfWork.designationRepository
                            .GetByIdAsync(employeeDetails.DesignationId, token);

                        string totalLoanFormatted = loanRequest.TotalLoan.HasValue
                            ? $"{loanRequest.TotalLoan.Value:N2}"
                            : "N/A";

                        // REJECTION
                        if (request.Status == 3)
                        {
                            foreach (var record in approvalRecords)
                            {
                                record.Status = Status.Rejected;
                            }

                            await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

                            var updateSuccess = await _unitOfWork.loanManagementRepository
                                .UpdateLoanRequestStatusAsync(request.TableValueId, Status.Rejected, token);
                            if (!updateSuccess)
                            {
                                results.Add(new { success = false, tableValueId = request.TableValueId, message = "Failed to update loan request status" });
                                continue;
                            }

                            string rejectionRemarks = !string.IsNullOrEmpty(loanRequest.Remarks)
                                ? $"<p><strong>Approval Remarks:</strong><br/>{loanRequest.Remarks.Replace("\n", "<br/>")}</p>"
                                : "";

                            string subject = "Loan Request Rejected";
                            string htmlMessage = $@"
<p>Hello,</p>
<p>Sorry! Your loan request has been rejected.</p>
<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
<p><strong>Loan Type:</strong> {loanRequest.LoanSetup?.LoanType ?? "N/A"}</p>
<p><strong>Total Loan:</strong> {totalLoanFormatted}</p>
{rejectionRemarks}
<p>Thank you,<br/>Halda Team</p>";

                            try
                            {
                                await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                                Console.WriteLine("✅ Rejection email sent successfully.");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Failed to send rejection email: {ex.Message}");
                            }

                            results.Add(new { success = true, tableValueId = request.TableValueId, message = "Loan rejected successfully" });
                        }
                        // APPROVAL
                        else if (request.Status == 4)
                        {
                            // Update current approver status
                            currentApproval.Status = Status.Completed;
                            await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
                            await _unitOfWork.SaveAsync(token);

                            Console.WriteLine($"✅ Updated approval for {approverId} to Completed");

                            // Re-fetch approval records to get updated status
                            var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                                .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                            // ✅ FIX: Get current approver's level order
                            int currentLevel = currentApproval.LevelOrder;
                            Console.WriteLine($"🔍 Current approver level: {currentLevel}");

                            // ✅ FIX: Find next level approvers (those with LevelOrder > currentLevel and Status = Pending)
                            var nextLevelOrder = updatedApprovalRecords
                                .Where(a => a.LevelOrder > currentLevel && a.Status == Status.Pending)
                                .OrderBy(a => a.LevelOrder)
                                .Select(a => a.LevelOrder)
                                .FirstOrDefault();

                            Console.WriteLine($"🔍 Next level order: {nextLevelOrder}");

                            if (nextLevelOrder > 0)
                            {
                                // Get all approvers at the next level
                                var nextLevelApprovers = updatedApprovalRecords
                                    .Where(a => a.LevelOrder == nextLevelOrder && a.Status == Status.Pending)
                                    .ToList();

                                Console.WriteLine($"🔍 Found {nextLevelApprovers.Count} approvers at next level");

                                // Send email to next level approvers
                                foreach (var nextApprover in nextLevelApprovers)
                                {
                                    var nextApproverDetails = await _unitOfWork.employeeRepository
                                        .GetEmployeeDataAsync(nextApprover.ApprovaerID, token);

                                    if (nextApproverDetails != null)
                                    {
                                        string subject = "Loan Approval Request";
                                        string link = Url.Action("ApprovingList", "Administration", new
                                        {
                                            type = "Loan Request",
                                            associateType = "Employee",
                                            associateId = loanRequest.EmpId,
                                            associateName = $"{employeeDetails.FirstName} {employeeDetails.LastName}"
                                        }, Request.Scheme);

                                        string existingRemarks = !string.IsNullOrEmpty(loanRequest.Remarks)
                                            ? $"<p><strong>Previous Approver Remarks:</strong><br/>{loanRequest.Remarks.Replace("\n", "<br/>")}</p>"
                                            : "";

                                        string htmlMessage = $@"
<p>Dear {nextApproverDetails.FirstName} {nextApproverDetails.LastName},</p>
<p>A loan request requires your approval.</p>

<h3>Request Details</h3>
<p><strong>Employee:</strong> {employeeDetails?.EmployeeCode ?? "N/A"} - {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
<p><strong>Loan Type:</strong> {loanRequest.LoanSetup?.LoanType ?? "N/A"}</p>
<p><strong>Total Loan:</strong> {totalLoanFormatted}</p>
<p><strong>Start Date:</strong> {(loanRequest.StartDate.HasValue ? loanRequest.StartDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
<p><strong>End Date:</strong> {(loanRequest.EndDate.HasValue ? loanRequest.EndDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
{existingRemarks}
<p>Please review and select either <strong>Approve</strong> or <strong>Reject</strong>.</p>
<p><a href='{link}' class='button'>View Request</a></p>
<p>Thank you,<br/>Halda Team</p>";

                                        try
                                        {
                                            await _emailService.SendEmailAsync(nextApproverDetails.PrimaryEmail, subject, htmlMessage);
                                            Console.WriteLine($"✅ Email sent to next approver: {nextApproverDetails.PrimaryEmail}");
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"❌ Failed to send email to {nextApproverDetails.PrimaryEmail}: {ex.Message}");
                                        }
                                    }
                                }

                                results.Add(new { success = true, tableValueId = request.TableValueId, message = "Approval forwarded to next level successfully" });
                            }
                            else
                            {
                                // All approvals completed - finalize the loan
                                Console.WriteLine("✅ All approval levels completed");

                                var (success, message, requiresFurtherApproval) =
                                    await _unitOfWork.loanManagementRepository.ApproveLoanRequestAndCreateLoanMainAsync(
                                        request.TableValueId, companyId, approverId, token);

                                if (!success)
                                {
                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = message });
                                    continue;
                                }

                                string approvalRemarks = !string.IsNullOrEmpty(loanRequest.Remarks)
                                    ? $"<p><strong>Approval Remarks:</strong><br/>{loanRequest.Remarks.Replace("\n", "<br/>")}</p>"
                                    : "";

                                string subject = "Loan Request Approved";
                                string htmlMessage = $@"
<p>Hello,</p>
<p>Congratulations! Your loan request has been approved.</p>
<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
<p><strong>Loan Type:</strong> {loanRequest.LoanSetup?.LoanType ?? "N/A"}</p>
<p><strong>Total Loan:</strong> {totalLoanFormatted}</p>
<p><strong>Start Date:</strong> {(loanRequest.StartDate.HasValue ? loanRequest.StartDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
<p><strong>End Date:</strong> {(loanRequest.EndDate.HasValue ? loanRequest.EndDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
{approvalRemarks}
<p>Thank you,<br/>Halda Team</p>";

                                try
                                {
                                    await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                                    Console.WriteLine("✅ Final approval email sent successfully.");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"❌ Failed to send final approval email: {ex.Message}");
                                }

                                results.Add(new { success = true, tableValueId = request.TableValueId, message = "Loan approved successfully" });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error processing request {request.TableValueId}: {ex.Message}");
                        results.Add(new { success = false, tableValueId = request.TableValueId, message = $"Error: {ex.Message}" });
                    }
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = true, results = results });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Fatal error in ApproveOrRejectLoan: {ex.Message}");
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }


        //        [HttpPost]
        //        public async Task<IActionResult> ApproveOrRejectLoan([FromBody] List<ApprovalActionRequest> requests, CancellationToken token)
        //        {
        //            try
        //            {
        //                // Validate that the request list is not null or empty
        //                if (requests == null || !requests.Any())
        //                {
        //                    return BadRequest(new { success = false, message = "No requests provided" });
        //                }

        //                var approverId = Request.GetEmployeeId();
        //                if (string.IsNullOrEmpty(approverId))
        //                {
        //                    return BadRequest(new { success = false, message = "Approver not found" });
        //                }

        //                var results = new List<object>();
        //                var companyId = User.GetCompanyId();

        //                // Get currency symbol based on company and country
        //                string currencySymbol = "$"; // Default to USD
        //                try
        //                {
        //                    var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);
        //                    if (company != null && !string.IsNullOrEmpty(company.CountryId))
        //                    {
        //                        var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, token);
        //                        if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
        //                        {
        //                            currencySymbol = country.CurrencySymbol;
        //                        }
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    Console.WriteLine($"❌ Failed to retrieve currency symbol for company ID {companyId}: {ex.Message}");
        //                }

        //                foreach (var request in requests)
        //                {
        //                    try
        //                    {
        //                        // Validate status (using same pattern as leave approval)
        //                        if (request.Status != 4 && request.Status != 3) // 4 = Approved, 3 = Rejected
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Invalid status value" });
        //                            continue;
        //                        }

        //                        // Fetch all approvals related to the TableValueId
        //                        var approvalRecords = await _unitOfWork.approvalDataReposiotry
        //                            .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

        //                        if (approvalRecords == null || !approvalRecords.Any())
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Approval records not found" });
        //                            continue;
        //                        }

        //                        // Get the approver's specific record
        //                        var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);
        //                        if (currentApproval == null)
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "You are not authorized to approve/reject this request" });
        //                            continue;
        //                        }

        //                        // Fetch the loan request record
        //                        var loanRequest = await _unitOfWork.loanManagementRepository
        //                            .GetLoanRequestByIdAndCompanyIdAsync(request.TableValueId, companyId, token);
        //                        if (loanRequest == null)
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Loan request not found" });
        //                            continue;
        //                        }

        //                        // ✅ FIXED: Proper remarks accumulation logic
        //                        if (!string.IsNullOrEmpty(request.Remarks))
        //                        {
        //                            // Get current approver details
        //                            var currentApproverDetails = await _unitOfWork.employeeRepository
        //                                .GetEmployeeDataAsync(approverId, token);
        //                            string approverName = currentApproverDetails != null
        //                                ? $"{currentApproverDetails.FirstName} {currentApproverDetails.LastName}"
        //                                : "Approver";

        //                            string newRemark = $"{approverName}: {request.Remarks}";

        //                            // Debug: Check current remarks before update
        //                            Console.WriteLine($"🔍 Before update - LoanRequest {request.TableValueId} remarks: '{loanRequest.Remarks}'");
        //                            Console.WriteLine($"🔍 New remark to add: '{newRemark}'");

        //                            if (string.IsNullOrEmpty(loanRequest.Remarks))
        //                            {
        //                                // First remark
        //                                loanRequest.Remarks = newRemark;
        //                            }
        //                            else
        //                            {
        //                                // Check if we're overwriting or appending
        //                                // If the textarea already contains previous remarks, we need to append the new one
        //                                if (loanRequest.Remarks.Contains(request.Remarks))
        //                                {
        //                                    // The new remark is already in the existing remarks (user didn't modify it)
        //                                    // So we keep the existing remarks as is
        //                                    Console.WriteLine($"ℹ️  Remark already exists in current remarks, keeping existing remarks");
        //                                }
        //                                else
        //                                {
        //                                    // Append to existing remarks
        //                                    loanRequest.Remarks = $"{loanRequest.Remarks}\n{newRemark}";
        //                                    Console.WriteLine($"✅ Appended new remark to existing remarks");
        //                                }
        //                            }

        //                            Console.WriteLine($"🔍 After update - LoanRequest {request.TableValueId} remarks: '{loanRequest.Remarks}'");

        //                            _unitOfWork.loanManagementRepository.UpdateLoanRequest(loanRequest);
        //                            await _unitOfWork.SaveAsync(token); // ✅ Save remarks immediately
        //                        }

        //                        // Fetch employee details
        //                        var employeeDetails = await _unitOfWork.employeeRepository
        //                            .GetEmployeeDataAsync(loanRequest.EmpId, token);
        //                        if (employeeDetails == null)
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Employee not found" });
        //                            continue;
        //                        }

        //                        // Validate companyId
        //                        if (string.IsNullOrEmpty(companyId))
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Company ID not found" });
        //                            continue;
        //                        }

        //                        // Fetch department and designation for emails
        //                        var employeeDept = await _unitOfWork.departmentRepository
        //                            .GetByIdAsync(employeeDetails.DepartmentId, token);
        //                        var employeeDesig = await _unitOfWork.designationRepository
        //                            .GetByIdAsync(employeeDetails.DesignationId, token);

        //                        // Format TotalLoan with dynamic currency symbol
        //                        string totalLoanFormatted = loanRequest.TotalLoan.HasValue
        //                            ? $"{loanRequest.TotalLoan.Value:N2}"
        //                            : "N/A";

        //                        // --------------------
        //                        // If REJECTED
        //                        // --------------------
        //                        if (request.Status == 3)
        //                        {
        //                            foreach (var record in approvalRecords)
        //                            {
        //                                record.Status = Status.Rejected;
        //                            }

        //                            await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

        //                            // Update loan request status to Rejected
        //                            var updateSuccess = await _unitOfWork.loanManagementRepository
        //                                .UpdateLoanRequestStatusAsync(request.TableValueId, Status.Rejected, token);
        //                            if (!updateSuccess)
        //                            {
        //                                results.Add(new { success = false, tableValueId = request.TableValueId, message = "Failed to update loan request status" });
        //                                continue;
        //                            }

        //                            // ✅ Include accumulated remarks in rejection email
        //                            string rejectionRemarks = !string.IsNullOrEmpty(loanRequest.Remarks)
        //                                ? $"<p><strong>Approval Remarks:</strong><br/>{loanRequest.Remarks.Replace("\n", "<br/>")}</p>"
        //                                : "";

        //                            // Send email to employee for rejection
        //                            string subject = "Loan Request Rejected";
        //                            string htmlMessage = $@"
        //<p>Hello,</p>
        //<p>Sorry! Your loan request has been rejected.</p>
        //<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
        //<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
        //<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
        //<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
        //<p><strong>Loan Type:</strong> {loanRequest.LoanSetup?.LoanType ?? "N/A"}</p>
        //<p><strong>Total Loan:</strong> {totalLoanFormatted}</p>
        //{rejectionRemarks}
        //<p>Thank you,<br/>Halda Team</p>";

        //                            try
        //                            {
        //                                await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
        //                                Console.WriteLine("✅ Email sent successfully.");
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                Console.WriteLine($"❌ Failed to send email: {ex.Message}");
        //                            }

        //                            results.Add(new { success = true, tableValueId = request.TableValueId, message = "Loan rejected successfully" });
        //                        }
        //                        // --------------------
        //                        // If APPROVED
        //                        // --------------------
        //                        else if (request.Status == 4)
        //                        {
        //                            // Update current approver
        //                            currentApproval.Status = Status.Completed;
        //                            await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
        //                            await _unitOfWork.SaveAsync(token);

        //                            // Re-fetch to check progress
        //                            var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
        //                                .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

        //                            bool allCompleted = updatedApprovalRecords.All(a => a.Status == Status.Completed);

        //                            if (allCompleted)
        //                            {
        //                                // Call ApproveLoanRequestAndCreateLoanMainAsync to handle final approval
        //                                var (success, message, requiresFurtherApproval) =
        //                                    await _unitOfWork.loanManagementRepository.ApproveLoanRequestAndCreateLoanMainAsync(
        //                                        request.TableValueId, companyId, approverId, token);

        //                                if (!success)
        //                                {
        //                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = message });
        //                                    continue;
        //                                }

        //                                // ✅ Include accumulated remarks in approval email
        //                                string approvalRemarks = !string.IsNullOrEmpty(loanRequest.Remarks)
        //                                    ? $"<p><strong>Approval Remarks:</strong><br/>{loanRequest.Remarks.Replace("\n", "<br/>")}</p>"
        //                                    : "";

        //                                // Send email to employee for approval
        //                                string subject = "Loan Request Approved";
        //                                string htmlMessage = $@"
        //<p>Hello,</p>
        //<p>Congratulations! Your loan request has been approved.</p>
        //<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
        //<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
        //<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
        //<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
        //<p><strong>Loan Type:</strong> {loanRequest.LoanSetup?.LoanType ?? "N/A"}</p>
        //<p><strong>Total Loan:</strong> {totalLoanFormatted}</p>
        //<p><strong>Start Date:</strong> {(loanRequest.StartDate.HasValue ? loanRequest.StartDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
        //<p><strong>End Date:</strong> {(loanRequest.EndDate.HasValue ? loanRequest.EndDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
        //{approvalRemarks}
        //<p>Thank you,<br/>Halda Team</p>";

        //                                try
        //                                {
        //                                    await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
        //                                    Console.WriteLine("✅ Email sent successfully.");
        //                                }
        //                                catch (Exception ex)
        //                                {
        //                                    Console.WriteLine($"❌ Failed to send email: {ex.Message}");
        //                                }

        //                                results.Add(new { success = true, tableValueId = request.TableValueId, message = "Loan approved successfully" });
        //                            }
        //                            else
        //                            {
        //                                // Use helper method to find next approver(s)
        //                                var nextApprovers = await _unitOfWork.approvalDataReposiotry.GetNextApproversAsync(
        //                                    request.TableValueId,
        //                                    "Loan Request",
        //                                    companyId,
        //                                    approverId,
        //                                    token);

        //                                if (nextApprovers.Any())
        //                                {
        //                                    foreach (var nextApprover in nextApprovers)
        //                                    {
        //                                        var nextApproverDetails = await _unitOfWork.employeeRepository
        //                                            .GetEmployeeDataAsync(nextApprover.ApprovaerID, token);

        //                                        if (nextApproverDetails != null)
        //                                        {
        //                                            string subject = "Loan Approval Request";
        //                                            string link = Url.Action("ApprovingList", "Administration", new
        //                                            {
        //                                                type = "Loan Request",
        //                                                associateType = "Employee",
        //                                                associateId = loanRequest.EmpId,
        //                                                associateName = $"{employeeDetails.FirstName} {employeeDetails.LastName}"
        //                                            }, Request.Scheme);

        //                                            // ✅ Show accumulated remarks to next approver
        //                                            string existingRemarks = !string.IsNullOrEmpty(loanRequest.Remarks)
        //                                                ? $"<p><strong>Previous Approver Remarks:</strong><br/>{loanRequest.Remarks.Replace("\n", "<br/>")}</p>"
        //                                                : "";

        //                                            string htmlMessage = $@"
        //<p>Hello,</p>
        //<p>A new loan request requires your approval.</p>
        //<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
        //<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
        //<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
        //<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
        //<p><strong>Loan Type:</strong> {loanRequest.LoanSetup?.LoanType ?? "N/A"}</p>
        //<p><strong>Total Loan:</strong> {totalLoanFormatted}</p>
        //<p><strong>Start Date:</strong> {(loanRequest.StartDate.HasValue ? loanRequest.StartDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
        //<p><strong>End Date:</strong> {(loanRequest.EndDate.HasValue ? loanRequest.EndDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
        //{existingRemarks}
        //<p>Please choose one of the options for Approve or Reject.</p>
        //<p>You can view the request form <a href='{link}'>here</a>.</p>
        //<p>Thank you,<br/>Halda Team</p>";

        //                                            try
        //                                            {
        //                                                await _emailService.SendEmailAsync(nextApproverDetails.PrimaryEmail, subject, htmlMessage);
        //                                                Console.WriteLine("✅ Email sent successfully to next approver.");
        //                                            }
        //                                            catch (Exception ex)
        //                                            {
        //                                                Console.WriteLine($"❌ Failed to send email to next approver: {ex.Message}");
        //                                            }
        //                                        }
        //                                    }
        //                                }

        //                                results.Add(new { success = true, tableValueId = request.TableValueId, message = "Approval status updated successfully" });
        //                            }
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        results.Add(new { success = false, tableValueId = request.TableValueId, message = $"Error processing request: {ex.Message}" });
        //                    }
        //                }

        //                await _unitOfWork.SaveAsync(token);
        //                return Ok(new { success = true, results = results });
        //            }
        //            catch (Exception ex)
        //            {
        //                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
        //            }
        //        }


        [HttpPost]
        public async Task<IActionResult> ApproveOrRejectLoanHalt([FromBody] List<ApprovalActionRequest> requests, CancellationToken token)
        {
            try
            {
                if (requests == null || !requests.Any())
                {
                    return BadRequest(new { success = false, message = "No requests provided" });
                }

                var approverId = Request.GetEmployeeId();
                if (string.IsNullOrEmpty(approverId))
                {
                    return BadRequest(new { success = false, message = "Approver not found" });
                }

                var results = new List<object>();
                var companyId = User.GetCompanyId();

                // Get currency symbol
                string currencySymbol = "$";
                try
                {
                    var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);
                    if (company != null && !string.IsNullOrEmpty(company.CountryId))
                    {
                        var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, token);
                        if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
                        {
                            currencySymbol = country.CurrencySymbol;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to retrieve currency symbol: {ex.Message}");
                }

                foreach (var request in requests)
                {
                    try
                    {
                        if (request.Status != 4 && request.Status != 3)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Invalid status value" });
                            continue;
                        }

                        var approvalRecords = await _unitOfWork.approvalDataReposiotry
                            .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                        if (approvalRecords == null || !approvalRecords.Any())
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Approval records not found" });
                            continue;
                        }

                        var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);
                        if (currentApproval == null)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "You are not authorized to approve/reject this request" });
                            continue;
                        }

                        var loanHalt = await _unitOfWork.loanManagementRepository
                            .GetLoanHaltByIdAsync(request.TableValueId, companyId, token);
                        if (loanHalt == null)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Loan halt request not found" });
                            continue;
                        }

                        // Handle remarks accumulation
                        if (!string.IsNullOrEmpty(request.Remarks))
                        {
                            var currentApproverDetails = await _unitOfWork.employeeRepository
                                .GetEmployeeDataAsync(approverId, token);
                            string approverName = currentApproverDetails != null
                                ? $"{currentApproverDetails.FirstName} {currentApproverDetails.LastName}"
                                : "Approver";

                            string newRemark = $"{approverName}: {request.Remarks}";

                            Console.WriteLine($"🔍 Loan Halt - Before update - remarks: '{loanHalt.Remarks}'");
                            Console.WriteLine($"🔍 Loan Halt - New remark: '{newRemark}'");

                            if (string.IsNullOrEmpty(loanHalt.Remarks))
                            {
                                loanHalt.Remarks = newRemark;
                            }
                            else if (!loanHalt.Remarks.Contains(request.Remarks))
                            {
                                loanHalt.Remarks = $"{loanHalt.Remarks}\n{newRemark}";
                            }

                            Console.WriteLine($"🔍 Loan Halt - After update - remarks: '{loanHalt.Remarks}'");

                            _unitOfWork.loanManagementRepository.UpdateLoanHalt(loanHalt);
                            await _unitOfWork.SaveAsync(token);
                        }

                        if (string.IsNullOrEmpty(companyId))
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Company ID not found" });
                            continue;
                        }

                        var employeeDetails = await _unitOfWork.employeeRepository
                            .GetEmployeeDataAsync(loanHalt.EmpId, token);
                        if (employeeDetails == null)
                        {
                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Employee not found" });
                            continue;
                        }

                        var employeeDept = employeeDetails.DepartmentId != null
                            ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, token)
                            : null;
                        var employeeDesig = employeeDetails.DesignationId != null
                            ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, token)
                            : null;

                        // Fetch LoanMain if not loaded
                        if (loanHalt.LoanMain == null && !string.IsNullOrEmpty(loanHalt.LoanMainId))
                        {
                            loanHalt.LoanMain = await _unitOfWork.loanManagementRepository
                                .GetLoanMainByIdAsync(loanHalt.LoanMainId, companyId, token);
                        }

                        string totalLoanFormatted = loanHalt.LoanMain?.TotalLoan.HasValue == true
                            ? $"{loanHalt.LoanMain.TotalLoan.Value:N2}"
                            : "N/A";

                        // Fetch LoanInstallment if not loaded
                        if (loanHalt.LoanInstallment == null && !string.IsNullOrEmpty(loanHalt.LoanInstallmentId))
                        {
                            loanHalt.LoanInstallment = await _unitOfWork.loanManagementRepository
                                .GetLoanInstallmentByIdAsync(loanHalt.LoanInstallmentId, token);
                        }

                        string loanHaltMonth = loanHalt.LoanInstallment?.LoanProcessDate != null
                            ? loanHalt.LoanInstallment.LoanProcessDate.ToString("MMMM yyyy")
                            : "N/A";

                        string accumulatedRemarks = !string.IsNullOrEmpty(loanHalt.Remarks)
                            ? $"<p><strong>Approval Remarks:</strong><br/>{loanHalt.Remarks.Replace("\n", "<br/>")}</p>"
                            : "";

                        // REJECTION
                        if (request.Status == 3)
                        {
                            foreach (var record in approvalRecords)
                            {
                                record.Status = Status.Rejected;
                            }

                            await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

                            loanHalt.Status = Status.Rejected;
                            _unitOfWork.loanManagementRepository.UpdateLoanHalt(loanHalt);

                            string subject = "Loan Halt Request Rejected";
                            string htmlMessage = $@"
<p>Hello,</p>
<p>Sorry! Your loan halt request has been rejected.</p>
<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>
<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>
{accumulatedRemarks}
<p>Thank you,<br/>Halda Team</p>";

                            try
                            {
                                await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                                Console.WriteLine("✅ Rejection email sent successfully.");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Failed to send rejection email: {ex.Message}");
                            }

                            results.Add(new { success = true, tableValueId = request.TableValueId, message = "Loan halt rejected successfully" });
                        }
                        // APPROVAL
                        else if (request.Status == 4)
                        {
                            // Update current approver status
                            currentApproval.Status = Status.Completed;
                            await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
                            await _unitOfWork.SaveAsync(token);

                            Console.WriteLine($"✅ Updated approval for {approverId} to Completed");

                            // Re-fetch approval records
                            var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                                .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                            // ✅ FIX: Get current approver's level order
                            int currentLevel = currentApproval.LevelOrder;
                            Console.WriteLine($"🔍 Current approver level: {currentLevel}");

                            // ✅ FIX: Find next level approvers
                            var nextLevelOrder = updatedApprovalRecords
                                .Where(a => a.LevelOrder > currentLevel && a.Status == Status.Pending)
                                .OrderBy(a => a.LevelOrder)
                                .Select(a => a.LevelOrder)
                                .FirstOrDefault();

                            Console.WriteLine($"🔍 Next level order: {nextLevelOrder}");

                            if (nextLevelOrder > 0)
                            {
                                // Set status to InApproval during the approval process
                                loanHalt.Status = Status.InApproval;
                                _unitOfWork.loanManagementRepository.UpdateLoanHalt(loanHalt);

                                // Get all approvers at the next level
                                var nextLevelApprovers = updatedApprovalRecords
                                    .Where(a => a.LevelOrder == nextLevelOrder && a.Status == Status.Pending)
                                    .ToList();

                                Console.WriteLine($"🔍 Found {nextLevelApprovers.Count} approvers at next level");

                                // Send email to next level approvers
                                foreach (var nextApprover in nextLevelApprovers)
                                {
                                    var nextApproverDetails = await _unitOfWork.employeeRepository
                                        .GetEmployeeDataAsync(nextApprover.ApprovaerID, token);

                                    if (nextApproverDetails != null)
                                    {
                                        string subject = "Loan Halt Approval Request";
                                        string link = Url.Action("ApprovingList", "Administration", new
                                        {
                                            type = "Loan Halt Request",
                                            associateType = "Employee",
                                            associateId = loanHalt.EmpId,
                                            associateName = $"{employeeDetails.FirstName} {employeeDetails.LastName}"
                                        }, Request.Scheme);

                                        string existingRemarks = !string.IsNullOrEmpty(loanHalt.Remarks)
                                            ? $"<p><strong>Previous Approver Remarks:</strong><br/>{loanHalt.Remarks.Replace("\n", "<br/>")}</p>"
                                            : "";

                                        string htmlMessage = $@"
<p>Dear {nextApproverDetails.FirstName} {nextApproverDetails.LastName},</p>
<p>A loan halt request requires your approval.</p>

<h3>Request Details</h3>
<p><strong>Employee:</strong> {employeeDetails?.EmployeeCode ?? "N/A"} - {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>
<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>
{existingRemarks}
<p>Please review and select either <strong>Approve</strong> or <strong>Reject</strong>.</p>
<p><a href='{link}' class='button'>View Request</a></p>
<p>Thank you,<br/>Halda Team</p>";

                                        try
                                        {
                                            await _emailService.SendEmailAsync(nextApproverDetails.PrimaryEmail, subject, htmlMessage);
                                            Console.WriteLine($"✅ Email sent to next approver: {nextApproverDetails.PrimaryEmail}");
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"❌ Failed to send email to {nextApproverDetails.PrimaryEmail}: {ex.Message}");
                                        }
                                    }
                                }

                                results.Add(new { success = true, tableValueId = request.TableValueId, message = "Approval forwarded to next level successfully" });
                            }
                            else
                            {
                                // All approvals completed - finalize the loan halt
                                Console.WriteLine("✅ All approval levels completed");

                                loanHalt.Status = Status.Approved;
                                _unitOfWork.loanManagementRepository.UpdateLoanHalt(loanHalt);

                                // Perform the loan halt approval logic
                                var allInstallments = await _unitOfWork.loanManagementRepository
                                    .GetLoanInstallmentsByLoanMainIdAsync(loanHalt.LoanMainId, companyId, token);

                                var haltedInstallment = await _unitOfWork.loanManagementRepository
                                    .GetLoanInstallmentByIdAsync(loanHalt.LoanInstallmentId, token);

                                if (haltedInstallment == null)
                                {
                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "Halted installment not found" });
                                    continue;
                                }

                                double instAmountPerMonth = haltedInstallment.InstAmountPerMonth > 0
                                    ? haltedInstallment.InstAmountPerMonth
                                    : haltedInstallment.InstallmentAmount;

                                if (instAmountPerMonth <= 0)
                                {
                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "Invalid installment amount" });
                                    continue;
                                }

                                var lastInstallment = allInstallments
                                    .Where(i => !i.IsDelete)
                                    .OrderByDescending(i => i.LoanProcessDate)
                                    .FirstOrDefault();

                                if (lastInstallment == null)
                                {
                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "No active installments found" });
                                    continue;
                                }

                                var loanMain = await _unitOfWork.loanManagementRepository
                                    .GetLoanMainByIdAsync(loanHalt.LoanMainId, companyId, token);

                                if (loanMain == null)
                                {
                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "Loan main record not found" });
                                    continue;
                                }

                                // Calculate the next LoanProcessDate
                                DateTime baseDate = lastInstallment.LoanProcessDate.AddMonths(1);
                                int year = baseDate.Year;
                                int month = baseDate.Month;

                                var salarySetup = await _unitOfWork.loanManagementRepository
                                    .GetSalarySetupAsync(companyId, token);

                                int day = salarySetup?.IsLastDayProcess == true
                                    ? DateTime.DaysInMonth(year, month)
                                    : (salarySetup?.ProcessDate > 0 && salarySetup.ProcessDate <= 31
                                        ? Math.Min(salarySetup.ProcessDate, DateTime.DaysInMonth(year, month))
                                        : DateTime.DaysInMonth(year, month));

                                DateTime newLoanProcessDate = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);

                                // Determine installment period and number
                                TimeSpan duration = lastInstallment.InstallmentEndDate - lastInstallment.InstallmentStartDate;
                                bool isSamePeriod = newLoanProcessDate >= lastInstallment.InstallmentStartDate &&
                                                    newLoanProcessDate <= lastInstallment.InstallmentEndDate;

                                int newInstallmentNumber = isSamePeriod ? lastInstallment.InstallmentNumber : lastInstallment.InstallmentNumber + 1;
                                DateTime newStartDate = isSamePeriod ? lastInstallment.InstallmentStartDate : lastInstallment.InstallmentEndDate;
                                DateTime newEndDate = newStartDate.Add(duration);

                                // Calculate final installment amount
                                double totalLoan = loanMain.TotalLoan ?? 0;
                                int totalInstallments = loanMain.InsNumber ?? 1;
                                double calculatedAmount = totalLoan / totalInstallments;

                                var newInstallment = new LoanInstallment
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    EmpId = loanHalt.EmpId,
                                    LoanMainId = loanHalt.LoanMainId,
                                    InstallmentNumber = newInstallmentNumber,
                                    InstallmentStartDate = newStartDate,
                                    InstallmentEndDate = newEndDate,
                                    LoanProcessDate = newLoanProcessDate,
                                    InstallmentAmount = calculatedAmount,
                                    InstAmountPerMonth = instAmountPerMonth,
                                    IsPaid = false,
                                    DocPath = null,
                                    CompanyId = companyId,
                                    CreatedByUserId = approverId,
                                    DateAdded = DateTime.UtcNow
                                };

                                await _unitOfWork.loanManagementRepository.AddLoanInstallmentAsync(newInstallment, token);

                                // Soft-delete the halted installment
                                haltedInstallment.IsDelete = true;
                                _unitOfWork.loanManagementRepository.UpdateLoanInstallment(haltedInstallment);

                                // Send final approval email to employee
                                string subject = "Loan Halt Request Approved";
                                string htmlMessage = $@"
<p>Hello,</p>
<p>Congratulations! Your loan halt request has been approved.</p>
<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>
<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>
{accumulatedRemarks}
<p>Thank you,<br/>Halda Team</p>";

                                try
                                {
                                    await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                                    Console.WriteLine("✅ Final approval email sent successfully.");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"❌ Failed to send final approval email: {ex.Message}");
                                }

                                results.Add(new { success = true, tableValueId = request.TableValueId, message = "Loan halt approved successfully" });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error processing request {request.TableValueId}: {ex.Message}");
                        results.Add(new { success = false, tableValueId = request.TableValueId, message = $"Error: {ex.Message}" });
                    }
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = true, results = results });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Fatal error in ApproveOrRejectLoanHalt: {ex.Message}");
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }


        //        [HttpPost]
        //        public async Task<IActionResult> ApproveOrRejectLoanHalt([FromBody] List<ApprovalActionRequest> requests, CancellationToken token)
        //        {
        //            try
        //            {
        //                // Validate that the request list is not null or empty
        //                if (requests == null || !requests.Any())
        //                {
        //                    return BadRequest(new { success = false, message = "No requests provided" });
        //                }

        //                var approverId = Request.GetEmployeeId();
        //                if (string.IsNullOrEmpty(approverId))
        //                {
        //                    return BadRequest(new { success = false, message = "Approver not found" });
        //                }

        //                var results = new List<object>();
        //                var companyId = User.GetCompanyId();

        //                // Get currency symbol based on company and country
        //                string currencySymbol = "$"; // Default to USD
        //                try
        //                {
        //                    var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);
        //                    if (company != null && !string.IsNullOrEmpty(company.CountryId))
        //                    {
        //                        var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, token);
        //                        if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
        //                        {
        //                            currencySymbol = country.CurrencySymbol;
        //                        }
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    Console.WriteLine($"❌ Failed to retrieve currency symbol for company ID {companyId}: {ex.Message}");
        //                }

        //                foreach (var request in requests)
        //                {
        //                    try
        //                    {
        //                        // Validate status
        //                        if (request.Status != 4 && request.Status != 3)
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Invalid status value" });
        //                            continue;
        //                        }

        //                        // Fetch all approvals related to the TableValueId
        //                        var approvalRecords = await _unitOfWork.approvalDataReposiotry
        //                            .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

        //                        if (approvalRecords == null || !approvalRecords.Any())
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Approval records not found" });
        //                            continue;
        //                        }

        //                        // Get the approver's specific record
        //                        var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);
        //                        if (currentApproval == null)
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "You are not authorized to approve/reject this request" });
        //                            continue;
        //                        }

        //                        // Fetch the loan halt request record
        //                        var loanHalt = await _unitOfWork.loanManagementRepository
        //                            .GetLoanHaltByIdAsync(request.TableValueId, companyId, token);
        //                        if (loanHalt == null)
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Loan halt request not found" });
        //                            continue;
        //                        }

        //                        // ✅ ADD REMARKS ACCUMULATION LOGIC FOR LOAN HALT
        //                        if (!string.IsNullOrEmpty(request.Remarks))
        //                        {
        //                            // Get current approver details
        //                            var currentApproverDetails = await _unitOfWork.employeeRepository
        //                                .GetEmployeeDataAsync(approverId, token);
        //                            string approverName = currentApproverDetails != null
        //                                ? $"{currentApproverDetails.FirstName} {currentApproverDetails.LastName}"
        //                                : "Approver";

        //                            string newRemark = $"{approverName}: {request.Remarks}";

        //                            // Debug: Check current remarks before update
        //                            Console.WriteLine($"🔍 Loan Halt - Before update - LoanHalt {request.TableValueId} remarks: '{loanHalt.Remarks}'");
        //                            Console.WriteLine($"🔍 Loan Halt - New remark to add: '{newRemark}'");

        //                            if (string.IsNullOrEmpty(loanHalt.Remarks))
        //                            {
        //                                // First remark
        //                                loanHalt.Remarks = newRemark;
        //                            }
        //                            else
        //                            {
        //                                // Always append the new remark
        //                                loanHalt.Remarks = $"{loanHalt.Remarks}\n{newRemark}";
        //                            }

        //                            Console.WriteLine($"🔍 Loan Halt - After update - LoanHalt {request.TableValueId} remarks: '{loanHalt.Remarks}'");

        //                            _unitOfWork.loanManagementRepository.UpdateLoanHalt(loanHalt);
        //                            await _unitOfWork.SaveAsync(token); // Save remarks immediately
        //                        }

        //                        // Validate companyId
        //                        if (string.IsNullOrEmpty(companyId))
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Company ID not found" });
        //                            continue;
        //                        }

        //                        // Fetch employee details
        //                        var employeeDetails = await _unitOfWork.employeeRepository
        //                            .GetEmployeeDataAsync(loanHalt.EmpId, token);
        //                        if (employeeDetails == null)
        //                        {
        //                            results.Add(new { success = false, tableValueId = request.TableValueId, message = "Employee not found" });
        //                            continue;
        //                        }

        //                        // Fetch department and designation for emails
        //                        var employeeDept = employeeDetails.DepartmentId != null
        //                            ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, token)
        //                            : null;
        //                        var employeeDesig = employeeDetails.DesignationId != null
        //                            ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, token)
        //                            : null;

        //                        // Fetch LoanMain explicitly if not loaded
        //                        if (loanHalt.LoanMain == null && !string.IsNullOrEmpty(loanHalt.LoanMainId))
        //                        {
        //                            loanHalt.LoanMain = await _unitOfWork.loanManagementRepository
        //                                .GetLoanMainByIdAsync(loanHalt.LoanMainId, companyId, token);
        //                        }

        //                        // Format Loan Amount with dynamic currency symbol
        //                        string totalLoanFormatted = loanHalt.LoanMain?.TotalLoan.HasValue == true
        //                            ? $"{loanHalt.LoanMain.TotalLoan.Value:N2}"
        //                            : "N/A";

        //                        // Fetch LoanInstallment explicitly if not loaded
        //                        if (loanHalt.LoanInstallment == null && !string.IsNullOrEmpty(loanHalt.LoanInstallmentId))
        //                        {
        //                            loanHalt.LoanInstallment = await _unitOfWork.loanManagementRepository
        //                                .GetLoanInstallmentByIdAsync(loanHalt.LoanInstallmentId, token);
        //                        }

        //                        // Format Loan Halt Month
        //                        string loanHaltMonth = loanHalt.LoanInstallment?.LoanProcessDate != null
        //                            ? loanHalt.LoanInstallment.LoanProcessDate.ToString("MMMM yyyy")
        //                            : "N/A";

        //                        // ✅ Include accumulated remarks in emails
        //                        string accumulatedRemarks = !string.IsNullOrEmpty(loanHalt.Remarks)
        //                            ? $"<p><strong>Approval Remarks:</strong><br/>{loanHalt.Remarks.Replace("\n", "<br/>")}</p>"
        //                            : "";

        //                        // --------------------
        //                        // If REJECTED
        //                        // --------------------
        //                        if (request.Status == 3)
        //                        {
        //                            foreach (var record in approvalRecords)
        //                            {
        //                                record.Status = Status.Rejected;
        //                            }

        //                            await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

        //                            // Update loan halt status to Rejected
        //                            loanHalt.Status = Status.Rejected;
        //                            _unitOfWork.loanManagementRepository.UpdateLoanHalt(loanHalt);

        //                            // Send email to employee for rejection
        //                            string subject = "Loan Halt Request Rejected";
        //                            string htmlMessage = $@"
        //<p>Hello,</p>
        //<p>Sorry! Your loan halt request has been rejected.</p>
        //<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
        //<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
        //<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
        //<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
        //<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>
        //<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>
        //{accumulatedRemarks}
        //<p>Thank you,<br/>Halda Team</p>";

        //                            try
        //                            {
        //                                await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
        //                                Console.WriteLine("✅ Email sent successfully.");
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                Console.WriteLine($"❌ Failed to send email: {ex.Message}");
        //                            }

        //                            results.Add(new { success = true, tableValueId = request.TableValueId, message = "Loan halt rejected successfully" });
        //                        }
        //                        // --------------------
        //                        // If APPROVED
        //                        // --------------------
        //                        else if (request.Status == 4)
        //                        {
        //                            // Update current approver
        //                            currentApproval.Status = Status.Completed;
        //                            await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
        //                            await _unitOfWork.SaveAsync(token);

        //                            // Re-fetch to check progress
        //                            var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
        //                                .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

        //                            bool allCompleted = updatedApprovalRecords.All(a => a.Status == Status.Completed);

        //                            if (allCompleted)
        //                            {
        //                                // Update loan halt status to Approved
        //                                loanHalt.Status = Status.Approved;
        //                                _unitOfWork.loanManagementRepository.UpdateLoanHalt(loanHalt);

        //                                // Perform the loan halt approval logic
        //                                var allInstallments = await _unitOfWork.loanManagementRepository
        //                                    .GetLoanInstallmentsByLoanMainIdAsync(loanHalt.LoanMainId, companyId, token);

        //                                var haltedInstallment = await _unitOfWork.loanManagementRepository
        //                                    .GetLoanInstallmentByIdAsync(loanHalt.LoanInstallmentId, token);

        //                                if (haltedInstallment == null)
        //                                {
        //                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "Halted installment not found" });
        //                                    continue;
        //                                }

        //                                double instAmountPerMonth = haltedInstallment.InstAmountPerMonth > 0
        //                                    ? haltedInstallment.InstAmountPerMonth
        //                                    : haltedInstallment.InstallmentAmount;

        //                                if (instAmountPerMonth <= 0)
        //                                {
        //                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "Invalid installment amount" });
        //                                    continue;
        //                                }

        //                                var lastInstallment = allInstallments
        //                                    .Where(i => !i.IsDelete)
        //                                    .OrderByDescending(i => i.LoanProcessDate)
        //                                    .FirstOrDefault();

        //                                if (lastInstallment == null)
        //                                {
        //                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "No active installments found" });
        //                                    continue;
        //                                }

        //                                var loanMain = await _unitOfWork.loanManagementRepository
        //                                    .GetLoanMainByIdAsync(loanHalt.LoanMainId, companyId, token);

        //                                if (loanMain == null)
        //                                {
        //                                    results.Add(new { success = false, tableValueId = request.TableValueId, message = "Loan main record not found" });
        //                                    continue;
        //                                }

        //                                // Calculate the next LoanProcessDate
        //                                DateTime baseDate = lastInstallment.LoanProcessDate.AddMonths(1);
        //                                int year = baseDate.Year;
        //                                int month = baseDate.Month;

        //                                var salarySetup = await _unitOfWork.loanManagementRepository
        //                                    .GetSalarySetupAsync(companyId, token);

        //                                int day = salarySetup?.IsLastDayProcess == true
        //                                    ? DateTime.DaysInMonth(year, month)
        //                                    : (salarySetup?.ProcessDate > 0 && salarySetup.ProcessDate <= 31
        //                                        ? Math.Min(salarySetup.ProcessDate, DateTime.DaysInMonth(year, month))
        //                                        : DateTime.DaysInMonth(year, month));

        //                                DateTime newLoanProcessDate = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);

        //                                // Determine installment period and number
        //                                TimeSpan duration = lastInstallment.InstallmentEndDate - lastInstallment.InstallmentStartDate;
        //                                bool isSamePeriod = newLoanProcessDate >= lastInstallment.InstallmentStartDate &&
        //                                                    newLoanProcessDate <= lastInstallment.InstallmentEndDate;

        //                                int newInstallmentNumber = isSamePeriod ? lastInstallment.InstallmentNumber : lastInstallment.InstallmentNumber + 1;
        //                                DateTime newStartDate = isSamePeriod ? lastInstallment.InstallmentStartDate : lastInstallment.InstallmentEndDate;
        //                                DateTime newEndDate = newStartDate.Add(duration);

        //                                // Calculate final installment amount
        //                                double totalLoan = loanMain.TotalLoan ?? 0;
        //                                int totalInstallments = loanMain.InsNumber ?? 1;
        //                                double calculatedAmount = totalLoan / totalInstallments;

        //                                var newInstallment = new LoanInstallment
        //                                {
        //                                    Id = Guid.NewGuid().ToString(),
        //                                    EmpId = loanHalt.EmpId,
        //                                    LoanMainId = loanHalt.LoanMainId,
        //                                    InstallmentNumber = newInstallmentNumber,
        //                                    InstallmentStartDate = newStartDate,
        //                                    InstallmentEndDate = newEndDate,
        //                                    LoanProcessDate = newLoanProcessDate,
        //                                    InstallmentAmount = calculatedAmount,
        //                                    InstAmountPerMonth = instAmountPerMonth,
        //                                    IsPaid = false,
        //                                    DocPath = null,
        //                                    CompanyId = companyId,
        //                                    CreatedByUserId = approverId,
        //                                    DateAdded = DateTime.UtcNow
        //                                };

        //                                await _unitOfWork.loanManagementRepository.AddLoanInstallmentAsync(newInstallment, token);

        //                                // Soft-delete the halted installment
        //                                haltedInstallment.IsDelete = true;
        //                                _unitOfWork.loanManagementRepository.UpdateLoanInstallment(haltedInstallment);

        //                                // Send email to employee for approval
        //                                string subject = "Loan Halt Request Approved";
        //                                string htmlMessage = $@"
        //<p>Hello,</p>
        //<p>Congratulations! Your loan halt request has been approved.</p>
        //<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
        //<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
        //<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
        //<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
        //<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>
        //<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>
        //{accumulatedRemarks}
        //<p>Thank you,<br/>Halda Team</p>";

        //                                try
        //                                {
        //                                    await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
        //                                    Console.WriteLine("✅ Email sent successfully.");
        //                                }
        //                                catch (Exception ex)
        //                                {
        //                                    Console.WriteLine($"❌ Failed to send email: {ex.Message}");
        //                                }

        //                                results.Add(new { success = true, tableValueId = request.TableValueId, message = "Loan halt approved successfully" });
        //                            }
        //                            else
        //                            {
        //                                // Set status to InApproval during the approval process
        //                                loanHalt.Status = Status.InApproval;
        //                                _unitOfWork.loanManagementRepository.UpdateLoanHalt(loanHalt);

        //                                // Use helper method to find next approver(s)
        //                                var nextApprovers = await _unitOfWork.approvalDataReposiotry.GetNextApproversAsync(
        //                                    request.TableValueId,
        //                                    "Loan Halt Request",
        //                                    companyId,
        //                                    approverId,
        //                                    token);

        //                                if (nextApprovers.Any())
        //                                {
        //                                    foreach (var nextApprover in nextApprovers)
        //                                    {
        //                                        var nextApproverDetails = await _unitOfWork.employeeRepository
        //                                            .GetEmployeeDataAsync(nextApprover.ApprovaerID, token);

        //                                        if (nextApproverDetails != null)
        //                                        {
        //                                            string subject = "Loan Halt Approval Request";
        //                                            string link = Url.Action("ApprovingList", "Administration", new
        //                                            {
        //                                                type = "Loan Halt Request",
        //                                                associateType = "Employee",
        //                                                associateId = loanHalt.EmpId,
        //                                                associateName = $"{employeeDetails.FirstName} {employeeDetails.LastName}"
        //                                            }, Request.Scheme);

        //                                            // ✅ Show accumulated remarks to next approver
        //                                            string existingRemarks = !string.IsNullOrEmpty(loanHalt.Remarks)
        //                                                ? $"<p><strong>Previous Approver Remarks:</strong><br/>{loanHalt.Remarks.Replace("\n", "<br/>")}</p>"
        //                                                : "";

        //                                            string htmlMessage = $@"
        //<p>Hello,</p>
        //<p>A new loan halt request requires your approval.</p>
        //<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
        //<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
        //<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
        //<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
        //<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>
        //<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>
        //{existingRemarks}
        //<p>Please choose one of the options for Approve or Reject.</p>
        //<p>You can view the request form <a href='{link}'>here</a>.</p>
        //<p>Thank you,<br/>Halda Team</p>";

        //                                            try
        //                                            {
        //                                                await _emailService.SendEmailAsync(nextApproverDetails.PrimaryEmail, subject, htmlMessage);
        //                                                Console.WriteLine("✅ Email sent successfully to next approver.");
        //                                            }
        //                                            catch (Exception ex)
        //                                            {
        //                                                Console.WriteLine($"❌ Failed to send email to next approver: {ex.Message}");
        //                                            }
        //                                        }
        //                                    }
        //                                }

        //                                results.Add(new { success = true, tableValueId = request.TableValueId, message = "Approval status updated successfully" });
        //                            }
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        results.Add(new { success = false, tableValueId = request.TableValueId, message = $"Error processing request: {ex.Message}" });
        //                    }
        //                }

        //                await _unitOfWork.SaveAsync(token);
        //                return Ok(new { success = true, results = results });
        //            }
        //            catch (Exception ex)
        //            {
        //                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
        //            }
        //        }





        [HttpGet]
        public async Task<IActionResult> GetFormLabels(string formName)
        {
            try
            {
                var companyId = User.GetCompanyId();

                var formLabel = await _unitOfWork.formLabelRepository.GetFormLabelsAsync(formName, companyId);

                if (formLabel == null)
                {
                    // Return empty response to let frontend parse HTML
                    return Ok(new { Success = true, Data = (FormLabel?)null });
                }

                return Ok(new { Success = true, Data = formLabel });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // POST: Save form label configuration
        [HttpPost]
        public async Task<IActionResult> SaveFormLabels([FromBody] FormLabelDTO formLabel, CancellationToken token)
        {
            try
            {
                // Get the company ID
                var companyId = User.GetCompanyId();
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { Success = false, Message = "Invalid data" });
                }

                // Check whether label data about the form exists
                var existingFormLabel = await _unitOfWork.formLabelRepository.GetFormLabelsAsync(formLabel.FormName, companyId);

                if (existingFormLabel != null)
                {
                    // Update existing configuration
                    existingFormLabel.LabelInfo.Clear();
                    // Create a collection of label info
                    ICollection<LabelInfo> LabelInfoList = new List<LabelInfo>();
                    // Iterate over each label
                    foreach (LabelInfoDTO labelInfoDto in formLabel.LabelInfo)
                    {
                        LabelInfo labelInfo = new LabelInfo
                        {
                            FormId = existingFormLabel.Id,
                            Name = labelInfoDto.Name,
                            ForAttribute = labelInfoDto.ForAttribute,
                            Description = labelInfoDto.Description,
                            CustomName = labelInfoDto.CustomName,
                            IsShown = labelInfoDto.IsShown,
                            IsReadOnly = labelInfoDto.IsReadOnly,
                            IsRequired = labelInfoDto.IsRequired,
                            CompanyId = companyId
                        };

                        LabelInfoList.Add(labelInfo);
                    }
                    existingFormLabel.LabelInfo = LabelInfoList;
                    await _unitOfWork.formLabelRepository.UpdateFormLabelsAsync(existingFormLabel);
                }
                else
                {
                    // Create a new FormLabel object
                    FormLabel newFormLabel = new FormLabel
                    {
                        FormName = formLabel.FormName,
                        CompanyId = companyId
                    };

                    // Create a new list of label information
                    ICollection<LabelInfo> newLabelInfo = formLabel.LabelInfo.Select(li => new LabelInfo
                    {
                        FormId = newFormLabel.Id,
                        Name = li.Name,
                        ForAttribute = li.ForAttribute,
                        Description = li.Description,
                        CustomName = li.CustomName,
                        IsShown = li.IsShown,
                        IsReadOnly = li.IsReadOnly,
                        IsRequired = li.IsRequired,
                        CompanyId = companyId
                    }).ToList();

                    newFormLabel.LabelInfo = newLabelInfo;

                    // Add new configuration
                    await _unitOfWork.formLabelRepository.AddFormLabelsAsync(newFormLabel);
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { Success = true, Message = "Form labels saved successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // DELETE: Remove form label configuration
        [HttpDelete]
        public async Task<IActionResult> DeleteFormLabels(string formName, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                var formLabel = await _unitOfWork.formLabelRepository.GetFormLabelsAsync(formName, companyId);

                if (formLabel == null)
                {
                    return Ok(new { Success = true, Message = "Currently using default configuration" });
                }
                await _unitOfWork.formLabelRepository.DeleteFormLabelsAsync(formLabel);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { Success = true, Message = "Restored form configuration successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetVariableSLNo(string type, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(type))
                {
                    return BadRequest(new { error = true, message = "Type parameter is required" });
                }

                var sl = await _unitOfWork.variableRepository.GetSLNo(companyId, type, token);
                return Ok(sl);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        public async Task<JsonResult> GetApprvaerReqDataList(CancellationToken token, string approvalType = "", string associatedType = "", string associatedId = "", string searchquery = "")
        {
            try
            {
                var companyId = User.GetCompanyId();
                var approverID = Request.GetEmployeeId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "No Company ID found for the current user." });
                }

                var approvalTypes = await _unitOfWork.variableRepository.GetByConditionAsync(predicate: u => u.Type == "approval", token);

                List<string> typesToProcess;

                if (string.IsNullOrEmpty(approvalType))
                {
                    typesToProcess = approvalTypes.Select(a => a.Value).ToList();
                }
                else
                {
                    typesToProcess = new List<string> { approvalType };
                }

                var flatResultList = new List<ApprovalItemDTO>();

                foreach (var type in typesToProcess)
                {


                    var approvalList = await _unitOfWork.approvalDataReposiotry.GetApprovallistAsync(
                        searchquery, companyId, approverID, type, token);

                    if (approvalList == null || !approvalList.Any())
                        continue;

                    foreach (var approval in approvalList)
                    {
                        object detail = null;
                        List<string> associatedIds = new();

                        switch (type)
                        {
                            case "Leave Request":
                                var leave = await _unitOfWork.empLeaveableRepository.GetEmployeeLeaveAvailByIdAsync(approval.tblvalueid, token);

                                if (leave == null)
                                    continue;

                                leave.FormattedFromDate = leave.FromDate != default ? leave.FromDate.ToString("dd-MMM-yyyy") : string.Empty;
                                leave.FormattedToDate = leave.ToDate != default ? leave.ToDate.ToString("dd-MMM-yyyy") : string.Empty;
                                associatedIds = new[] { leave.DepartmentId, leave.DesignationId, leave.UnitId, leave.LineId, leave.FloorId }.Where(x => !string.IsNullOrEmpty(x)).ToList();
                                detail = leave;
                                break;

                            case "Recruitment":
                                var job = await _unitOfWork.applicantRepository.GetJobApplicationById(approval.tblvalueid, token);
                                if (job == null) continue;
                                job.AnySuggestion = job.ResponseDate?.ToString("dd-MMM-yyyy");
                                if (!string.IsNullOrEmpty(job.OfferLetter))
                                {
                                    string pattern = @"\b(\d{1,2}[-/.]\d{1,2}[-/.]\d{4}|\d{4}[-/.]\d{2}[-/.]\d{2}|\d{1,2}-[A-Za-z]{3}-\d{4}|\b[A-Za-z]{3} \d{1,2}, \d{4}|\d{1,2} [A-Za-z]+ \d{4})\b";
                                    Match match = Regex.Match(job.OfferLetter, pattern);
                                    if (match.Success && DateTime.TryParse(match.Value, out var parsed))
                                        job.OfferLetter = parsed.ToString("dd-MMM-yyyy");
                                }
                                associatedIds = new[] { job.JobPost?.Designation?.DepartmentId, job.JobPost?.DesignationId }.Where(x => !string.IsNullOrEmpty(x)).ToList();
                                detail = job;
                                break;

                            case "Employee Course":
                                var course = await _unitOfWork.employeeCourseRepository.GetEmployeeCourseDetailsForApprovalAsync(approval.tblvalueid, token);
                                if (course == null) continue;
                                associatedIds = new[] { course.Employee.DepartmentId, course.Employee.DesignationId, course.Employee.UnitId, course.Employee.LineId, course.Employee.FloorId }.Where(x => !string.IsNullOrEmpty(x)).ToList();
                                detail = course;
                                break;

                            case "CareerPath Task Request":
                                var career = await _unitOfWork.careerProgressRepository.GetEmployeeCareerPathDetailsForApprovalAsync(approval.tblvalueid, token);
                                if (career == null) continue;
                                associatedIds = new[] { career.Employee.DepartmentId, career.Employee.DesignationId, career.Employee.UnitId, career.Employee.LineId, career.Employee.FloorId }.Where(x => !string.IsNullOrEmpty(x)).ToList();
                                detail = career;
                                break;

                            case "Resign Request":
                                var resigns = await _unitOfWork.resignRequestRepository.GetResignRequestsDetailsEmployee(approval.tblvalueid, companyId);
                                var resign = resigns?.FirstOrDefault();
                                if (resign == null) continue;
                                resign.FormattedLastWorkDay = resign.LastWorkDay.ToString("dd-MMM-yyyy");
                                resign.FormattedResignDate = resign.ResignDate.ToString("dd-MMM-yyyy");
                                resign.FormattedSubmitDate = resign.SubmitDate.ToString("dd-MMM-yyyy");
                                associatedIds = new[] { resign.DepartmentId, resign.DesignationId, resign.UnitId, resign.LineId, resign.FloorId }.Where(x => !string.IsNullOrEmpty(x)).ToList();
                                detail = resign;
                                break;

                            case "Loan Request":
                                var loans = await _unitOfWork.loanManagementRepository.GetLoanRequestsDetails(approval.tblvalueid, companyId, token);
                                var loan = loans?.FirstOrDefault();
                                if (loan == null) continue;
                                loan.FormattedStartDate = loan.StartDate?.ToString("dd-MMM-yyyy");
                                loan.FormattedEndDate = loan.EndDate?.ToString("dd-MMM-yyyy");
                                associatedIds = new[] { loan.DepartmentId, loan.DesignationId, loan.UnitId, loan.LineId, loan.FloorId }.Where(x => !string.IsNullOrEmpty(x)).ToList();
                                detail = loan;
                                break;

                            case "Loan Halt Request":
                                var halts = await _unitOfWork.loanManagementRepository.GetLoanHaltDetails(approval.tblvalueid, companyId, token);
                                var halt = halts?.FirstOrDefault();
                                if (halt == null) continue;
                                associatedIds = new[] { halt.DepartmentId, halt.DesignationId, halt.UnitId, halt.LineId, halt.FloorId }.Where(x => !string.IsNullOrEmpty(x)).ToList();
                                detail = halt;
                                break;

                            case "Forecasting":
                                var forecast = await _unitOfWork.forecastingRepository.GetForecastingDetailsForApprovalAsync(approval.tblvalueid, token);
                                if (forecast == null) continue;
                                forecast.FormattedStartDate = forecast.StartDate.ToString("dd-MMM-yyyy");
                                forecast.FormattedEndDate = forecast.EndDate.ToString("dd-MMM-yyyy");
                                detail = forecast;
                                break;
                        }

                        if (detail == null)
                            continue;

                        if (type != "Forecasting" && associatedType != "All" && (!associatedIds.Any() || !associatedIds.Contains(associatedId)))
                            continue;

                        flatResultList.Add(new ApprovalItemDTO
                        {
                            Type = type,
                            Data = detail
                        });

                    }
                }

                if (!flatResultList.Any())
                {
                    return Json(new { success = false, message = "No approvals available for the current criteria." });
                }

                return Json(new { success = true, data = flatResultList });
            }
            catch (OperationCanceledException ex)
            {
                return Json(new { success = false, message = $"Operation canceled: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetCompanyDetails(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); // Get the company ID from user context
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var companyDetails = await _unitOfWork.companyRepository.GetCompanyDetailsAsync(companyId, token);

                if (companyDetails == null)
                {
                    return NotFound(new { error = true, message = "Company not found or no associated country." });
                }

                return Ok(new
                {
                    success = true,
                    data = companyDetails
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetSubApprovalLevelList(
            CancellationToken token,
            string searchQuery = "",
            string approvalType = "",
            string associatedType = "",   // Existing parameter
            int page = 1,
            int size = 5,
            string filterData = null)     // ✅ New parameter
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

                        // Optional logging for debugging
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
                        return Json(new
                        {
                            success = false,
                            message = "Invalid filter format: " + ex.Message
                        });
                    }
                }

                var subApprovalLevels = await _unitOfWork.subapprovalLevelRepository
                    .GetSubApprovalLevelListAsync(searchQuery, companyId, approvalType, associatedType, token, page, size, filters); // Pass filters

                if (subApprovalLevels == null || !subApprovalLevels.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No sub-approval levels found for the specified criteria."
                    });
                }

                var totalRecordCount = await _unitOfWork.subapprovalLevelRepository
                    .GetTotalRecordCountAsync(searchQuery, companyId, approvalType, associatedType, token, filters); // Pass filters

                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = subApprovalLevels,
                    totalRecordCount,
                    pageCount,
                    currentPage = page,
                    pageSize = size
                });
            }
            catch (OperationCanceledException ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Operation was canceled: {ex.Message}"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"An error occurred: {ex.Message}"
                });
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetEmployeeSubApprovalLevelApprovers(
            string employeeId,
            string approvalType,
            string associatedType,
            string associatedId,
            CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(employeeId) ||
                string.IsNullOrWhiteSpace(approvalType) ||
                string.IsNullOrWhiteSpace(associatedType))
            {
                return BadRequest(new { error = true, message = "Missing required parameters." });
            }

            try
            {
                var dto = await _unitOfWork.subapprovalLevelRepository
                    .GetSubApprovalLevelsWithEmployeeInfoAsync(employeeId, approvalType, associatedType, associatedId, token);

                return Ok(new
                {
                    error = false,
                    message = "Approvers fetched successfully.",
                    data = dto
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = $"Error fetching approvers: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveSingleEmpSubApprovalLevel(
     [FromBody] List<SubApprovalLevel> models,
     CancellationToken token)
        {
            if (models == null || !models.Any())
                return BadRequest(new { error = true, message = "Invalid sub-approval levels data." });

            try
            {
                // ✅ Get CompanyId and CreatedByUserId from current logged-in user
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrWhiteSpace(companyId) || string.IsNullOrWhiteSpace(userId))
                    return BadRequest(new { error = true, message = "Cannot determine current user's CompanyId or UserId." });

                var first = models.First();
                var employeeId = first.EmployeeId;
                var approvalType = first.ApprovalType;

                if (string.IsNullOrWhiteSpace(employeeId) || string.IsNullOrWhiteSpace(approvalType))
                    return BadRequest(new { error = true, message = "EmployeeId and ApprovalType are required." });

                // 🔹 Step 1: Remove existing sub-approvals for this employee + approvalType + company
                var existingSubs = await _unitOfWork.subapprovalLevelRepository
                    .GetByEmployeeAndApprovalTypeAsync(employeeId, approvalType, companyId, token);

                foreach (var sub in existingSubs)
                    await _unitOfWork.subapprovalLevelRepository.RemoveAsync(sub);

                // 🔹 Step 2: Insert the new sub-approval levels
                foreach (var model in models)
                {
                    model.Id = Guid.NewGuid().ToString();
                    model.AssociatedType = "Employee"; // Always "Employee"
                    model.CompanyId = companyId;

                    // Ensure ApprovalStepName or ApprovalState is included if coming from frontend
                    if (string.IsNullOrWhiteSpace(model.ApprovalStepName))
                        model.ApprovalStepName = $"Step {model.LevelOrder}";

                    await _unitOfWork.subapprovalLevelRepository.AddAsync(model);
                }

                // 🔹 Step 3: Commit all changes once
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    error = false,
                    message = "Sub approval levels updated successfully.",
                    count = models.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = $"Error saving sub approval levels: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> DeleteSingleEmpSubApprovalLevel(
      [FromBody] DeleteSubApprovalDto dto,
      CancellationToken token)
        {
            try
            {
                // 🔹 Validate input
                if (dto == null || string.IsNullOrEmpty(dto.EmployeeId) ||
                    string.IsNullOrEmpty(dto.ApprovalType) ||
                    string.IsNullOrEmpty(dto.ApproverId) ||
                    string.IsNullOrEmpty(dto.AssociatedType))
                {
                    return Ok(new { success = "0", msg = "Invalid input parameters" });
                }

                // 🔹 Get CompanyId
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Ok(new { success = "0", msg = "Company ID is required" });
                }

                // 🔹 Fetch the current sub-approval level
                var subApprovalLevels = await _unitOfWork.subapprovalLevelRepository.GetByConditionAsync(
                    sal => sal.ApprovalType == dto.ApprovalType
                        && sal.AssociatedType == dto.AssociatedType
                        && sal.EmployeeId == dto.EmployeeId
                        && sal.CompanyId == companyId
                        && sal.ApproverId == dto.ApproverId,
                    token);

                var subApprovalLevel = subApprovalLevels.OrderBy(s => s.LevelOrder).FirstOrDefault();
                if (subApprovalLevel == null)
                {
                    return Ok(new { success = "0", msg = "Sub approval level not found" });
                }

                int currentLevel = subApprovalLevel.LevelOrder;

                // 🔹 Check if any **higher level exists for the same employee & approval type**
                var maxLevel = await _unitOfWork.subapprovalLevelRepository
                    .GetByConditionAsync(
                        sal => sal.ApprovalType == dto.ApprovalType
                            && sal.AssociatedType == dto.AssociatedType
                            && sal.EmployeeId == dto.EmployeeId
                            && sal.CompanyId == companyId,
                        token);

                int highestLevel = maxLevel.Any() ? maxLevel.Max(s => s.LevelOrder) : 0;

                if (highestLevel > currentLevel)
                {
                    return Ok(new
                    {
                        success = "0",
                        msg = $"Cannot delete: Level {highestLevel} exists. Delete the highest level first."
                    });
                }

                // 🔹 Delete the current sub-approval level
                await _unitOfWork.subapprovalLevelRepository.RemoveAsync(subApprovalLevel.Id);

                // 🔹 Save changes
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = "0", msg = $"An error occurred while deleting the sub approval level: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveApprovalLevelList([FromBody] List<SubApprovalLevelList> approvalLevelDtos, CancellationToken token)
        {
            if (approvalLevelDtos == null || !approvalLevelDtos.Any())
            {
                return BadRequest(new { Message = "The approval level list has some issues. Please recheck the Excel data again." });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { Message = "Company ID or User ID not found in claims." });
                }

                // Define valid approval types
                var validApprovalTypes = new List<string>
        {
            "Resign Request",
            "Loan Halt Request",
            "Recruitment",
            "Loan Request",
            "CareerPath Task Request",
            "Employee Course",
            "Leave Request",
            "Fixed Attendance",
            "Forecasting",
            "Requisition"
        };

                // Validate mandatory fields and ApprovalType
                var invalidRecords = approvalLevelDtos
                    .Select((dto, index) => new { Dto = dto, Index = index })
                    .Where(x => string.IsNullOrWhiteSpace(x.Dto.ApprovalType) ||
                                !validApprovalTypes.Contains(x.Dto.ApprovalType) ||
                                string.IsNullOrWhiteSpace(x.Dto.ApproverEmployeeCode) ||
                                string.IsNullOrWhiteSpace(x.Dto.EmployeeCode) ||
                                x.Dto.LevelOrder <= 0)
                    .ToList();

                if (invalidRecords.Any())
                {
                    var errorMessages = invalidRecords.Select(x =>
                        $"Record at index {x.Index + 1} is invalid: " +
                        $"{(string.IsNullOrWhiteSpace(x.Dto.ApprovalType) ? "ApprovalType is missing, " : "")}" +
                        $"{(!string.IsNullOrWhiteSpace(x.Dto.ApprovalType) && !validApprovalTypes.Contains(x.Dto.ApprovalType) ? $"ApprovalType '{x.Dto.ApprovalType}' is not valid. Valid types are: {string.Join(", ", validApprovalTypes)}, " : "")}" +
                        $"{(string.IsNullOrWhiteSpace(x.Dto.ApproverEmployeeCode) ? "ApproverEmployeeCode is missing, " : "")}" +
                        $"{(string.IsNullOrWhiteSpace(x.Dto.EmployeeCode) ? "EmployeeCode is missing, " : "")}" +
                        $"{(x.Dto.LevelOrder <= 0 ? "LevelOrder must be positive" : "")}")
                        .ToList();

                    return BadRequest(new { Message = string.Join("; ", errorMessages) });
                }

                // Validate EmployeeCode and ApproverEmployeeCode existence
                var employeeCodes = approvalLevelDtos.Select(dto => dto.EmployeeCode).Distinct().ToList();
                var approverCodes = approvalLevelDtos.Select(dto => dto.ApproverEmployeeCode).Distinct().ToList();
                var allCodes = employeeCodes.Union(approverCodes).Distinct().ToList();

                var employees = await _unitOfWork.employeeRepository.GetEmployeesByCodesAsync(allCodes, companyId, token);

                var missingCodes = allCodes
                    .Where(code => !employees.ContainsKey(code))
                    .ToList();

                if (missingCodes.Any())
                {
                    return BadRequest(new { Message = $"The following employee codes were not found: {string.Join(", ", missingCodes)}" });
                }

                // Ensure AssociatedType is "Employee" for all records
                foreach (var dto in approvalLevelDtos)
                {
                    dto.AssociatedType = "Employee";
                }

                // Save or update approval levels
                await _unitOfWork.subapprovalLevelRepository.AddOrUpdateApprovalLevelsAsync(approvalLevelDtos, userId, companyId, token);

                return Ok(new { Message = "Approval level list saved or updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error saving approval level list", Error = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteSingleResourcebtn(string singleResourceid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.resourceTemplatesRepository.RemoveAsync(singleResourceid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });

            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> HasRecruitmentApproval(string companyId, CancellationToken token)
        {
            var hasApproval = await _unitOfWork.approvalLevelRepository.ExistsAsync(
                predicate: al => al.CompanyId == companyId && al.ApprovalType == "Recruitment",
                cancellationToken: token
            );
            return Ok(new { hasApproval });
        }


        // AdministrationController.cs

        [HttpGet]
        public async Task<JsonResult> GetCompanyWeekdays(string companyId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(companyId))
                    return Json(new { success = false, message = "Company ID is required." });

                var result = await _unitOfWork.comweekdaysRepository
                    .GetByConditionAsync(x => x.CompanyId == companyId, token);

                var weekdays = result.FirstOrDefault();

                if (weekdays == null)
                {
                    // Return default full working week if nothing saved yet
                    return Json(new
                    {
                        success = true,
                        exists = false,
                        data = new
                        {
                            sat = DayStatus.Fullday,
                            sun = DayStatus.Fullday,
                            mon = DayStatus.Fullday,
                            tue = DayStatus.Fullday,
                            wed = DayStatus.Fullday,
                            thu = DayStatus.Fullday,
                            fri = DayStatus.Fullday
                        }
                    });
                }

                return Json(new
                {
                    success = true,
                    exists = true,
                    data = new
                    {
                        id = weekdays.Id,
                        sat = weekdays.Sat,
                        sun = weekdays.Sun,
                        mon = weekdays.Mon,
                        tue = weekdays.Tue,
                        wed = weekdays.Wed,
                        thu = weekdays.Thu,
                        fri = weekdays.Fri
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveCompanyWeekdays([FromBody] CompanyWeekdaysDto model, CancellationToken token)
        {
            if (!ModelState.IsValid || model == null)
                return BadRequest(new { error = true, message = "Invalid data submitted." });

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                return Unauthorized(new { error = true, message = "Unauthorized." });

            try
            {
                var existing = await _unitOfWork.comweekdaysRepository
                    .GetByConditionAsync(x => x.CompanyId == companyId, token);

                var record = existing.FirstOrDefault();

                if (record != null)
                {
                    // Update
                    record.Sat = model.Sat;
                    record.Sun = model.Sun;
                    record.Mon = model.Mon;
                    record.Tue = model.Tue;
                    record.Wed = model.Wed;
                    record.Thu = model.Thu;
                    record.Fri = model.Fri;
                    record.UpdateByUserId = userId;
                    record.DateUpdated = DateTime.UtcNow; // ← CRITICAL: Use UTC!
                    await _unitOfWork.comweekdaysRepository.EditAsync(record);
                }
                else
                {
                    // Insert
                    record = new Comweekdays
                    {
                        Id = Guid.NewGuid().ToString(),
                        CompanyId = companyId,
                        Sat = model.Sat,
                        Sun = model.Sun,
                        Mon = model.Mon,
                        Tue = model.Tue,
                        Wed = model.Wed,
                        Thu = model.Thu,
                        Fri = model.Fri,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow // ← UTC here too!
                    };
                    await _unitOfWork.comweekdaysRepository.AddAsync(record);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Company weekdays saved successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }
    }
}