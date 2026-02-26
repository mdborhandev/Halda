using DocumentFormat.OpenXml.Spreadsheet;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Controllers;
using Halda.Application.Email;
using Halda.Application.Handler;
using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.DashBoard;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Performance;
using Halda.Core.Enums;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.Utilities.FileUpload;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;

using System.Text;
using System.Text.Json;

using JsonException = System.Text.Json.JsonException;
using JsonSerializer = System.Text.Json.JsonSerializer;

//[ChitraAuthorization]
public class PerformanceController : BaseController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly IEmailComService _emailComService;
    private readonly IRawQueryHelper _rawQueryHelper;
    private readonly AuditLogDbContext _auditContext;



    public PerformanceController(IUnitOfWork unitOfWork, IFileService fileService, IEmailComService emailComService, IRawQueryHelper rawQueryHelper, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _fileService = fileService;
        _emailComService = emailComService;
        _rawQueryHelper = rawQueryHelper;
        _auditContext = auditContext;
    }


    public IActionResult Index()
    {
        return View();
    }

    public IActionResult DashBoard()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult Rating_Configuration()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult Performance_Variable_Data()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult NeedExtension()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult EmployeeAppraisalDocument()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult AppraisalCycleView()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult QuestionnaireTemplates()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult KRAMasterData()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ExcelUploadKRAMasterData()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult ExcelUploadKPIMasterData()
    {
        ViewBag.CompanyId = User.GetCompanyId();
        ViewBag.UserId = User.GetUserId();
        return View();
    }

    public IActionResult ExcelUploadSkillMasterData()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult ExcelUploadSummaryQuestionnaireData()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult SummaryQuestionnaireTemplateList()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult CreateSummaryQuestionnaireTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult EditSummaryQuestionnaireTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult EditSummaryTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult UserAppraisalForm()
    {
        ViewBag.employeeId = Request.GetEmployeeId();
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult SkillMasterData()
    {
        SetCompanyAndUserId();
        return View("SkillMasterData");
    }
    public IActionResult KRATemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult SkillTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult Feedback()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult Summary()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult AppraisalcycleTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult PerformanceTemplates()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult SalaryIncrementTemplates()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult CompetencyTemplateList()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult CreateCompetencyTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult EditCompetencyTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ProductionTemplateList()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult DisciplineTemplateList()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult CreateProductionTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult EditProductionTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult CreateDisciplineTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult EditDisciplineTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult Appraisalcycle()
    {
        SetCompanyAndUserId();
        return View();
    }



    public IActionResult EditKRATemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult CreateSkillTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult CreateKRATemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult EditSkillTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    private void SetCompanyAndUserId()
    {
        ViewBag.CompanyId = User.GetCompanyId();
        ViewBag.UserId = User.GetUserId();
    }
    public IActionResult GoalSetup()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ProjectSetup()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult PMSTemplates()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult KPIMasterData()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult KPITemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult EditKPITemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult CreateKPITemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult SummaryQuestionnaire()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ReviewEmployeePerformance()
    {
        SetCompanyAndUserId();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ReviewAnsScoreEmployee(
        string appraisalCycleId,
        string employeeId,
        CancellationToken token = default)
    {
        SetCompanyAndUserId();

        var companyId = User.GetCompanyId();
        var reviewerId = Request.GetEmployeeId();

        // -------------------------------------------------
        // 1. Basic validation
        // -------------------------------------------------
        if (string.IsNullOrWhiteSpace(companyId))
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(appraisalCycleId) ||
            string.IsNullOrWhiteSpace(employeeId) ||
            string.IsNullOrWhiteSpace(reviewerId))
        {
            TempData["Error"] = "Invalid request. Required information is missing.";
            return RedirectToAction("ReviewEmployeePerformance", "Performance",
                new { appraisalCycleId, employeeId });
        }

        // -------------------------------------------------
        // 2. Load the employee-appraisal record
        // -------------------------------------------------
        AppraisalCycleEmployee? appraisalRecord = null;
        try
        {
            var appraisalRecords = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetByConditionAsync(
                    x => x.AppraisalCycleId == appraisalCycleId
                         && x.EmpId == employeeId
                         && x.AppraisalCycle.CompanyId == companyId
                         && !x.IsDelete,
                    token);
            appraisalRecord = appraisalRecords.FirstOrDefault();
        }
        catch (OperationCanceledException)
        {
            // Log the cancellation if needed
        }

        if (appraisalRecord == null)
        {
            TempData["Error"] = "Appraisal record not found.";
            return RedirectToAction("ReviewEmployeePerformance", "Performance",
                new { appraisalCycleId, employeeId });
        }

        // -------------------------------------------------
        // 3. Employee must have COMPLETED self-review
        // -------------------------------------------------
        if (appraisalRecord.Status != AppraisalStatus.Completed)
        {
            TempData["Error"] = "Employee has not completed their self-review yet. You cannot review at this time.";
            return RedirectToAction("ReviewEmployeePerformance", "Performance",
                new { appraisalCycleId, employeeId });
        }

        // -------------------------------------------------
        // 4. Get reviewer's specific record
        // -------------------------------------------------
        AppraisalReviewer? reviewerRecord = null;
        try
        {
            var reviewerRecords = await _unitOfWork.appraisalReviewerRepository
                .GetByConditionAsync(
                    r => r.AppraisalCycleEmployeeId == appraisalRecord.Id.ToString()
                         && r.ReviewerEmpId == reviewerId
                         && !r.IsDelete,
                    token);
            reviewerRecord = reviewerRecords.FirstOrDefault();
        }
        catch (OperationCanceledException)
        {
            // Log the cancellation if needed
        }

        if (reviewerRecord == null)
        {
            TempData["Error"] = "You are not assigned as a reviewer for this employee.";
            return RedirectToAction("ReviewEmployeePerformance", "Performance",
                new { appraisalCycleId, employeeId });
        }

        // -------------------------------------------------
        // 5. Reviewer must NOT have already finalized
        // -------------------------------------------------
        if (reviewerRecord.Status == AppraisalStatus.Finalized)
        {
            TempData["Info"] = "You have already finalized your review for this employee.";
            return RedirectToAction("ReviewEmployeePerformance", "Performance",
                new { appraisalCycleId, employeeId });
        }

        // -------------------------------------------------
        // 6. Overall appraisal must NOT be globally finalized
        // -------------------------------------------------
        if (appraisalRecord.Status == AppraisalStatus.Finalized)
        {
            // This is expected → go to final view
            return RedirectToAction("ReviewEmployeePerformance", "Performance",
                new { appraisalCycleId, employeeId });
        }

        // -------------------------------------------------
        // 7. ALL CHECKS PASSED → Show scoring page
        // -------------------------------------------------
        ViewBag.CompanyId = companyId;
        ViewBag.ReviewerId = reviewerId;
        ViewBag.AppraisalCycleId = appraisalCycleId;
        ViewBag.EmployeeId = employeeId;
        ViewBag.CycleName = appraisalRecord.AppraisalCycle?.CycleName ?? "Appraisal";

        return View();
    }

    public IActionResult EmployeeReviewDetails()
    {
        SetCompanyAndUserId();
        return View();
    }


    public IActionResult PerformanceBoxSetup()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ExcelUploadKRATemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ExcelUploadKPITemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ExcelUploadSkillTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ExcelUploadGoalSetup()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ExcelUploadCompetencyTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    public IActionResult ExcelUploadProductionTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }
    public IActionResult ExcelUploadDisciplineTemplate()
    {
        SetCompanyAndUserId();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> AppraisalCycleEmployees(string appraisalCycleId)
    {
        if (string.IsNullOrEmpty(appraisalCycleId))
        {
            return BadRequest("Appraisal Cycle ID is required.");
        }

        ViewBag.AppraisalCycleId = appraisalCycleId;
        SetCompanyAndUserId();

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> AppraisalCycleSalaryProcess(string appraisalCycleId)
    {
        if (string.IsNullOrEmpty(appraisalCycleId))
        {
            return BadRequest("Appraisal Cycle ID is required.");
        }

        ViewBag.AppraisalCycleId = appraisalCycleId;
        SetCompanyAndUserId();

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> EmployeeAppraisalCycleForm(
        string appraisalCycleId,
        string employeeId,
        CancellationToken token = default)
    {
        // -------------------------------------------------
        // 1. Basic validation
        // -------------------------------------------------
        var companyId = User.GetCompanyId();
        if (string.IsNullOrWhiteSpace(companyId))
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(appraisalCycleId) || string.IsNullOrWhiteSpace(employeeId))
            return BadRequest("Both appraisalCycleId and employeeId are required.");

        // -------------------------------------------------
        // 2. Load the appraisal record with Status
        // -------------------------------------------------
        AppraisalCycleEmployee? employeeRecord = null;
        try
        {
            var employeeRecords = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetByConditionAsync(
                    x => x.AppraisalCycleId == appraisalCycleId
                         && x.EmpId == employeeId
                         && x.AppraisalCycle.CompanyId == companyId
                         && !x.IsDelete,
                    token);
            employeeRecord = employeeRecords.FirstOrDefault();
        }
        catch (OperationCanceledException)
        {
            // Log the cancellation if needed
            // For now, we'll just let it result in a "not found"
        }

        if (employeeRecord == null)
            return NotFound("Appraisal record not found.");

        // -------------------------------------------------
        // 3. Check allowed statuses: only NotStarted or Pending
        // -------------------------------------------------
        var allowedStatuses = new[] { AppraisalStatus.NotStarted, AppraisalStatus.Pending };

        if (!allowedStatuses.Contains(employeeRecord.Status ?? AppraisalStatus.NotStarted))
        {
            // Optional: You can give different messages based on status
            var message = employeeRecord.Status switch
            {
                AppraisalStatus.Draft => "Your appraisal is already in progress. Please continue from where you left off.",
                AppraisalStatus.Completed or
                AppraisalStatus.UnderReview or
                AppraisalStatus.Reviewed or
                AppraisalStatus.Finalized => "This appraisal has already been submitted and cannot be edited.",
                AppraisalStatus.Started or
                AppraisalStatus.Active => "The appraisal process is not yet open for self-assessment.",
                _ => "You cannot access the appraisal form at this stage."
            };

            // Redirect to the list page with a message (or use TempData)
            TempData["ErrorMessage"] = message;

            var redirectUrl = Url.Action(
                "AppraisalCycleEmployees",
                "Performance",
                new { appraisalCycleId },
                Request.Scheme);

            return Redirect(redirectUrl ?? "/");
        }

        // -------------------------------------------------
        // 4. Allowed → Show the form
        // -------------------------------------------------
        ViewBag.CompanyId = companyId;
        ViewBag.UserId = User.GetUserId();
        ViewBag.AppraisalCycleId = appraisalCycleId;
        ViewBag.EmployeeId = employeeId;
        ViewBag.CycleName = employeeRecord.AppraisalCycle?.CycleName ?? "Appraisal";
        ViewBag.AppraisalStatus = employeeRecord.Status; // Optional: pass current status to view

        return View(employeeRecord); // You can pass the model if needed
    }


    [HttpGet]
    public async Task<IActionResult> MyAppraisalcycleDetails(
        string appraisalCycleId,
        CancellationToken token = default)
    {
        // -------------------------------------------------
        // 1. Company / User validation
        // -------------------------------------------------
        var companyId = User.GetCompanyId();
        if (string.IsNullOrWhiteSpace(companyId))
            return Unauthorized();

        var employeeId = Request.GetEmployeeId();
        if (string.IsNullOrWhiteSpace(employeeId))
            return BadRequest("Employee ID is required.");

        if (string.IsNullOrWhiteSpace(appraisalCycleId))
            return BadRequest("AppraisalCycleId is required.");

        // -------------------------------------------------
        // 2. Load the employee's appraisal record (with AppraisalCycle included)
        // -------------------------------------------------
        AppraisalCycleEmployee? employeeRecord = null;
        try
        {
            var employeeRecords = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetByConditionAsync(
                    x => x.AppraisalCycleId == appraisalCycleId
                         && x.EmpId == employeeId
                         && x.AppraisalCycle.CompanyId == companyId
                         && !x.IsDelete,
                    token);
            employeeRecord = employeeRecords.FirstOrDefault();
        }
        catch (OperationCanceledException)
        {
            // Log the cancellation if needed
            // For now, we'll just let it result in a "not found"
        }

        if (employeeRecord == null)
            return NotFound("Appraisal record not found.");

        // Ensure AppraisalCycle navigation property is loaded (if not already included in query)
        // If your repository query doesn't include it, you may need to eager load or fetch separately
        if (employeeRecord.AppraisalCycle == null)
        {
            employeeRecord.AppraisalCycle = await _unitOfWork.appraisalCycleRepository
                .GetByIdAsync(appraisalCycleId, token);
        }

        // -------------------------------------------------
        // 3. Check if the overall Appraisal Cycle is active/open
        // -------------------------------------------------
        var cycleStatus = employeeRecord.AppraisalCycle?.Status ?? AppraisalStatus.NotStarted;

        // Adjust this condition based on what status means "cycle is open for self-appraisal"
        if (cycleStatus != AppraisalStatus.Active) // Common values: Active, InProgress, Open, etc.
        {
            TempData["ErrorMessage"] = "This appraisal cycle is not currently active or available.";
            return RedirectToAction("Index", "Performance");
        }

        // -------------------------------------------------
        // 4. Determine employee's self-appraisal progress using SelfReviewStatus
        // -------------------------------------------------
        var selfReviewStatus = employeeRecord.SelfReviewStatus ?? AppraisalStatus.NotStarted;

        // If employee has started, saved draft, submitted, or it's under review/finalized → go to form
        if (selfReviewStatus is AppraisalStatus.Draft
                              or AppraisalStatus.Completed
                              or AppraisalStatus.UnderReview
                              or AppraisalStatus.Reviewed
                              or AppraisalStatus.Finalized)
        {
            return RedirectToAction("UserAppraisalForm", "Performance", new { appraisalCycleId, employeeId });
        }

        // If self-review is NotStarted or Pending → show the welcome / start page
        if (selfReviewStatus is AppraisalStatus.NotStarted or AppraisalStatus.Pending)
        {
            SetCompanyAndUserId();

            ViewBag.EmployeeId = employeeId;
            ViewBag.AppraisalCycleId = appraisalCycleId;
            ViewBag.CycleName = employeeRecord.AppraisalCycle?.CycleName ?? "Appraisal Cycle";
            ViewBag.CurrentStatus = selfReviewStatus;
            ViewBag.CycleStartDate = employeeRecord.AppraisalCycle?.StartPeriod;
            ViewBag.CycleEndDate = employeeRecord.AppraisalCycle?.EndPeriod;
            ViewBag.ReviewEndDate = employeeRecord.AppraisalCycle?.ReviewEndDate;

            // Pass the employee record if your view needs more details (e.g., deadlines, instructions)
            return View(employeeRecord);
        }

        // -------------------------------------------------
        // 5. Fallback: Any unexpected status
        // -------------------------------------------------
        TempData["ErrorMessage"] = "This appraisal is currently not available for viewing or editing.";
        return RedirectToAction("Index", "Performance");
    }

    #region<Apprisal Cycle>


    //[HttpPost]
    //[AllowAnonymous]
    //public async Task<IActionResult> SaveAppraisalCycle([FromForm] AppraisalCycleSaveDto dto, string updateId, CancellationToken token)
    //{
    //    try
    //    {
    //        if (dto == null)
    //            return BadRequest(new { error = true, message = "Invalid data received." });

    //        if (string.IsNullOrEmpty(dto.CycleName))
    //            ModelState.AddModelError("CycleName", "Appraisal Cycle Name is required");
    //        if (dto.StartPeriod == null)
    //            ModelState.AddModelError("StartPeriod", "Start Period is required");
    //        if (dto.EndPeriod == null)
    //            ModelState.AddModelError("EndPeriod", "End Period is required");
    //        if (dto.StartPeriod != null && dto.EndPeriod != null && dto.StartPeriod >= dto.EndPeriod)
    //            ModelState.AddModelError("EndPeriod", "End Period must be later than Start Period");

    //        var companyId = User.GetCompanyId();
    //        var userId = User.GetUserId();

    //        // Set default values for null DateOnly fields
    //        dto.StartPeriod ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
    //        dto.EndPeriod ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
    //        dto.ReviewStartDate ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
    //        dto.ReviewEndDate ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
    //        dto.NoticeDate ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
    //        dto.VisibilityStartDate ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
    //        dto.ClosedOn ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));

    //        // Check for document prefix if CycleCode is null, empty, or N/A
    //        if (string.IsNullOrWhiteSpace(dto.CycleCode) || dto.CycleCode == "N/A")
    //        {
    //            var doctypeId = _unitOfWork.docTypeRepository.GetAll()
    //                .Where(x => x.DocType == "Appraisal Cycle")
    //                .Select(x => x.Id)
    //                .FirstOrDefault();

    //            if (doctypeId == null)
    //                return Ok(new { error = true, message = "Document type for Appraisal Cycle not configured. Cycle code is required." });

    //            var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
    //                .Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
    //                .FirstOrDefault();

    //            if (docPrefix == null)
    //                return Ok(new { error = true, message = "Document prefix not configured for Appraisal Cycle. Cycle code is required." });

    //            dto.CycleCode = GetDocprefixCode(doctypeId);
    //        }
    //        else
    //        {
    //            var isCycleCodeExists = await _unitOfWork.appraisalCycleRepository.IsCycleCodeExistsForOtherCycleAsync(
    //                dto.CycleCode, companyId, dto.Id, token);

    //            if (isCycleCodeExists)
    //                return Ok(new { error = true, message = "Cycle Code must be unique." });
    //        }

    //        AppraisalCycle appraisalCycle;

    //        // Handle additional documents
    //        var additionalDocumentPaths = new List<AppraisalCycleDocument>();
    //        var existingAdditionalDocuments = new List<AppraisalCycleDocument>();
    //        if (!string.IsNullOrEmpty(dto.Id))
    //        {
    //            existingAdditionalDocuments = (await _unitOfWork.appraisalCycleDocumentRepository.GetAllAsync(token))
    //                .Where(x => x.AppraisalCycleId == dto.Id)
    //                .ToList();
    //        }

    //        // Process each submitted document metadata
    //        if (dto.AdditionalDocuments != null)
    //        {
    //            foreach (var docDto in dto.AdditionalDocuments)
    //            {
    //                string? filePath = null;
    //                var uploadedFile = dto.AdditionalDocumentFiles?.FirstOrDefault(f => f.FileName == docDto.DocumentName);

    //                if (uploadedFile != null)
    //                {
    //                    filePath = _fileService.FileUploadProcessing(uploadedFile, "Media/AppraisalDocuments");
    //                }

    //                if (!string.IsNullOrEmpty(docDto.Id))
    //                {
    //                    // Existing document
    //                    var existingDoc = existingAdditionalDocuments.FirstOrDefault(x => x.Id == docDto.Id);
    //                    if (existingDoc != null)
    //                    {
    //                        // If new file uploaded, delete old file and update path
    //                        if (uploadedFile != null && !string.IsNullOrEmpty(existingDoc.DocumentPath))
    //                        {
    //                            _fileService.DeleteFile(existingDoc.DocumentPath);
    //                        }

    //                        existingDoc.DocumentName = docDto.DocumentName ?? existingDoc.DocumentName;
    //                        existingDoc.DocumentPath = filePath ?? existingDoc.DocumentPath;
    //                        existingDoc.IsVisibleToAdmin = docDto.IsVisibleToAdmin;
    //                        existingDoc.IsVisibleToReviewer = docDto.IsVisibleToReviewer;
    //                        existingDoc.IsVisibleToEmployee = docDto.IsVisibleToEmployee;
    //                        existingDoc.DateUpdated = DateTime.UtcNow;
    //                        existingDoc.UpdateByUserId = userId;
    //                        existingDoc.IsDelete = false;
    //                        additionalDocumentPaths.Add(existingDoc);
    //                    }
    //                }
    //                else
    //                {
    //                    // New document
    //                    if (uploadedFile != null)
    //                    {
    //                        additionalDocumentPaths.Add(new AppraisalCycleDocument
    //                        {
    //                            Id = Guid.NewGuid().ToString(),
    //                            DocumentName = docDto.DocumentName ?? uploadedFile.FileName,
    //                            DocumentPath = filePath,
    //                            IsVisibleToAdmin = docDto.IsVisibleToAdmin,
    //                            IsVisibleToReviewer = docDto.IsVisibleToReviewer,
    //                            IsVisibleToEmployee = docDto.IsVisibleToEmployee,
    //                            CompanyId = companyId,
    //                            CreatedByUserId = userId,
    //                            DateAdded = DateTime.UtcNow,
    //                            IsDelete = false
    //                        });
    //                    }
    //                }
    //            }
    //        }

    //        // Soft delete documents that are no longer included
    //        var submittedDocIds = dto.AdditionalDocuments?.Where(d => !string.IsNullOrEmpty(d.Id)).Select(d => d.Id).ToList() ?? new List<string>();
    //        var documentsToSoftDelete = existingAdditionalDocuments.Where(x => !submittedDocIds.Contains(x.Id) && !x.IsDelete).ToList();
    //        foreach (var doc in documentsToSoftDelete)
    //        {
    //            doc.DateUpdated = DateTime.UtcNow;
    //            doc.UpdateByUserId = userId;
    //            await _unitOfWork.appraisalCycleDocumentRepository.SoftDeleteAsync(doc);
    //        }

    //        if (!string.IsNullOrEmpty(dto.Id)) // Update existing appraisal cycle
    //        {
    //            appraisalCycle = await _unitOfWork.appraisalCycleRepository.GetByIdAsync(dto.Id, token);
    //            if (appraisalCycle == null)
    //                return NotFound(new { error = true, message = "Appraisal cycle not found." });

    //            // Handle single document upload for AppraisalCycle.Document
    //            if (dto.DocumentFile != null)
    //            {
    //                if (!string.IsNullOrEmpty(appraisalCycle.Document))
    //                {
    //                    _fileService.DeleteFile(appraisalCycle.Document);
    //                }
    //                appraisalCycle.Document = _fileService.FileUploadProcessing(dto.DocumentFile, "Media/AppraisalDocuments");
    //            }

    //            // Preserve original CreatedByUserId and DateAdded
    //            var originalUserId = appraisalCycle.CreatedByUserId;
    //            var originalDateAdded = appraisalCycle.DateAdded;

    //            // Update meta
    //            appraisalCycle.CompanyId = companyId;
    //            appraisalCycle.DateUpdated = DateTime.UtcNow;
    //            appraisalCycle.UpdateByUserId = userId;

    //            // Map fields
    //            appraisalCycle.CycleName = dto.CycleName;
    //            appraisalCycle.CycleCode = dto.CycleCode;
    //            appraisalCycle.Description = dto.Description;
    //            appraisalCycle.StartPeriod = dto.StartPeriod.Value;
    //            appraisalCycle.EndPeriod = dto.EndPeriod.Value;
    //            appraisalCycle.ReviewStartDate = dto.ReviewStartDate.Value;
    //            appraisalCycle.ReviewEndDate = dto.ReviewEndDate.Value;
    //            appraisalCycle.NoticeDate = dto.NoticeDate.Value;
    //            appraisalCycle.VisibilityStartDate = dto.VisibilityStartDate.Value;
    //            appraisalCycle.IsHitSalary = dto.IsHitSalary;
    //            appraisalCycle.HitType = dto.HitType;
    //            appraisalCycle.HitAmount = dto.HitAmount;
    //            appraisalCycle.Status = dto.Status;
    //            appraisalCycle.IsSelfReviewers = dto.IsSelfReviewers;
    //            appraisalCycle.ClosedOn = dto.ClosedOn.Value;
    //            appraisalCycle.ClosedBy = dto.ClosedBy;
    //            appraisalCycle.AdditionalDocuments = additionalDocumentPaths;

    //            // Restore preserved values
    //            appraisalCycle.CreatedByUserId = originalUserId;
    //            appraisalCycle.DateAdded = originalDateAdded;

    //            await _unitOfWork.appraisalCycleRepository.EditAsync(appraisalCycle);
    //        }
    //        else // Create new appraisal cycle
    //        {
    //            appraisalCycle = new AppraisalCycle
    //            {
    //                Id = Guid.NewGuid().ToString(),
    //                CompanyId = companyId,
    //                CreatedByUserId = userId,
    //                DateAdded = DateTime.UtcNow,
    //                IsDelete = false,
    //                CycleCode = dto.CycleCode,
    //                CycleName = dto.CycleName,
    //                Description = dto.Description,
    //                StartPeriod = dto.StartPeriod.Value,
    //                EndPeriod = dto.EndPeriod.Value,
    //                ReviewStartDate = dto.ReviewStartDate.Value,
    //                ReviewEndDate = dto.ReviewEndDate.Value,
    //                NoticeDate = dto.NoticeDate.Value,
    //                VisibilityStartDate = dto.VisibilityStartDate.Value,
    //                IsHitSalary = dto.IsHitSalary,
    //                HitType = dto.HitType,
    //                HitAmount = dto.HitAmount,
    //                Status = dto.Status,
    //                IsSelfReviewers = dto.IsSelfReviewers,
    //                ClosedOn = dto.ClosedOn.Value,
    //                ClosedBy = dto.ClosedBy,
    //                AdditionalDocuments = additionalDocumentPaths
    //            };

    //            // Handle single document upload for new cycle
    //            if (dto.DocumentFile != null)
    //            {
    //                appraisalCycle.Document = _fileService.FileUploadProcessing(dto.DocumentFile, "Media/AppraisalDocuments");
    //            }

    //            await _unitOfWork.appraisalCycleRepository.AddAsync(appraisalCycle);
    //        }

    //        // Fetch existing employees and reviewers (including soft-deleted ones)
    //        var existingEmployees = (await _unitOfWork.appraisalCycleEmployeeRepository.GetAllAsync(token))
    //            .Where(x => x.AppraisalCycleId == appraisalCycle.Id)
    //            .ToList();
    //        var existingReviewers = (await _unitOfWork.appraisalReviewerRepository.GetAllAsync(token))
    //            .Where(x => x.AppraisalCycleId == appraisalCycle.Id)
    //            .ToList();

    //        // Deserialize JSON
    //        var moduleConfigs = string.IsNullOrEmpty(dto.ModuleConfigs)
    //            ? new List<ModuleConfigSaveDto>()
    //            : JsonConvert.DeserializeObject<List<ModuleConfigSaveDto>>(dto.ModuleConfigs);

    //        var employees = string.IsNullOrEmpty(dto.Employees)
    //            ? new List<EmployeeSaveDto>()
    //            : JsonConvert.DeserializeObject<List<EmployeeSaveDto>>(dto.Employees);

    //        // Soft delete employees that are no longer included
    //        var submittedEmpIds = employees.Select(e => e.EmpId).ToList();
    //        var employeesToSoftDelete = existingEmployees.Where(x => !submittedEmpIds.Contains(x.EmpId) && !x.IsDelete).ToList();
    //        foreach (var emp in employeesToSoftDelete)
    //        {
    //            emp.DateUpdated = DateTime.UtcNow;
    //            emp.UpdateByUserId = userId;
    //            await _unitOfWork.appraisalCycleEmployeeRepository.SoftDeleteAsync(emp);
    //        }

    //        // Process employees and their reviewers
    //        if (employees.Any())
    //        {
    //            foreach (var empDto in employees)
    //            {
    //                var existingEmployee = existingEmployees.FirstOrDefault(x => x.EmpId == empDto.EmpId);
    //                AppraisalCycleEmployee cycleEmployee;

    //                if (existingEmployee != null)
    //                {
    //                    // Update existing employee (restore if soft-deleted)
    //                    cycleEmployee = existingEmployee;
    //                    cycleEmployee.IsDelete = false;
    //                    cycleEmployee.DateUpdated = DateTime.UtcNow;
    //                    cycleEmployee.UpdateByUserId = userId;
    //                    await _unitOfWork.appraisalCycleEmployeeRepository.EditAsync(cycleEmployee);
    //                }
    //                else
    //                {
    //                    // Add new employee
    //                    cycleEmployee = new AppraisalCycleEmployee
    //                    {
    //                        Id = Guid.NewGuid().ToString(),
    //                        AppraisalCycleId = appraisalCycle.Id,
    //                        EmpId = empDto.EmpId,
    //                        CompanyId = companyId,
    //                        CreatedByUserId = userId,
    //                        DateAdded = DateTime.UtcNow,
    //                        IsDelete = false
    //                    };
    //                    await _unitOfWork.appraisalCycleEmployeeRepository.AddAsync(cycleEmployee);
    //                }

    //                // Soft delete reviewers that are no longer included
    //                var submittedReviewerIds = empDto.Reviewers.Select(r => r.ReviewerEmpId).ToList();
    //                var reviewersToSoftDelete = existingReviewers
    //                    .Where(x => x.AppraisalCycleEmployeeId == cycleEmployee.Id && !submittedReviewerIds.Contains(x.ReviewerEmpId) && !x.IsDelete)
    //                    .ToList();
    //                foreach (var rev in reviewersToSoftDelete)
    //                {
    //                    rev.DateUpdated = DateTime.UtcNow;
    //                    rev.UpdateByUserId = userId;
    //                    await _unitOfWork.appraisalReviewerRepository.SoftDeleteAsync(rev);
    //                }

    //                // Process reviewers
    //                if (empDto.Reviewers.Any())
    //                {
    //                    foreach (var reviewerDto in empDto.Reviewers)
    //                    {
    //                        var existingReviewer = existingReviewers.FirstOrDefault(x => x.AppraisalCycleEmployeeId == cycleEmployee.Id && x.ReviewerEmpId == reviewerDto.ReviewerEmpId);
    //                        if (existingReviewer != null)
    //                        {
    //                            // Restore soft-deleted reviewer
    //                            existingReviewer.IsDelete = false;
    //                            existingReviewer.DateUpdated = DateTime.UtcNow;
    //                            existingReviewer.UpdateByUserId = userId;
    //                            await _unitOfWork.appraisalReviewerRepository.EditAsync(existingReviewer);
    //                        }
    //                        else
    //                        {
    //                            // Add new reviewer
    //                            var reviewer = new AppraisalReviewer
    //                            {
    //                                Id = Guid.NewGuid().ToString(),
    //                                AppraisalCycleId = appraisalCycle.Id,
    //                                AppraisalCycleEmployeeId = cycleEmployee.Id,
    //                                ReviewerEmpId = reviewerDto.ReviewerEmpId,
    //                                EmpId = cycleEmployee.EmpId,
    //                                CompanyId = companyId,
    //                                CreatedByUserId = userId,
    //                                DateAdded = DateTime.UtcNow,
    //                                IsDelete = false
    //                            };
    //                            await _unitOfWork.appraisalReviewerRepository.AddAsync(reviewer);
    //                        }
    //                    }
    //                }
    //            }
    //        }

    //        // Handle module configs
    //        var existingConfigs = (await _unitOfWork.appraisalCycleModuleConfigRepository.GetAllAsync(token))
    //            .Where(x => x.AppraisalCycleId == appraisalCycle.Id)
    //            .ToList();
    //        var submittedModuleIds = moduleConfigs.Select(c => (AppraisalModule?)c.Module).ToList();
    //        var configsToSoftDelete = existingConfigs
    //            .Where(x => !submittedModuleIds.Contains(x.Module) && !x.IsDelete)
    //            .ToList();
    //        foreach (var config in configsToSoftDelete)
    //        {
    //            config.DateUpdated = DateTime.UtcNow;
    //            config.UpdateByUserId = userId;
    //            await _unitOfWork.appraisalCycleModuleConfigRepository.SoftDeleteAsync(config);
    //        }

    //        if (moduleConfigs.Any())
    //        {
    //            foreach (var configDto in moduleConfigs)
    //            {
    //                var existingConfig = existingConfigs.FirstOrDefault(x => x.Module == (AppraisalModule?)configDto.Module);
    //                if (existingConfig != null)
    //                {
    //                    // Update existing config (restore if soft-deleted)
    //                    existingConfig.IsDelete = false;
    //                    existingConfig.Weightage = configDto.Weightage;
    //                    existingConfig.IsInclude = configDto.IsInclude;
    //                    existingConfig.IsScore = configDto.IsScore;
    //                    existingConfig.DisplayName = configDto.DisplayName;
    //                    existingConfig.DateUpdated = DateTime.UtcNow;
    //                    existingConfig.UpdateByUserId = userId;
    //                    await _unitOfWork.appraisalCycleModuleConfigRepository.EditAsync(existingConfig);
    //                }
    //                else
    //                {
    //                    // Add new config
    //                    var config = new AppraisalCycleModuleConfig
    //                    {
    //                        Id = Guid.NewGuid().ToString(),
    //                        AppraisalCycleId = appraisalCycle.Id,
    //                        Module = (AppraisalModule?)configDto.Module,
    //                        Weightage = configDto.Weightage,
    //                        IsInclude = configDto.IsInclude,
    //                        IsScore = configDto.IsScore,
    //                        DisplayName = configDto.DisplayName,
    //                        CompanyId = companyId,
    //                        CreatedByUserId = userId,
    //                        DateAdded = DateTime.UtcNow,
    //                        IsDelete = false
    //                    };
    //                    await _unitOfWork.appraisalCycleModuleConfigRepository.AddAsync(config);
    //                }
    //            }
    //        }

    //        // Save additional documents
    //        if (additionalDocumentPaths.Any())
    //        {
    //            foreach (var doc in additionalDocumentPaths)
    //            {
    //                doc.AppraisalCycleId = appraisalCycle.Id;
    //                if (existingAdditionalDocuments.Any(x => x.Id == doc.Id))
    //                {
    //                    await _unitOfWork.appraisalCycleDocumentRepository.EditAsync(doc);
    //                }
    //                else
    //                {
    //                    await _unitOfWork.appraisalCycleDocumentRepository.AddAsync(doc);
    //                }
    //            }
    //        }

    //        // Save all changes
    //        await _unitOfWork.SaveAsync(token);

    //        return Ok(new
    //        {
    //            error = false,
    //            id = appraisalCycle.Id,
    //            message = string.IsNullOrEmpty(dto.Id) ? "Saved successfully" : "Updated successfully"
    //        });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
    //    }
    //}
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> SaveAppraisalCycle([FromForm] AppraisalCycleSaveDto dto, string updateId, CancellationToken token)
    {
        try
        {
            if (dto == null)
                return BadRequest(new { error = true, message = "Invalid data received." });

            if (string.IsNullOrEmpty(dto.CycleName))
                ModelState.AddModelError("CycleName", "Appraisal Cycle Name is required");

            if (dto.StartPeriod == null)
                ModelState.AddModelError("StartPeriod", "Start Period is required");

            if (dto.EndPeriod == null)
                ModelState.AddModelError("EndPeriod", "End Period is required");

            if (dto.StartPeriod != null && dto.EndPeriod != null && dto.StartPeriod >= dto.EndPeriod)
                ModelState.AddModelError("EndPeriod", "End Period must be later than Start Period");

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            // Set default values for null DateOnly fields
            dto.StartPeriod ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
            dto.EndPeriod ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
            dto.ReviewStartDate ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
            dto.ReviewEndDate ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
            dto.NoticeDate ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
            dto.VisibilityStartDate ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));
            dto.ClosedOn ??= DateOnly.FromDateTime(DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc));

            // Check for document prefix if CycleCode is null, empty, or N/A
            if (string.IsNullOrWhiteSpace(dto.CycleCode) || dto.CycleCode == "N/A")
            {
                var doctypeId = _unitOfWork.docTypeRepository.GetAll()
                    .Where(x => x.DocType == "Appraisal Cycle")
                    .Select(x => x.Id)
                    .FirstOrDefault();

                if (doctypeId == null)
                    return Ok(new { error = true, message = "Document type for Appraisal Cycle not configured. Cycle code is required." });

                var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
                    .Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
                    .FirstOrDefault();

                if (docPrefix == null)
                    return Ok(new { error = true, message = "Document prefix not configured for Appraisal Cycle. Cycle code is required." });

                dto.CycleCode = GetDocprefixCode(doctypeId);
            }
            else
            {
                var isCycleCodeExists = await _unitOfWork.appraisalCycleRepository.IsCycleCodeExistsForOtherCycleAsync(
                    dto.CycleCode, companyId, dto.Id, token);

                if (isCycleCodeExists)
                    return Ok(new { error = true, message = "Cycle Code must be unique." });
            }

            // Audit logging setup
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            AppraisalCycle appraisalCycle;

            // Additional documents handling
            var additionalDocumentPaths = new List<AppraisalCycleDocument>();
            var existingAdditionalDocuments = new List<AppraisalCycleDocument>();

            if (!string.IsNullOrEmpty(dto.Id))
            {
                existingAdditionalDocuments = (await _unitOfWork.appraisalCycleDocumentRepository.GetAllAsync(token))
                    .Where(x => x.AppraisalCycleId == dto.Id)
                    .ToList();

                appraisalCycle = await _unitOfWork.appraisalCycleRepository.GetByIdAsync(dto.Id, token);
                if (appraisalCycle == null)
                    return NotFound(new { error = true, message = "Appraisal cycle not found." });

                // old values capture
                oldDetached = System.Text.Json.JsonSerializer.Deserialize<AppraisalCycle>(
                    System.Text.Json.JsonSerializer.Serialize(appraisalCycle, jsonOptions), jsonOptions
                );

                // Handle single document upload for AppraisalCycle.Document
                if (dto.DocumentFile != null)
                {
                    if (!string.IsNullOrEmpty(appraisalCycle.Document))
                    {
                        _fileService.DeleteFile(appraisalCycle.Document);
                    }
                    appraisalCycle.Document = _fileService.FileUploadProcessing(dto.DocumentFile, "Media/AppraisalDocuments");
                }

                // Preserve original CreatedByUserId and DateAdded
                var originalUserId = appraisalCycle.CreatedByUserId;
                var originalDateAdded = appraisalCycle.DateAdded;

                // Update meta
                appraisalCycle.CompanyId = companyId;
                appraisalCycle.DateUpdated = DateTime.UtcNow;
                appraisalCycle.UpdateByUserId = userId;

                // Map fields
                appraisalCycle.CycleName = dto.CycleName;
                appraisalCycle.CycleCode = dto.CycleCode;
                appraisalCycle.Description = dto.Description;
                appraisalCycle.StartPeriod = dto.StartPeriod.Value;
                appraisalCycle.EndPeriod = dto.EndPeriod.Value;
                appraisalCycle.ReviewStartDate = dto.ReviewStartDate.Value;
                appraisalCycle.ReviewEndDate = dto.ReviewEndDate.Value;
                appraisalCycle.NoticeDate = dto.NoticeDate.Value;
                appraisalCycle.VisibilityStartDate = dto.VisibilityStartDate.Value;
                appraisalCycle.IsHitSalary = dto.IsHitSalary;
                appraisalCycle.HitType = dto.HitType;
                appraisalCycle.HitAmount = dto.HitAmount;
                appraisalCycle.Status = dto.Status;
                appraisalCycle.IsSelfReviewers = dto.IsSelfReviewers;
                appraisalCycle.ClosedOn = dto.ClosedOn.Value;
                appraisalCycle.ClosedBy = dto.ClosedBy;

                // Restore preserved values
                appraisalCycle.CreatedByUserId = originalUserId;
                appraisalCycle.DateAdded = originalDateAdded;

                await _unitOfWork.appraisalCycleRepository.EditAsync(appraisalCycle);
            }
            else // Create new appraisal cycle
            {
                appraisalCycle = new AppraisalCycle
                {
                    Id = Guid.NewGuid().ToString(),
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    IsDelete = false,
                    CycleCode = dto.CycleCode,
                    CycleName = dto.CycleName,
                    Description = dto.Description,
                    StartPeriod = dto.StartPeriod.Value,
                    EndPeriod = dto.EndPeriod.Value,
                    ReviewStartDate = dto.ReviewStartDate.Value,
                    ReviewEndDate = dto.ReviewEndDate.Value,
                    NoticeDate = dto.NoticeDate.Value,
                    VisibilityStartDate = dto.VisibilityStartDate.Value,
                    IsHitSalary = dto.IsHitSalary,
                    HitType = dto.HitType,
                    HitAmount = dto.HitAmount,
                    Status = dto.Status,
                    IsSelfReviewers = dto.IsSelfReviewers,
                    ClosedOn = dto.ClosedOn.Value,
                    ClosedBy = dto.ClosedBy,
                    AdditionalDocuments = additionalDocumentPaths
                };

                // Handle single document upload for new cycle
                if (dto.DocumentFile != null)
                {
                    appraisalCycle.Document = _fileService.FileUploadProcessing(dto.DocumentFile, "Media/AppraisalDocuments");
                }

                await _unitOfWork.appraisalCycleRepository.AddAsync(appraisalCycle);
            }

            // Fetch existing employees and reviewers (including soft-deleted ones)
            var existingEmployees = (await _unitOfWork.appraisalCycleEmployeeRepository.GetAllAsync(token))
                .Where(x => x.AppraisalCycleId == appraisalCycle.Id)
                .ToList();

            var existingReviewers = (await _unitOfWork.appraisalReviewerRepository.GetAllAsync(token))
                .Where(x => x.AppraisalCycleId == appraisalCycle.Id)
                .ToList();

            // Deserialize JSON
            var moduleConfigs = string.IsNullOrEmpty(dto.ModuleConfigs)
                ? new List<ModuleConfigSaveDto>()
                : JsonConvert.DeserializeObject<List<ModuleConfigSaveDto>>(dto.ModuleConfigs);

            var employees = string.IsNullOrEmpty(dto.Employees)
                ? new List<EmployeeSaveDto>()
                : JsonConvert.DeserializeObject<List<EmployeeSaveDto>>(dto.Employees);

            // Soft delete employees that are no longer included
            var submittedEmpIds = employees.Select(e => e.EmpId).ToList();
            var employeesToSoftDelete = existingEmployees.Where(x => !submittedEmpIds.Contains(x.EmpId) && !x.IsDelete).ToList();

            foreach (var emp in employeesToSoftDelete)
            {
                emp.DateUpdated = DateTime.UtcNow;
                emp.UpdateByUserId = userId;
                await _unitOfWork.appraisalCycleEmployeeRepository.SoftDeleteAsync(emp);
            }

            // Process employees and their reviewers
            if (employees.Any())
            {
                foreach (var empDto in employees)
                {
                    var existingEmployee = existingEmployees.FirstOrDefault(x => x.EmpId == empDto.EmpId);
                    AppraisalCycleEmployee cycleEmployee;

                    if (existingEmployee != null)
                    {
                        cycleEmployee = existingEmployee;
                        cycleEmployee.IsDelete = false;
                        cycleEmployee.DateUpdated = DateTime.UtcNow;
                        cycleEmployee.UpdateByUserId = userId;
                        await _unitOfWork.appraisalCycleEmployeeRepository.EditAsync(cycleEmployee);
                    }
                    else
                    {
                        cycleEmployee = new AppraisalCycleEmployee
                        {
                            Id = Guid.NewGuid().ToString(),
                            AppraisalCycleId = appraisalCycle.Id,
                            EmpId = empDto.EmpId,
                            CompanyId = companyId,
                            CreatedByUserId = userId,
                            DateAdded = DateTime.UtcNow,
                            IsDelete = false
                        };
                        await _unitOfWork.appraisalCycleEmployeeRepository.AddAsync(cycleEmployee);
                    }

                    // Soft delete reviewers that are no longer included
                    var submittedReviewerIds = empDto.Reviewers.Select(r => r.ReviewerEmpId).ToList();
                    var reviewersToSoftDelete = existingReviewers
                        .Where(x => x.AppraisalCycleEmployeeId == cycleEmployee.Id && !submittedReviewerIds.Contains(x.ReviewerEmpId) && !x.IsDelete)
                        .ToList();

                    foreach (var rev in reviewersToSoftDelete)
                    {
                        rev.DateUpdated = DateTime.UtcNow;
                        rev.UpdateByUserId = userId;
                        await _unitOfWork.appraisalReviewerRepository.SoftDeleteAsync(rev);
                    }

                    // Process reviewers
                    if (empDto.Reviewers.Any())
                    {
                        foreach (var reviewerDto in empDto.Reviewers)
                        {
                            var existingReviewer = existingReviewers.FirstOrDefault(x => x.AppraisalCycleEmployeeId == cycleEmployee.Id && x.ReviewerEmpId == reviewerDto.ReviewerEmpId);
                            if (existingReviewer != null)
                            {
                                existingReviewer.IsDelete = false;
                                existingReviewer.DateUpdated = DateTime.UtcNow;
                                existingReviewer.UpdateByUserId = userId;
                                await _unitOfWork.appraisalReviewerRepository.EditAsync(existingReviewer);
                            }
                            else
                            {
                                var reviewer = new AppraisalReviewer
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    AppraisalCycleId = appraisalCycle.Id,
                                    AppraisalCycleEmployeeId = cycleEmployee.Id,
                                    ReviewerEmpId = reviewerDto.ReviewerEmpId,
                                    EmpId = cycleEmployee.EmpId,
                                    CompanyId = companyId,
                                    CreatedByUserId = userId,
                                    DateAdded = DateTime.UtcNow,
                                    IsDelete = false
                                };
                                await _unitOfWork.appraisalReviewerRepository.AddAsync(reviewer);
                            }
                        }
                    }
                }
            }

            // Handle module configs
            var existingConfigs = (await _unitOfWork.appraisalCycleModuleConfigRepository.GetAllAsync(token))
                .Where(x => x.AppraisalCycleId == appraisalCycle.Id)
                .ToList();

            var submittedModuleIds = moduleConfigs.Select(c => (AppraisalModule?)c.Module).ToList();
            var configsToSoftDelete = existingConfigs
                .Where(x => !submittedModuleIds.Contains(x.Module) && !x.IsDelete)
                .ToList();

            foreach (var config in configsToSoftDelete)
            {
                config.DateUpdated = DateTime.UtcNow;
                config.UpdateByUserId = userId;
                await _unitOfWork.appraisalCycleModuleConfigRepository.SoftDeleteAsync(config);
            }

            if (moduleConfigs.Any())
            {
                foreach (var configDto in moduleConfigs)
                {
                    var existingConfig = existingConfigs.FirstOrDefault(x => x.Module == (AppraisalModule?)configDto.Module);
                    if (existingConfig != null)
                    {
                        existingConfig.IsDelete = false;
                        existingConfig.Weightage = configDto.Weightage;
                        existingConfig.IsInclude = configDto.IsInclude;
                        existingConfig.IsScore = configDto.IsScore;
                        existingConfig.DisplayName = configDto.DisplayName;
                        existingConfig.DateUpdated = DateTime.UtcNow;
                        existingConfig.UpdateByUserId = userId;
                        await _unitOfWork.appraisalCycleModuleConfigRepository.EditAsync(existingConfig);
                    }
                    else
                    {
                        var config = new AppraisalCycleModuleConfig
                        {
                            Id = Guid.NewGuid().ToString(),
                            AppraisalCycleId = appraisalCycle.Id,
                            Module = (AppraisalModule?)configDto.Module,
                            Weightage = configDto.Weightage,
                            IsInclude = configDto.IsInclude,
                            IsScore = configDto.IsScore,
                            DisplayName = configDto.DisplayName,
                            CompanyId = companyId,
                            CreatedByUserId = userId,
                            DateAdded = DateTime.UtcNow,
                            IsDelete = false
                        };
                        await _unitOfWork.appraisalCycleModuleConfigRepository.AddAsync(config);
                    }
                }
            }

            // Save additional documents
            if (additionalDocumentPaths.Any())
            {
                foreach (var doc in additionalDocumentPaths)
                {
                    doc.AppraisalCycleId = appraisalCycle.Id;
                    if (existingAdditionalDocuments.Any(x => x.Id == doc.Id))
                    {
                        await _unitOfWork.appraisalCycleDocumentRepository.EditAsync(doc);
                    }
                    else
                    {
                        await _unitOfWork.appraisalCycleDocumentRepository.AddAsync(doc);
                    }
                }
            }

            // Save all changes
            await _unitOfWork.SaveAsync(token);


            var newDetached = System.Text.Json.JsonSerializer.Deserialize<AppraisalCycle>(
                System.Text.Json.JsonSerializer.Serialize(appraisalCycle, jsonOptions), jsonOptions
            );

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "AppraisalCycle",
                action: string.IsNullOrEmpty(dto.Id) ? "Create" : "Update",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"CycleName: {dto.CycleName ?? "N/A"} | CycleCode: {dto.CycleCode ?? "N/A"}"
            );

            return Ok(new
            {
                error = false,
                id = appraisalCycle.Id,
                message = string.IsNullOrEmpty(dto.Id) ? "Saved successfully" : "Updated successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }



    [AllowAnonymous]
    public async Task<JsonResult> GetAppraisalCycleList(
        CancellationToken token,
        string fromDate = "",
        string toDate = "",
        int page = 1,
        decimal size = 4,
        string searchquery = "",
        int? status = null) // Changed default to null for "all"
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

            // Update appraisal cycle statuses before fetching
            await _unitOfWork.appraisalCycleRepository.UpdateAppraisalCycleStatusAsync(companyId, token);

            // Get the paginated list of cycles
            var appraisalCycleList = await _unitOfWork.appraisalCycleRepository
                .GetAppraisalCycleListAsync(searchquery, companyId, token, page, (int)size, status);

            // Get total record count for pagination based on current filter status
            var totalRecordCount = await _unitOfWork.appraisalCycleRepository
                .GetTotalRecordCountAsync(searchquery, companyId, token, status);

            // Get counts for each status (ignoring current filter)
            var totalCycles = await _unitOfWork.appraisalCycleRepository.GetTotalRecordCountAsync(null, companyId, token, null);
            var activeCycles = await _unitOfWork.appraisalCycleRepository.GetTotalRecordCountAsync(null, companyId, token, (int)AppraisalStatus.Active);
            var completedCycles = await _unitOfWork.appraisalCycleRepository.GetTotalRecordCountAsync(null, companyId, token, (int)AppraisalStatus.Completed);
            var underReviewCycles = await _unitOfWork.appraisalCycleRepository.GetTotalRecordCountAsync(null, companyId, token, (int)AppraisalStatus.UnderReview);
            var notStartedCycles = await _unitOfWork.appraisalCycleRepository.GetTotalRecordCountAsync(null, companyId, token, (int)AppraisalStatus.NotStarted);

            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = appraisalCycleList,
                totalRecordCount,
                pageCount,
                totalCycles,
                activeCycles,
                completedCycles,
                underReviewCycles,
                notStartedCycles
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
    public async Task<IActionResult> GetAppraisalCycleById(string id, CancellationToken token)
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

            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });
            }

            var appraisalCycle = await _unitOfWork.appraisalCycleRepository
                .GetAppraisalCycleByIdAsync(id, companyId, token);

            if (appraisalCycle == null)
            {
                return NotFound(new { error = true, message = "Appraisal cycle not found" });
            }

            return Ok(new
            {
                success = true,
                data = appraisalCycle
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }

    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteAppraisalCycle(string cycleid, CancellationToken token)
    //{
    //    try
    //    {
    //        await _unitOfWork.appraisalCycleRepository.SoftDeleteAsync(cycleid);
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
    public async Task<IActionResult> DeleteAppraisalCycle(string cycleid, CancellationToken token)
    {
        try
        {
            // Fetch the existing appraisal cycle for audit
            var existingCycle = await _unitOfWork.appraisalCycleRepository.GetByIdAsync(cycleid, token);
            if (existingCycle == null)
            {
                return NotFound(new { success = "0", msg = "Appraisal cycle not found" });
            }

            // Audit logging setup
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<AppraisalCycle>(
                System.Text.Json.JsonSerializer.Serialize(existingCycle, jsonOptions), jsonOptions
            );


            await _unitOfWork.appraisalCycleRepository.SoftDeleteAsync(cycleid);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "AppraisalCycle",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"CycleId: {cycleid} | CycleName: {existingCycle.CycleName ?? "N/A"} | CompanyId: {existingCycle.CompanyId ?? "N/A"}"
            );

            return Ok(new { success = "1", msg = "Deleted Successfully" });
        }
        catch (Exception)
        {
            throw;
        }
    }

    #endregion

    #region<KRA Master>

    //[HttpPost]
    //public async Task<IActionResult> SaveKRAMaster([FromBody] KRAMaster model, CancellationToken token)
    //{
    //    if (model == null)
    //    {
    //        return BadRequest(new { error = true, message = "Invalid Skill Master data" });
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

    //        // Check for duplicate SkillMaster Name within the same company
    //        var existingKRAMaster = await _unitOfWork.kraMasterRepository.SingleOrDefaultAsync(
    //            s => s,
    //            token,
    //            predicate: s =>
    //                s.CompanyId == companyId &&
    //                s.Name.ToLower() == model.Name.ToLower() &&
    //                s.Id != model.Id // Exclude the current skill master when updating
    //        );

    //        if (existingKRAMaster != null)
    //        {
    //            return BadRequest(new { error = true, message = "A skill master with this name already exists in the company" });
    //        }

    //        // Set CompanyId and CreatedByUserId
    //        model.CompanyId = companyId;
    //        model.CreatedByUserId = userId;

    //        if (!string.IsNullOrEmpty(model.Id))
    //        {
    //            // Update existing entry
    //            await _unitOfWork.kraMasterRepository.EditAsync(model);
    //            await _unitOfWork.SaveAsync(token);
    //            return Ok(new { error = false, message = "Updated successfully" });
    //        }
    //        else
    //        {
    //            // Create new entry
    //            model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
    //            await _unitOfWork.kraMasterRepository.AddAsync(model);
    //            await _unitOfWork.SaveAsync(token);
    //            return Ok(new { error = false, message = "Saved successfully" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log the exception if necessary
    //        return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> SaveKRAMaster([FromBody] KRAMaster model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid Skill Master data" });
        }

        try
        {
            // Audit logging setup
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            bool isUpdate = !string.IsNullOrEmpty(model.Id);

            KRAMaster entityToSave;

            if (isUpdate)
            {
                // Update case — existing KRA master 
                var existing = await _unitOfWork.kraMasterRepository.GetByIdAsync(model.Id, token);
                if (existing == null)
                {
                    return NotFound(new { error = true, message = "KRA Master not found" });
                }

                // old values capture (deep copy)
                oldDetached = System.Text.Json.JsonSerializer.Deserialize<KRAMaster>(
                    System.Text.Json.JsonSerializer.Serialize(existing, jsonOptions), jsonOptions
                );


                entityToSave = existing;

                entityToSave.Name = model.Name;
                entityToSave.CompanyId = model.CompanyId;
                entityToSave.DateUpdated = DateTime.UtcNow;
                entityToSave.UpdateByUserId = User.GetUserId();

            }
            else
            {
                // Create new entry
                model.Id = Guid.NewGuid().ToString();
                entityToSave = model;
            }

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { error = true, message = "CompanyId is missing" });
            }

            // Set CompanyId and CreatedByUserId
            entityToSave.CompanyId = companyId;
            entityToSave.CreatedByUserId = userId;

            // Check for duplicate SkillMaster Name within the same company
            var existingKRAMaster = await _unitOfWork.kraMasterRepository.SingleOrDefaultAsync(
                s => s,
                token,
                predicate: s =>
                    s.CompanyId == companyId &&
                    s.Name.ToLower() == entityToSave.Name.ToLower() &&
                    s.Id != entityToSave.Id // Exclude the current skill master when updating
            );

            if (existingKRAMaster != null)
            {
                return BadRequest(new { error = true, message = "A skill master with this name already exists in the company" });
            }

            if (isUpdate)
            {
                await _unitOfWork.kraMasterRepository.EditAsync(entityToSave);
            }
            else
            {
                await _unitOfWork.kraMasterRepository.AddAsync(entityToSave);
            }

            await _unitOfWork.SaveAsync(token);


            var newDetached = System.Text.Json.JsonSerializer.Deserialize<KRAMaster>(
                System.Text.Json.JsonSerializer.Serialize(entityToSave, jsonOptions), jsonOptions
            );

            // Audit log insert
            await InsertIntoAuditLog(
                tableName: "KRAMaster",
                action: isUpdate ? "Update" : "Create",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"Name: {entityToSave.Name ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
            );

            return Ok(new { error = false, message = isUpdate ? "Updated successfully" : "Saved successfully" });
        }
        catch (Exception ex)
        {
            // Log the exception if necessary
            return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<JsonResult> GetKRAMasterList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

            var kraMasterList = await _unitOfWork.kraMasterRepository.GetKRAMasterListAsync(searchquery, companyId, token, page, (int)size);

            if (kraMasterList == null || !kraMasterList.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No skill masters found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.kraMasterRepository.GetTotalKRAMasterCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = kraMasterList,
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

    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteKRAMaster(string Id, CancellationToken token)
    //{
    //    try
    //    {
    //        await _unitOfWork.kraMasterRepository.SoftDeleteAsync(Id);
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
    public async Task<IActionResult> DeleteKRAMaster(string kraMasterId, CancellationToken token)
    {
        try
        {
            if (string.IsNullOrEmpty(kraMasterId))
            {
                return BadRequest(new { success = "0", msg = "KRA Master ID is required" });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { success = "0", msg = "CompanyId is missing" });
            }

            // Fetch the existing KRA master for audit
            var existingKra = await _unitOfWork.kraMasterRepository.GetByIdAsync(kraMasterId, token);
            if (existingKra == null)
            {
                return NotFound(new { success = "0", msg = "KRA master not found" });
            }

            // Audit logging setup
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<KRAMaster>(
                System.Text.Json.JsonSerializer.Serialize(existingKra, jsonOptions), jsonOptions
            );

            await _unitOfWork.kraMasterRepository.SoftDeleteAsync(kraMasterId);
            await _unitOfWork.SaveAsync(token);

            await InsertIntoAuditLog(
                tableName: "KraMaster",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"KraId: {kraMasterId} | Name: {existingKra.Name ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
            );

            return Ok(new { success = "1", msg = "Deleted Successfully" });
        }
        catch (Exception)
        {
            throw;
        }
    }














    #endregion

    #region <KRA SKILL MASTER>

    //[HttpPost]
    //public async Task<IActionResult> SaveSkillMaster([FromBody] SkillMaster model, CancellationToken token)
    //{
    //    if (model == null)
    //    {
    //        return BadRequest(new { error = true, message = "Invalid Skill Master data" });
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

    //        // Check for duplicate SkillMaster Name within the same company
    //        var existingSkillMaster = await _unitOfWork.skillMasterRepository.SingleOrDefaultAsync(
    //            s => s,
    //            token,
    //            predicate: s =>
    //                s.CompanyId == companyId &&
    //                s.Name.ToLower() == model.Name.ToLower() &&
    //                s.Id != model.Id // Exclude the current skill master when updating
    //        );

    //        if (existingSkillMaster != null)
    //        {
    //            return BadRequest(new { error = true, message = "A skill master with this name already exists in the company" });
    //        }

    //        // Set CompanyId and CreatedByUserId
    //        model.CompanyId = companyId;
    //        model.CreatedByUserId = userId;

    //        if (!string.IsNullOrEmpty(model.Id))
    //        {
    //            // Update existing entry
    //            await _unitOfWork.skillMasterRepository.EditAsync(model);
    //            await _unitOfWork.SaveAsync(token);
    //            return Ok(new { error = false, message = "Updated successfully" });
    //        }
    //        else
    //        {
    //            // Create new entry
    //            model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
    //            await _unitOfWork.skillMasterRepository.AddAsync(model);
    //            await _unitOfWork.SaveAsync(token);
    //            return Ok(new { error = false, message = "Saved successfully" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log the exception if necessary
    //        return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
    //    }
    //}

    [HttpPost]
    [Route("SaveSkillMaster")]
    public async Task<IActionResult> SaveSkillMaster([FromBody] SkillMaster model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid Skill Master data" });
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

            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            bool isUpdate = !string.IsNullOrEmpty(model.Id);

            SkillMaster entityToSave;

            if (isUpdate)
            {
                // Update case — existing Skill master 
                var existingSkill = await _unitOfWork.skillMasterRepository.GetByIdAsync(model.Id, token);
                if (existingSkill == null)
                {
                    return NotFound(new { error = true, message = "Skill Master not found" });
                }

                // old values capture (deep copy)
                oldDetached = System.Text.Json.JsonSerializer.Deserialize<SkillMaster>(
                    System.Text.Json.JsonSerializer.Serialize(existingSkill, jsonOptions), jsonOptions
                );

                // Existing entity-
                entityToSave = existingSkill;

                // Update properties from incoming model
                entityToSave.Name = model.Name;
                entityToSave.Type = model.Type;
                entityToSave.Description = model.Description;
                entityToSave.Color = model.Color;
                entityToSave.UpdateByUserId = userId;
                entityToSave.DateUpdated = DateTime.UtcNow;
            }
            else
            {
                // Create new entry
                model.Id = Guid.NewGuid().ToString();
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;
                entityToSave = model;
            }

            // Validate model
            if (string.IsNullOrEmpty(entityToSave.Name))
            {
                return BadRequest(new { error = true, message = "Skill Name is required" });
            }
            if (entityToSave.Name.Length > 200)
            {
                return BadRequest(new { error = true, message = "Skill Name cannot exceed 200 characters" });
            }

            // Check for duplicate Skill Name within the same company
            var existingSkillMaster = await _unitOfWork.skillMasterRepository.SingleOrDefaultAsync(
                s => s,
                token,
                predicate: s =>
                    s.CompanyId == companyId &&
                    s.Name.ToLower() == entityToSave.Name.ToLower() &&
                    s.Id != entityToSave.Id // Exclude the current skill master when updating
            );

            if (existingSkillMaster != null)
            {
                return BadRequest(new { error = true, message = "A Skill Master with this name already exists in the company" });
            }

            if (isUpdate)
            {
                await _unitOfWork.skillMasterRepository.EditAsync(entityToSave);
            }
            else
            {
                await _unitOfWork.skillMasterRepository.AddAsync(entityToSave);
            }

            await _unitOfWork.SaveAsync(token);

            
            var newDetached = System.Text.Json.JsonSerializer.Deserialize<SkillMaster>(
                System.Text.Json.JsonSerializer.Serialize(entityToSave, jsonOptions), jsonOptions
            );

            // Audit log insert
            await InsertIntoAuditLog(
                tableName: "SkillMaster",
                action: isUpdate ? "Update" : "Create",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"SkillId: {entityToSave.Id ?? "N/A"} | Name: {entityToSave.Name ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
            );

            return Ok(new { error = false, message = isUpdate ? "Updated successfully" : "Saved successfully" });
        }
        catch (Exception ex)
        {
            // Log the exception if necessary
            return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<JsonResult> GetSkillMasterList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

            var skillMasterList = await _unitOfWork.skillMasterRepository.GetSkillMasterListAsync(searchquery, companyId, token, page, (int)size);

            if (skillMasterList == null || !skillMasterList.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No skill masters found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.skillMasterRepository.GetTotalSkillMasterCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = skillMasterList,
                totalRecordCount = totalRecordCount,
                pageCount = pageCount
            });
        }
        catch (OperationCanceledException ex)
        {
            throw new Exception(ex.Message);
        }
    }

    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteSkillMaster(string Id, CancellationToken token)
    //{
    //    try
    //    {
    //        await _unitOfWork.skillMasterRepository.SoftDeleteAsync(Id);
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
    public async Task<IActionResult> DeleteSkillMaster(string skillMasterId, CancellationToken token)
    {
        try
        {
            // Fetch the existing skill master for audit
            var existingSkill = await _unitOfWork.skillMasterRepository.GetByIdAsync(skillMasterId, token);
            if (existingSkill == null)
            {
                return NotFound(new { success = "0", msg = "Skill master not found" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(existingSkill, jsonOptions), jsonOptions
            );

            
            await _unitOfWork.skillMasterRepository.SoftDeleteAsync(skillMasterId);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "SkillMaster",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"SkillId: {skillMasterId} | SkillName: {existingSkill.Name ?? "N/A"} | CompanyId: {existingSkill.CompanyId ?? "N/A"}"
            );

            return Ok(new { success = "1", msg = "Deleted Successfully" });
        }
        catch (Exception)
        {
            throw;
        }
    }

    #endregion

    #region<KRA TEMPLATE>

    [AllowAnonymous]
    public async Task<JsonResult> GetKRATemplates(string designationId, string? companyId = null, CancellationToken token = default)
    {
        try
        {
            if (string.IsNullOrEmpty(designationId))
            {
                return Json(new { success = false, message = "Invalid Designation ID." });
            }

            var kraTemplates = await _unitOfWork.kraTemplateRepository.GetKraTemplatesAsync(designationId, companyId, token);

            if (kraTemplates == null || !kraTemplates.Any())
            {
                return Json(new { success = true, data = new List<KRATemplateViewModel>() });
            }

            return Json(new { success = true, data = kraTemplates });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [AllowAnonymous]
    public async Task<JsonResult> GetKRATemplatesByDesignation(CancellationToken token, string searchquery = "", int page = 1, decimal size = 5)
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

            var kraTemplatesGrouped = await _unitOfWork.kraTemplateRepository.GetKRATemplatesByDesignationAsync(searchquery, companyId, token, page, (int)size);

            if (kraTemplatesGrouped == null || !kraTemplatesGrouped.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No resource templates found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.kraTemplateRepository.GetTotalKRARecordCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = kraTemplatesGrouped,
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


    //[HttpPost]
    //public async Task<IActionResult> SaveKRATemplates([FromForm] SaveKRATemplatesModel model, CancellationToken token)
    //{
    //    if (model == null || model.kraTemplates == null || !model.kraTemplates.Any())
    //    {
    //        return BadRequest(new { error = true, message = "Invalid KRA template data" });
    //    }

    //    try
    //    {
    //        string companyId = User.GetCompanyId();
    //        string userId = User.GetUserId();

    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //        {
    //            return BadRequest(new { error = true, message = "Company or user information is missing" });
    //        }

    //        var designationId = model.kraTemplates.FirstOrDefault()?.DesignationId;
    //        if (string.IsNullOrEmpty(designationId))
    //        {
    //            return BadRequest(new { error = true, message = "Designation ID is required" });
    //        }

    //        // File upload validation (before processing templates)
    //        string folder = "Media/KRATemplates";
    //        const long maxSize = 10 * 1024 * 1024; // 10 MB

    //        foreach (var kraTemplateDto in model.kraTemplates)
    //        {
    //            if (kraTemplateDto.DocumentFile != null && kraTemplateDto.DocumentFile.Length > 0)
    //            {
    //                if (kraTemplateDto.DocumentFile.Length > maxSize)
    //                    return BadRequest(new { error = true, message = $"File for KRA '{kraTemplateDto.KRAId}' exceeds 10MB" });

    //                // Upload file
    //                kraTemplateDto.AdminDocuments = _fileService.FileUploadProcessing(kraTemplateDto.DocumentFile, folder);
    //            }
    //        }

    //        // Validate total weightage
    //        // Validate total weightage: Must be exactly 100 OR exactly 0
    //        decimal totalWeightage = model.kraTemplates.Sum(t => t.Weightage ?? 0);

    //        if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
    //        {
    //            return BadRequest(new
    //            {
    //                error = true,
    //                message = $"Total weightage must be exactly 100% or 0%. Current total: {totalWeightage}%"
    //            });
    //        }

    //        // Check if templates already exist for create mode
    //        if (model.mode?.ToLower() == "create")
    //        {
    //            bool templatesExist = await _unitOfWork.kraTemplateRepository.AnyAsync(
    //                t => t.DesignationId == designationId && t.CompanyId == companyId && !t.IsDelete, token);

    //            if (templatesExist)
    //            {
    //                return BadRequest(new { error = true, message = "A KRA template already exists for this designation. Please edit the existing template." });
    //            }
    //        }

    //        // Get existing templates for this designation using GetByConditionAsync
    //        var existingTemplates = await _unitOfWork.kraTemplateRepository
    //            .GetByConditionAsync(t => t.DesignationId == designationId &&
    //                                    t.CompanyId == companyId &&
    //                                    !t.IsDelete, token);

    //        var submittedIds = model.kraTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

    //        // Process new and updated templates
    //        foreach (var kraTemplateDto in model.kraTemplates)
    //        {
    //            if (string.IsNullOrEmpty(kraTemplateDto.KRAId))
    //            {
    //                return BadRequest(new { error = true, message = "KRA ID is required." });
    //            }

    //            if (!kraTemplateDto.Weightage.HasValue || kraTemplateDto.Weightage < 0)
    //            {
    //                return BadRequest(new { error = true, message = "Weightage must be equal and greater than 0." });
    //            }

    //            bool isNew = string.IsNullOrEmpty(kraTemplateDto.Id);

    //            var kraTemplate = new KRATemplate
    //            {
    //                Id = isNew ? Guid.NewGuid().ToString() : kraTemplateDto.Id,
    //                KRAId = kraTemplateDto.KRAId,
    //                DesignationId = designationId,
    //                Weightage = kraTemplateDto.Weightage ?? 0,
    //                AdminDocument = kraTemplateDto.AdminDocuments,
    //                FilePath = kraTemplateDto.AdminDocuments, // Same as AdminDocument for consistency
    //                AdminExpectation = kraTemplateDto.AdminExpectation,
    //                IsActive = true, // Default
    //                ActivationDate = DateTime.UtcNow, // Default
    //                DeactivationDate = null, // Default
    //                TempDesc = null, // Default
    //                StatusReason = null, // Default
    //                CompanyId = companyId,
    //                CreatedByUserId = userId,
    //                DateAdded = DateTime.UtcNow,
    //                DateUpdated = DateTime.UtcNow
    //            };

    //            if (isNew)
    //            {
    //                // Check for duplicate KRAId
    //                bool kraExists = await _unitOfWork.kraTemplateRepository.AnyAsync(
    //                    t => t.DesignationId == designationId &&
    //                         t.KRAId == kraTemplate.KRAId &&
    //                         t.CompanyId == companyId &&
    //                         !t.IsDelete, token);

    //                if (kraExists)
    //                {
    //                    return BadRequest(new { error = true, message = $"Duplicate KRA '{kraTemplate.KRAId}' found for designation" });
    //                }

    //                await _unitOfWork.kraTemplateRepository.AddAsync(kraTemplate);
    //            }
    //            else
    //            {
    //                // Update existing - First fetch the existing record
    //                var existingTemplate = await _unitOfWork.kraTemplateRepository.GetByIdAsync(kraTemplateDto.Id, token);
    //                if (existingTemplate != null)
    //                {
    //                    // Check for duplicate KRAId if changed
    //                    if (existingTemplate.KRAId != kraTemplate.KRAId)
    //                    {
    //                        bool kraExists = await _unitOfWork.kraTemplateRepository.AnyAsync(
    //                            t => t.DesignationId == designationId &&
    //                                 t.KRAId == kraTemplate.KRAId &&
    //                                 t.CompanyId == companyId &&
    //                                 t.Id != kraTemplateDto.Id &&
    //                                 !t.IsDelete, token);

    //                        if (kraExists)
    //                        {
    //                            return BadRequest(new { error = true, message = $"Duplicate KRA '{kraTemplate.KRAId}' found for designation" });
    //                        }
    //                    }

    //                    // Update fields
    //                    existingTemplate.KRAId = kraTemplate.KRAId;
    //                    existingTemplate.Weightage = kraTemplate.Weightage;
    //                    existingTemplate.AdminDocument = kraTemplate.AdminDocument;
    //                    existingTemplate.AdminExpectation = kraTemplate.AdminExpectation;
    //                    existingTemplate.FilePath = kraTemplate.FilePath;
    //                    existingTemplate.IsActive = true;
    //                    existingTemplate.ActivationDate = DateTime.UtcNow;
    //                    existingTemplate.DateUpdated = DateTime.UtcNow;
    //                    existingTemplate.UpdateByUserId = userId;

    //                    await _unitOfWork.kraTemplateRepository.EditAsync(existingTemplate);
    //                }
    //                else
    //                {
    //                    return BadRequest(new { error = true, message = $"KRA template with ID '{kraTemplateDto.Id}' not found." });
    //                }
    //            }
    //        }

    //        // Delete templates that are no longer in the request (soft delete)
    //        if (existingTemplates != null && existingTemplates.Any())
    //        {
    //            var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();

    //            foreach (var templateToDelete in templatesToDelete)
    //            {
    //                // Use SoftDeleteAsync method from your repository
    //                await _unitOfWork.kraTemplateRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
    //            }
    //        }

    //        await _unitOfWork.kraTemplateRepository.SaveAsync();

    //        return Ok(new { error = false, message = "KRA templates saved successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> SaveKRATemplates([FromForm] SaveKRATemplatesModel model, CancellationToken token)
    {
        if (model == null || model.kraTemplates == null || !model.kraTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid KRA template data" });
        }

        try
        {
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { error = true, message = "Company or user information is missing" });
            }

            var designationId = model.kraTemplates.FirstOrDefault()?.DesignationId;
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { error = true, message = "Designation ID is required" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;

            // Get existing templates for this designation
            var existingTemplates = await _unitOfWork.kraTemplateRepository
                .GetByConditionAsync(t => t.DesignationId == designationId &&
                                        t.CompanyId == companyId &&
                                        !t.IsDelete, token);

            var submittedIds = model.kraTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

            if (existingTemplates.Any())
            {

                oldDetached = existingTemplates.Select(t => System.Text.Json.JsonSerializer.Deserialize<object>(
                    System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
                )).ToList();
            }

            // File upload validation (before processing templates)
            string folder = "Media/KRATemplates";
            const long maxSize = 10 * 1024 * 1024; // 10 MB

            foreach (var kraTemplateDto in model.kraTemplates)
            {
                if (kraTemplateDto.DocumentFile != null && kraTemplateDto.DocumentFile.Length > 0)
                {
                    if (kraTemplateDto.DocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"File for KRA '{kraTemplateDto.KRAId}' exceeds 10MB" });

                    // Upload file
                    kraTemplateDto.AdminDocuments = _fileService.FileUploadProcessing(kraTemplateDto.DocumentFile, folder);
                }
            }

            // Validate total weightage
            decimal totalWeightage = model.kraTemplates.Sum(t => t.Weightage ?? 0);
            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage must be exactly 100% or 0%. Current total: {totalWeightage}%"
                });
            }

            // Check if templates already exist for create mode
            if (model.mode?.ToLower() == "create")
            {
                bool templatesExist = await _unitOfWork.kraTemplateRepository.AnyAsync(
                    t => t.DesignationId == designationId && t.CompanyId == companyId && !t.IsDelete, token);

                if (templatesExist)
                {
                    return BadRequest(new { error = true, message = "A KRA template already exists for this designation. Please edit the existing template." });
                }
            }

            // Process new and updated templates
            foreach (var kraTemplateDto in model.kraTemplates)
            {
                if (string.IsNullOrEmpty(kraTemplateDto.KRAId))
                {
                    return BadRequest(new { error = true, message = "KRA ID is required." });
                }

                if (!kraTemplateDto.Weightage.HasValue || kraTemplateDto.Weightage < 0)
                {
                    return BadRequest(new { error = true, message = "Weightage must be equal and greater than 0." });
                }

                bool isNew = string.IsNullOrEmpty(kraTemplateDto.Id);

                var kraTemplate = new KRATemplate
                {
                    Id = isNew ? Guid.NewGuid().ToString() : kraTemplateDto.Id,
                    KRAId = kraTemplateDto.KRAId,
                    DesignationId = designationId,
                    Weightage = kraTemplateDto.Weightage ?? 0,
                    AdminDocument = kraTemplateDto.AdminDocuments,
                    FilePath = kraTemplateDto.AdminDocuments, // Same as AdminDocument for consistency
                    AdminExpectation = kraTemplateDto.AdminExpectation,
                    IsActive = true, // Default
                    ActivationDate = DateTime.UtcNow, // Default
                    DeactivationDate = null, // Default
                    TempDesc = null, // Default
                    StatusReason = null, // Default
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow
                };

                if (isNew)
                {
                    // Check for duplicate KRAId
                    bool kraExists = await _unitOfWork.kraTemplateRepository.AnyAsync(
                        t => t.DesignationId == designationId &&
                             t.KRAId == kraTemplate.KRAId &&
                             t.CompanyId == companyId &&
                             !t.IsDelete, token);

                    if (kraExists)
                    {
                        return BadRequest(new { error = true, message = $"Duplicate KRA '{kraTemplate.KRAId}' found for designation" });
                    }

                    await _unitOfWork.kraTemplateRepository.AddAsync(kraTemplate);
                }
                else
                {
                    // Update existing - First fetch the existing record
                    var existingTemplate = await _unitOfWork.kraTemplateRepository.GetByIdAsync(kraTemplateDto.Id, token);
                    if (existingTemplate != null)
                    {
                        // Check for duplicate KRAId if changed
                        if (existingTemplate.KRAId != kraTemplate.KRAId)
                        {
                            bool kraExists = await _unitOfWork.kraTemplateRepository.AnyAsync(
                                t => t.DesignationId == designationId &&
                                     t.KRAId == kraTemplate.KRAId &&
                                     t.CompanyId == companyId &&
                                     t.Id != kraTemplateDto.Id &&
                                     !t.IsDelete, token);

                            if (kraExists)
                            {
                                return BadRequest(new { error = true, message = $"Duplicate KRA '{kraTemplate.KRAId}' found for designation" });
                            }
                        }

                        // Update fields
                        existingTemplate.KRAId = kraTemplate.KRAId;
                        existingTemplate.Weightage = kraTemplate.Weightage;
                        existingTemplate.AdminDocument = kraTemplate.AdminDocument;
                        existingTemplate.AdminExpectation = kraTemplate.AdminExpectation;
                        existingTemplate.FilePath = kraTemplate.FilePath;
                        existingTemplate.IsActive = true;
                        existingTemplate.ActivationDate = DateTime.UtcNow;
                        existingTemplate.DateUpdated = DateTime.UtcNow;
                        existingTemplate.UpdateByUserId = userId;

                        await _unitOfWork.kraTemplateRepository.EditAsync(existingTemplate);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"KRA template with ID '{kraTemplateDto.Id}' not found." });
                    }
                }
            }

            // Delete templates that are no longer in the request (soft delete)
            if (existingTemplates != null && existingTemplates.Any())
            {
                var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();
                foreach (var templateToDelete in templatesToDelete)
                {
                    await _unitOfWork.kraTemplateRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
                }
            }

            await _unitOfWork.kraTemplateRepository.SaveAsync();


            var newDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(model, jsonOptions), jsonOptions
            );

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "KRATemplate",
                action: "Create",
                oldValues: null,
                newValues: newDetached,
                changedColumns: $"DesignationId: {designationId ?? "N/A"} | KRA Templates Count: {model.kraTemplates.Count}"
            );

            return Ok(new { error = false, message = "KRA templates saved successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }

    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteKRATemplatesByDesignationId(string designationId, CancellationToken token)
    //{
    //    try
    //    {
    //        // Ensure the designation ID is valid and provided
    //        if (string.IsNullOrEmpty(designationId))
    //        {
    //            return BadRequest(new { success = false, msg = "Designation ID is required" });
    //        }

    //        // Get all resource templates for the given designationId
    //        var kraTemplates = await _unitOfWork.kraTemplateRepository.GetKRATemplatesByDesignationIdAsync(designationId, token);

    //        // If no resource templates are found, return an error message
    //        if (kraTemplates == null || !kraTemplates.Any())
    //        {
    //            return NotFound(new { success = false, msg = "No resource templates found for the specified designation" });
    //        }

    //        // Remove all resource templates for the given designationId
    //        await _unitOfWork.kraTemplateRepository.RemoveRangeAsync(kraTemplates);
    //        await _unitOfWork.SaveAsync(token);

    //        return Ok(new { success = true, msg = "All resource templates under the designation have been deleted successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { success = false, msg = "An error occurred while deleting the resource templates", error = ex.Message });
    //    }
    //}

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteKRATemplatesByDesignationId(string designationId, CancellationToken token)
    {
        try
        {
            // Ensure the designation ID is valid and provided
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { success = false, msg = "Designation ID is required" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // Get all KRA templates for the given designationId for audit
            var kraTemplates = await _unitOfWork.kraTemplateRepository.GetKRATemplatesByDesignationIdAsync(designationId, token);

            // If no templates found, return error (but still log if needed)
            if (kraTemplates == null || !kraTemplates.Any())
            {
                return NotFound(new { success = false, msg = "No KRA templates found for the specified designation" });
            }

            // old values capture (deep copy of all templates)
            var oldDetached = kraTemplates.Select(t => System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
            )).ToList();


            await _unitOfWork.kraTemplateRepository.RemoveRangeAsync(kraTemplates);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "KRATemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"DesignationId: {designationId} | Deleted Count: {kraTemplates.Count()}"
            );

            return Ok(new { success = true, msg = "All KRA templates under the designation have been deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, msg = "An error occurred while deleting the KRA templates", error = ex.Message });
        }
    }

    //[HttpDelete]
    //public async Task<IActionResult> DeleteKRATemplate(string id, CancellationToken token)
    //{
    //    try
    //    {
    //        if (string.IsNullOrEmpty(id))
    //        {
    //            return BadRequest(new { success = false, message = "Invalid KRA template ID." });
    //        }

    //        var companyId = User.GetCompanyId();
    //        if (string.IsNullOrEmpty(companyId))
    //        {
    //            return Unauthorized(new { success = false, message = "No Company ID found for the current user." });
    //        }

    //        var kraTemplate = await _unitOfWork.kraTemplateRepository.GetByIdAsync(id, token);
    //        if (kraTemplate == null || kraTemplate.CompanyId != companyId)
    //        {
    //            return NotFound(new { success = false, message = "KRA template not found or you do not have permission to delete it." });
    //        }

    //        await _unitOfWork.kraTemplateRepository.RemoveAsync(id);
    //        await _unitOfWork.SaveAsync(token);

    //        return Ok(new { success = true, message = "KRA template deleted successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { success = false, message = $"Error deleting KRA template: {ex.Message}" });
    //    }
    //}

    [HttpDelete]
    public async Task<IActionResult> DeleteKRATemplate(string id, CancellationToken token)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { success = false, message = "Invalid KRA template ID." });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Unauthorized(new { success = false, message = "No Company ID found for the current user." });
            }

            // Fetch the existing KRA template for audit
            var kraTemplate = await _unitOfWork.kraTemplateRepository.GetByIdAsync(id, token);
            if (kraTemplate == null || kraTemplate.CompanyId != companyId)
            {
                return NotFound(new { success = false, message = "KRA template not found or you do not have permission to delete it." });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(kraTemplate, jsonOptions), jsonOptions
            );


            await _unitOfWork.kraTemplateRepository.RemoveAsync(id);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "KRATemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"TemplateId: {id} | DesignationId: {kraTemplate.DesignationId ?? "N/A"} | KRAId: {kraTemplate.KRAId ?? "N/A"}"
            );

            return Ok(new { success = true, message = "KRA template deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Error deleting KRA template: {ex.Message}" });
        }
    }

    #endregion

    #region<SKILL TEMPLATE>



    [AllowAnonymous]
    public async Task<JsonResult> GetSkillTemplates(string designationId, CancellationToken token)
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

            var skillTemplates = await _unitOfWork.skillTemplateRepository.GetSkillTemplatesAsync(designationId, token);

            if (skillTemplates == null || !skillTemplates.Any())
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
                data = skillTemplates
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



    [AllowAnonymous]
    public async Task<JsonResult> GetSKILLTemplatesByDesignation(CancellationToken token, string searchquery = "", int page = 1, decimal size = 5)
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

            var skillTemplatesGrouped = await _unitOfWork.skillTemplateRepository.GetSkillTemplatesByDesignationAsync(searchquery, companyId, token, page, (int)size);

            if (skillTemplatesGrouped == null || !skillTemplatesGrouped.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No resource templates found for the specified Company ID."
                });
            }
            var totalRecordCount = await _unitOfWork.skillTemplateRepository.GetTotalSkillRecordCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = skillTemplatesGrouped,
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
    //[HttpPost]
    //public async Task<IActionResult> SaveSKILLTemplates([FromForm] SaveSkillTemplatesModel model, CancellationToken token)
    //{
    //    if (model == null || model.skillTemplates == null || !model.skillTemplates.Any())
    //    {
    //        return BadRequest(new { error = true, message = "Invalid skill template data" });
    //    }

    //    try
    //    {
    //        // Retrieve company and user information
    //        string companyId = User.GetCompanyId();
    //        string userId = User.GetUserId();

    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //        {
    //            return BadRequest(new { error = true, message = "Company or user information is missing" });
    //        }

    //        var designationId = model.skillTemplates.FirstOrDefault()?.DesignationId;
    //        if (string.IsNullOrEmpty(designationId))
    //        {
    //            return BadRequest(new { error = true, message = "Designation ID is required" });
    //        }

    //        // File upload validation (before processing templates)
    //        string folder = "Media/SkillTemplate";
    //        const long maxSize = 10 * 1024 * 1024; // 10MB

    //        foreach (var skillTemplateDto in model.skillTemplates)
    //        {
    //            if (skillTemplateDto.File != null && skillTemplateDto.File.Length > 0)
    //            {
    //                if (skillTemplateDto.File.Length > maxSize)
    //                {
    //                    return BadRequest(new { error = true, message = $"File for skill '{skillTemplateDto.SkillId}' exceeds 10MB" });
    //                }

    //                // Upload file
    //                skillTemplateDto.DocumentFilePath = _fileService.FileUploadProcessing(skillTemplateDto.File, folder);
    //            }
    //        }

    //        // Validate total weightage
    //        decimal totalWeightage = model.skillTemplates.Sum(t => t.Weightage ?? 0);

    //        if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
    //        {
    //            return BadRequest(new
    //            {
    //                error = true,
    //                message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
    //            });
    //        }

    //        // Check if templates already exist for create mode
    //        if (model.mode?.ToLower() == "create")
    //        {
    //            bool templatesExist = await _unitOfWork.skillTemplateRepository.AnyAsync(
    //                t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);

    //            if (templatesExist)
    //            {
    //                return BadRequest(new { error = true, message = "A skill template already exists for this designation. Please edit the existing template." });
    //            }
    //        }

    //        // Get existing templates for this designation
    //        var existingTemplates = await _unitOfWork.skillTemplateRepository.GetByConditionAsync(
    //            t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);

    //        var submittedIds = model.skillTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

    //        // Process new and updated templates
    //        foreach (var skillTemplateDto in model.skillTemplates)
    //        {
    //            // Validate required fields
    //            if (string.IsNullOrEmpty(skillTemplateDto.SkillId))
    //            {
    //                return BadRequest(new { error = true, message = "Skill ID is required." });
    //            }
    //            if (string.IsNullOrEmpty(skillTemplateDto.DesignationId))
    //            {
    //                return BadRequest(new { error = true, message = "Designation ID is required." });
    //            }
    //            //if (string.IsNullOrEmpty(skillTemplateDto.Applicable))
    //            //{
    //            //    return BadRequest(new { error = true, message = "Applicable field is required." });
    //            //}
    //            if (!skillTemplateDto.Weightage.HasValue || skillTemplateDto.Weightage < 0)
    //            {
    //                return BadRequest(new { error = true, message = "Weightage must be greater than 0." });
    //            }

    //            bool isNew = string.IsNullOrEmpty(skillTemplateDto.Id);

    //            // Map SkillTemplateDto to SkillTemplate entity
    //            var skillTemplate = new SkillTemplate
    //            {
    //                Id = isNew ? Guid.NewGuid().ToString() : skillTemplateDto.Id,
    //                SkillId = skillTemplateDto.SkillId,
    //                DesignationID = designationId,
    //                Applicable = skillTemplateDto.Applicable,
    //                Weightage = skillTemplateDto.Weightage ?? 0,
    //                AppraisalCycleId = skillTemplateDto.AppraisalCycleId,
    //                CompanyId = companyId,
    //                CreatedByUserId = userId,
    //                DocumentFilePath = skillTemplateDto.DocumentFilePath,
    //                AdminComments = skillTemplateDto.AdminComments,
    //                AdminExpectation = skillTemplateDto.AdminExpectation,
    //                DateAdded = DateTime.UtcNow,
    //                DateUpdated = DateTime.UtcNow,
    //                IsActive = true,
    //                ActivationDate = DateTime.UtcNow,
    //                DeactivationDate = null
    //            };

    //            if (isNew)
    //            {
    //                // Check for duplicate SkillId within the same DesignationId
    //                bool skillExists = await _unitOfWork.skillTemplateRepository.AnyAsync(
    //                    t => t.DesignationID == designationId &&
    //                         t.SkillId == skillTemplate.SkillId &&
    //                         t.CompanyId == companyId && !t.IsDelete, token);

    //                if (skillExists)
    //                {
    //                    return BadRequest(new { error = true, message = $"Duplicate skill '{skillTemplate.SkillId}' found for designation" });
    //                }

    //                await _unitOfWork.skillTemplateRepository.AddAsync(skillTemplate);
    //            }
    //            else
    //            {
    //                // Fetch existing template
    //                var existingTemplate = await _unitOfWork.skillTemplateRepository.GetByIdAsync(skillTemplateDto.Id, token);
    //                if (existingTemplate == null)
    //                {
    //                    return BadRequest(new { error = true, message = $"Skill template with ID '{skillTemplateDto.Id}' not found." });
    //                }

    //                // Check for duplicate SkillId if changed
    //                if (existingTemplate.SkillId != skillTemplate.SkillId)
    //                {
    //                    bool skillExists = await _unitOfWork.skillTemplateRepository.AnyAsync(
    //                        t => t.DesignationID == designationId &&
    //                             t.SkillId == skillTemplate.SkillId &&
    //                             t.CompanyId == companyId &&
    //                             t.Id != skillTemplateDto.Id && !t.IsDelete, token);

    //                    if (skillExists)
    //                    {
    //                        return BadRequest(new { error = true, message = $"Duplicate skill '{skillTemplate.SkillId}' found for designation" });
    //                    }
    //                }

    //                // Update fields
    //                existingTemplate.SkillId = skillTemplate.SkillId;
    //                existingTemplate.DesignationID = designationId;
    //                existingTemplate.Applicable = skillTemplate.Applicable;
    //                existingTemplate.Weightage = skillTemplate.Weightage;
    //                existingTemplate.DocumentFilePath = skillTemplate.DocumentFilePath ?? existingTemplate.DocumentFilePath;
    //                existingTemplate.AdminComments = skillTemplate.AdminComments;
    //                existingTemplate.AdminExpectation = skillTemplate.AdminExpectation;
    //                existingTemplate.AppraisalCycleId = skillTemplate.AppraisalCycleId;
    //                existingTemplate.CompanyId = companyId;
    //                existingTemplate.CreatedByUserId = userId;
    //                existingTemplate.UpdateByUserId = userId;
    //                existingTemplate.DateUpdated = DateTime.UtcNow;
    //                existingTemplate.IsActive = true;
    //                existingTemplate.ActivationDate = DateTime.UtcNow;
    //                existingTemplate.DeactivationDate = null;

    //                await _unitOfWork.skillTemplateRepository.EditAsync(existingTemplate);
    //            }
    //        }

    //        // Delete templates that are no longer in the request (soft delete)
    //        if (existingTemplates != null && existingTemplates.Any())
    //        {
    //            var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();

    //            foreach (var templateToDelete in templatesToDelete)
    //            {
    //                await _unitOfWork.skillTemplateRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
    //            }
    //        }

    //        // Save changes to the database
    //        await _unitOfWork.skillTemplateRepository.SaveAsync();

    //        return Ok(new { error = false, message = "Skill templates saved successfully" });
    //    }
    //    catch (InvalidOperationException ex)
    //    {
    //        return BadRequest(new { error = true, message = ex.Message });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { error = true, message = $"An error occurred while saving skill templates: {ex.Message}" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> SaveSKILLTemplates([FromForm] SaveSkillTemplatesModel model, CancellationToken token)
    {
        if (model == null || model.skillTemplates == null || !model.skillTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid skill template data" });
        }

        try
        {
            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };


            var newDetached = model.skillTemplates.Select(t => new
            {
                SkillId = t.SkillId,
                DesignationId = t.DesignationId,
                Weightage = t.Weightage,
                AdminExpectation = t.AdminExpectation,
                AdminDocument = t.DocumentFilePath
            }).ToList();

            // Retrieve company and user information
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { error = true, message = "Company or user information is missing" });
            }

            var designationId = model.skillTemplates.FirstOrDefault()?.DesignationId;
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { error = true, message = "Designation ID is required" });
            }

            // File upload validation (before processing templates)
            string folder = "Media/SkillTemplate";
            const long maxSize = 10 * 1024 * 1024; // 10MB

            foreach (var skillTemplateDto in model.skillTemplates)
            {
                if (skillTemplateDto.File != null && skillTemplateDto.File.Length > 0)
                {
                    if (skillTemplateDto.File.Length > maxSize)
                    {
                        return BadRequest(new { error = true, message = $"File for skill '{skillTemplateDto.SkillId}' exceeds 10MB" });
                    }

                    // Upload file
                    skillTemplateDto.DocumentFilePath = _fileService.FileUploadProcessing(skillTemplateDto.File, folder);
                }
            }

            // Validate total weightage
            decimal totalWeightage = model.skillTemplates.Sum(t => t.Weightage ?? 0);

            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
                });
            }

            // Check if templates already exist for create mode
            if (model.mode?.ToLower() == "create")
            {
                bool templatesExist = await _unitOfWork.skillTemplateRepository.AnyAsync(
                    t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);

                if (templatesExist)
                {
                    return BadRequest(new { error = true, message = "A skill template already exists for this designation. Please edit the existing template." });
                }
            }

            // Get existing templates for this designation
            var existingTemplates = await _unitOfWork.skillTemplateRepository.GetByConditionAsync(
                t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);

            var submittedIds = model.skillTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

            // Process new and updated templates
            foreach (var skillTemplateDto in model.skillTemplates)
            {
                // Validate required fields
                if (string.IsNullOrEmpty(skillTemplateDto.SkillId))
                {
                    return BadRequest(new { error = true, message = "Skill ID is required." });
                }

                if (string.IsNullOrEmpty(skillTemplateDto.DesignationId))
                {
                    return BadRequest(new { error = true, message = "Designation ID is required." });
                }

                if (!skillTemplateDto.Weightage.HasValue || skillTemplateDto.Weightage < 0)
                {
                    return BadRequest(new { error = true, message = "Weightage must be greater than 0." });
                }

                bool isNew = string.IsNullOrEmpty(skillTemplateDto.Id);

                // Map SkillTemplateDto to SkillTemplate entity
                var skillTemplate = new SkillTemplate
                {
                    Id = isNew ? Guid.NewGuid().ToString() : skillTemplateDto.Id,
                    SkillId = skillTemplateDto.SkillId,
                    DesignationID = designationId,
                    Applicable = skillTemplateDto.Applicable,
                    Weightage = skillTemplateDto.Weightage ?? 0,
                    AppraisalCycleId = skillTemplateDto.AppraisalCycleId,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DocumentFilePath = skillTemplateDto.DocumentFilePath,
                    AdminComments = skillTemplateDto.AdminComments,
                    AdminExpectation = skillTemplateDto.AdminExpectation,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    IsActive = true,
                    ActivationDate = DateTime.UtcNow,
                    DeactivationDate = null
                };

                if (isNew)
                {
                    // Check for duplicate SkillId within the same DesignationId
                    bool skillExists = await _unitOfWork.skillTemplateRepository.AnyAsync(
                        t => t.DesignationID == designationId &&
                             t.SkillId == skillTemplate.SkillId &&
                             t.CompanyId == companyId && !t.IsDelete, token);

                    if (skillExists)
                    {
                        return BadRequest(new { error = true, message = $"Duplicate skill '{skillTemplate.SkillId}' found for designation" });
                    }

                    await _unitOfWork.skillTemplateRepository.AddAsync(skillTemplate);
                }
                else
                {
                    // Fetch existing template
                    var existingTemplate = await _unitOfWork.skillTemplateRepository.GetByIdAsync(skillTemplateDto.Id, token);
                    if (existingTemplate == null)
                    {
                        return BadRequest(new { error = true, message = $"Skill template with ID '{skillTemplateDto.Id}' not found." });
                    }

                    // Check for duplicate SkillId if changed
                    if (existingTemplate.SkillId != skillTemplate.SkillId)
                    {
                        bool skillExists = await _unitOfWork.skillTemplateRepository.AnyAsync(
                            t => t.DesignationID == designationId &&
                                 t.SkillId == skillTemplate.SkillId &&
                                 t.CompanyId == companyId &&
                                 t.Id != skillTemplateDto.Id && !t.IsDelete, token);

                        if (skillExists)
                        {
                            return BadRequest(new { error = true, message = $"Duplicate skill '{skillTemplate.SkillId}' found for designation" });
                        }
                    }

                    // Update fields
                    existingTemplate.SkillId = skillTemplate.SkillId;
                    existingTemplate.DesignationID = designationId;
                    existingTemplate.Applicable = skillTemplate.Applicable;
                    existingTemplate.Weightage = skillTemplate.Weightage;
                    existingTemplate.DocumentFilePath = skillTemplate.DocumentFilePath ?? existingTemplate.DocumentFilePath;
                    existingTemplate.AdminComments = skillTemplate.AdminComments;
                    existingTemplate.AdminExpectation = skillTemplate.AdminExpectation;
                    existingTemplate.AppraisalCycleId = skillTemplate.AppraisalCycleId;
                    existingTemplate.CompanyId = companyId;
                    existingTemplate.CreatedByUserId = userId;
                    existingTemplate.UpdateByUserId = userId;
                    existingTemplate.DateUpdated = DateTime.UtcNow;
                    existingTemplate.IsActive = true;
                    existingTemplate.ActivationDate = DateTime.UtcNow;
                    existingTemplate.DeactivationDate = null;

                    await _unitOfWork.skillTemplateRepository.EditAsync(existingTemplate);
                }
            }

            // Delete templates that are no longer in the request (soft delete)
            if (existingTemplates != null && existingTemplates.Any())
            {
                var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();

                foreach (var templateToDelete in templatesToDelete)
                {
                    await _unitOfWork.skillTemplateRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
                }
            }

            // Save changes to the database
            await _unitOfWork.skillTemplateRepository.SaveAsync();

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "SkillTemplate",
                action: "Create",
                oldValues: null,
                newValues: newDetached,
                changedColumns: $"DesignationId: {designationId ?? "N/A"} | Templates Count: {model.skillTemplates.Count}"
            );

            return Ok(new { error = false, message = "Skill templates saved successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred while saving skill templates: {ex.Message}" });
        }
    }


    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteSkillTemplatesByDesignationId(string designationId, CancellationToken token)
    //{
    //    try
    //    {
    //        // Ensure the designation ID is valid and provided
    //        if (string.IsNullOrEmpty(designationId))
    //        {
    //            return BadRequest(new { success = false, msg = "Designation ID is required" });
    //        }

    //        // Get all resource templates for the given designationId
    //        var skillTemplates = await _unitOfWork.skillTemplateRepository.GetSkillTemplatesByDesignationIdAsync(designationId, token);

    //        // If no resource templates are found, return an error message
    //        if (skillTemplates == null || !skillTemplates.Any())
    //        {
    //            return NotFound(new { success = false, msg = "No resource templates found for the specified designation" });
    //        }

    //        // Remove all resource templates for the given designationId
    //        await _unitOfWork.skillTemplateRepository.RemoveRangeAsync(skillTemplates);
    //        await _unitOfWork.SaveAsync(token);

    //        return Ok(new { success = true, msg = "All resource templates under the designation have been deleted successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log the exception (for debugging purposes) and return a generic error message
    //        // You can log the exception to your log system here
    //        return StatusCode(500, new { success = false, msg = "An error occurred while deleting the resource templates", error = ex.Message });
    //    }
    //}

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteSkillTemplatesByDesignationId(string designationId, CancellationToken token)
    {
        try
        {
            // Ensure the designation ID is valid and provided
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { success = false, msg = "Designation ID is required" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // Get all skill templates for the given designationId (for old values)
            var skillTemplates = await _unitOfWork.skillTemplateRepository.GetSkillTemplatesByDesignationIdAsync(designationId, token);

            object? oldDetached = null;
            if (skillTemplates != null && skillTemplates.Any())
            {
                // old values capture (deep copy of all templates)
                oldDetached = skillTemplates.Select(t => System.Text.Json.JsonSerializer.Deserialize<object>(
                    System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
                )).ToList();
            }
            else
            {
                return NotFound(new { success = false, msg = "No skill templates found for the specified designation" });
            }

            // Remove all skill templates for the given designationId
            await _unitOfWork.skillTemplateRepository.RemoveRangeAsync(skillTemplates);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "SkillTemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"DesignationId: {designationId} | Templates Count: {skillTemplates.Count()}"
            );

            return Ok(new { success = true, msg = "All skill templates under the designation have been deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, msg = "An error occurred while deleting the skill templates", error = ex.Message });
        }
    }


    //[HttpDelete]
    //public async Task<IActionResult> DeleteSkillTemplate(string id, CancellationToken token)
    //{
    //    try
    //    {
    //        if (string.IsNullOrEmpty(id))
    //        {
    //            return BadRequest(new { success = false, message = "Invalid Skill template ID." });
    //        }

    //        var companyId = User.GetCompanyId();
    //        if (string.IsNullOrEmpty(companyId))
    //        {
    //            return Unauthorized(new { success = false, message = "No Company ID found for the current user." });
    //        }

    //        var skillTemplate = await _unitOfWork.skillTemplateRepository.GetByIdAsync(id, token);
    //        if (skillTemplate == null || skillTemplate.CompanyId != companyId)
    //        {
    //            return NotFound(new { success = false, message = "Skill template not found or you do not have permission to delete it." });
    //        }

    //        // Optionally delete associated file from storage
    //        if (!string.IsNullOrEmpty(skillTemplate.DocumentFilePath))
    //        {
    //            _fileService.DeleteFile(skillTemplate.DocumentFilePath);
    //        }

    //        await _unitOfWork.skillTemplateRepository.RemoveAsync(id);
    //        await _unitOfWork.SaveAsync(token);

    //        return Ok(new { success = true, message = "Skill template deleted successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { success = false, message = $"Error deleting Skill template: {ex.Message}" });
    //    }
    //}

    [HttpDelete]
    public async Task<IActionResult> DeleteSkillTemplate(string id, CancellationToken token)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { success = false, message = "Invalid Skill template ID." });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Unauthorized(new { success = false, message = "No Company ID found for the current user." });
            }

            var skillTemplate = await _unitOfWork.skillTemplateRepository.GetByIdAsync(id, token);
            if (skillTemplate == null || skillTemplate.CompanyId != companyId)
            {
                return NotFound(new { success = false, message = "Skill template not found or you do not have permission to delete it." });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<SkillTemplate>(
                System.Text.Json.JsonSerializer.Serialize(skillTemplate, jsonOptions), jsonOptions
            );

            // Optionally delete associated file from storage
            if (!string.IsNullOrEmpty(skillTemplate.DocumentFilePath))
            {
                _fileService.DeleteFile(skillTemplate.DocumentFilePath);
            }

            await _unitOfWork.skillTemplateRepository.RemoveAsync(id);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "SkillTemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"TemplateId: {id} | SkillId: {skillTemplate.SkillId ?? "N/A"} | DesignationID: {skillTemplate.DesignationID ?? "N/A"}"
            );

            return Ok(new { success = true, message = "Skill template deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Error deleting Skill template: {ex.Message}" });
        }
    }

    #endregion

    #region<Goal Emp>


    #endregion

    #region<Project>




    [HttpPost]
    public async Task<IActionResult> SaveProjectPerformance([FromBody] ProjectAppraisal projectAppraisal, CancellationToken cancellationToken = default)
    {
        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();
        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { success = false, message = "Company ID or User ID is missing in user claims." });
        }

        if (projectAppraisal == null)
        {
            return BadRequest(new { success = false, message = "Project appraisal must be provided." });
        }

        try
        {
            if (string.IsNullOrEmpty(projectAppraisal.ProjectName))
            {
                return BadRequest(new { success = false, message = "Project must have a non-empty project name." });
            }

            if (string.IsNullOrEmpty(projectAppraisal.AppraisalCycleId))
            {
                return BadRequest(new { success = false, message = "Appraisal Cycle ID is required." });
            }

            var appraisalCycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == projectAppraisal.AppraisalCycleId && !x.IsDelete, cancellationToken);
            if (!appraisalCycleExists)
            {
                return BadRequest(new { success = false, message = $"Invalid Appraisal Cycle ID: {projectAppraisal.AppraisalCycleId}." });
            }

            // Validate contributors
            if (projectAppraisal.Contributors == null || !projectAppraisal.Contributors.Any())
            {
                return BadRequest(new { success = false, message = "At least one contributor is required." });
            }

            if (projectAppraisal.Contributors.Any(c => string.IsNullOrEmpty(c.ContributorId)))
            {
                return BadRequest(new { success = false, message = "All contributors must have a valid ContributorId." });
            }

            // Validate contributor existence
            foreach (var contributor in projectAppraisal.Contributors)
            {
                var contributorExists = await _unitOfWork.employeeRepository.AnyAsync(
                    x => x.Id == contributor.ContributorId && !x.IsDelete, cancellationToken);
                if (!contributorExists)
                {
                    return BadRequest(new { success = false, message = $"Invalid Contributor ID: {contributor.ContributorId}." });
                }
            }

            if (projectAppraisal.StartDate.HasValue && projectAppraisal.EndDate.HasValue && projectAppraisal.EndDate < projectAppraisal.StartDate)
            {
                return BadRequest(new { success = false, message = "End date cannot be before start date." });
            }

            // Check for duplicate project name
            var projectExists = await _unitOfWork.projectappraisalRepository.AnyAsync(
                x => x.ProjectName == projectAppraisal.ProjectName && x.AppraisalCycleId == projectAppraisal.AppraisalCycleId && !x.IsDelete && x.Id != projectAppraisal.Id, cancellationToken);
            if (projectExists)
            {
                return BadRequest(new { success = false, message = $"A project with the name '{projectAppraisal.ProjectName}' already exists in this appraisal cycle." });
            }

            await _unitOfWork.projectappraisalRepository.AddOrUpdateAsync(projectAppraisal, companyId, userId, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);

            return Ok(new { success = true, message = "Project appraisal saved successfully." });
        }
        catch (OperationCanceledException)
        {
            return StatusCode(499, new { success = false, message = "Request was canceled." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
        }
    }

    [AllowAnonymous]
    public async Task<JsonResult> GetProjectList(
        CancellationToken token,
        string cycleId = "",
        int page = 1,
        decimal size = 5,
        string searchquery = "")
    {
        try
        {
            // Get CompanyId (hardcoded for now, replace with User.GetCompanyId() later)
            var companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new
                {
                    success = false,
                    message = "No Company ID found for the current user."
                });
            }

            // Fetch paginated project list
            var projectList = await _unitOfWork.projectappraisalRepository
                .GetProjectListAsync(companyId, cycleId, searchquery, token, page, (int)size);

            if (projectList == null || !projectList.Any())
            {
                return Json(new
                {
                    success = false,
                    message = string.IsNullOrEmpty(cycleId)
                        ? "No projects found for the company."
                        : "No project data found for the specified cycle."
                });
            }

            // Get total records for pagination
            var totalRecordCount = await _unitOfWork.projectappraisalRepository
                .GetTotalRecordCountAsync(companyId, cycleId, searchquery, token);

            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = projectList,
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
    [AllowAnonymous]
    public async Task<IActionResult> GetProjectDetails(string projectId, CancellationToken token)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return Ok(new { success = false, message = "Project ID is required." });
            }

            var project = await _unitOfWork.projectappraisalRepository
                .GetProjectWithDetailsAsync(projectId, token);

            if (project == null)
            {
                return Ok(new { success = false, message = "Project not found" });
            }

            var viewModel = new ProjectDetailsViewModel
            {
                Id = project.Id,
                ProjectName = project.ProjectName,
                StartDate = project.StartDate?
                .ToLocalTime()
                .ToString("dd MMM yyyy"),

                EndDate = project.EndDate?
                .ToLocalTime()
                .ToString("dd MMM yyyy"),

                Description = project.Description,
                AppraisalCycleId = project.AppraisalCycleId,
                AppraisalCycle = project.AppraisalCycle == null ? null : new AppraisalCycleViewModel
                {
                    Id = project.AppraisalCycle.Id,
                    CycleName = project.AppraisalCycle.CycleName,
                    StartPeriod = project.AppraisalCycle.StartPeriod?.ToString("dd MMM yyyy"),
                    EndPeriod = project.AppraisalCycle.EndPeriod?.ToString("dd MMM yyyy")
                },
                Contributors = project.Contributors.Select(c => new ProjectContributorViewModel
                {
                    ContributorId = c.ContributorId,
                    EmployeeCode = c.Contributor?.EmployeeCode ?? "N/A",
                    FirstName = c.Contributor?.FirstName ?? "",
                    LastName = c.Contributor?.LastName ?? ""
                }).ToList()
            };

            return Ok(new { success = true, data = viewModel });
        }
        catch (Exception ex)
        {
            return Ok(new { success = false, message = $"Error retrieving project details: {ex.Message}" });
        }
    }


    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteProject(string projectId, CancellationToken token)
    {
        try
        {
            await _unitOfWork.projectappraisalRepository.SoftDeleteAsync(projectId);
            await _unitOfWork.SaveAsync(token);
            return Ok(new { success = "1", msg = "Project deleted successfully" });
        }
        catch (Exception ex)
        {
            return Ok(new { success = "0", msg = $"Error deleting project: {ex.Message}" });
        }
    }

    #endregion

    // Doc Prefix function //
    public string GetDocprefixCode(string doctypeId)
    {
        var companyId = User.GetCompanyId();
        ViewBag.CompanyId = companyId;

        var docPrefix = _unitOfWork.documentPrefixRepository.GetAll().Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId).FirstOrDefault();

        if (docPrefix.MonthSuffix == false && docPrefix.YearSuffix == false && docPrefix.DateSuffix == false)
        {
            var docNo = docPrefix.LastDocNo + 1;
            var code = docPrefix.DocPrefix + "_" + docNo.ToString();

            docPrefix.LastDocNo += 1;
            docPrefix.LastGeneratedCode = code;
            _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
            return code;
        }
        else if (docPrefix.YearSuffix == true)
        {
            string yearFormat = docPrefix.Format.Contains("yyyy") ? "yyyy" : "yy";

            DateTime currentDate = DateTime.Now;

            int currentYear = int.Parse(currentDate.ToString(yearFormat));

            if (docPrefix.LastGeneratedCode == null)
            {
                var docNo = docPrefix.LastDocNo + 1;
                var code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();

                docPrefix.LastDocNo += 1;
                docPrefix.LastGeneratedCode = code;
                _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                return code;
            }
            else
            {
                int firstUnderscoreIndex = docPrefix.LastGeneratedCode.IndexOf('_');

                int secondUnderscoreIndex = docPrefix.LastGeneratedCode.IndexOf('_', firstUnderscoreIndex + 1);

                int yearSubstring = int.Parse(docPrefix.LastGeneratedCode.Substring(firstUnderscoreIndex + 1, secondUnderscoreIndex - firstUnderscoreIndex - 1));

                if (yearFormat == "yy" && yearSubstring > 100)
                {
                    yearSubstring = yearSubstring % 100;
                }

                if (yearSubstring < currentYear)
                {
                    var docNo = docPrefix.FirstDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();

                    docPrefix.LastDocNo = docPrefix.FirstDocNo;
                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
                else
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
            }
        }
        else if (docPrefix.MonthSuffix == true)
        {
            DateTime currentDate = DateTime.Now;

            string[] formatparts = docPrefix.Format.Split('/');

            int currentYear = int.Parse(currentDate.ToString(formatparts[1]));
            int currentMonth = int.Parse(currentDate.ToString(formatparts[0]));

            if (docPrefix.LastGeneratedCode == null)
            {
                var docNo = docPrefix.LastDocNo + 1;
                var code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();

                docPrefix.LastDocNo += 1;
                docPrefix.LastGeneratedCode = code;
                _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                return code;
            }
            else
            {
                string[] parts = docPrefix.LastGeneratedCode.Split('_');
                string[] parts2 = parts[1].Split('/');

                int month = int.Parse(parts2[0]);
                int year = int.Parse(parts2[1]);

                if (month < currentMonth && year <= currentYear)
                {
                    var docNo = docPrefix.FirstDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();

                    docPrefix.LastDocNo = docPrefix.FirstDocNo;
                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
                else
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
            }
        }
        else if (docPrefix.DateSuffix == true)
        {
            DateTimeOffset currentDate = DateTimeOffset.Now;

            var dateFormat = docPrefix.Format;
            string formattedDate = $"{currentDate.ToString(dateFormat)}";

            if (docPrefix.LastGeneratedCode == null)
            {
                var docNo = docPrefix.LastDocNo + 1;
                var code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();

                docPrefix.LastDocNo += 1;
                docPrefix.LastGeneratedCode = code;
                _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                return code;
            }
            else
            {
                string inputString = docPrefix.LastGeneratedCode;
                string[] parts = inputString.Split('_');

                string dateString = parts[1];

                DateTime date = DateTime.Parse(dateString);

                if (date.Date < currentDate.Date)
                {
                    var docNo = docPrefix.FirstDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();

                    docPrefix.LastDocNo = docPrefix.FirstDocNo;
                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
                else
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
            }
        }

        return "";
    }

    #region  Competency
    //[HttpPost]
    //public async Task<IActionResult> SaveCompetencyTemplates([FromForm] SaveCompetencyTemplatesModel model, CancellationToken token)
    //{
    //    if (model == null || model.competencyTemplates == null || !model.competencyTemplates.Any())
    //    {
    //        return BadRequest(new { error = true, message = "Invalid competency template data" });
    //    }

    //    try
    //    {
    //        // Retrieve company and user information
    //        string companyId = User.GetCompanyId();
    //        string userId = User.GetUserId();

    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //        {
    //            return BadRequest(new { error = true, message = "Company or user information is missing" });
    //        }

    //        // Get designationId from the first template
    //        var designationId = model.competencyTemplates.FirstOrDefault()?.DesignationId;
    //        if (string.IsNullOrEmpty(designationId))
    //        {
    //            return BadRequest(new { error = true, message = "Designation ID is required" });
    //        }

    //        // File upload validation (before processing templates)
    //        string folder = "Media/CompetencyTemplates";
    //        var allowedTypes = new[] { "application/pdf", "image/jpeg", "image/png", "image/gif" };
    //        const long maxSize = 10 * 1024 * 1024; // 10 MB

    //        foreach (var competencyTemplateDto in model.competencyTemplates)
    //        {
    //            if (competencyTemplateDto.DocumentFile != null && competencyTemplateDto.DocumentFile.Length > 0)
    //            {
    //                if (!allowedTypes.Contains(competencyTemplateDto.DocumentFile.ContentType))
    //                {
    //                    return BadRequest(new { error = true, message = $"Invalid file type for competency '{competencyTemplateDto.CompetencyName}'. Allowed types: PDF, JPG, PNG, GIF" });
    //                }

    //                if (competencyTemplateDto.DocumentFile.Length > maxSize)
    //                {
    //                    return BadRequest(new { error = true, message = $"File for competency '{competencyTemplateDto.CompetencyName}' exceeds 10MB" });
    //                }

    //                // Upload file
    //                competencyTemplateDto.AdminDocuments = _fileService.FileUploadProcessing(competencyTemplateDto.DocumentFile, folder);
    //            }
    //        }

    //        // Validate total weightage
    //        decimal totalWeightage = model.competencyTemplates.Sum(t => t.Weightage ?? 0);
    //        if (Math.Abs(totalWeightage - 100) > 0.01m)
    //        {
    //            return BadRequest(new { error = true, message = $"Total weightage must equal 100%. Current total: {totalWeightage}%" });
    //        }

    //        // Check if templates already exist for create mode
    //        if (model.mode?.ToLower() == "create")
    //        {
    //            bool templatesExist = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
    //                t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);

    //            if (templatesExist)
    //            {
    //                return BadRequest(new { error = true, message = "A competency template already exists for this designation. Please edit the existing template." });
    //            }
    //        }

    //        // Get existing templates for this designation
    //        var existingTemplates = await _unitOfWork.competencyTemplatesRepository
    //            .GetByConditionAsync(t => t.DesignationID == designationId &&
    //                                     t.CompanyId == companyId &&
    //                                     !t.IsDelete, token);

    //        var submittedIds = model.competencyTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

    //        // Process new and updated templates
    //        foreach (var competencyTemplateDto in model.competencyTemplates)
    //        {
    //            // Validate required fields
    //            if (string.IsNullOrEmpty(competencyTemplateDto.CompetencyName))
    //            {
    //                return BadRequest(new { error = true, message = "Competency Name is required." });
    //            }

    //            if (string.IsNullOrEmpty(competencyTemplateDto.ExpectedLevel))
    //            {
    //                return BadRequest(new { error = true, message = "Expected Level is required." });
    //            }

    //            if (!competencyTemplateDto.Weightage.HasValue || competencyTemplateDto.Weightage <= 0)
    //            {
    //                return BadRequest(new { error = true, message = "Weightage must be greater than 0." });
    //            }

    //            bool isNew = string.IsNullOrEmpty(competencyTemplateDto.Id);

    //            // Map CompetencyTemplateDto to CompetencyTemplate entity
    //            var competencyTemplate = new CompetencyTemplate
    //            {
    //                Id = isNew ? Guid.NewGuid().ToString() : competencyTemplateDto.Id,
    //                DesignationID = designationId,
    //                CompetencyName = competencyTemplateDto.CompetencyName,
    //                Description = competencyTemplateDto.Description,
    //                Weightage = competencyTemplateDto.Weightage ?? 0,
    //                ExpectedLevel = competencyTemplateDto.ExpectedLevel,
    //                AppraisalCycleID = competencyTemplateDto.AppraisalCycleId,
    //                AdminDocument = competencyTemplateDto.AdminDocuments,
    //                AdminRemarks = competencyTemplateDto.AdminRemarks,
    //                CompanyId = companyId,
    //                CreatedByUserId = userId,
    //                DateAdded = DateTime.UtcNow,
    //                DateUpdated = DateTime.UtcNow,
    //                IsActive = true, // Default, as in KRATemplate
    //                ActivationDate = DateTime.UtcNow, // Default, as in KRATemplate
    //                DeactivationDate = null, // Default, as in KRATemplate
    //                StatusReason = null // Default, as in KRATemplate
    //            };

    //            if (isNew)
    //            {
    //                // Check for duplicate CompetencyName
    //                bool competencyExists = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
    //                    t => t.DesignationID == designationId &&
    //                         t.CompetencyName == competencyTemplate.CompetencyName &&
    //                         t.CompanyId == companyId &&
    //                         !t.IsDelete, token);

    //                if (competencyExists)
    //                {
    //                    return BadRequest(new { error = true, message = $"Duplicate competency '{competencyTemplate.CompetencyName}' found for designation" });
    //                }

    //                await _unitOfWork.competencyTemplatesRepository.AddAsync(competencyTemplate);
    //            }
    //            else
    //            {
    //                // Update existing - Fetch the existing record
    //                var existingTemplate = await _unitOfWork.competencyTemplatesRepository.GetByIdAsync(competencyTemplateDto.Id, token);
    //                if (existingTemplate != null)
    //                {
    //                    // Check for duplicate CompetencyName if changed
    //                    if (existingTemplate.CompetencyName != competencyTemplate.CompetencyName)
    //                    {
    //                        bool competencyExists = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
    //                            t => t.DesignationID == designationId &&
    //                                 t.CompetencyName == competencyTemplate.CompetencyName &&
    //                                 t.CompanyId == companyId &&
    //                                 t.Id != competencyTemplateDto.Id &&
    //                                 !t.IsDelete, token);

    //                        if (competencyExists)
    //                        {
    //                            return BadRequest(new { error = true, message = $"Duplicate competency '{competencyTemplate.CompetencyName}' found for designation" });
    //                        }
    //                    }

    //                    // Update fields
    //                    existingTemplate.CompetencyName = competencyTemplate.CompetencyName;
    //                    existingTemplate.Description = competencyTemplate.Description;
    //                    existingTemplate.Weightage = competencyTemplate.Weightage;
    //                    existingTemplate.ExpectedLevel = competencyTemplate.ExpectedLevel;
    //                    existingTemplate.AppraisalCycleID = competencyTemplate.AppraisalCycleID;
    //                    existingTemplate.AdminDocument = competencyTemplate.AdminDocument;
    //                    existingTemplate.AdminRemarks = competencyTemplate.AdminRemarks;
    //                    existingTemplate.CompanyId = companyId;
    //                    existingTemplate.CreatedByUserId = userId;
    //                    existingTemplate.UpdateByUserId = userId;
    //                    existingTemplate.DateUpdated = DateTime.UtcNow;
    //                    existingTemplate.IsActive = true;
    //                    existingTemplate.ActivationDate = DateTime.UtcNow;

    //                    await _unitOfWork.competencyTemplatesRepository.EditAsync(existingTemplate);
    //                }
    //                else
    //                {
    //                    return BadRequest(new { error = true, message = $"Competency template with ID '{competencyTemplateDto.Id}' not found." });
    //                }
    //            }
    //        }

    //        // Delete templates that are no longer in the request (soft delete)
    //        if (existingTemplates != null && existingTemplates.Any())
    //        {
    //            var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();

    //            foreach (var templateToDelete in templatesToDelete)
    //            {
    //                // Use SoftDeleteAsync method from your repository
    //                await _unitOfWork.competencyTemplatesRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
    //            }
    //        }

    //        // Save changes to the database
    //        await _unitOfWork.competencyTemplatesRepository.SaveAsync();

    //        return Ok(new { error = false, message = "Competency templates saved successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> SaveCompetencyTemplates([FromForm] SaveCompetencyTemplatesModel model, CancellationToken token = default)
    {
        if (model == null || model.competencyTemplates == null || !model.competencyTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid competency template data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Audit logging setup
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            bool isUpdate = model.competencyTemplates.Any(t => !string.IsNullOrEmpty(t.Id));

            if (isUpdate)
            {
                var existingTemplatesForAudit = new List<CompetencyTemplate>();

                foreach (var competencyTemplateDto in model.competencyTemplates)
                {
                    if (!string.IsNullOrEmpty(competencyTemplateDto.Id))
                    {
                        var existing = await _unitOfWork.competencyTemplatesRepository.GetByIdAsync(competencyTemplateDto.Id, token);
                        if (existing != null)
                        {
                            existingTemplatesForAudit.Add(existing);
                        }
                    }
                }

                oldDetached = existingTemplatesForAudit.Select(t => System.Text.Json.JsonSerializer.Deserialize<CompetencyTemplate>(
                    System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
                )).ToList();
            }

            var designationId = model.competencyTemplates.FirstOrDefault()?.DesignationId;
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { error = true, message = "Designation ID is required" });
            }

            // File upload validation
            string folder = "Media/CompetencyTemplates";
            const long maxSize = 10 * 1024 * 1024;
            foreach (var competencyTemplateDto in model.competencyTemplates)
            {
                if (competencyTemplateDto.DocumentFile != null && competencyTemplateDto.DocumentFile.Length > 0)
                {
                    if (competencyTemplateDto.DocumentFile.Length > maxSize)
                    {
                        return BadRequest(new { error = true, message = $"File for competency '{competencyTemplateDto.CompetencyName}' exceeds 10MB" });
                    }
                    competencyTemplateDto.AdminDocuments = _fileService.FileUploadProcessing(competencyTemplateDto.DocumentFile, folder);
                }
            }

            // Validate total weightage
            decimal totalWeightage = model.competencyTemplates.Sum(t => t.Weightage ?? 0);
            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
                });
            }

            // Check if templates already exist for create mode
            if (model.mode?.ToLower() == "create")
            {
                bool templatesExist = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
                    t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);
                if (templatesExist)
                {
                    return BadRequest(new { error = true, message = "A competency template already exists for this designation. Please edit the existing template." });
                }
            }

            // Get existing templates for this designation
            var existingTemplates = await _unitOfWork.competencyTemplatesRepository
                .GetByConditionAsync(t => t.DesignationID == designationId &&
                                         t.CompanyId == companyId &&
                                         !t.IsDelete, token);

            var submittedIds = model.competencyTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

            foreach (var competencyTemplateDto in model.competencyTemplates)
            {
                if (string.IsNullOrEmpty(competencyTemplateDto.CompetencyName))
                {
                    return BadRequest(new { error = true, message = "Competency Name is required." });
                }

                if (!competencyTemplateDto.Weightage.HasValue || competencyTemplateDto.Weightage < 0)
                {
                    return BadRequest(new { error = true, message = "Weightage must be greater than 0." });
                }

                bool isNew = string.IsNullOrEmpty(competencyTemplateDto.Id);

                var competencyTemplate = new CompetencyTemplate
                {
                    Id = isNew ? Guid.NewGuid().ToString() : competencyTemplateDto.Id,
                    DesignationID = designationId,
                    CompetencyName = competencyTemplateDto.CompetencyName,
                    Description = competencyTemplateDto.Description,
                    Weightage = competencyTemplateDto.Weightage ?? 0,
                    ExpectedLevel = competencyTemplateDto.ExpectedLevel,
                    AppraisalCycleID = competencyTemplateDto.AppraisalCycleId,
                    AdminDocument = competencyTemplateDto.AdminDocuments,
                    AdminRemarks = competencyTemplateDto.AdminRemarks,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    IsActive = true,
                    ActivationDate = DateTime.UtcNow,
                    DeactivationDate = null,
                    StatusReason = null
                };

                if (isNew)
                {
                    bool competencyExists = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
                        t => t.DesignationID == designationId &&
                             t.CompetencyName == competencyTemplate.CompetencyName &&
                             t.CompanyId == companyId &&
                             !t.IsDelete, token);
                    if (competencyExists)
                    {
                        return BadRequest(new { error = true, message = $"Duplicate competency '{competencyTemplate.CompetencyName}' found for designation" });
                    }
                    await _unitOfWork.competencyTemplatesRepository.AddAsync(competencyTemplate);
                }
                else
                {
                    var existingTemplate = await _unitOfWork.competencyTemplatesRepository.GetByIdAsync(competencyTemplateDto.Id, token);
                    if (existingTemplate != null)
                    {
                        if (existingTemplate.CompetencyName != competencyTemplate.CompetencyName)
                        {
                            bool competencyExists = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
                                t => t.DesignationID == designationId &&
                                     t.CompetencyName == competencyTemplate.CompetencyName &&
                                     t.CompanyId == companyId &&
                                     t.Id != competencyTemplateDto.Id &&
                                     !t.IsDelete, token);
                            if (competencyExists)
                            {
                                return BadRequest(new { error = true, message = $"Duplicate competency '{competencyTemplate.CompetencyName}' found for designation" });
                            }
                        }

                        existingTemplate.CompetencyName = competencyTemplate.CompetencyName;
                        existingTemplate.Description = competencyTemplate.Description;
                        existingTemplate.Weightage = competencyTemplate.Weightage;
                        existingTemplate.ExpectedLevel = competencyTemplate.ExpectedLevel;
                        existingTemplate.AppraisalCycleID = competencyTemplate.AppraisalCycleID;
                        existingTemplate.AdminDocument = competencyTemplate.AdminDocument;
                        existingTemplate.AdminRemarks = competencyTemplate.AdminRemarks;
                        existingTemplate.CompanyId = companyId;
                        existingTemplate.CreatedByUserId = userId;
                        existingTemplate.UpdateByUserId = userId;
                        existingTemplate.DateUpdated = DateTime.UtcNow;
                        existingTemplate.IsActive = true;
                        existingTemplate.ActivationDate = DateTime.UtcNow;
                        await _unitOfWork.competencyTemplatesRepository.EditAsync(existingTemplate);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"Competency template with ID '{competencyTemplateDto.Id}' not found." });
                    }
                }
            }

            // Delete templates that are no longer in the request (soft delete)
            if (existingTemplates != null && existingTemplates.Any())
            {
                var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();
                foreach (var templateToDelete in templatesToDelete)
                {
                    await _unitOfWork.competencyTemplatesRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
                }
            }

            // Save changes to the database — শুধুমাত্র একবার
            await _unitOfWork.SaveAsync(token);

            // নতুন values capture
            var newDetached = model.competencyTemplates.Select(t => new
            {
                Id = t.Id,
                CompetencyName = t.CompetencyName,
                Description = t.Description,
                Weightage = t.Weightage,
                ExpectedLevel = t.ExpectedLevel,
                AppraisalCycleId = t.AppraisalCycleId
            }).ToList();

            // Audit log insert
            await InsertIntoAuditLog(
                tableName: "CompetencyTemplate",
                action: isUpdate ? "Update" : "Create",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"DesignationId: {designationId ?? "N/A"} | Templates Count: {model.competencyTemplates.Count}"
            );

            return Ok(new { error = false, message = "Competency templates saved successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }
    //[HttpPost]
    //public async Task<IActionResult> SaveCompetencyTemplates([FromForm] SaveCompetencyTemplatesModel model, CancellationToken token)
    //{
    //    if (model == null || model.competencyTemplates == null || !model.competencyTemplates.Any())
    //    {
    //        return BadRequest(new { error = true, message = "Invalid competency template data" });
    //    }
    //    try
    //    {
    //        // Retrieve company and user information
    //        string companyId = User.GetCompanyId();
    //        string userId = User.GetUserId();
    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //        {
    //            return BadRequest(new { error = true, message = "Company or user information is missing" });
    //        }
    //        // Get designationId from the first template
    //        var designationId = model.competencyTemplates.FirstOrDefault()?.DesignationId;
    //        if (string.IsNullOrEmpty(designationId))
    //        {
    //            return BadRequest(new { error = true, message = "Designation ID is required" });
    //        }

    //        // File upload validation (before processing templates) - SAME AS KRA
    //        string folder = "Media/CompetencyTemplates";
    //        const long maxSize = 10 * 1024 * 1024; // 10 MB

    //        foreach (var competencyTemplateDto in model.competencyTemplates)
    //        {
    //            if (competencyTemplateDto.DocumentFile != null && competencyTemplateDto.DocumentFile.Length > 0)
    //            {
    //                if (competencyTemplateDto.DocumentFile.Length > maxSize)
    //                {
    //                    return BadRequest(new { error = true, message = $"File for competency '{competencyTemplateDto.CompetencyName}' exceeds 10MB" });
    //                }
    //                // Upload file (same as KRA)
    //                competencyTemplateDto.AdminDocuments = _fileService.FileUploadProcessing(competencyTemplateDto.DocumentFile, folder);
    //            }
    //        }

    //        // Validate total weightage - SAME AS KRA
    //        decimal totalWeightage = model.competencyTemplates.Sum(t => t.Weightage ?? 0);
    //        if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
    //        {
    //            return BadRequest(new
    //            {
    //                error = true,
    //                message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
    //            });
    //        }

    //        // Check if templates already exist for create mode
    //        if (model.mode?.ToLower() == "create")
    //        {
    //            bool templatesExist = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
    //                t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);
    //            if (templatesExist)
    //            {
    //                return BadRequest(new { error = true, message = "A competency template already exists for this designation. Please edit the existing template." });
    //            }
    //        }

    //        // Get existing templates for this designation
    //        var existingTemplates = await _unitOfWork.competencyTemplatesRepository
    //            .GetByConditionAsync(t => t.DesignationID == designationId &&
    //                                     t.CompanyId == companyId &&
    //                                     !t.IsDelete, token);
    //        var submittedIds = model.competencyTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

    //        // Process new and updated templates
    //        foreach (var competencyTemplateDto in model.competencyTemplates)
    //        {
    //            // Validate required fields
    //            if (string.IsNullOrEmpty(competencyTemplateDto.CompetencyName))
    //            {
    //                return BadRequest(new { error = true, message = "Competency Name is required." });
    //            }
    //            //if (string.IsNullOrEmpty(competencyTemplateDto.ExpectedLevel))
    //            //{
    //            //    return BadRequest(new { error = true, message = "Expected Level is required." });
    //            //}
    //            if (!competencyTemplateDto.Weightage.HasValue || competencyTemplateDto.Weightage < 0)
    //            {
    //                return BadRequest(new { error = true, message = "Weightage must be greater than 0." });
    //            }

    //            bool isNew = string.IsNullOrEmpty(competencyTemplateDto.Id);
    //            // Map CompetencyTemplateDto to CompetencyTemplate entity
    //            var competencyTemplate = new CompetencyTemplate
    //            {
    //                Id = isNew ? Guid.NewGuid().ToString() : competencyTemplateDto.Id,
    //                DesignationID = designationId,
    //                CompetencyName = competencyTemplateDto.CompetencyName,
    //                Description = competencyTemplateDto.Description,
    //                Weightage = competencyTemplateDto.Weightage ?? 0,
    //                ExpectedLevel = competencyTemplateDto.ExpectedLevel,
    //                AppraisalCycleID = competencyTemplateDto.AppraisalCycleId,
    //                AdminDocument = competencyTemplateDto.AdminDocuments,
    //                AdminRemarks = competencyTemplateDto.AdminRemarks,
    //                CompanyId = companyId,
    //                CreatedByUserId = userId,
    //                DateAdded = DateTime.UtcNow,
    //                DateUpdated = DateTime.UtcNow,
    //                IsActive = true,
    //                ActivationDate = DateTime.UtcNow,
    //                DeactivationDate = null,
    //                StatusReason = null
    //            };

    //            if (isNew)
    //            {
    //                // Check for duplicate CompetencyName
    //                bool competencyExists = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
    //                    t => t.DesignationID == designationId &&
    //                         t.CompetencyName == competencyTemplate.CompetencyName &&
    //                         t.CompanyId == companyId &&
    //                         !t.IsDelete, token);
    //                if (competencyExists)
    //                {
    //                    return BadRequest(new { error = true, message = $"Duplicate competency '{competencyTemplate.CompetencyName}' found for designation" });
    //                }
    //                await _unitOfWork.competencyTemplatesRepository.AddAsync(competencyTemplate);
    //            }
    //            else
    //            {
    //                // Update existing - Fetch the existing record
    //                var existingTemplate = await _unitOfWork.competencyTemplatesRepository.GetByIdAsync(competencyTemplateDto.Id, token);
    //                if (existingTemplate != null)
    //                {
    //                    // Check for duplicate CompetencyName if changed
    //                    if (existingTemplate.CompetencyName != competencyTemplate.CompetencyName)
    //                    {
    //                        bool competencyExists = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
    //                            t => t.DesignationID == designationId &&
    //                                 t.CompetencyName == competencyTemplate.CompetencyName &&
    //                                 t.CompanyId == companyId &&
    //                                 t.Id != competencyTemplateDto.Id &&
    //                                 !t.IsDelete, token);
    //                        if (competencyExists)
    //                        {
    //                            return BadRequest(new { error = true, message = $"Duplicate competency '{competencyTemplate.CompetencyName}' found for designation" });
    //                        }
    //                    }
    //                    // Update fields
    //                    existingTemplate.CompetencyName = competencyTemplate.CompetencyName;
    //                    existingTemplate.Description = competencyTemplate.Description;
    //                    existingTemplate.Weightage = competencyTemplate.Weightage;
    //                    existingTemplate.ExpectedLevel = competencyTemplate.ExpectedLevel;
    //                    existingTemplate.AppraisalCycleID = competencyTemplate.AppraisalCycleID;
    //                    existingTemplate.AdminDocument = competencyTemplate.AdminDocument;
    //                    existingTemplate.AdminRemarks = competencyTemplate.AdminRemarks;
    //                    existingTemplate.CompanyId = companyId;
    //                    existingTemplate.CreatedByUserId = userId;
    //                    existingTemplate.UpdateByUserId = userId;
    //                    existingTemplate.DateUpdated = DateTime.UtcNow;
    //                    existingTemplate.IsActive = true;
    //                    existingTemplate.ActivationDate = DateTime.UtcNow;
    //                    await _unitOfWork.competencyTemplatesRepository.EditAsync(existingTemplate);
    //                }
    //                else
    //                {
    //                    return BadRequest(new { error = true, message = $"Competency template with ID '{competencyTemplateDto.Id}' not found." });
    //                }
    //            }
    //        }

    //        // Delete templates that are no longer in the request (soft delete)
    //        if (existingTemplates != null && existingTemplates.Any())
    //        {
    //            var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();
    //            foreach (var templateToDelete in templatesToDelete)
    //            {
    //                await _unitOfWork.competencyTemplatesRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
    //            }
    //        }

    //        // Save changes to the database
    //        await _unitOfWork.competencyTemplatesRepository.SaveAsync();
    //        return Ok(new { error = false, message = "Competency templates saved successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
    //    }
    //}
    [AllowAnonymous]
    public async Task<JsonResult> GetCompetencyTemplatesByDesignation(CancellationToken token, string searchquery = "", int page = 1, decimal size = 5)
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

            var competencyTemplatesGrouped = await _unitOfWork.competencyTemplatesRepository.GetCompetencyTemplatesByDesignationAsync(searchquery, companyId, token, page, (int)size);

            if (competencyTemplatesGrouped == null || !competencyTemplatesGrouped.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No competency templates found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.competencyTemplatesRepository.GetTotalCompetencyRecordCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = competencyTemplatesGrouped,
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

    //[HttpPost]
    //public async Task<JsonResult> DeleteCompetencyTemplatesByDesignationId(string designationId)
    //{
    //    try
    //    {
    //        var companyId = User.GetCompanyId();

    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(designationId))
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "Invalid Company ID or Designation ID."
    //            });
    //        }

    //        var deleted = await _unitOfWork.competencyTemplatesRepository.DeleteByDesignationIdAsync(designationId, companyId);

    //        if (deleted)
    //        {
    //            return Json(new
    //            {
    //                success = true,
    //                message = "Competency templates deleted successfully."
    //            });
    //        }
    //        else
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "No competency templates found for the specified designation."
    //            });
    //        }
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

    [HttpPost]
    public async Task<JsonResult> DeleteCompetencyTemplatesByDesignationId(string designationId)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(designationId))
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Company ID or Designation ID."
                });
            }

            // Fetch existing templates for audit (multiple delete)
            var existingTemplates = await _unitOfWork.competencyTemplatesRepository
    .GetByConditionAsync(
        t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete,
        CancellationToken.None
    );

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            if (existingTemplates != null && existingTemplates.Any())
            {
                oldDetached = existingTemplates.Select(t => System.Text.Json.JsonSerializer.Deserialize<CompetencyTemplate>(
                    System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
                )).ToList();
            }


            var deleted = await _unitOfWork.competencyTemplatesRepository.DeleteByDesignationIdAsync(designationId, companyId);

            if (deleted)
            {

                await InsertIntoAuditLog(
                    tableName: "CompetencyTemplate",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"DesignationId: {designationId} | Templates Deleted Count: {existingTemplates?.Count ?? 0} | CompanyId: {companyId ?? "N/A"}"
                );

                return Json(new
                {
                    success = true,
                    message = "Competency templates deleted successfully."
                });
            }
            else
            {
                return Json(new
                {
                    success = false,
                    message = "No competency templates found for the specified designation."
                });
            }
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

    [AllowAnonymous]
    public async Task<JsonResult> GetCompetencyTemplates(string designationId, CancellationToken token)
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

            var competencyTemplates = await _unitOfWork.competencyTemplatesRepository
                .GetCompetencyTemplatesAsync(designationId, token);

            if (competencyTemplates == null || !competencyTemplates.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No competency templates found for the specified Designation ID."
                });
            }

            return Json(new
            {
                success = true,
                data = competencyTemplates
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

    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteSingleCompetencyTemplate(string id, CancellationToken token)
    //{
    //    try
    //    {
    //        await _unitOfWork.competencyTemplatesRepository.RemoveAsync(id);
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
    public async Task<IActionResult> DeleteSingleCompetencyTemplate(string id, CancellationToken token)
    {
        try
        {
            // Fetch the existing competency template for audit
            var existingTemplate = await _unitOfWork.competencyTemplatesRepository.GetByIdAsync(id, token);
            if (existingTemplate == null)
            {
                return NotFound(new { success = "0", msg = "Competency template not found" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<CompetencyTemplate>(
                System.Text.Json.JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
            );


            await _unitOfWork.competencyTemplatesRepository.RemoveAsync(id);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "CompetencyTemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"TemplateId: {id} | CompetencyName: {existingTemplate.CompetencyName ?? "N/A"} | DesignationId: {existingTemplate.DesignationID ?? "N/A"}"
            );

            return Ok(new { success = "1", msg = "Deleted Successfully" });
        }
        catch (Exception)
        {
            throw;
        }
    }
    #endregion


    #region Production
    //[HttpPost]
    //public async Task<IActionResult> SaveProductionTemplates([FromForm] SaveProductionTemplatesModel model, CancellationToken token)
    //{
    //    if (model == null || model.productionTemplates == null || !model.productionTemplates.Any())
    //    {
    //        return BadRequest(new { error = true, message = "Invalid production template data" });
    //    }

    //    try
    //    {
    //        // Retrieve company and user information
    //        string companyId = User.GetCompanyId();
    //        string userId = User.GetUserId();

    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //        {
    //            return BadRequest(new { error = true, message = "Company or user information is missing" });
    //        }

    //        // Get designationId from the first template
    //        var designationId = model.productionTemplates.FirstOrDefault()?.DesignationID;
    //        if (string.IsNullOrEmpty(designationId))
    //        {
    //            return BadRequest(new { error = true, message = "Designation ID is required" });
    //        }

    //        // File upload validation (before processing templates)
    //        string folder = "Media/ProductionTemplate";
    //        const long maxSize = 10 * 1024 * 1024; // 10 MB

    //        foreach (var productionTemplateDto in model.productionTemplates)
    //        {
    //            if (productionTemplateDto.DocumentFile != null && productionTemplateDto.DocumentFile.Length > 0)
    //            {
    //                if (productionTemplateDto.DocumentFile.Length > maxSize)
    //                {
    //                    return BadRequest(new { error = true, message = $"File for production item '{productionTemplateDto.ProductionItem}' exceeds 10MB" });
    //                }

    //                // Upload file
    //                productionTemplateDto.AdminDocuments = _fileService.FileUploadProcessing(productionTemplateDto.DocumentFile, folder);
    //            }
    //        }

    //        // Validate total weightage
    //        decimal totalWeightage = model.productionTemplates.Sum(t => t.Weightage ?? 0);
    //        if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
    //        {
    //            return BadRequest(new
    //            {
    //                error = true,
    //                message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
    //            });
    //        }

    //        // Check if templates already exist for create mode
    //        if (model.mode?.ToLower() == "create")
    //        {
    //            bool templatesExist = await _unitOfWork.productionTemplatesRepository.AnyAsync(
    //                t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);

    //            if (templatesExist)
    //            {
    //                return BadRequest(new { error = true, message = "A production template already exists for this designation. Please edit the existing template." });
    //            }
    //        }

    //        // Get existing templates for this designation
    //        var existingTemplates = await _unitOfWork.productionTemplatesRepository
    //            .GetByConditionAsync(t => t.DesignationID == designationId &&
    //                                     t.CompanyId == companyId &&
    //                                     !t.IsDelete, token);

    //        var submittedIds = model.productionTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

    //        // Process new and updated templates
    //        foreach (var productionTemplateDto in model.productionTemplates)
    //        {
    //            // Validate required fields
    //            if (string.IsNullOrEmpty(productionTemplateDto.ProductionItem))
    //            {
    //                return BadRequest(new { error = true, message = "Production Item is required." });
    //            }

    //            if (!productionTemplateDto.Weightage.HasValue || productionTemplateDto.Weightage < 0)
    //            {
    //                return BadRequest(new { error = true, message = "Weightage must be greater than 0." });
    //            }

    //            bool isNew = string.IsNullOrEmpty(productionTemplateDto.Id);

    //            // Map ProductionTemplateDto to ProductionTemplate entity
    //            var productionTemplate = new ProductionTemplate
    //            {
    //                Id = isNew ? Guid.NewGuid().ToString() : productionTemplateDto.Id,
    //                DesignationID = designationId,
    //                ProductionItem = productionTemplateDto.ProductionItem,
    //                UnitType = productionTemplateDto.UnitType,
    //                Weightage = productionTemplateDto.Weightage ?? 0,
    //                TargetUnits = productionTemplateDto.TargetUnits,
    //                TargetEfficiency = productionTemplateDto.TargetEfficiency,
    //                UnitsProduced = productionTemplateDto.UnitsProduced,
    //                EfficiencyRate = productionTemplateDto.EfficiencyRate,
    //                Remarks = productionTemplateDto.Remarks,
    //                AdminDocuments = productionTemplateDto.AdminDocuments,
    //                AppraisalCycleID = productionTemplateDto.AppraisalCycleID,
    //                CompanyId = companyId,
    //                CreatedByUserId = userId,
    //                DateAdded = DateTime.UtcNow,
    //                DateUpdated = DateTime.UtcNow,
    //                IsActive = true, // Default, as in KRATemplate
    //                ActivationDate = DateTime.UtcNow, // Default, as in KRATemplate
    //                DeactivationDate = null, // Default, as in KRATemplate
    //                StatusReason = null // Default, as in KRATemplate
    //            };

    //            if (isNew)
    //            {
    //                // Check for duplicate ProductionItem
    //                bool productionItemExists = await _unitOfWork.productionTemplatesRepository.AnyAsync(
    //                    t => t.DesignationID == designationId &&
    //                         t.ProductionItem == productionTemplate.ProductionItem &&
    //                         t.CompanyId == companyId &&
    //                         !t.IsDelete, token);

    //                if (productionItemExists)
    //                {
    //                    return BadRequest(new { error = true, message = $"Duplicate production item '{productionTemplate.ProductionItem}' found for designation" });
    //                }

    //                await _unitOfWork.productionTemplatesRepository.AddAsync(productionTemplate);
    //            }
    //            else
    //            {
    //                // Update existing - Fetch the existing record
    //                var existingTemplate = await _unitOfWork.productionTemplatesRepository.GetByIdAsync(productionTemplateDto.Id, token);
    //                if (existingTemplate != null)
    //                {
    //                    // Check for duplicate ProductionItem if changed
    //                    if (existingTemplate.ProductionItem != productionTemplate.ProductionItem)
    //                    {
    //                        bool productionItemExists = await _unitOfWork.productionTemplatesRepository.AnyAsync(
    //                            t => t.DesignationID == designationId &&
    //                                 t.ProductionItem == productionTemplate.ProductionItem &&
    //                                 t.CompanyId == companyId &&
    //                                 t.Id != productionTemplateDto.Id &&
    //                                 !t.IsDelete, token);

    //                        if (productionItemExists)
    //                        {
    //                            return BadRequest(new { error = true, message = $"Duplicate production item '{productionTemplate.ProductionItem}' found for designation" });
    //                        }
    //                    }

    //                    // Update fields
    //                    existingTemplate.ProductionItem = productionTemplate.ProductionItem;
    //                    existingTemplate.UnitType = productionTemplate.UnitType;
    //                    existingTemplate.Weightage = productionTemplate.Weightage;
    //                    existingTemplate.TargetUnits = productionTemplate.TargetUnits;
    //                    existingTemplate.TargetEfficiency = productionTemplate.TargetEfficiency;
    //                    existingTemplate.UnitsProduced = productionTemplate.UnitsProduced;
    //                    existingTemplate.EfficiencyRate = productionTemplate.EfficiencyRate;
    //                    existingTemplate.Remarks = productionTemplate.Remarks;
    //                    existingTemplate.AppraisalCycleID = productionTemplate.AppraisalCycleID;
    //                    existingTemplate.AdminDocuments = productionTemplate.AdminDocuments;
    //                    existingTemplate.CompanyId = companyId;
    //                    existingTemplate.CreatedByUserId = userId;
    //                    existingTemplate.UpdateByUserId = userId;
    //                    existingTemplate.DateUpdated = DateTime.UtcNow;
    //                    existingTemplate.IsActive = true;
    //                    existingTemplate.ActivationDate = DateTime.UtcNow;

    //                    await _unitOfWork.productionTemplatesRepository.EditAsync(existingTemplate);
    //                }
    //                else
    //                {
    //                    return BadRequest(new { error = true, message = $"Production template with ID '{productionTemplateDto.Id}' not found." });
    //                }
    //            }
    //        }

    //        // Delete templates that are no longer in the request (soft delete)
    //        if (existingTemplates != null && existingTemplates.Any())
    //        {
    //            var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();

    //            foreach (var templateToDelete in templatesToDelete)
    //            {
    //                // Use SoftDeleteAsync method from your repository
    //                await _unitOfWork.productionTemplatesRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
    //            }
    //        }

    //        // Save changes to the database
    //        await _unitOfWork.productionTemplatesRepository.SaveAsync();

    //        return Ok(new { error = false, message = "Production templates saved successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> SaveProductionTemplates([FromForm] SaveProductionTemplatesModel model, CancellationToken token = default)
    {
        if (model == null || model.productionTemplates == null || !model.productionTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid production template data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            bool isUpdate = model.productionTemplates.Any(t => !string.IsNullOrEmpty(t.Id));

            if (isUpdate)
            {
                var existingTemplatesForAudit = new List<ProductionTemplate>();

                foreach (var productionTemplateDto in model.productionTemplates)
                {
                    if (!string.IsNullOrEmpty(productionTemplateDto.Id))
                    {
                        var existing = await _unitOfWork.productionTemplatesRepository.GetByIdAsync(productionTemplateDto.Id, token);
                        if (existing != null)
                        {
                            existingTemplatesForAudit.Add(existing);
                        }
                    }
                }

                oldDetached = existingTemplatesForAudit.Select(t => System.Text.Json.JsonSerializer.Deserialize<ProductionTemplate>(
                    System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
                )).ToList();
            }

            
            var designationId = model.productionTemplates.FirstOrDefault()?.DesignationID;
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { error = true, message = "Designation ID is required" });
            }

            // File upload validation (before processing templates)
            string folder = "Media/ProductionTemplate";
            const long maxSize = 10 * 1024 * 1024; // 10 MB
            foreach (var productionTemplateDto in model.productionTemplates)
            {
                if (productionTemplateDto.DocumentFile != null && productionTemplateDto.DocumentFile.Length > 0)
                {
                    if (productionTemplateDto.DocumentFile.Length > maxSize)
                    {
                        return BadRequest(new { error = true, message = $"File for production item '{productionTemplateDto.ProductionItem}' exceeds 10MB" });
                    }
                    productionTemplateDto.AdminDocuments = _fileService.FileUploadProcessing(productionTemplateDto.DocumentFile, folder);
                }
            }

            // Validate total weightage
            decimal totalWeightage = model.productionTemplates.Sum(t => t.Weightage ?? 0);
            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
                });
            }

            // Check if templates already exist for create mode
            if (model.mode?.ToLower() == "create")
            {
                bool templatesExist = await _unitOfWork.productionTemplatesRepository.AnyAsync(
                    t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);
                if (templatesExist)
                {
                    return BadRequest(new { error = true, message = "A production template already exists for this designation. Please edit the existing template." });
                }
            }

            // Get existing templates for this designation
            var existingTemplates = await _unitOfWork.productionTemplatesRepository
                .GetByConditionAsync(t => t.DesignationID == designationId &&
                                         t.CompanyId == companyId &&
                                         !t.IsDelete, token);

            var submittedIds = model.productionTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

            foreach (var productionTemplateDto in model.productionTemplates)
            {
                // Validate required fields
                if (string.IsNullOrEmpty(productionTemplateDto.ProductionItem))
                {
                    return BadRequest(new { error = true, message = "Production Item is required." });
                }

                if (!productionTemplateDto.Weightage.HasValue || productionTemplateDto.Weightage < 0)
                {
                    return BadRequest(new { error = true, message = "Weightage must be greater than 0." });
                }

                bool isNew = string.IsNullOrEmpty(productionTemplateDto.Id);

                // Map ProductionTemplateDto to ProductionTemplate entity
                var productionTemplate = new ProductionTemplate
                {
                    Id = isNew ? Guid.NewGuid().ToString() : productionTemplateDto.Id,
                    DesignationID = designationId,
                    ProductionItem = productionTemplateDto.ProductionItem,
                    UnitType = productionTemplateDto.UnitType,
                    Weightage = productionTemplateDto.Weightage ?? 0,
                    TargetUnits = productionTemplateDto.TargetUnits,
                    TargetEfficiency = productionTemplateDto.TargetEfficiency,
                    UnitsProduced = productionTemplateDto.UnitsProduced,
                    EfficiencyRate = productionTemplateDto.EfficiencyRate,
                    Remarks = productionTemplateDto.Remarks,
                    AdminDocuments = productionTemplateDto.AdminDocuments,
                    AppraisalCycleID = productionTemplateDto.AppraisalCycleID,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    IsActive = true,
                    ActivationDate = DateTime.UtcNow,
                    DeactivationDate = null,
                    StatusReason = null
                };

                if (isNew)
                {
                    // Check for duplicate ProductionItem
                    bool productionItemExists = await _unitOfWork.productionTemplatesRepository.AnyAsync(
                        t => t.DesignationID == designationId &&
                             t.ProductionItem == productionTemplate.ProductionItem &&
                             t.CompanyId == companyId &&
                             !t.IsDelete, token);
                    if (productionItemExists)
                    {
                        return BadRequest(new { error = true, message = $"Duplicate production item '{productionTemplate.ProductionItem}' found for designation" });
                    }
                    await _unitOfWork.productionTemplatesRepository.AddAsync(productionTemplate);
                }
                else
                {
                    // Update existing - Fetch the existing record
                    var existingTemplate = await _unitOfWork.productionTemplatesRepository.GetByIdAsync(productionTemplateDto.Id, token);
                    if (existingTemplate != null)
                    {
                        // Check for duplicate ProductionItem if changed
                        if (existingTemplate.ProductionItem != productionTemplate.ProductionItem)
                        {
                            bool productionItemExists = await _unitOfWork.productionTemplatesRepository.AnyAsync(
                                t => t.DesignationID == designationId &&
                                     t.ProductionItem == productionTemplate.ProductionItem &&
                                     t.CompanyId == companyId &&
                                     t.Id != productionTemplateDto.Id &&
                                     !t.IsDelete, token);
                            if (productionItemExists)
                            {
                                return BadRequest(new { error = true, message = $"Duplicate production item '{productionTemplate.ProductionItem}' found for designation" });
                            }
                        }

                        // Update fields
                        existingTemplate.ProductionItem = productionTemplate.ProductionItem;
                        existingTemplate.UnitType = productionTemplate.UnitType;
                        existingTemplate.Weightage = productionTemplate.Weightage;
                        existingTemplate.TargetUnits = productionTemplate.TargetUnits;
                        existingTemplate.TargetEfficiency = productionTemplate.TargetEfficiency;
                        existingTemplate.UnitsProduced = productionTemplate.UnitsProduced;
                        existingTemplate.EfficiencyRate = productionTemplate.EfficiencyRate;
                        existingTemplate.Remarks = productionTemplate.Remarks;
                        existingTemplate.AppraisalCycleID = productionTemplate.AppraisalCycleID;
                        existingTemplate.AdminDocuments = productionTemplate.AdminDocuments;
                        existingTemplate.CompanyId = companyId;
                        existingTemplate.CreatedByUserId = userId;
                        existingTemplate.UpdateByUserId = userId;
                        existingTemplate.DateUpdated = DateTime.UtcNow;
                        existingTemplate.IsActive = true;
                        existingTemplate.ActivationDate = DateTime.UtcNow;
                        await _unitOfWork.productionTemplatesRepository.EditAsync(existingTemplate);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"Production template with ID '{productionTemplateDto.Id}' not found." });
                    }
                }
            }

            // Delete templates that are no longer in the request (soft delete)
            if (existingTemplates != null && existingTemplates.Any())
            {
                var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();
                foreach (var templateToDelete in templatesToDelete)
                {
                    await _unitOfWork.productionTemplatesRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
                }
            }

            // Save changes to the database 
            await _unitOfWork.SaveAsync(token);

           
            var newDetached = model.productionTemplates.Select(t => new
            {
                Id = t.Id,
                ProductionItem = t.ProductionItem,
                UnitType = t.UnitType,
                Weightage = t.Weightage,
                TargetUnits = t.TargetUnits,
                TargetEfficiency = t.TargetEfficiency,
                UnitsProduced = t.UnitsProduced,
                EfficiencyRate = t.EfficiencyRate,
                Remarks = t.Remarks,
                AppraisalCycleID = t.AppraisalCycleID
            }).ToList();

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "ProductionTemplate",
                action: isUpdate ? "Update" : "Create",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"DesignationId: {designationId ?? "N/A"} | Templates Count: {model.productionTemplates.Count}"
            );

            return Ok(new { error = false, message = "Production templates saved successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }

    [AllowAnonymous]
    public async Task<JsonResult> GetProductionTemplatesByDesignation(CancellationToken token, string searchquery = "", int page = 1, decimal size = 5)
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

            var productionTemplatesGrouped = await _unitOfWork.productionTemplatesRepository.GetProductionTemplatesByDesignationAsync(searchquery, companyId, token, page, (int)size);

            if (productionTemplatesGrouped == null || !productionTemplatesGrouped.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No production templates found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.productionTemplatesRepository.GetTotalProductionRecordCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = productionTemplatesGrouped,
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

    //[HttpPost]
    //public async Task<JsonResult> DeleteProductionTemplatesByDesignationId(string designationId)
    //{
    //    try
    //    {
    //        var companyId = User.GetCompanyId();

    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(designationId))
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "Invalid Company ID or Designation ID."
    //            });
    //        }

    //        var deleted = await _unitOfWork.productionTemplatesRepository.DeleteByDesignationIdAsync(designationId, companyId);

    //        if (deleted)
    //        {
    //            return Json(new
    //            {
    //                success = true,
    //                message = "Production templates deleted successfully."
    //            });
    //        }
    //        else
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "No production templates found for the specified designation."
    //            });
    //        }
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


    [HttpPost]
    public async Task<JsonResult> DeleteProductionTemplatesByDesignationId(string designationId, CancellationToken token = default)
    {
        try
        {
            var companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(designationId))
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Company ID or Designation ID."
                });
            }

            // Fetch existing templates for audit (multiple delete)
            var existingTemplates = await _unitOfWork.productionTemplatesRepository
                .GetByConditionAsync(t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            if (existingTemplates != null && existingTemplates.Any())
            {
                oldDetached = existingTemplates.Select(t => System.Text.Json.JsonSerializer.Deserialize<ProductionTemplate>(
                    System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
                )).ToList();
            }

            
            var deleted = await _unitOfWork.productionTemplatesRepository.DeleteByDesignationIdAsync(designationId, companyId);

            if (deleted)
            {
                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "ProductionTemplate",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"DesignationId: {designationId} | Templates Deleted Count: {existingTemplates?.Count ?? 0} | CompanyId: {companyId ?? "N/A"}"
                );

                return Json(new
                {
                    success = true,
                    message = "Production templates deleted successfully."
                });
            }
            else
            {
                return Json(new
                {
                    success = false,
                    message = "No production templates found for the specified designation."
                });
            }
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



    [AllowAnonymous]
    public async Task<JsonResult> GetProductionTemplates(string designationId, CancellationToken token)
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

            var productionTemplates = await _unitOfWork.productionTemplatesRepository
                .GetProductionTemplatesAsync(designationId, token);

            if (productionTemplates == null || !productionTemplates.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No production templates found for the specified Designation ID."
                });
            }

            return Json(new
            {
                success = true,
                data = productionTemplates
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

    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteSingleProductionTemplate(string id, CancellationToken token)
    //{
    //    try
    //    {
    //        await _unitOfWork.productionTemplatesRepository.RemoveAsync(id);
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
    public async Task<IActionResult> DeleteSingleProductionTemplate(string id, CancellationToken token)
    {
        try
        {
            // Fetch the existing production template for audit
            var existingTemplate = await _unitOfWork.productionTemplatesRepository.GetByIdAsync(id, token);
            if (existingTemplate == null)
            {
                return NotFound(new { success = "0", msg = "Production template not found" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<ProductionTemplate>(
                System.Text.Json.JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
            );

            
            await _unitOfWork.productionTemplatesRepository.RemoveAsync(id);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "ProductionTemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"TemplateId: {id} | ProductionItem: {existingTemplate.ProductionItem ?? "N/A"} | DesignationId: {existingTemplate.DesignationID ?? "N/A"}"
            );

            return Ok(new { success = "1", msg = "Deleted Successfully" });
        }
        catch (Exception)
        {
            throw;
        }
    }
    #endregion


    [HttpGet]
    [AllowAnonymous]
    public async Task<JsonResult> GetDisciplineTemplatesByDesignation(CancellationToken token, string searchquery = "", int page = 1, decimal size = 5)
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

            var disciplineTemplatesGrouped = await _unitOfWork.disciplineTemplatesRepository.GetDisciplineTemplatesByDesignationAsync(searchquery, companyId, token, page, (int)size);

            if (disciplineTemplatesGrouped == null || !disciplineTemplatesGrouped.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No discipline templates found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.disciplineTemplatesRepository.GetTotalDisciplineRecordCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = disciplineTemplatesGrouped,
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

    //[HttpPost]
    //public async Task<JsonResult> DeleteDisciplineTemplatesByDesignationId(string designationId)
    //{
    //    try
    //    {
    //        var companyId = User.GetCompanyId();

    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(designationId))
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "Invalid Company ID or Designation ID."
    //            });
    //        }

    //        var deleted = await _unitOfWork.disciplineTemplatesRepository.DeleteByDesignationIdAsync(designationId, companyId);

    //        if (deleted)
    //        {
    //            return Json(new
    //            {
    //                success = true,
    //                message = "Discipline templates deleted successfully."
    //            });
    //        }
    //        else
    //        {
    //            return Json(new
    //            {
    //                success = false,
    //                message = "No discipline templates found for the specified designation."
    //            });
    //        }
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

    [HttpPost]
    public async Task<JsonResult> DeleteDisciplineTemplatesByDesignationId(string designationId, CancellationToken token = default)
    {
        try
        {
            var companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(designationId))
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Company ID or Designation ID."
                });
            }

            // Fetch existing templates for audit (multiple delete)
            var existingTemplates = await _unitOfWork.disciplineTemplatesRepository
                .GetByConditionAsync(t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            if (existingTemplates != null && existingTemplates.Any())
            {
                oldDetached = existingTemplates.Select(t => System.Text.Json.JsonSerializer.Deserialize<DisciplineTemplate>(
                    System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
                )).ToList();
            }

            
            var deleted = await _unitOfWork.disciplineTemplatesRepository.DeleteByDesignationIdAsync(designationId, companyId);

            if (deleted)
            {
                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "DisciplineTemplate",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"DesignationId: {designationId} | Templates Deleted Count: {existingTemplates?.Count ?? 0} | CompanyId: {companyId ?? "N/A"}"
                );

                return Json(new
                {
                    success = true,
                    message = "Discipline templates deleted successfully."
                });
            }
            else
            {
                return Json(new
                {
                    success = false,
                    message = "No discipline templates found for the specified designation."
                });
            }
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
    public async Task<JsonResult> GetDisciplineTemplates(string designationId, CancellationToken token)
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

            var disciplineTemplates = await _unitOfWork.disciplineTemplatesRepository
                .GetDisciplineTemplatesAsync(designationId, token);

            if (disciplineTemplates == null || !disciplineTemplates.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No discipline templates found for the specified Designation ID."
                });
            }

            return Json(new
            {
                success = true,
                data = disciplineTemplates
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

    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteSingleDisciplineTemplate(string id, CancellationToken token)
    //{
    //    try
    //    {
    //        await _unitOfWork.disciplineTemplatesRepository.RemoveAsync(id);
    //        await _unitOfWork.SaveAsync(token);
    //        return Ok(new { success = "1", msg = "Deleted Successfully" });
    //    }
    //    catch (Exception)
    //    {
    //        return StatusCode(500, new { error = true, message = "An error occurred while deleting the discipline template" });
    //    }
    //}

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteSingleDisciplineTemplate(string id, CancellationToken token)
    {
        try
        {
            // Fetch the existing discipline template for audit
            var existingTemplate = await _unitOfWork.disciplineTemplatesRepository.GetByIdAsync(id, token);
            if (existingTemplate == null)
            {
                return NotFound(new { success = "0", msg = "Discipline template not found" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<DisciplineTemplate>(
                System.Text.Json.JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
            );

            
            await _unitOfWork.disciplineTemplatesRepository.RemoveAsync(id);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "DisciplineTemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"TemplateId: {id} | DisciplineName: {existingTemplate.DisciplineName ?? "N/A"} | DesignationId: {existingTemplate.DesignationID ?? "N/A"}"
            );

            return Ok(new { success = "1", msg = "Deleted Successfully" });
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while deleting the discipline template" });
        }
    }


    [HttpGet]
    public async Task<IActionResult> GetPerformanceStats(CancellationToken token)
    {
        var companyId = User.GetCompanyId();

        // Distinct counts (DesignationId, EmployeeId)
        var createKRATemplateCount = await _unitOfWork.kraTemplateRepository
            .GetDistinctCountAsync(x => x.CompanyId == companyId && !x.IsDelete, x => x.DesignationId, token);

        var createKPITemplateCount = await _unitOfWork.kpiTemplateRepository
            .GetDistinctCountAsync(x => x.CompanyId == companyId && !x.IsDelete, x => x.DesignationId, token);

        var skillTemplateCount = await _unitOfWork.skillTemplateRepository
            .GetDistinctCountAsync(x => x.CompanyId == companyId && !x.IsDelete, x => x.DesignationID, token);

        var projectSetupCount = await _unitOfWork.projectappraisalRepository
            .GetCountAsync(x => x.CompanyId == companyId && !x.IsDelete);

        var competencyTemplateCount = await _unitOfWork.competencyTemplatesRepository
            .GetDistinctCountAsync(x => x.CompanyId == companyId && !x.IsDelete, x => x.DesignationID, token);

        var productionTemplateCount = await _unitOfWork.productionTemplatesRepository
            .GetDistinctCountAsync(x => x.CompanyId == companyId && !x.IsDelete, x => x.DesignationID, token);

        var disciplineTemplateCount = await _unitOfWork.disciplineTemplatesRepository
            .GetDistinctCountAsync(x => x.CompanyId == companyId && !x.IsDelete, x => x.DesignationID, token);

        var goalSetupCount = await _unitOfWork.goalEmpRepository
            .GetDistinctCountAsync(x => x.CompanyId == companyId && !x.IsDelete, x => x.EmpId, token);

        // Simple counts (with IsDelete check)
        var kraMasterCount = await _unitOfWork.kraMasterRepository
            .GetCountAsync(x => x.CompanyId == companyId && !x.IsDelete);
        var kpiMasterCount = await _unitOfWork.kpiMasterRepository
            .GetCountAsync(x => x.CompanyId == companyId && !x.IsDelete);

        var skillMasterCount = await _unitOfWork.skillMasterRepository
            .GetCountAsync(x => x.CompanyId == companyId && !x.IsDelete);

        var summaryquestionnaireCount = await _unitOfWork.summaryQuestionnaireRepository
            .GetCountAsync(x => x.CompanyId == companyId && !x.IsDelete);

        var stats = new
        {
            createKRATemplateCount,
            createKPITemplateCount,
            skillTemplateCount,
            goalSetupCount,
            projectSetupCount,
            competencyTemplateCount,
            productionTemplateCount,
            disciplineTemplateCount,
            kraMasterCount,
            kpiMasterCount,
            skillMasterCount,
            summaryquestionnaireCount
        };

        return Json(stats);
    }

    //[HttpPost]
    //public async Task<IActionResult> SaveBlukGoal([FromForm] BulkGoalSaveDto model, CancellationToken token)
    //{
    //    if (model == null || !model.Tasks.Any() || !model.EmpIds.Any())
    //    {
    //        return BadRequest(new { error = true, message = "Invalid goal data" });
    //    }

    //    var companyId = User.GetCompanyId();
    //    var userId = User.GetUserId();

    //    if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //    {
    //        return BadRequest(new { error = true, message = "Company or user information is missing" });
    //    }

    //    try
    //    {
    //        // Check for existing goals in the database for all EmployeeId and AppraisalCycleId combinations
    //        var employeeIds = model.EmpIds.Distinct().ToList();
    //        var existingGoals = await _unitOfWork.goalEmpRepository.GetByConditionAsync(
    //            x => employeeIds.Contains(x.EmpId) && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete,
    //            token);

    //        if (existingGoals.Any())
    //        {
    //            // Group existing goals by EmployeeId to identify all conflicts
    //            var conflictingEmployeeIds = existingGoals.Select(g => g.EmpId).Distinct().ToList();

    //            // Fetch employee details for all conflicting employees
    //            var employees = await _unitOfWork.employeeRepository.GetByConditionAsync(
    //                x => conflictingEmployeeIds.Contains(x.Id) && !x.IsDelete,
    //                token);

    //            // Construct message with all conflicting employees
    //            var conflictingEmployeeDetails = employees
    //                .Where(e => conflictingEmployeeIds.Contains(e.Id))
    //                .Select(e => $"{e.EmployeeCode}: {e.FirstName} {e.LastName}")
    //                .ToList();

    //            if (conflictingEmployeeDetails.Any())
    //            {
    //                return BadRequest(new
    //                {
    //                    error = true,
    //                    message = $"The following employees already have goals for the specified appraisal cycle: {string.Join(", ", conflictingEmployeeDetails)}"
    //                });
    //            }
    //        }

    //        // Validate shared fields
    //        if (string.IsNullOrEmpty(model.AppraisalCycleId))
    //            return BadRequest(new { error = true, message = "Appraisal Cycle is required" });

    //        // Validate appraisal cycle existence
    //        var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
    //            x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
    //        if (!cycleExists)
    //        {
    //            return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
    //        }

    //        // Validate each task
    //        foreach (var task in model.Tasks)
    //        {
    //            if (string.IsNullOrEmpty(task.TaskName))
    //                return BadRequest(new { error = true, message = "Task Name is required" });

    //            if (task.Weightage.HasValue && (task.Weightage < 0m || task.Weightage > 100m))
    //                return BadRequest(new { error = true, message = "Weightage must be between 0 and 100" });

    //            if (task.EndDate.HasValue && task.StartDate.HasValue && task.EndDate < task.StartDate)
    //                return BadRequest(new { error = true, message = "End date cannot be before start date for task: " + task.TaskName });
    //        }

    //        // Validate total weightage (allow 0 or 100)
    //        var totalWeightage = model.Tasks.Sum(x => x.Weightage ?? 0m);

    //        if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
    //        {
    //            return BadRequest(new
    //            {
    //                error = true,
    //                message = $"Total weightage for tasks must be either 0% or exactly 100%. Current total: {totalWeightage}%"
    //            });
    //        }


    //        // Validate employees existence
    //        foreach (var empId in model.EmpIds)
    //        {
    //            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
    //                x => x.Id == empId && !x.IsDelete, token);
    //            if (!employeeExists)
    //            {
    //                return BadRequest(new { error = true, message = $"Invalid Employee ID: {empId}" });
    //            }
    //        }

    //        // Handle file uploads for tasks
    //        string folder = "Media/GoalDocuments";
    //        foreach (var task in model.Tasks)
    //        {
    //            if (task.AdminDocumentFile != null)
    //            {
    //                task.AdminDocument = _fileService.FileUploadProcessing(task.AdminDocumentFile, folder);
    //            }
    //        }

    //        // Create GoalEmpDto list
    //        var goals = new List<GoalEmpDto>();
    //        foreach (var empId in model.EmpIds)
    //        {
    //            foreach (var task in model.Tasks)
    //            {
    //                goals.Add(new GoalEmpDto
    //                {
    //                    Id = null,
    //                    TaskName = task.TaskName,
    //                    StartDate = task.StartDate,
    //                    EndDate = task.EndDate,
    //                    Weightage = task.Weightage,
    //                    AppraisalCycleId = model.AppraisalCycleId,
    //                    EmpId = empId,
    //                    AdminDocument = task.AdminDocument,
    //                    AdminExpectation = task.AdminExpectation
    //                });
    //            }
    //        }

    //        // Save
    //        await _unitOfWork.goalEmpRepository.AddOrUpdateRangeAsync(goals, companyId, userId, token);

    //        return Ok(new { error = false, message = "Goals saved successfully" });
    //    }
    //    catch (InvalidOperationException ex)
    //    {
    //        return BadRequest(new { error = true, message = ex.Message });
    //    }
    //    catch (Exception)
    //    {
    //        return StatusCode(500, new { error = true, message = "An error occurred while saving goals" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> SaveBlukGoal([FromForm] BulkGoalSaveDto model, CancellationToken token)
    {
        if (model == null || !model.Tasks.Any() || !model.EmpIds.Any())
        {
            return BadRequest(new { error = true, message = "Invalid goal data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // নতুন values capture 
            var newDetached = new
            {
                AppraisalCycleId = model.AppraisalCycleId,
                EmployeeIds = model.EmpIds,
                TasksCount = model.Tasks.Count,
                Tasks = model.Tasks.Select(t => new
                {
                    TaskName = t.TaskName,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate,
                    Weightage = t.Weightage,
                    AdminExpectation = t.AdminExpectation
                }).ToList()
            };

            // Check for existing goals in the database for all EmployeeId and AppraisalCycleId combinations
            var employeeIds = model.EmpIds.Distinct().ToList();
            var existingGoals = await _unitOfWork.goalEmpRepository.GetByConditionAsync(
                x => employeeIds.Contains(x.EmpId) && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete,
                token);

            if (existingGoals.Any())
            {
                // Group existing goals by EmployeeId to identify all conflicts
                var conflictingEmployeeIds = existingGoals.Select(g => g.EmpId).Distinct().ToList();
                // Fetch employee details for all conflicting employees
                var employees = await _unitOfWork.employeeRepository.GetByConditionAsync(
                    x => conflictingEmployeeIds.Contains(x.Id) && !x.IsDelete,
                    token);
                // Construct message with all conflicting employees
                var conflictingEmployeeDetails = employees
                    .Where(e => conflictingEmployeeIds.Contains(e.Id))
                    .Select(e => $"{e.EmployeeCode}: {e.FirstName} {e.LastName}")
                    .ToList();

                if (conflictingEmployeeDetails.Any())
                {
                    return BadRequest(new
                    {
                        error = true,
                        message = $"The following employees already have goals for the specified appraisal cycle: {string.Join(", ", conflictingEmployeeDetails)}"
                    });
                }
            }

            // Validate shared fields
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle is required" });

            // Validate appraisal cycle existence
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);

            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate each task
            foreach (var task in model.Tasks)
            {
                if (string.IsNullOrEmpty(task.TaskName))
                    return BadRequest(new { error = true, message = "Task Name is required" });

                if (task.Weightage.HasValue && (task.Weightage < 0m || task.Weightage > 100m))
                    return BadRequest(new { error = true, message = "Weightage must be between 0 and 100" });

                if (task.EndDate.HasValue && task.StartDate.HasValue && task.EndDate < task.StartDate)
                    return BadRequest(new { error = true, message = "End date cannot be before start date for task: " + task.TaskName });
            }

            // Validate total weightage (allow 0 or 100)
            var totalWeightage = model.Tasks.Sum(x => x.Weightage ?? 0m);
            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage for tasks must be either 0% or exactly 100%. Current total: {totalWeightage}%"
                });
            }

            // Validate employees existence
            foreach (var empId in model.EmpIds)
            {
                var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                    x => x.Id == empId && !x.IsDelete, token);

                if (!employeeExists)
                {
                    return BadRequest(new { error = true, message = $"Invalid Employee ID: {empId}" });
                }
            }

            // Handle file uploads for tasks
            string folder = "Media/GoalDocuments";
            foreach (var task in model.Tasks)
            {
                if (task.AdminDocumentFile != null)
                {
                    task.AdminDocument = _fileService.FileUploadProcessing(task.AdminDocumentFile, folder);
                }
            }

            // Create GoalEmpDto list
            var goals = new List<GoalEmpDto>();
            foreach (var empId in model.EmpIds)
            {
                foreach (var task in model.Tasks)
                {
                    goals.Add(new GoalEmpDto
                    {
                        Id = null,
                        TaskName = task.TaskName,
                        StartDate = task.StartDate,
                        EndDate = task.EndDate,
                        Weightage = task.Weightage,
                        AppraisalCycleId = model.AppraisalCycleId,
                        EmpId = empId,
                        AdminDocument = task.AdminDocument,
                        AdminExpectation = task.AdminExpectation
                    });
                }
            }

            // Save
            await _unitOfWork.goalEmpRepository.AddOrUpdateRangeAsync(goals, companyId, userId, token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "GoalEmp",
                action: "Create",
                oldValues: null,
                newValues: newDetached,
                changedColumns: $"AppraisalCycleId: {model.AppraisalCycleId ?? "N/A"} | EmployeeIds Count: {model.EmpIds.Count} | Tasks Count: {model.Tasks.Count}"
            );

            return Ok(new { error = false, message = "Goals saved successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while saving goals" });
        }
    }

    //[HttpPost]
    //public async Task<IActionResult> SaveEmpGoal([FromForm] EmpGoalSaveDto model, CancellationToken token)
    //{
    //    if (model == null || !model.Tasks.Any())
    //    {
    //        return BadRequest(new { error = true, message = "Invalid goal data" });
    //    }

    //    var companyId = User.GetCompanyId();
    //    var userId = User.GetUserId();

    //    if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //    {
    //        return BadRequest(new { error = true, message = "Company or user information is missing" });
    //    }

    //    try
    //    {
    //        // Validate shared fields
    //        if (string.IsNullOrEmpty(model.AppraisalCycleId))
    //            return BadRequest(new { error = true, message = "Appraisal Cycle is required" });

    //        if (string.IsNullOrEmpty(model.EmpId))
    //            return BadRequest(new { error = true, message = "Employee ID is required" });

    //        // Validate appraisal cycle existence
    //        var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
    //            x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
    //        if (!cycleExists)
    //        {
    //            return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
    //        }

    //        // Validate employee existence
    //        var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
    //            x => x.Id == model.EmpId && !x.IsDelete, token);
    //        if (!employeeExists)
    //        {
    //            return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
    //        }

    //        // Validate each task
    //        foreach (var task in model.Tasks)
    //        {
    //            if (string.IsNullOrEmpty(task.TaskName))
    //                return BadRequest(new { error = true, message = "Task Name is required" });

    //            if (task.Weightage.HasValue && (task.Weightage < 0m || task.Weightage > 100m))
    //                return BadRequest(new { error = true, message = "Weightage must be between 0 and 100" });

    //            if (task.EndDate.HasValue && task.StartDate.HasValue && task.EndDate < task.StartDate)
    //                return BadRequest(new { error = true, message = "End date cannot be before start date for task: " + task.TaskName });
    //        }

    //        // Validate total weightage (allow 0 or 100)
    //        var totalWeightage = model.Tasks.Sum(x => x.Weightage ?? 0m);

    //        if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
    //        {
    //            return BadRequest(new
    //            {
    //                error = true,
    //                message = $"Total weightage for tasks must be either 0% or exactly 100%. Current total: {totalWeightage}%"
    //            });
    //        }


    //        // Handle file uploads for tasks
    //        string folder = "Media/GoalDocuments";
    //        foreach (var task in model.Tasks)
    //        {
    //            if (task.AdminDocumentFile != null)
    //            {
    //                task.AdminDocument = _fileService.FileUploadProcessing(task.AdminDocumentFile, folder);
    //            }
    //        }

    //        // Fetch existing goals for the employee and appraisal cycle
    //        var existingGoals = await _unitOfWork.goalEmpRepository.GetByConditionAsync(
    //            x => x.EmpId == model.EmpId && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete, token);

    //        // Determine goals to soft delete (those not in the submitted list)
    //        var submittedGoalIds = model.Tasks.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToList();
    //        var goalsToDelete = existingGoals.Where(g => !submittedGoalIds.Contains(g.Id)).ToList();
    //        foreach (var goal in goalsToDelete)
    //        {
    //            await _unitOfWork.goalEmpRepository.RemoveAsync(goal);
    //        }

    //        // Create/Update GoalEmpDto list
    //        var goals = new List<GoalEmpDto>();
    //        foreach (var task in model.Tasks)
    //        {
    //            goals.Add(new GoalEmpDto
    //            {
    //                Id = string.IsNullOrEmpty(task.Id) ? null : task.Id, // Handle null/empty IDs for new tasks
    //                TaskName = task.TaskName,
    //                AdminExpectation = task.AdminExpectation,
    //                StartDate = task.StartDate,
    //                EndDate = task.EndDate,
    //                Weightage = task.Weightage,
    //                Empscore = task.Empscore,
    //                AppraisalCycleId = model.AppraisalCycleId,
    //                EmpId = model.EmpId,
    //                AdminDocument = task.AdminDocument,
    //                Status = task.Status,
    //                Progress = task.Progress

    //            });
    //        }

    //        // Save or Update
    //        await _unitOfWork.goalEmpRepository.AddOrUpdateRangeAsync(goals, companyId, userId, token);

    //        await _unitOfWork.goalEmpRepository.SaveAsync();

    //        return Ok(new { error = false, message = "Employee goals saved/updated successfully" });
    //    }
    //    catch (InvalidOperationException ex)
    //    {
    //        return BadRequest(new { error = true, message = ex.Message });
    //    }
    //    catch (Exception)
    //    {
    //        return StatusCode(500, new { error = true, message = "An error occurred while saving employee goals" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> SaveEmpGoal([FromForm] EmpGoalSaveDto model, CancellationToken token)
    {
        if (model == null || !model.Tasks.Any())
        {
            return BadRequest(new { error = true, message = "Invalid goal data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            bool isUpdate = model.Tasks.Any(t => !string.IsNullOrEmpty(t.Id));

            if (isUpdate)
            {

                var existingGoalsForAudit = await _unitOfWork.goalEmpRepository.GetByConditionAsync(
                    x => x.EmpId == model.EmpId && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete,
                    token);

                // deep copy for old values
                oldDetached = existingGoalsForAudit.Select(g => System.Text.Json.JsonSerializer.Deserialize<object>(
                    System.Text.Json.JsonSerializer.Serialize(g, jsonOptions), jsonOptions
                )).ToList();
            }


            if (string.IsNullOrEmpty(model.AppraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle is required" });

            if (string.IsNullOrEmpty(model.EmpId))
                return BadRequest(new { error = true, message = "Employee ID is required" });

            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);

            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpId && !x.IsDelete, token);

            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
            }

            foreach (var task in model.Tasks)
            {
                if (string.IsNullOrEmpty(task.TaskName))
                    return BadRequest(new { error = true, message = "Task Name is required" });

                if (task.Weightage.HasValue && (task.Weightage < 0m || task.Weightage > 100m))
                    return BadRequest(new { error = true, message = "Weightage must be between 0 and 100" });

                if (task.EndDate.HasValue && task.StartDate.HasValue && task.EndDate < task.StartDate)
                    return BadRequest(new { error = true, message = "End date cannot be before start date for task: " + task.TaskName });
            }

            var totalWeightage = model.Tasks.Sum(x => x.Weightage ?? 0m);
            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage for tasks must be either 0% or exactly 100%. Current total: {totalWeightage}%"
                });
            }

            string folder = "Media/GoalDocuments";
            foreach (var task in model.Tasks)
            {
                if (task.AdminDocumentFile != null)
                {
                    task.AdminDocument = _fileService.FileUploadProcessing(task.AdminDocumentFile, folder);
                }
            }

            var existingGoals = await _unitOfWork.goalEmpRepository.GetByConditionAsync(
                x => x.EmpId == model.EmpId && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete, token);

            var submittedGoalIds = model.Tasks.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToList();
            var goalsToDelete = existingGoals.Where(g => !submittedGoalIds.Contains(g.Id)).ToList();

            foreach (var goal in goalsToDelete)
            {
                await _unitOfWork.goalEmpRepository.RemoveAsync(goal);
            }

            var goals = new List<GoalEmpDto>();
            foreach (var task in model.Tasks)
            {
                goals.Add(new GoalEmpDto
                {
                    Id = string.IsNullOrEmpty(task.Id) ? null : task.Id,
                    TaskName = task.TaskName,
                    AdminExpectation = task.AdminExpectation,
                    StartDate = task.StartDate,
                    EndDate = task.EndDate,
                    Weightage = task.Weightage,
                    Empscore = task.Empscore,
                    AppraisalCycleId = model.AppraisalCycleId,
                    EmpId = model.EmpId,
                    AdminDocument = task.AdminDocument,
                    Status = task.Status,
                    Progress = task.Progress
                });
            }

            await _unitOfWork.goalEmpRepository.AddOrUpdateRangeAsync(goals, companyId, userId, token);


            var newDetached = goals.Select(g => new
            {
                TaskName = g.TaskName,
                StartDate = g.StartDate,
                EndDate = g.EndDate,
                Weightage = g.Weightage,
                AppraisalCycleId = g.AppraisalCycleId,
                EmpId = g.EmpId,
                AdminDocument = g.AdminDocument
            }).ToList();

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "GoalEmp",
                action: isUpdate ? "Update" : "Create",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"AppraisalCycleId: {model.AppraisalCycleId ?? "N/A"} | EmployeeId: {model.EmpId ?? "N/A"} | Tasks Count: {model.Tasks.Count}"
            );

            return Ok(new { error = false, message = "Employee goals saved/updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while saving employee goals" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployeeGoals(string employeeId, string appraisalCycleId, CancellationToken token)
    {
        if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(appraisalCycleId))
        {
            return BadRequest(new { success = false, message = "Employee ID or Appraisal Cycle ID is missing" });
        }

        try
        {
            var goals = await _unitOfWork.goalEmpRepository.GetByConditionAsync(
                x => x.EmpId == employeeId && x.AppraisalCycleId == appraisalCycleId && !x.IsDelete,
                token);

            var goalDtos = goals.Select(g => new
            {
                id = g.Id, // Include the goal ID in the response
                taskName = g.TaskName,
                weightage = g.Weightage,
                startDate = g.StartDate?.ToLocalTime().ToString("dd MMM yyyy"), // Format date for frontend
                endDate = g.EndDate?.ToLocalTime().ToString("dd MMM yyyy"),     // Format date for frontend
                appraisalCycleId = g.AppraisalCycleId,
                empId = g.EmpId,
                progress = g.Progress,
                status = g.Status,
                adminDocument = g.AdminDocument,
                adminExpectation = g.AdminExpectation
            }).ToList();

            return Ok(new { success = true, data = goalDtos });
        }
        catch (Exception)
        {
            return StatusCode(500, new { success = false, message = "Error retrieving employee goals" });
        }
    }


    [HttpGet]
    public async Task<IActionResult> GetKRAsByDesignation(string designationId, CancellationToken token)
    {
        try
        {
            var companyId = User.GetCompanyId(); // or however you fetch it

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "No Company ID found for the current user." });
            }

            var kraList = await _unitOfWork.kraTemplateRepository.GetKRAsByDesignationAsync(designationId, companyId, token);

            if (kraList == null || !kraList.Any())
            {
                return Json(new { success = false, message = "No KRAs found for the specified designation." });
            }

            return Json(new { success = true, data = kraList });
        }
        catch (OperationCanceledException ex)
        {
            throw new Exception(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Error retrieving KRAs: {ex.Message}" });
        }
    }


    [HttpGet]
    public async Task<IActionResult> GetEmployeesByCycle(
     string appraisalCycleId,
     CancellationToken token,
     string fromDate = "",
     string toDate = "",
     int page = 1,
     decimal size = 5,
     string searchquery = "",
     string filterData = null,
     string statusFilter = null)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Ok(new { success = false, message = "No Company ID found.", data = new List<object>() });
            }

            if (string.IsNullOrEmpty(appraisalCycleId))
            {
                return BadRequest(new { success = false, message = "Appraisal Cycle ID is required." });
            }

            // --- Start: Updated Summary Calculation Logic ---
            // Fetch all employees for the cycle (ignoring soft-delete)
            var allEmployeesInCycle = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetByConditionAsync(
                    e => e.AppraisalCycleId == appraisalCycleId && !e.IsDelete,
                    token);

            allEmployeesInCycle ??= new List<AppraisalCycleEmployee>();

            var totalEmployees = allEmployeesInCycle.Count;

            // Finalized employees
            var finalizedCount = allEmployeesInCycle
                .Count(e => e.Status == AppraisalStatus.Finalized);

            // Submitted employees: Completed, UnderReview, Reviewed
            var submittedCount = allEmployeesInCycle
                .Count(e => e.Status == AppraisalStatus.Completed ||
                            e.Status == AppraisalStatus.UnderReview ||
                            e.Status == AppraisalStatus.Reviewed);

            // Not submitted employees: Any status that is not submitted or finalized
            var notSubmittedCount = allEmployeesInCycle
                .Count(e => e.Status != AppraisalStatus.Completed &&
                            e.Status != AppraisalStatus.UnderReview &&
                            e.Status != AppraisalStatus.Reviewed &&
                            e.Status != AppraisalStatus.Finalized);

            // --- End: Updated Summary Calculation Logic ---

            // Parse filter data if provided
            Dictionary<string, FilterDTO.FilterField> filters = null;
            if (!string.IsNullOrEmpty(filterData))
            {
                try
                {
                    filters = JsonSerializer.Deserialize<Dictionary<string, FilterDTO.FilterField>>(
                        filterData,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                catch (JsonException ex)
                {
                    return BadRequest(new { success = false, message = "Invalid filter format: " + ex.Message });
                }
            }

            // Get cycle name/code
            var appraisalCycle = await _unitOfWork.appraisalCycleRepository
                .Single(ac => ac.Id == appraisalCycleId && !ac.IsDelete);

            var cycleName = appraisalCycle?.CycleName ?? "N/A";
            var cycleCode = appraisalCycle?.CycleCode ?? "N/A";

            // Paginated & filtered list for the table
            var employeeList = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetEmployeesByCycleAsync(
                    appraisalCycleId, searchquery, companyId, token, page, (int)size, filters, statusFilter);

            employeeList ??= new List<AppraisalEmployeeListDTO>();

            var totalRecordCount = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetEmployeesByCycleTotalCountAsync(
                    appraisalCycleId, searchquery, companyId, token, filters, statusFilter);

            var pageCount = size > 0 ? (int)Math.Ceiling((decimal)totalRecordCount / size) : 0;

            return Ok(new
            {
                success = true,
                data = employeeList,
                last_page = pageCount,
                totalRecordCount,
                pageCount,
                cycleName,
                cycleCode,

                // New summary fields
                totalEmployees,
                finalizedCount,
                submittedCount,
                notSubmittedCount
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetEmployeesByCycle: {ex.Message}\nStackTrace: {ex.StackTrace}");
            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while fetching employee data: " + ex.Message
            });
        }
    }


    [HttpGet]
    public async Task<IActionResult> GetModuleConfigsByAppraisalCycleId(string appraisalCycleId, CancellationToken token)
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

            if (string.IsNullOrEmpty(appraisalCycleId))
            {
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });
            }

            var moduleConfigs = await _unitOfWork.appraisalCycleModuleConfigRepository
                .GetModuleConfigsByAppraisalCycleIdAsync(appraisalCycleId, companyId, token);

            if (moduleConfigs == null || !moduleConfigs.Any())
            {
                return NotFound(new { error = true, message = "No module configurations found for the specified appraisal cycle" });
            }

            return Ok(new
            {
                success = true,
                data = moduleConfigs
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }


    //[HttpPost]
    //[Route("SaveKPIMaster")]
    //public async Task<IActionResult> SaveKPIMaster([FromBody] KPIMaster model, CancellationToken token)
    //{
    //    if (model == null)
    //    {
    //        return BadRequest(new { error = true, message = "Invalid KPI Master data" });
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

    //        // Validate model
    //        if (string.IsNullOrEmpty(model.Name))
    //        {
    //            return BadRequest(new { error = true, message = "KPI Name is required" });
    //        }
    //        if (model.Name.Length > 200)
    //        {
    //            return BadRequest(new { error = true, message = "KPI Name cannot exceed 200 characters" });
    //        }

    //        // Check for duplicate KPI Name within the same company
    //        var existingKPIMaster = await _unitOfWork.kpiMasterRepository.SingleOrDefaultAsync(
    //            s => s,
    //            token,
    //            predicate: s =>
    //                s.CompanyId == companyId &&
    //                s.Name.ToLower() == model.Name.ToLower() &&
    //                s.Id != model.Id // Exclude the current KPI master when updating
    //        );

    //        if (existingKPIMaster != null)
    //        {
    //            return BadRequest(new { error = true, message = "A KPI Master with this name already exists in the company" });
    //        }

    //        // Set CompanyId and CreatedByUserId
    //        model.CompanyId = companyId;
    //        model.CreatedByUserId = userId;

    //        // Set default IsActive if null
    //        model.IsActive ??= true;

    //        if (!string.IsNullOrEmpty(model.Id))
    //        {
    //            // Update existing entry
    //            await _unitOfWork.kpiMasterRepository.EditAsync(model);
    //            await _unitOfWork.SaveAsync(token);
    //            return Ok(new { error = false, message = "Updated successfully" });
    //        }
    //        else
    //        {
    //            // Create new entry
    //            model.Id = Guid.NewGuid().ToString();
    //            await _unitOfWork.kpiMasterRepository.AddAsync(model);
    //            await _unitOfWork.SaveAsync(token);
    //            return Ok(new { error = false, message = "Saved successfully" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log the exception if necessary
    //        return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
    //    }
    //}


    [HttpPost]
    [Route("SaveKPIMaster")]
    public async Task<IActionResult> SaveKPIMaster([FromBody] KPIMaster model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid KPI Master data" });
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

            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            bool isUpdate = !string.IsNullOrEmpty(model.Id);

            KPIMaster entityToSave;

            if (isUpdate)
            {
                // Update case — existing KPI master 
                var existingKPI = await _unitOfWork.kpiMasterRepository.GetByIdAsync(model.Id, token);
                if (existingKPI == null)
                {
                    return NotFound(new { error = true, message = "KPI Master not found" });
                }

                // old values capture (deep copy)
                oldDetached = System.Text.Json.JsonSerializer.Deserialize<KPIMaster>(
                    System.Text.Json.JsonSerializer.Serialize(existingKPI, jsonOptions), jsonOptions
                );

                // Existing entity-
                entityToSave = existingKPI;

                // Update properties from incoming model
                entityToSave.Name = model.Name;
                entityToSave.IsActive = model.IsActive ?? true;
                entityToSave.UpdateByUserId = userId;
                entityToSave.DateUpdated = DateTime.UtcNow;
                
            }
            else
            {
                // Create new entry
                model.Id = Guid.NewGuid().ToString();
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;
                model.IsActive ??= true;
                entityToSave = model;
            }

            // Validate model
            if (string.IsNullOrEmpty(entityToSave.Name))
            {
                return BadRequest(new { error = true, message = "KPI Name is required" });
            }
            if (entityToSave.Name.Length > 200)
            {
                return BadRequest(new { error = true, message = "KPI Name cannot exceed 200 characters" });
            }

            // Check for duplicate KPI Name within the same company
            var existingKPIMaster = await _unitOfWork.kpiMasterRepository.SingleOrDefaultAsync(
                s => s,
                token,
                predicate: s =>
                    s.CompanyId == companyId &&
                    s.Name.ToLower() == entityToSave.Name.ToLower() &&
                    s.Id != entityToSave.Id // Exclude the current KPI master when updating
            );

            if (existingKPIMaster != null)
            {
                return BadRequest(new { error = true, message = "A KPI Master with this name already exists in the company" });
            }

            if (isUpdate)
            {
                await _unitOfWork.kpiMasterRepository.EditAsync(entityToSave);
            }
            else
            {
                await _unitOfWork.kpiMasterRepository.AddAsync(entityToSave);
            }

            await _unitOfWork.SaveAsync(token);

            
            var newDetached = System.Text.Json.JsonSerializer.Deserialize<KPIMaster>(
                System.Text.Json.JsonSerializer.Serialize(entityToSave, jsonOptions), jsonOptions
            );

            // Audit log insert
            await InsertIntoAuditLog(
                tableName: "KPIMaster",
                action: isUpdate ? "Update" : "Create",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"KPIId: {entityToSave.Id ?? "N/A"} | Name: {entityToSave.Name ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
            );

            return Ok(new { error = false, message = isUpdate ? "Updated successfully" : "Saved successfully" });
        }
        catch (Exception ex)
        {
            // Log the exception if necessary
            return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
        }
    }


    [HttpGet]
    [Route("GetKPIMasterList")]
    [AllowAnonymous]
    public async Task<JsonResult> GetKPIMasterList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

            var kpiMasterList = await _unitOfWork.kpiMasterRepository.GetKPIMasterListAsync(searchquery, companyId, token, page, (int)size);

            if (kpiMasterList == null || !kpiMasterList.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No KPI masters found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.kpiMasterRepository.GetTotalKPIMasterCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = kpiMasterList,
                totalRecordCount = totalRecordCount,
                pageCount = pageCount
            });
        }
        catch (OperationCanceledException)
        {
            return Json(new
            {
                success = false,
                message = "Operation was canceled."
            });
        }
        catch (Exception)
        {
            return Json(new
            {
                success = false,
                message = "An error occurred while retrieving the KPI Master list."
            });
        }
    }

    //[HttpGet]
    //[Route("DeleteKPIMaster")]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteKPIMaster(string kpiMasterId, CancellationToken token)
    //{
    //    try
    //    {
    //        if (string.IsNullOrEmpty(kpiMasterId))
    //        {
    //            return BadRequest(new { success = "0", msg = "KPI Master ID is required" });
    //        }

    //        var companyId = User.GetCompanyId();
    //        if (string.IsNullOrEmpty(companyId))
    //        {
    //            return BadRequest(new { success = "0", msg = "CompanyId is missing" });
    //        }

    //        var kpiMaster = await _unitOfWork.kpiMasterRepository.SingleOrDefaultAsync(
    //            s => s,
    //            token,
    //            predicate: s => s.Id == kpiMasterId && s.CompanyId == companyId
    //        );

    //        if (kpiMaster == null)
    //        {
    //            return BadRequest(new { success = "0", msg = "KPI Master not found" });
    //        }

    //        await _unitOfWork.kpiMasterRepository.SoftDeleteAsync(kpiMasterId);
    //        await _unitOfWork.SaveAsync(token);
    //        return Ok(new { success = "1", msg = "Deleted Successfully" });
    //    }
    //    catch (Exception)
    //    {
    //        return StatusCode(500, new { success = "0", msg = "An error occurred while deleting the KPI Master." });
    //    }
    //}

    [HttpGet]
    [Route("DeleteKPIMaster")]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteKPIMaster(string kpiMasterId, CancellationToken token)
    {
        try
        {
            if (string.IsNullOrEmpty(kpiMasterId))
            {
                return BadRequest(new { success = "0", msg = "KPI Master ID is required" });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { success = "0", msg = "CompanyId is missing" });
            }

            // Fetch the existing KPI master for audit
            var existingKpi = await _unitOfWork.kpiMasterRepository.GetByIdAsync(kpiMasterId, token);
            if (existingKpi == null || existingKpi.CompanyId != companyId)
            {
                return BadRequest(new { success = "0", msg = "KPI Master not found" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(existingKpi, jsonOptions), jsonOptions
            );

            
            await _unitOfWork.kpiMasterRepository.SoftDeleteAsync(kpiMasterId);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "KpiMaster",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"KpiId: {kpiMasterId} | KpiName: {existingKpi.Name ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
            );

            return Ok(new { success = "1", msg = "Deleted Successfully" });
        }
        catch (Exception)
        {
            return StatusCode(500, new { success = "0", msg = "An error occurred while deleting the KPI Master." });
        }
    }






    [AllowAnonymous]
    public async Task<JsonResult> GetKPITemplates(string designationId, CancellationToken token)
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

            var kpiTemplates = await _unitOfWork.kpiTemplateRepository.GetKPITemplatesAsync(designationId, token);

            if (kpiTemplates == null || !kpiTemplates.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No KPI templates found for the specified Designation ID."
                });
            }

            return Json(new
            {
                success = true,
                data = kpiTemplates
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

    [AllowAnonymous]
    public async Task<JsonResult> GetKPITemplatesByDesignation(CancellationToken token, string searchquery = "", int page = 1, decimal size = 5)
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

            var kpiTemplatesGrouped = await _unitOfWork.kpiTemplateRepository.GetKPITemplatesByDesignationAsync(searchquery, companyId, token, page, (int)size);
            if (kpiTemplatesGrouped == null || !kpiTemplatesGrouped.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No KPI templates found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.kpiTemplateRepository.GetTotalKPIRecordCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = kpiTemplatesGrouped,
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
    //[HttpPost]
    // public async Task<IActionResult> SaveKPITemplates([FromForm] SaveKPITemplatesModel model, CancellationToken token)
    // {
    //     if (model == null || model.kPITemplates == null || !model.kPITemplates.Any())
    //     {
    //         return BadRequest(new { error = true, message = "Invalid KPI template data" });
    //     }

    //     try
    //     {
    //         // Retrieve company and user information
    //         string companyId = User.GetCompanyId();
    //         string userId = User.GetUserId();

    //         if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //         {
    //             return BadRequest(new { error = true, message = "Company or user information is missing" });
    //         }

    //         var designationId = model.kPITemplates.FirstOrDefault()?.DesignationId;
    //         if (string.IsNullOrEmpty(designationId))
    //         {
    //             return BadRequest(new { error = true, message = "Designation ID is required" });
    //         }

    //         // File upload validation (before processing templates)
    //         string folder = "Media/KPITemplates";
    //         const long maxSize = 10 * 1024 * 1024; // 10MB

    //         foreach (var kpiTemplateDto in model.kPITemplates)
    //         {
    //             if (kpiTemplateDto.DocumentFile != null && kpiTemplateDto.DocumentFile.Length > 0)
    //             {
    //                 if (kpiTemplateDto.DocumentFile.Length > maxSize)
    //                 {
    //                     var kpiName = (await _unitOfWork.kpiMasterRepository.GetByIdAsync(kpiTemplateDto.KPIId, token))?.Name ?? kpiTemplateDto.KPIId;
    //                     return BadRequest(new { error = true, message = $"File for KPI '{kpiName}' exceeds 10MB" });
    //                 }

    //                 // Upload file
    //                 kpiTemplateDto.AdminDocuments = _fileService.FileUploadProcessing(kpiTemplateDto.DocumentFile, folder);
    //             }
    //         }

    //         // Validate total weightage
    //         // === NEW: Total Weightage must be 100% OR 0% ONLY ===
    //         decimal totalWeightage = model.kPITemplates.Sum(t => t.Weightage ?? 0);

    //         if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
    //         {
    //             return BadRequest(new
    //             {
    //                 error = true,
    //                 message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
    //             });
    //         }

    //         // Check if templates already exist for create mode
    //         if (model.mode?.ToLower() == "create")
    //         {
    //             bool templatesExist = await _unitOfWork.kpiTemplateRepository.AnyAsync(
    //                 t => t.DesignationId == designationId && t.CompanyId == companyId && !t.IsDelete, token);

    //             if (templatesExist)
    //             {
    //                 return BadRequest(new { error = true, message = "A KPI template already exists for this designation. Please edit the existing template." });
    //             }
    //         }

    //         // Get existing templates for this designation
    //         var existingTemplates = await _unitOfWork.kpiTemplateRepository.GetByConditionAsync(
    //             t => t.DesignationId == designationId && t.CompanyId == companyId && !t.IsDelete, token);

    //         var submittedIds = model.kPITemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

    //         // Process new and updated templates
    //         foreach (var kpiTemplateDto in model.kPITemplates)
    //         {
    //             // Validate required fields
    //             if (string.IsNullOrEmpty(kpiTemplateDto.KPIId))
    //             {
    //                 return BadRequest(new { error = true, message = "KPI ID is required." });
    //             }
    //             if (string.IsNullOrEmpty(kpiTemplateDto.DesignationId))
    //             {
    //                 return BadRequest(new { error = true, message = "Designation ID is required." });
    //             }
    //             if (!kpiTemplateDto.Weightage.HasValue || kpiTemplateDto.Weightage < 0)
    //             {
    //                 return BadRequest(new { error = true, message = "Weightage must be equal greater than 0." });
    //             }
    //             if (!kpiTemplateDto.DefaultTarget.HasValue || kpiTemplateDto.DefaultTarget <= 0)
    //             {
    //                 return BadRequest(new { error = true, message = "Target is required and must be greater than 0." });
    //             }
    //             if (!string.IsNullOrEmpty(kpiTemplateDto.Unit) && kpiTemplateDto.Unit.Length > 50)
    //             {
    //                 return BadRequest(new { error = true, message = "Unit cannot exceed 50 characters." });
    //             }

    //             bool isNew = string.IsNullOrEmpty(kpiTemplateDto.Id);

    //             // Map KPITemplateDto to KPITemplate entity
    //             var kpiTemplate = new KPITemplate
    //             {
    //                 Id = isNew ? Guid.NewGuid().ToString() : kpiTemplateDto.Id,
    //                 KPIId = kpiTemplateDto.KPIId,
    //                 KRAId = kpiTemplateDto.KRAId,
    //                 Unit = kpiTemplateDto.Unit,
    //                 Weightage = kpiTemplateDto.Weightage ?? 0,
    //                 DefaultTarget = kpiTemplateDto.DefaultTarget ?? 0,
    //                 AppraisalCycleId = kpiTemplateDto.AppraisalCycleId,
    //                 DesignationId = designationId,
    //                 AdminDocument = kpiTemplateDto.AdminDocuments,
    //                 AdminComments = kpiTemplateDto.AdminComments,
    //                 FilePath = kpiTemplateDto.AdminDocuments, // Same as AdminDocument for consistency
    //                 CompanyId = companyId,
    //                 CreatedByUserId = userId,
    //                 DateAdded = DateTime.UtcNow,
    //                 DateUpdated = DateTime.UtcNow,
    //                 IsActive = true,
    //                 ActivationDate = DateTime.UtcNow,
    //                 DeactivationDate = null
    //             };

    //             if (isNew)
    //             {
    //                 // Check for duplicate KPIId within the same DesignationId and AppraisalCycleId
    //                 bool kpiExists = await _unitOfWork.kpiTemplateRepository.AnyAsync(
    //                     x => x.DesignationId == designationId &&
    //                          x.KPIId == kpiTemplate.KPIId &&
    //                          x.AppraisalCycleId == kpiTemplate.AppraisalCycleId &&
    //                          x.CompanyId == companyId && !x.IsDelete, token);

    //                 if (kpiExists)
    //                 {
    //                     var kpiName = (await _unitOfWork.kpiMasterRepository.GetByIdAsync(kpiTemplate.KPIId, token))?.Name ?? kpiTemplate.KPIId;
    //                     return BadRequest(new { error = true, message = $"Duplicate KPI '{kpiName}' found for designation" });
    //                 }

    //                 await _unitOfWork.kpiTemplateRepository.AddAsync(kpiTemplate);
    //             }
    //             else
    //             {
    //                 // Fetch existing template
    //                 var existingTemplate = await _unitOfWork.kpiTemplateRepository.GetByIdAsync(kpiTemplateDto.Id, token);
    //                 if (existingTemplate == null)
    //                 {
    //                     return BadRequest(new { error = true, message = $"KPI template with ID '{kpiTemplateDto.Id}' not found." });
    //                 }

    //                 // Check for duplicate KPIId if changed
    //                 if (existingTemplate.KPIId != kpiTemplate.KPIId || existingTemplate.AppraisalCycleId != kpiTemplate.AppraisalCycleId)
    //                 {
    //                     bool kpiExists = await _unitOfWork.kpiTemplateRepository.AnyAsync(
    //                         x => x.DesignationId == designationId &&
    //                              x.KPIId == kpiTemplate.KPIId &&
    //                              x.AppraisalCycleId == kpiTemplate.AppraisalCycleId &&
    //                              x.CompanyId == companyId &&
    //                              x.Id != kpiTemplateDto.Id && !x.IsDelete, token);

    //                     if (kpiExists)
    //                     {
    //                         var kpiName = (await _unitOfWork.kpiMasterRepository.GetByIdAsync(kpiTemplate.KPIId, token))?.Name ?? kpiTemplate.KPIId;
    //                         return BadRequest(new { error = true, message = $"Duplicate KPI '{kpiName}' found for designation" });
    //                     }
    //                 }

    //                 // Update fields
    //                 existingTemplate.KPIId = kpiTemplate.KPIId;
    //                 existingTemplate.KRAId = kpiTemplate.KRAId;
    //                 existingTemplate.Unit = kpiTemplate.Unit;
    //                 existingTemplate.Weightage = kpiTemplate.Weightage;
    //                 existingTemplate.DefaultTarget = kpiTemplate.DefaultTarget;
    //                 existingTemplate.AppraisalCycleId = kpiTemplate.AppraisalCycleId;
    //                 existingTemplate.DesignationId = designationId;
    //                 existingTemplate.AdminComments = kpiTemplate.AdminComments;
    //                 existingTemplate.AdminDocument = kpiTemplate.AdminDocument ?? existingTemplate.AdminDocument;
    //                 existingTemplate.FilePath = kpiTemplate.FilePath ?? existingTemplate.FilePath;
    //                 existingTemplate.UpdateByUserId = userId;
    //                 existingTemplate.DateUpdated = DateTime.UtcNow;
    //                 existingTemplate.IsActive = true;
    //                 existingTemplate.ActivationDate = DateTime.UtcNow;

    //                 await _unitOfWork.kpiTemplateRepository.EditAsync(existingTemplate);
    //             }
    //         }

    //         // Delete templates that are no longer in the request (soft delete)
    //         if (existingTemplates != null && existingTemplates.Any())
    //         {
    //             var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();

    //             foreach (var templateToDelete in templatesToDelete)
    //             {
    //                 await _unitOfWork.kpiTemplateRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
    //             }
    //         }

    //         // Save changes to the database
    //         await _unitOfWork.kpiTemplateRepository.SaveAsync();

    //         return Ok(new { error = false, message = "KPI templates saved successfully" });
    //     }
    //     catch (InvalidOperationException ex)
    //     {
    //         return BadRequest(new { error = true, message = ex.Message });
    //     }
    //     catch (Exception ex)
    //     {
    //         return StatusCode(500, new { error = true, message = $"An error occurred while saving KPI templates: {ex.Message}" });
    //     }
    // }

    [HttpPost]
    public async Task<IActionResult> SaveKPITemplates([FromForm] SaveKPITemplatesModel model, CancellationToken token)
    {
        if (model == null || model.kPITemplates == null || !model.kPITemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid KPI template data" });
        }

        try
        {
            // Audit logging setup — আগের সব action-এর মতোই
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // নতুন values capture (যেহেতু এটা নতুন/updated KPI templates)
            var newDetached = model.kPITemplates.Select(t => new
            {
                KPIId = t.KPIId,
                DesignationId = t.DesignationId,
                Weightage = t.Weightage,
                DefaultTarget = t.DefaultTarget,
                Unit = t.Unit
            }).ToList();

            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { error = true, message = "Company or user information is missing" });
            }

            var designationId = model.kPITemplates.FirstOrDefault()?.DesignationId;
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { error = true, message = "Designation ID is required" });
            }

            // File upload validation (before processing templates)
            string folder = "Media/KPITemplates";
            const long maxSize = 10 * 1024 * 1024; // 10MB

            foreach (var kpiTemplateDto in model.kPITemplates)
            {
                if (kpiTemplateDto.DocumentFile != null && kpiTemplateDto.DocumentFile.Length > 0)
                {
                    if (kpiTemplateDto.DocumentFile.Length > maxSize)
                    {
                        var kpiName = (await _unitOfWork.kpiMasterRepository.GetByIdAsync(kpiTemplateDto.KPIId, token))?.Name ?? kpiTemplateDto.KPIId;
                        return BadRequest(new { error = true, message = $"File for KPI '{kpiName}' exceeds 10MB" });
                    }

                    // Upload file
                    kpiTemplateDto.AdminDocuments = _fileService.FileUploadProcessing(kpiTemplateDto.DocumentFile, folder);
                }
            }

            // Validate total weightage
            decimal totalWeightage = model.kPITemplates.Sum(t => t.Weightage ?? 0);

            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
                });
            }

            // Check if templates already exist for create mode
            if (model.mode?.ToLower() == "create")
            {
                bool templatesExist = await _unitOfWork.kpiTemplateRepository.AnyAsync(
                    t => t.DesignationId == designationId && t.CompanyId == companyId && !t.IsDelete, token);

                if (templatesExist)
                {
                    return BadRequest(new { error = true, message = "A KPI template already exists for this designation. Please edit the existing template." });
                }
            }

            // Get existing templates for this designation
            var existingTemplates = await _unitOfWork.kpiTemplateRepository.GetByConditionAsync(
                t => t.DesignationId == designationId && t.CompanyId == companyId && !t.IsDelete, token);

            var submittedIds = model.kPITemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

            // Process new and updated templates
            foreach (var kpiTemplateDto in model.kPITemplates)
            {
                // Validate required fields
                if (string.IsNullOrEmpty(kpiTemplateDto.KPIId))
                {
                    return BadRequest(new { error = true, message = "KPI ID is required." });
                }

                if (string.IsNullOrEmpty(kpiTemplateDto.DesignationId))
                {
                    return BadRequest(new { error = true, message = "Designation ID is required." });
                }

                if (!kpiTemplateDto.Weightage.HasValue || kpiTemplateDto.Weightage < 0)
                {
                    return BadRequest(new { error = true, message = "Weightage must be equal greater than 0." });
                }

                if (!kpiTemplateDto.DefaultTarget.HasValue || kpiTemplateDto.DefaultTarget <= 0)
                {
                    return BadRequest(new { error = true, message = "Target is required and must be greater than 0." });
                }

                if (!string.IsNullOrEmpty(kpiTemplateDto.Unit) && kpiTemplateDto.Unit.Length > 50)
                {
                    return BadRequest(new { error = true, message = "Unit cannot exceed 50 characters." });
                }

                bool isNew = string.IsNullOrEmpty(kpiTemplateDto.Id);

                // Map KPITemplateDto to KPITemplate entity
                var kpiTemplate = new KPITemplate
                {
                    Id = isNew ? Guid.NewGuid().ToString() : kpiTemplateDto.Id,
                    KPIId = kpiTemplateDto.KPIId,
                    KRAId = kpiTemplateDto.KRAId,
                    Unit = kpiTemplateDto.Unit,
                    Weightage = kpiTemplateDto.Weightage ?? 0,
                    DefaultTarget = kpiTemplateDto.DefaultTarget ?? 0,
                    AppraisalCycleId = kpiTemplateDto.AppraisalCycleId,
                    DesignationId = designationId,
                    AdminDocument = kpiTemplateDto.AdminDocuments,
                    AdminComments = kpiTemplateDto.AdminComments,
                    FilePath = kpiTemplateDto.AdminDocuments, // Same as AdminDocument for consistency
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    IsActive = true,
                    ActivationDate = DateTime.UtcNow,
                    DeactivationDate = null
                };

                if (isNew)
                {
                    // Check for duplicate KPIId within the same DesignationId and AppraisalCycleId
                    bool kpiExists = await _unitOfWork.kpiTemplateRepository.AnyAsync(
                        x => x.DesignationId == designationId &&
                             x.KPIId == kpiTemplate.KPIId &&
                             x.AppraisalCycleId == kpiTemplate.AppraisalCycleId &&
                             x.CompanyId == companyId && !x.IsDelete, token);

                    if (kpiExists)
                    {
                        var kpiName = (await _unitOfWork.kpiMasterRepository.GetByIdAsync(kpiTemplate.KPIId, token))?.Name ?? kpiTemplate.KPIId;
                        return BadRequest(new { error = true, message = $"Duplicate KPI '{kpiName}' found for designation" });
                    }

                    await _unitOfWork.kpiTemplateRepository.AddAsync(kpiTemplate);
                }
                else
                {
                    // Fetch existing template
                    var existingTemplate = await _unitOfWork.kpiTemplateRepository.GetByIdAsync(kpiTemplateDto.Id, token);
                    if (existingTemplate == null)
                    {
                        return BadRequest(new { error = true, message = $"KPI template with ID '{kpiTemplateDto.Id}' not found." });
                    }

                    // Check for duplicate KPIId if changed
                    if (existingTemplate.KPIId != kpiTemplate.KPIId || existingTemplate.AppraisalCycleId != kpiTemplate.AppraisalCycleId)
                    {
                        bool kpiExists = await _unitOfWork.kpiTemplateRepository.AnyAsync(
                            x => x.DesignationId == designationId &&
                                 x.KPIId == kpiTemplate.KPIId &&
                                 x.AppraisalCycleId == kpiTemplate.AppraisalCycleId &&
                                 x.CompanyId == companyId &&
                                 x.Id != kpiTemplateDto.Id && !x.IsDelete, token);

                        if (kpiExists)
                        {
                            var kpiName = (await _unitOfWork.kpiMasterRepository.GetByIdAsync(kpiTemplate.KPIId, token))?.Name ?? kpiTemplate.KPIId;
                            return BadRequest(new { error = true, message = $"Duplicate KPI '{kpiName}' found for designation" });
                        }
                    }

                    // Update fields
                    existingTemplate.KPIId = kpiTemplate.KPIId;
                    existingTemplate.KRAId = kpiTemplate.KRAId;
                    existingTemplate.Unit = kpiTemplate.Unit;
                    existingTemplate.Weightage = kpiTemplate.Weightage;
                    existingTemplate.DefaultTarget = kpiTemplate.DefaultTarget;
                    existingTemplate.AppraisalCycleId = kpiTemplate.AppraisalCycleId;
                    existingTemplate.DesignationId = designationId;
                    existingTemplate.AdminComments = kpiTemplate.AdminComments;
                    existingTemplate.AdminDocument = kpiTemplate.AdminDocument ?? existingTemplate.AdminDocument;
                    existingTemplate.FilePath = kpiTemplate.FilePath ?? existingTemplate.FilePath;
                    existingTemplate.UpdateByUserId = userId;
                    existingTemplate.DateUpdated = DateTime.UtcNow;
                    existingTemplate.IsActive = true;
                    existingTemplate.ActivationDate = DateTime.UtcNow;

                    await _unitOfWork.kpiTemplateRepository.EditAsync(existingTemplate);
                }
            }

            // Delete templates that are no longer in the request (soft delete)
            if (existingTemplates != null && existingTemplates.Any())
            {
                var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();

                foreach (var templateToDelete in templatesToDelete)
                {
                    await _unitOfWork.kpiTemplateRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
                }
            }

            // Save changes to the database
            await _unitOfWork.kpiTemplateRepository.SaveAsync();

            // Audit log insert — আগের স্টাইলে (Create/Update)
            await InsertIntoAuditLog(
                tableName: "KPITemplate",
                action: model.mode?.ToLower() == "create" ? "Create" : "Update",
                oldValues: null,
                newValues: newDetached,
                changedColumns: $"DesignationId: {designationId ?? "N/A"} | Templates Count: {model.kPITemplates.Count}"
            );

            return Ok(new { error = false, message = "KPI templates saved successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred while saving KPI templates: {ex.Message}" });
        }
    }

    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteKPITemplatesByDesignationId(string designationId, CancellationToken token)
    //{
    //    try
    //    {
    //        // Ensure the designation ID is valid and provided
    //        if (string.IsNullOrEmpty(designationId))
    //        {
    //            return BadRequest(new { success = false, msg = "Designation ID is required" });
    //        }

    //        // Get all KPI templates for the given designationId
    //        var kpiTemplates = await _unitOfWork.kpiTemplateRepository.GetKPITemplatesByDesignationIdAsync(designationId, token);

    //        // If no KPI templates are found, return an error message
    //        if (kpiTemplates == null || !kpiTemplates.Any())
    //        {
    //            return NotFound(new { success = false, msg = "No KPI templates found for the specified designation" });
    //        }

    //        // Remove all KPI templates for the given designationId
    //        await _unitOfWork.kpiTemplateRepository.RemoveRangeAsync(kpiTemplates);
    //        await _unitOfWork.SaveAsync(token);

    //        return Ok(new { success = true, msg = "All KPI templates under the designation have been deleted successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { success = false, msg = "An error occurred while deleting the KPI templates", error = ex.Message });
    //    }
    //}

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteKPITemplatesByDesignationId(string designationId, CancellationToken token)
    {
        try
        {
            // Ensure the designation ID is valid and provided
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { success = false, msg = "Designation ID is required" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // Get all KPI templates for the given designationId (for audit old values)
            var kpiTemplates = await _unitOfWork.kpiTemplateRepository.GetKPITemplatesByDesignationIdAsync(designationId, token);

            // If no KPI templates are found, return an error message
            if (kpiTemplates == null || !kpiTemplates.Any())
            {
                return NotFound(new { success = false, msg = "No KPI templates found for the specified designation" });
            }

            // old values capture (deep copy of all templates being deleted)
            var oldDetached = kpiTemplates.Select(t => System.Text.Json.JsonSerializer.Deserialize<KPITemplate>(
                System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
            )).ToList();

            // Remove all KPI templates for the given designationId
            await _unitOfWork.kpiTemplateRepository.RemoveRangeAsync(kpiTemplates);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "KPITemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"DesignationId: {designationId} | Templates Count: {kpiTemplates.Count()}"
            );

            return Ok(new { success = true, msg = "All KPI templates under the designation have been deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, msg = "An error occurred while deleting the KPI templates", error = ex.Message });
        }
    }

    //[HttpDelete]
    //public async Task<IActionResult> DeleteKPITemplate(string id, CancellationToken token)
    //{
    //    try
    //    {
    //        if (string.IsNullOrEmpty(id))
    //        {
    //            return BadRequest(new { success = false, message = "Invalid KPI template ID." });
    //        }

    //        var companyId = User.GetCompanyId();
    //        if (string.IsNullOrEmpty(companyId))
    //        {
    //            return Unauthorized(new { success = false, message = "No Company ID found for the current user." });
    //        }

    //        var kpiTemplate = await _unitOfWork.kpiTemplateRepository.GetByIdAsync(id, token);
    //        if (kpiTemplate == null || kpiTemplate.CompanyId != companyId)
    //        {
    //            return NotFound(new { success = false, message = "KPI template not found or you do not have permission to delete it." });
    //        }

    //        await _unitOfWork.kpiTemplateRepository.RemoveAsync(id);
    //        await _unitOfWork.SaveAsync(token);

    //        return Ok(new { success = true, message = "KPI template deleted successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { success = false, message = $"Error deleting KPI template: {ex.Message}" });
    //    }
    //}
    [HttpDelete]
    public async Task<IActionResult> DeleteKPITemplate(string id, CancellationToken token)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { success = false, message = "Invalid KPI template ID." });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Unauthorized(new { success = false, message = "No Company ID found for the current user." });
            }

            // Fetch the existing KPI template for audit
            var kpiTemplate = await _unitOfWork.kpiTemplateRepository.GetByIdAsync(id, token);
            if (kpiTemplate == null || kpiTemplate.CompanyId != companyId)
            {
                return NotFound(new { success = false, message = "KPI template not found or you do not have permission to delete it." });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<KPITemplate>(
                System.Text.Json.JsonSerializer.Serialize(kpiTemplate, jsonOptions), jsonOptions
            );


            await _unitOfWork.kpiTemplateRepository.RemoveAsync(id);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "KPITemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"KPIId: {kpiTemplate.KPIId ?? "N/A"} | DesignationId: {kpiTemplate.DesignationId ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
            );

            return Ok(new { success = true, message = "KPI template deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Error deleting KPI template: {ex.Message}" });
        }
    }



    //[HttpPost]
    //public async Task<IActionResult> SaveSummaryQuestionnaire([FromBody] SummaryQuestionnaire model, CancellationToken token)
    //{
    //    if (model == null)
    //    {
    //        return BadRequest(new { error = true, message = "Invalid Summary Questionnaire data" });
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


    //        // Check for duplicate QuestionText and CreatedBy within the same company
    //        var existingSummaryQuestionnaire = await _unitOfWork.summaryQuestionnaireRepository.SingleOrDefaultAsync(
    //            s => s,
    //            token,
    //            predicate: s =>
    //                s.CompanyId == companyId &&
    //                s.QuestionText.ToLower() == model.QuestionText.ToLower() &&
    //                s.Id != model.Id // Exclude the current questionnaire when updating
    //        );

    //        if (existingSummaryQuestionnaire != null)
    //        {
    //            return BadRequest(new { error = true, message = "A summary questionnaire with this question text and created by already exists in the company" });
    //        }

    //        // Set CompanyId and CreatedByUserId
    //        model.CompanyId = companyId;
    //        model.CreatedByUserId = userId;

    //        if (!string.IsNullOrEmpty(model.Id))
    //        {
    //            // Update existing entry
    //            await _unitOfWork.summaryQuestionnaireRepository.EditAsync(model);
    //            await _unitOfWork.SaveAsync(token);
    //            return Ok(new { error = false, message = "Updated successfully" });
    //        }
    //        else
    //        {
    //            // Create new entry
    //            model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
    //            await _unitOfWork.summaryQuestionnaireRepository.AddAsync(model);
    //            await _unitOfWork.SaveAsync(token);
    //            return Ok(new { error = false, message = "Saved successfully" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log the exception if necessary
    //        return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
    //    }
    //}


    [HttpPost]
    public async Task<IActionResult> SaveSummaryQuestionnaire([FromBody] SummaryQuestionnaire model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid Summary Questionnaire data" });
        }

        try
        {
            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;
            bool isUpdate = !string.IsNullOrEmpty(model.Id);

            SummaryQuestionnaire entityToSave;

            if (isUpdate)
            {
                // Update case — existing record 
                var existing = await _unitOfWork.summaryQuestionnaireRepository.GetByIdAsync(model.Id, token);
                if (existing == null)
                {
                    return NotFound(new { error = true, message = "Summary Questionnaire not found" });
                }

                // old values capture (deep copy)
                oldDetached = System.Text.Json.JsonSerializer.Deserialize<SummaryQuestionnaire>(
                    System.Text.Json.JsonSerializer.Serialize(existing, jsonOptions), jsonOptions
                );

                
                entityToSave = existing;

                entityToSave.QuestionText = model.QuestionText;
                entityToSave.CompanyId = model.CompanyId;
                entityToSave.UpdateByUserId = User.GetUserId();
                entityToSave.DateUpdated = DateTime.UtcNow;
                
            }
            else
            {
                // Create new entry
                model.Id = Guid.NewGuid().ToString();
                entityToSave = model;
            }

            // Get CompanyId and CreatedByUserId from claims
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { error = true, message = "CompanyId is missing" });
            }

            // Check for duplicate QuestionText and CreatedBy within the same company
            var existingSummaryQuestionnaire = await _unitOfWork.summaryQuestionnaireRepository.SingleOrDefaultAsync(
                s => s,
                token,
                predicate: s =>
                    s.CompanyId == companyId &&
                    s.QuestionText.ToLower() == model.QuestionText.ToLower() &&
                    s.Id != model.Id // Exclude the current questionnaire when updating
            );

            if (existingSummaryQuestionnaire != null)
            {
                return BadRequest(new { error = true, message = "A summary questionnaire with this question text and created by already exists in the company" });
            }

            // Set CompanyId and CreatedByUserId
            entityToSave.CompanyId = companyId;
            entityToSave.CreatedByUserId = userId;

            if (isUpdate)
            {
                await _unitOfWork.summaryQuestionnaireRepository.EditAsync(entityToSave);
            }
            else
            {
                await _unitOfWork.summaryQuestionnaireRepository.AddAsync(entityToSave);
            }

            await _unitOfWork.SaveAsync(token);

           
            var newDetached = System.Text.Json.JsonSerializer.Deserialize<SummaryQuestionnaire>(
                System.Text.Json.JsonSerializer.Serialize(entityToSave, jsonOptions), jsonOptions
            );

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "SummaryQuestionnaire",
                action: isUpdate ? "Update" : "Create",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"QuestionText: {(string.IsNullOrEmpty(entityToSave.QuestionText) ? "N/A" : entityToSave.QuestionText.Substring(0, Math.Min(50, entityToSave.QuestionText.Length)))} | CompanyId: {companyId ?? "N/A"}"
            );

            return Ok(new { error = false, message = isUpdate ? "Updated successfully" : "Saved successfully" });
        }
        catch (Exception ex)
        {
            // Log the exception if necessary
            return StatusCode(500, new { error = true, message = "An unexpected error occurred. Please try again later." });
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<JsonResult> GetSummaryQuestionnaireList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 10, string searchquery = "")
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

            var summaryQuestionnaireList = await _unitOfWork.summaryQuestionnaireRepository.GetSummaryQuestionnaireListAsync(searchquery, companyId, token, page, (int)size);

            if (summaryQuestionnaireList == null || !summaryQuestionnaireList.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No summary questionnaires found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.summaryQuestionnaireRepository.GetTotalSummaryQuestionnaireCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = summaryQuestionnaireList,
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

    //[HttpGet]
    //[AllowAnonymous]
    //public async Task<IActionResult> DeleteSummaryQuestionnaire(string summaryQuestionnaireId, CancellationToken token)
    //{
    //    try
    //    {
    //        await _unitOfWork.summaryQuestionnaireRepository.SoftDeleteAsync(summaryQuestionnaireId);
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
    public async Task<IActionResult> DeleteSummaryQuestionnaire(string summaryQuestionnaireId, CancellationToken token)
    {
        try
        {
            // Fetch the existing summary questionnaire for audit
            var existingSummary = await _unitOfWork.summaryQuestionnaireRepository.GetByIdAsync(summaryQuestionnaireId, token);
            if (existingSummary == null)
            {
                return NotFound(new { success = "0", msg = "Summary questionnaire not found" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(existingSummary, jsonOptions), jsonOptions
            );

            
            await _unitOfWork.summaryQuestionnaireRepository.SoftDeleteAsync(summaryQuestionnaireId);
            await _unitOfWork.SaveAsync(token);

            // Audit log insert
            await InsertIntoAuditLog(
                tableName: "SummaryQuestionnaire",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"SummaryQuestionnaireId: {summaryQuestionnaireId} | CompanyId: {existingSummary.CompanyId ?? "N/A"}"
            );

            return Ok(new { success = "1", msg = "Deleted Successfully" });
        }
        catch (Exception)
        {
            throw;
        }
    }


    [HttpGet]
    public async Task<IActionResult> GetGoalsByAppraisalCycleAndEmp(string appraisalCycleId, string empId, CancellationToken token)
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

            if (string.IsNullOrEmpty(appraisalCycleId) || string.IsNullOrEmpty(empId))
            {
                return BadRequest(new { error = true, message = "Appraisal Cycle ID and Employee ID are required" });
            }

            var goals = await _unitOfWork.goalEmpRepository
                .GetGoalsByAppraisalCycleAndEmpAsync(appraisalCycleId, empId, companyId, token);


            return Ok(new
            {
                success = true,
                data = goals
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }


    [HttpGet]
    public async Task<IActionResult> GetProjectsByAppraisalCycleAndContributor(string appraisalCycleId, string contributorId, CancellationToken token)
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

            if (string.IsNullOrEmpty(appraisalCycleId) || string.IsNullOrEmpty(contributorId))
            {
                return BadRequest(new { error = true, message = "Appraisal Cycle ID and Contributor ID are required" });
            }

            var projects = await _unitOfWork.projectcontributorRepository
                .GetProjectsByAppraisalCycleAndContributorAsync(appraisalCycleId, contributorId, companyId, token);

            if (projects == null || !projects.Any())
            {
                return NotFound(new { error = true, message = "No projects found for the specified contributor and appraisal cycle" });
            }

            return Ok(new
            {
                success = true,
                data = projects
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }


    [HttpGet]
    public async Task<IActionResult> GetKRAsByAppraisalCycleAndEmp(string appraisalCycleId, string empId, CancellationToken token)
    {
        try
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();

            var kraData = await _unitOfWork.empKRARepository
                .GetEmployeeKRAsAsync(appraisalCycleId, empId, comid, userid, token);

            return Ok(new { success = true, data = kraData });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetDisciplinesByAppraisalCycleAndEmp(string appraisalCycleId, string empId, CancellationToken token)
    {
        try
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();

            var disciplineData = await _unitOfWork.empDisciplineRepository
                .GetEmployeeDisciplinesAsync(appraisalCycleId, empId, comid, userid, token);

            return Ok(new { success = true, data = disciplineData });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetCompetenciesByAppraisalCycleAndEmp(string appraisalCycleId, string empId, CancellationToken token)
    {
        try
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();

            var competencyData = await _unitOfWork.empCompetencyRepository
                .GetEmployeeCompetenciesAsync(appraisalCycleId, empId, comid, userid, token);

            return Ok(new { success = true, data = competencyData });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetKPIsByAppraisalCycleAndEmp(string appraisalCycleId, string empId, CancellationToken token)
    {
        try
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();

            var kpiData = await _unitOfWork.kpiEmpRepository
                .GetEmployeeKPIsAsync(appraisalCycleId, empId, comid, userid, token);

            return Ok(new { success = true, data = kpiData });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetSkillsByAppraisalCycleAndEmp(string appraisalCycleId, string empId, CancellationToken token)
    {
        try
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();

            var skillData = await _unitOfWork.employeeSkillRepository
                .GetEmployeeSkillsAsync(appraisalCycleId, empId, comid, userid, token);

            return Ok(new { success = true, data = skillData });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetProductionRecordsByAppraisalCycleAndEmp(string appraisalCycleId, string empId, CancellationToken token)
    {
        try
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();

            var productionData = await _unitOfWork.empProductionRecordRepository
                .GetEmployeeProductionRecordsAsync(appraisalCycleId, empId, comid, userid, token);

            return Ok(new { success = true, data = productionData });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveKRAMasterList([FromBody] List<KRAMaster> models, CancellationToken token)
    {
        if (models == null || models.Count == 0)
        {
            return BadRequest(new { error = true, message = "No KRA data provided" });
        }

        try
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { error = true, message = "CompanyId is missing" });
            }

            foreach (var model in models)
            {
                if (string.IsNullOrWhiteSpace(model.Name))
                    continue; // Skip empty rows

                // Check for duplicates inside DB
                var existing = await _unitOfWork.kraMasterRepository.SingleOrDefaultAsync(
                    s => s,
                    token,
                    predicate: s =>
                        s.CompanyId == companyId &&
                        s.Name.ToLower() == model.Name.ToLower() &&
                        s.Id != model.Id
                );

                if (existing != null)
                    continue; // Skip duplicate

                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (string.IsNullOrEmpty(model.Id))
                {
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.kraMasterRepository.AddAsync(model);
                }
                else
                {
                    await _unitOfWork.kraMasterRepository.EditAsync(model);
                }
            }

            await _unitOfWork.SaveAsync(token);

            return Ok(new { error = false, message = "KRA Master list saved successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "Unexpected error: " + ex.Message });
        }
    }


    [HttpPost]
    public async Task<IActionResult> SaveKPIMasterList([FromBody] List<KPIMaster> models, CancellationToken token)
    {
        if (models == null || models.Count == 0)
        {
            return BadRequest(new { error = true, message = "No KPI data provided" });
        }

        try
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { error = true, message = "CompanyId is missing" });
            }

            foreach (var model in models)
            {
                if (string.IsNullOrWhiteSpace(model.Name))
                    continue; // Skip empty rows

                // Check for duplicates in DB (case-insensitive on Name)
                var existing = await _unitOfWork.kpiMasterRepository.SingleOrDefaultAsync(
                    s => s,
                    token,
                    predicate: s =>
                        s.CompanyId == companyId &&
                        s.Name.ToLower() == model.Name.ToLower() &&
                        s.Id != model.Id
                );

                if (existing != null)
                    continue; // Skip duplicate (already exists with same name)

                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (string.IsNullOrEmpty(model.Id))
                {
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.kpiMasterRepository.AddAsync(model);
                }
                else
                {
                    await _unitOfWork.kpiMasterRepository.EditAsync(model);
                }
            }

            await _unitOfWork.SaveAsync(token);

            return Ok(new { error = false, message = "KPI Master list saved successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "Unexpected error: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveSkillMasterList([FromBody] List<SkillMaster> models, CancellationToken token)
    {
        if (models == null || models.Count == 0)
        {
            return BadRequest(new { error = true, message = "No Skill Master data provided" });
        }

        try
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { error = true, message = "CompanyId is missing" });
            }

            foreach (var model in models)
            {
                if (string.IsNullOrWhiteSpace(model.Name))
                    continue; // Skip empty entries

                // Check for duplicate by Name in the same company
                var existing = await _unitOfWork.skillMasterRepository.SingleOrDefaultAsync(
                    s => s,
                    token,
                    predicate: s =>
                        s.CompanyId == companyId &&
                        s.Name.ToLower() == model.Name.ToLower() &&
                        s.Id != model.Id
                );

                if (existing != null)
                    continue; // Skip duplicate entries

                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (string.IsNullOrEmpty(model.Id))
                {
                    model.Id = Guid.NewGuid().ToString(); // Assign new Id for new entries
                    await _unitOfWork.skillMasterRepository.AddAsync(model);
                }
                else
                {
                    await _unitOfWork.skillMasterRepository.EditAsync(model);
                }
            }

            await _unitOfWork.SaveAsync(token);

            return Ok(new { error = false, message = "Skill Master list saved successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "Unexpected error: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveSummaryQuestionnaireList([FromBody] List<SummaryQuestionnaire> models, CancellationToken token)
    {
        if (models == null || models.Count == 0)
        {
            return BadRequest(new { error = true, message = "No Summary Questionnaire data provided" });
        }

        try
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { error = true, message = "CompanyId is missing" });
            }

            foreach (var model in models)
            {
                if (string.IsNullOrWhiteSpace(model.QuestionText))
                    continue; // Skip invalid entries with empty QuestionText

                // Check for duplicate by QuestionText within the same company
                var existing = await _unitOfWork.summaryQuestionnaireRepository.SingleOrDefaultAsync(
                    s => s,
                    token,
                    predicate: s =>
                        s.CompanyId == companyId &&
                        s.QuestionText.ToLower() == model.QuestionText.ToLower() &&
                        s.Id != model.Id
                );

                if (existing != null)
                    continue; // Skip duplicates

                model.CompanyId = companyId;
                model.CreatedByUserId = userId;
                model.IsActive = true; // Set default value for IsActive
                model.CreatedBy = userId;

                if (string.IsNullOrEmpty(model.Id))
                {
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.summaryQuestionnaireRepository.AddAsync(model);
                }
                else
                {
                    await _unitOfWork.summaryQuestionnaireRepository.EditAsync(model);
                }
            }

            await _unitOfWork.SaveAsync(token);

            return Ok(new { error = false, message = "Summary Questionnaire list saved successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "Unexpected error: " + ex.Message });
        }
    }

    [AllowAnonymous]
    public async Task<JsonResult> GetAppraisalCyclesByEmployeeId(
        CancellationToken token,
        int page = 1,
        int size = 4,
        string searchquery = "",
        int? status = null) // Changed type and default value
    {
        try
        {
            var companyId = User.GetCompanyId();
            var employeeId = Request.GetEmployeeId();

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new
                {
                    success = false,
                    message = "No Company ID found for the current user."
                });
            }

            if (string.IsNullOrEmpty(employeeId))
            {
                return Json(new
                {
                    success = false,
                    message = "Employee ID cannot be null or empty."
                });
            }

            var appraisalCycleList = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetAppraisalCyclesByEmployeeIdAsync(employeeId, companyId, token, page, size, status, searchquery);

            // Get total record count for pagination based on current filter status
            var totalRecordCount = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetTotalRecordCountByEmployeeIdAsync(employeeId, companyId, token, status, searchquery);

            // Get counts for each status (ignoring current filter)
            var totalCycles = await _unitOfWork.appraisalCycleEmployeeRepository.GetTotalRecordCountByEmployeeIdAsync(employeeId, companyId, token, null, null);
            var activeCycles = await _unitOfWork.appraisalCycleEmployeeRepository.GetTotalRecordCountByEmployeeIdAsync(employeeId, companyId, token, (int)AppraisalStatus.Active, null);
            var underReviewCycles = await _unitOfWork.appraisalCycleEmployeeRepository.GetTotalRecordCountByEmployeeIdAsync(employeeId, companyId, token, (int)AppraisalStatus.UnderReview, null);
            var completedCycles = await _unitOfWork.appraisalCycleEmployeeRepository.GetTotalRecordCountByEmployeeIdAsync(employeeId, companyId, token, (int)AppraisalStatus.Completed, null);
            var notStartedCycles = await _unitOfWork.appraisalCycleEmployeeRepository.GetTotalRecordCountByEmployeeIdAsync(employeeId, companyId, token, (int)AppraisalStatus.NotStarted, null);

            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = appraisalCycleList,
                totalRecordCount,
                pageCount,
                // Summary Counts
                totalCycles,
                activeCycles,
                underReviewCycles,
                completedCycles,
                notStartedCycles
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

    [HttpPost]
    public async Task<IActionResult> SaveEmpGoals([FromForm] EmpGoalDto model, CancellationToken token)
    {
        if (model == null || !model.Goals.Any())
        {
            return BadRequest(new { error = true, message = "Invalid goal data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Log incoming data for debugging
            Console.WriteLine("Received Goals:");
            foreach (var goal in model.Goals)
            {
                Console.WriteLine($"Goal: {goal.TaskName}, Status: {goal.Status?.ToString()} ({(int?)goal.Status})");
            }

            // Validate shared fields
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });

            if (string.IsNullOrEmpty(model.EmpId))
                return BadRequest(new { error = true, message = "Employee ID is required" });

            // Validate appraisal cycle existence
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate employee existence
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpId && !x.IsDelete, token);
            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
            }

            // Define valid statuses
            var validStatuses = new HashSet<AppraisalStatus>
        {
            AppraisalStatus.NotStarted,
            AppraisalStatus.Started,
            AppraisalStatus.Completed
        };

            // Map client-side status values to server-side AppraisalStatus
            var statusMap = new Dictionary<int, AppraisalStatus>
        {
            { 0, AppraisalStatus.NotStarted },
            { 1, AppraisalStatus.Started },
            { 4, AppraisalStatus.Completed }
        };

            // Validate each goal
            foreach (var goal in model.Goals)
            {
                if (string.IsNullOrEmpty(goal.TaskName))
                {
                    Console.WriteLine($"Validation failed: TaskName is null or empty for goal: {goal.TaskName}");
                    return BadRequest(new { error = true, message = "Task Name is required" });
                }

                if (goal.EndDate.HasValue && goal.StartDate.HasValue && goal.EndDate < goal.StartDate)
                {
                    Console.WriteLine($"Validation failed: EndDate {goal.EndDate} is before StartDate {goal.StartDate} for goal: {goal.TaskName}");
                    return BadRequest(new { error = true, message = $"End date cannot be before start date for task: {goal.TaskName}" });
                }

                if (goal.Weightage.HasValue && (goal.Weightage < 0 || goal.Weightage > 100))
                {
                    Console.WriteLine($"Validation failed: Invalid Weightage {goal.Weightage} for goal: {goal.TaskName}");
                    return BadRequest(new { error = true, message = $"Weightage must be between 0 and 100 for task: {goal.TaskName}" });
                }

                if (goal.Progress < 0 || goal.Progress > 100)
                {
                    Console.WriteLine($"Validation failed: Invalid Progress {goal.Progress} for goal: {goal.TaskName}");
                    return BadRequest(new { error = true, message = $"Progress must be between 0 and 100 for task: {goal.TaskName}" });
                }

                // Validate Status
                if (!goal.Status.HasValue)
                {
                    Console.WriteLine($"Validation failed: Status is null for goal: {goal.TaskName}");
                    return BadRequest(new { error = true, message = $"Status is required for task: {goal.TaskName}" });
                }

                int clientStatus = (int)goal.Status.Value;
                if (!statusMap.ContainsKey(clientStatus))
                {
                    Console.WriteLine($"Validation failed: Invalid Status {clientStatus} for goal: {goal.TaskName}");
                    return BadRequest(new { error = true, message = $"Invalid status {clientStatus} for task: {goal.TaskName}" });
                }
            }

            // Validate total weightage (allow 0 or 100)
            var totalWeightage = model.Goals.Sum(x => x.Weightage ?? 0m);

            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
            {
                Console.WriteLine($"Validation failed: Total weightage {totalWeightage}% is not 0% or 100%");
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage for goals must be either 0% or exactly 100%. Current total: {totalWeightage}%"
                });
            }


            // Handle file uploads
            string folder = "Media/GoalDocuments";
            const long maxSize = 10 * 1024 * 1024; // 10MB

            foreach (var goal in model.Goals)
            {
                if (goal.AdminDocumentFile != null)
                {
                    Console.WriteLine($"AdminDocumentFile received: {goal.AdminDocumentFile.FileName}, Size: {goal.AdminDocumentFile.Length}");
                    if (goal.AdminDocumentFile.Length > maxSize)
                    {
                        Console.WriteLine($"Validation failed: Admin document size {goal.AdminDocumentFile.Length} exceeds 10MB for goal: {goal.TaskName}");
                        return BadRequest(new { error = true, message = $"Admin document for '{goal.TaskName}' exceeds 10MB" });
                    }
                    goal.AdminDocument = _fileService.FileUploadProcessing(goal.AdminDocumentFile, folder);
                    Console.WriteLine($"AdminDocument saved as: {goal.AdminDocument}");
                }

                if (goal.UserDocumentFile != null)
                {
                    Console.WriteLine($"UserDocumentFile received: {goal.UserDocumentFile.FileName}, Size: {goal.UserDocumentFile.Length}");
                    if (goal.UserDocumentFile.Length > maxSize)
                    {
                        Console.WriteLine($"Validation failed: User document size {goal.UserDocumentFile.Length} exceeds 10MB for goal: {goal.TaskName}");
                        return BadRequest(new { error = true, message = $"User document for '{goal.TaskName}' exceeds 10MB" });
                    }
                    goal.UserDocument = _fileService.FileUploadProcessing(goal.UserDocumentFile, folder);
                    Console.WriteLine($"UserDocument saved as: {goal.UserDocument}");
                }
            }

            // Fetch existing goals
            var existingGoals = await _unitOfWork.goalEmpRepository.GetByConditionAsync(
                x => x.EmpId == model.EmpId && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete, token);

            // Determine goals to delete
            var submittedGoalIds = model.Goals.Where(g => !string.IsNullOrEmpty(g.Id)).Select(g => g.Id).ToList();
            var goalsToDelete = existingGoals.Where(g => !submittedGoalIds.Contains(g.Id)).ToList();
            foreach (var goal in goalsToDelete)
            {
                Console.WriteLine($"Deleting Goal: {goal.TaskName}");
                await _unitOfWork.goalEmpRepository.RemoveAsync(goal);
            }

            // Insert or Update goals
            foreach (var goal in model.Goals)
            {
                // Map client-side Status to server-side AppraisalStatus
                var mappedStatus = statusMap[(int)goal.Status.Value];

                if (string.IsNullOrEmpty(goal.Id)) // New goal
                {
                    var newGoal = new GoalEmp
                    {
                        TaskName = goal.TaskName,
                        AdminExpectation = goal.AdminExpectation,
                        EmployeeOutcome = goal.EmployeeOutcome,
                        GapAnalysis = goal.GapAnalysis,
                        StartDate = goal.StartDate?.ToUniversalTime(),
                        EndDate = goal.EndDate?.ToUniversalTime(),
                        Weightage = goal.Weightage,
                        Empscore = goal.Empscore,
                        Progress = goal.Progress,
                        AppraisalCycleId = model.AppraisalCycleId,
                        EmpId = model.EmpId,
                        AdminDocument = goal.AdminDocument,
                        UserDocument = goal.UserDocument,
                        EmployeeComments = goal.EmployeeComments,
                        CompanyId = companyId,
                        Status = mappedStatus,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    };
                    Console.WriteLine($"Saving new Goal: {goal.TaskName}, Status: {(int)newGoal.Status} ({newGoal.Status}), AdminDocument: {newGoal.AdminDocument}, UserDocument: {newGoal.UserDocument}");
                    await _unitOfWork.goalEmpRepository.AddAsync(newGoal);
                }
                else // Update existing
                {
                    var existing = existingGoals.FirstOrDefault(g => g.Id == goal.Id);
                    if (existing != null)
                    {
                        existing.TaskName = goal.TaskName;
                        existing.AdminExpectation = goal.AdminExpectation;
                        existing.EmployeeOutcome = goal.EmployeeOutcome;
                        existing.GapAnalysis = goal.GapAnalysis;
                        existing.StartDate = goal.StartDate?.ToUniversalTime();
                        existing.EndDate = goal.EndDate?.ToUniversalTime();
                        existing.Weightage = goal.Weightage;
                        existing.Empscore = goal.Empscore;
                        existing.Progress = goal.Progress;
                        existing.AdminDocument = goal.AdminDocument ?? existing.AdminDocument;
                        existing.UserDocument = goal.UserDocument ?? existing.UserDocument;
                        existing.EmployeeComments = goal.EmployeeComments;
                        existing.Status = mappedStatus;
                        existing.DateUpdated = DateTime.UtcNow;
                        Console.WriteLine($"Updating Goal: {goal.TaskName}, Status: {(int)existing.Status} ({existing.Status}), AdminDocument: {existing.AdminDocument}, UserDocument: {existing.UserDocument}");
                        await _unitOfWork.goalEmpRepository.EditAsync(existing);
                    }
                }
            }

            // Save changes
            Console.WriteLine("Saving changes to database...");
            await _unitOfWork.goalEmpRepository.SaveAsync();
            Console.WriteLine("Changes saved successfully.");

            return Ok(new { error = false, message = "Employee goals saved/updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"InvalidOperationException: {ex.Message}");
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
            return StatusCode(500, new { error = true, message = $"An error occurred while saving goals: {ex.Message}" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> SearchKRAMasterList(string searchTerm, string selectedValue, CancellationToken token)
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

            var kraList = await _unitOfWork.kraMasterRepository.GetAllKRAMasterAsync(
                searchTerm,
                companyId,
                selectedValue,
                token
            );

            return Ok(kraList);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> SearchSummaryQuestions(string searchTerm, string selectedValue, CancellationToken token)
    {
        try
        {
            var companyId = User.GetCompanyId(); // Assuming extension method to get CompanyId from User

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new
                {
                    success = false,
                    message = "No Company ID found for the current user."
                });
            }

            var questionList = await _unitOfWork.summaryQuestionnaireRepository.GetAllSummaryQuestionsAsync(
                searchTerm,
                companyId,
                selectedValue,
                token
            );

            return Ok(questionList);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> SearchKPIMasterList(string searchTerm, string selectedValue, CancellationToken token)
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

            var kpiList = await _unitOfWork.kpiMasterRepository.GetAllKPIMasterAsync(
                searchTerm,
                companyId,
                selectedValue,
                token
            );

            return Ok(kpiList);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }


    [HttpPost]
    public async Task<IActionResult> SaveEmpKRAs([FromForm] EmpKRADto model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid KRA data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Shared field validation
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });

            if (string.IsNullOrEmpty(model.EmpId))
                return BadRequest(new { error = true, message = "Employee ID is required" });

            // Validate appraisal cycle
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate employee
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpId && !x.IsDelete, token);
            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
            }

            // Allowed completion statuses (enum-based)
            var validStatuses = new HashSet<AppraisalStatus>
        {
            AppraisalStatus.Started,
            AppraisalStatus.NotStarted,
            AppraisalStatus.Completed
        };

            // Validate each KRA
            foreach (var kra in model.KRAs)
            {
                if (string.IsNullOrEmpty(kra.KraId))
                    return BadRequest(new { error = true, message = "KRA Name is required" });

                if (kra.Weightage < 0 || kra.Weightage > 100)
                {
                    return BadRequest(new { error = true, message = $"Weightage must be between 0 and 100 for competency: {kra.KraId}" });
                }

                if (!kra.CompletionStatus.HasValue || !validStatuses.Contains(kra.CompletionStatus.Value))
                    return BadRequest(new { error = true, message = $"Invalid completion status for KRA: {kra.KraId}" });
            }

            var totalWeightage = model.KRAs.Sum(x => x.Weightage ?? 0m);

            if (model.KRAs.Any() && totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage must be either 0% or exactly 100%. Current: {totalWeightage}%"
                });
            }


            // File upload validation
            string folder = "Media/KRADocuments";
            const long maxSize = 10 * 1024 * 1024; // 10 MB

            foreach (var kra in model.KRAs)
            {
                // Validate AdminDocumentFile
                if (kra.AdminDocumentFile != null)
                {
                    Console.WriteLine($"AdminDocumentFile received: {kra.AdminDocumentFile.FileName}, Size: {kra.AdminDocumentFile.Length}");
                    if (kra.AdminDocumentFile.Length > maxSize)
                    {
                        return BadRequest(new { error = true, message = $"Admin document for '{kra.KraId}' exceeds 10MB" });
                    }
                    kra.AdminDocument = _fileService.FileUploadProcessing(kra.AdminDocumentFile, folder);
                    Console.WriteLine($"AdminDocument saved as: {kra.AdminDocument}");
                }

                // Validate UserDocumentFile
                if (kra.UserDocumentFile != null)
                {
                    if (kra.UserDocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"User document for '{kra.KraId}' exceeds 10MB" });

                    kra.UserDocument = _fileService.FileUploadProcessing(kra.UserDocumentFile, folder);
                }
            }

            // Fetch existing KRAs for this employee & cycle
            var existingKRAs = await _unitOfWork.empKRARepository.GetByConditionAsync(
                x => x.EmpId == model.EmpId && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete, token);

            // Find KRAs to delete (soft delete)
            var submittedKRAIds = model.KRAs
                .Where(g => !string.IsNullOrEmpty(g.Id))
                .Select(g => g.Id)
                .ToHashSet();

            var krasToDelete = existingKRAs
                .Where(g => !submittedKRAIds.Contains(g.Id))
                .ToList();

            // Soft delete KRAs not in the submitted list
            if (krasToDelete.Any())
            {
                foreach (var kraToDelete in krasToDelete)
                {
                    await _unitOfWork.empKRARepository.RemoveAsync(t => t.Id == kraToDelete.Id);
                }
            }

            // Insert or Update KRAs
            foreach (var kra in model.KRAs)
            {
                if (string.IsNullOrEmpty(kra.Id)) // New KRA
                {
                    var newKRA = new KRAEmp
                    {
                        KRAId = kra.KraId,
                        Weightage = kra.Weightage,
                        CompletionStatus = kra.CompletionStatus.Value,
                        AppraisalCycleId = model.AppraisalCycleId,
                        EmpId = model.EmpId,
                        AdminDocument = kra.AdminDocument,
                        UserDocument = kra.UserDocument,
                        AdminExpectation = kra.AdminExpectation,
                        EmployeeOutcome = kra.EmployeeOutcome,
                        EmployeeRemarks = kra.EmployeeRemarks,
                        Empscore = kra.Empscore,
                        CompanyId = companyId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        UpdateByUserId = userId
                    };

                    await _unitOfWork.empKRARepository.AddAsync(newKRA);
                }
                else // Update existing
                {
                    var existing = existingKRAs.FirstOrDefault(g => g.Id == kra.Id);
                    if (existing != null)
                    {
                        existing.KRAId = kra.KraId;
                        existing.Weightage = kra.Weightage;
                        existing.CompletionStatus = kra.CompletionStatus.Value;
                        existing.UserDocument = kra.UserDocument ?? existing.UserDocument;
                        existing.AdminDocument = kra.AdminDocument ?? existing.AdminDocument;
                        existing.AdminExpectation = kra.AdminExpectation;
                        existing.EmployeeOutcome = kra.EmployeeOutcome;
                        existing.EmployeeRemarks = kra.EmployeeRemarks;
                        existing.Empscore = kra.Empscore;
                        existing.DateUpdated = DateTime.UtcNow;
                        existing.UpdateByUserId = userId;

                        await _unitOfWork.empKRARepository.EditAsync(existing);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"KRA with ID '{kra.Id}' not found." });
                    }
                }
            }

            // Save changes
            await _unitOfWork.empKRARepository.SaveAsync();

            return Ok(new { error = false, message = "Employee KRAs saved/updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while saving KRAs" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveEmpKPIs([FromForm] EmpKPIDto model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid KPI data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Shared field validation
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });

            if (string.IsNullOrEmpty(model.EmpId))
                return BadRequest(new { error = true, message = "Employee ID is required" });

            // Validate appraisal cycle
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate employee
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpId && !x.IsDelete, token);
            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
            }

            // Define valid statuses
            var validStatuses = new HashSet<AppraisalStatus>
        {
            AppraisalStatus.NotStarted,
            AppraisalStatus.Started,
            AppraisalStatus.Completed
        };

            // Validate each KPI
            foreach (var kpi in model.KPIs)
            {
                if (string.IsNullOrEmpty(kpi.KpiId))
                    return BadRequest(new { error = true, message = "KPI ID is required" });

                //if (string.IsNullOrEmpty(kpi.KraId))
                //    return BadRequest(new { error = true, message = $"KRA ID is required for KPI: {kpi.KpiName}" });

                if (kpi.Weightage < 0 || kpi.Weightage > 100)
                    return BadRequest(new { error = true, message = $"Weightage must be between 0 and 100 for KPI: {kpi.KpiName}" });

                if (!kpi.TargetValue.HasValue)
                    return BadRequest(new { error = true, message = $"Target Value is required for KPI: {kpi.KpiName}" });

                if (kpi.ActualValue.HasValue && kpi.ActualValue < 0)
                    return BadRequest(new { error = true, message = $"Actual Value cannot be negative for KPI: {kpi.KpiName}" });

                if (!kpi.CompletionStatus.HasValue || !validStatuses.Contains(kpi.CompletionStatus.Value))
                    return BadRequest(new { error = true, message = $"Invalid completion status for KPI: {kpi.KpiName}" });
            }

            // Validate total weightage (allow 0 or 100)
            var totalWeightage = model.KPIs.Sum(x => x.Weightage ?? 0m);

            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage for KPIs must be either 0% or exactly 100%. Current total: {totalWeightage}%"
                });
            }


            // File upload validation
            string folder = "Media/KPIDocuments";
            const long maxSize = 10 * 1024 * 1024; // 10 MB

            foreach (var kpi in model.KPIs)
            {
                // Validate AdminDocumentFile
                if (kpi.AdminDocumentFile != null)
                {
                    Console.WriteLine($"AdminDocumentFile received: {kpi.AdminDocumentFile.FileName}, Size: {kpi.AdminDocumentFile.Length}");
                    if (kpi.AdminDocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"Admin document for '{kpi.KpiId}' exceeds 10MB" });

                    kpi.AdminDocument = _fileService.FileUploadProcessing(kpi.AdminDocumentFile, folder);
                    Console.WriteLine($"AdminDocument saved as: {kpi.AdminDocument}");
                }

                // Validate UserDocumentFile
                if (kpi.UserDocumentFile != null)
                {
                    if (kpi.UserDocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"User document for '{kpi.KpiId}' exceeds 10MB" });

                    kpi.UserDocument = _fileService.FileUploadProcessing(kpi.UserDocumentFile, folder);
                }
            }

            // Fetch existing KPIs for this employee & cycle
            var existingKPIs = await _unitOfWork.kpiEmpRepository.GetByConditionAsync(
                x => x.EmpId == model.EmpId && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete, token);

            // Find KPIs to delete (soft delete)
            var submittedKPIIds = model.KPIs
                .Where(g => !string.IsNullOrEmpty(g.Id))
                .Select(g => g.Id)
                .ToHashSet();

            var kpisToDelete = existingKPIs
                .Where(g => !submittedKPIIds.Contains(g.Id))
                .ToList();

            // Soft delete KPIs not in the submitted list
            if (kpisToDelete.Any())
            {
                foreach (var kpiToDelete in kpisToDelete)
                {
                    await _unitOfWork.kpiEmpRepository.RemoveAsync(t => t.Id == kpiToDelete.Id);
                }
            }

            // Insert or Update KPIs
            foreach (var kpi in model.KPIs)
            {
                if (string.IsNullOrEmpty(kpi.Id)) // New KPI
                {
                    var newKPI = new KPIEmployee
                    {
                        KPIId = kpi.KpiId,
                        KRAId = kpi.KraId,
                        Unit = kpi.Unit,
                        Weightage = kpi.Weightage,
                        TargetValue = kpi.TargetValue,
                        ActualValue = kpi.ActualValue,
                        Status = kpi.CompletionStatus.Value,
                        AppraisalCycleId = model.AppraisalCycleId,
                        EmpId = model.EmpId,
                        AdminDocument = kpi.AdminDocument,
                        AdminComments = kpi.AdminComments,
                        UserDocument = kpi.UserDocument,
                        EmployeeComments = kpi.EmployeeComments,
                        Empscore = kpi.Empscore,
                        AchievementPercentage = kpi.AchievementPercentage,
                        CompanyId = companyId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        UpdateByUserId = userId
                    };
                    await _unitOfWork.kpiEmpRepository.AddAsync(newKPI);
                }
                else // Update existing
                {
                    var existing = existingKPIs.FirstOrDefault(g => g.Id == kpi.Id);
                    if (existing != null)
                    {
                        existing.KPIId = kpi.KpiId;
                        existing.KRAId = kpi.KraId;
                        existing.Unit = kpi.Unit;
                        existing.Weightage = kpi.Weightage;
                        existing.TargetValue = kpi.TargetValue;
                        existing.ActualValue = kpi.ActualValue;
                        existing.Status = kpi.CompletionStatus.Value;
                        existing.AdminDocument = kpi.AdminDocument ?? existing.AdminDocument;
                        existing.UserDocument = kpi.UserDocument ?? existing.UserDocument;
                        existing.AdminComments = kpi.AdminComments;
                        existing.EmployeeComments = kpi.EmployeeComments;
                        existing.Empscore = kpi.Empscore;
                        existing.AchievementPercentage = kpi.AchievementPercentage;
                        existing.DateUpdated = DateTime.UtcNow;
                        existing.UpdateByUserId = userId;
                        await _unitOfWork.kpiEmpRepository.EditAsync(existing);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"KPI with ID '{kpi.Id}' not found." });
                    }
                }
            }

            // Save changes
            await _unitOfWork.kpiEmpRepository.SaveAsync();

            return Ok(new { error = false, message = "Employee KPIs saved/updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while saving KPIs" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveEmpSkills([FromForm] EmpSkillDto model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid skill data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Log incoming data for debugging
            Console.WriteLine("Received Skills:");
            foreach (var skill in model.Skills)
            {
                Console.WriteLine($"Skill: {skill.SkillId}, Status: {skill.Status?.ToString()} ({(int?)skill.Status})");
            }

            // Shared field validation
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });

            if (string.IsNullOrEmpty(model.EmpId))
                return BadRequest(new { error = true, message = "Employee ID is required" });

            // Validate appraisal cycle
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate employee
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpId && !x.IsDelete, token);
            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
            }

            // Define valid statuses
            var validStatuses = new HashSet<AppraisalStatus>
        {
            AppraisalStatus.NotStarted,
            AppraisalStatus.Started,
            AppraisalStatus.Completed
        };

            // Map client-side status values to server-side AppraisalStatus
            var statusMap = new Dictionary<int, AppraisalStatus>
        {
            { 0, AppraisalStatus.NotStarted },
            { 1, AppraisalStatus.Started },
            { 4, AppraisalStatus.Completed }
        };

            // Validate each skill
            foreach (var skill in model.Skills)
            {
                if (string.IsNullOrEmpty(skill.SkillId))
                    return BadRequest(new { error = true, message = "Skill ID is required" });

                //if (skill.Weightage.HasValue && (skill.Weightage <= 0 || skill.Weightage > 100))
                //    return BadRequest(new { error = true, message = $"Weightage must be between 1 and 100 for skill: {skill.SkillId}" });
                if (skill.Weightage < 0 || skill.Weightage > 100)
                    return BadRequest(new { error = true, message = $"Weightage must be between 0 and 100 for skill: {skill.SkillId}" });

                // Validate and map Status
                if (!skill.Status.HasValue)
                {
                    Console.WriteLine($"Validation failed: Status is null for skill: {skill.SkillId}");
                    return BadRequest(new { error = true, message = $"Status is required for skill: {skill.SkillId}" });
                }

                int clientStatus = (int)skill.Status.Value;
                if (!statusMap.ContainsKey(clientStatus))
                {
                    Console.WriteLine($"Validation failed: Invalid Status {clientStatus} for skill: {skill.SkillId}");
                    return BadRequest(new { error = true, message = $"Invalid status {clientStatus} for skill: {skill.SkillId}" });
                }
            }

            // Validate total weightage (allow 0 or 100)
            var totalWeightage = model.Skills.Sum(x => x.Weightage ?? 0m);

            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage for skills must be either 0% or exactly 100%. Current total: {totalWeightage}%"
                });
            }


            // File upload validation
            string folder = "Media/SkillDocuments";
            const long maxSize = 10 * 1024 * 1024; // 10 MB

            foreach (var skill in model.Skills)
            {
                // Validate AdminDocumentFile
                if (skill.AdminDocumentFile != null)
                {
                    Console.WriteLine($"AdminDocumentFile received: {skill.AdminDocumentFile.FileName}, Size: {skill.AdminDocumentFile.Length}");
                    if (skill.AdminDocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"Admin document for '{skill.SkillId}' exceeds 10MB" });

                    skill.AdminDocument = _fileService.FileUploadProcessing(skill.AdminDocumentFile, folder);
                    Console.WriteLine($"AdminDocument saved as: {skill.AdminDocument}");
                }

                // Validate UserDocumentFile
                if (skill.UserDocumentFile != null)
                {
                    Console.WriteLine($"UserDocumentFile received: {skill.UserDocumentFile.FileName}, Size: {skill.UserDocumentFile.Length}");
                    if (skill.UserDocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"User document for '{skill.SkillId}' exceeds 10MB" });

                    skill.UserDocument = _fileService.FileUploadProcessing(skill.UserDocumentFile, folder);
                    Console.WriteLine($"UserDocument saved as: {skill.UserDocument}");
                }
            }

            // Fetch existing skills for this employee & cycle
            var existingSkills = await _unitOfWork.employeeSkillRepository.GetByConditionAsync(
                x => x.EmpId == model.EmpId && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete, token);

            // Find skills to delete (soft delete)
            var submittedSkillIds = model.Skills
                .Where(s => !string.IsNullOrEmpty(s.Id))
                .Select(s => s.Id)
                .ToHashSet();

            var skillsToDelete = existingSkills
                .Where(s => !submittedSkillIds.Contains(s.Id))
                .ToList();

            // Soft delete skills not in the submitted list
            if (skillsToDelete.Any())
            {
                foreach (var skillToDelete in skillsToDelete)
                {
                    Console.WriteLine($"Soft deleting Skill: {skillToDelete.SkillID}");
                    await _unitOfWork.employeeSkillRepository.RemoveAsync(t => t.Id == skillToDelete.Id);
                }
            }

            // Insert or Update Skills
            foreach (var skill in model.Skills)
            {
                // Map client-side Status to server-side AppraisalStatus
                var mappedStatus = statusMap[(int)skill.Status.Value];

                if (string.IsNullOrEmpty(skill.Id)) // New Skill
                {
                    var newSkill = new EmpSkillPerformance
                    {
                        Id = Guid.NewGuid().ToString(),
                        SkillID = skill.SkillId,
                        Weightage = skill.Weightage,
                        AdminDocument = skill.AdminDocument,
                        UserDocument = skill.UserDocument,
                        Empscore = skill.Empscore,
                        Applicable = skill.Applicable,
                        Status = mappedStatus,
                        AppraisalCycleId = model.AppraisalCycleId,
                        EmpId = model.EmpId,
                        AdminExpectation = skill.AdminExpectation,
                        AdminComments = skill.AdminComments,
                        EmployeeOutcome = skill.EmployeeOutcome ?? skill.EmployeeComments,
                        EmployeeComments = skill.EmployeeComments,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        UpdateByUserId = userId,
                        IsDelete = false
                    };
                    Console.WriteLine($"Saving new Skill: {skill.SkillId}, Status: {(int)newSkill.Status} ({newSkill.Status}), AdminDocument: {newSkill.AdminDocument}, UserDocument: {newSkill.UserDocument}");
                    await _unitOfWork.employeeSkillRepository.AddAsync(newSkill);
                }
                else // Update existing
                {
                    var existing = existingSkills.FirstOrDefault(s => s.Id == skill.Id);
                    if (existing != null)
                    {
                        existing.SkillID = skill.SkillId;
                        existing.Weightage = skill.Weightage;
                        existing.AdminDocument = skill.AdminDocument ?? existing.AdminDocument;
                        existing.UserDocument = skill.UserDocument ?? existing.UserDocument;
                        existing.Empscore = skill.Empscore;
                        existing.Applicable = skill.Applicable;
                        existing.Status = mappedStatus;
                        existing.AdminExpectation = skill.AdminExpectation;
                        existing.AdminComments = skill.AdminComments;
                        existing.EmployeeOutcome = skill.EmployeeOutcome ?? skill.EmployeeComments;
                        existing.EmployeeComments = skill.EmployeeComments;
                        existing.DateUpdated = DateTime.UtcNow;
                        existing.UpdateByUserId = userId;
                        Console.WriteLine($"Updating Skill: {skill.SkillId}, Status: {(int)existing.Status} ({existing.Status}), AdminDocument: {existing.AdminDocument}, UserDocument: {existing.UserDocument}");
                        await _unitOfWork.employeeSkillRepository.EditAsync(existing);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"Skill with ID '{skill.Id}' not found." });
                    }
                }
            }

            // Save changes
            Console.WriteLine("Saving changes to database...");
            await _unitOfWork.employeeSkillRepository.SaveAsync();
            Console.WriteLine("Changes saved successfully.");

            return Ok(new { error = false, message = "Employee skills saved/updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"InvalidOperationException: {ex.Message}");
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
            return StatusCode(500, new { error = true, message = "An error occurred while saving skills" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveEmpProductionRecords([FromForm] ProductionRecordSaveDto model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid production record data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Log incoming data for debugging
            Console.WriteLine("Received Production Records:");
            foreach (var record in model.Records)
            {
                Console.WriteLine($"Production Item: {record.ProductionItem}, Status: {record.Status?.ToString()} ({(int?)record.Status})");
            }

            // Shared field validation
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
            {
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });
            }

            if (string.IsNullOrEmpty(model.EmpId))
            {
                return BadRequest(new { error = true, message = "Employee ID is required" });
            }

            // Validate appraisal cycle
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate employee
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpId && !x.IsDelete, token);
            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
            }

            // Define valid statuses
            var validStatuses = new HashSet<AppraisalStatus>
        {
            AppraisalStatus.NotStarted,
            AppraisalStatus.Started,
            AppraisalStatus.Completed
        };

            // Map client-side status values to server-side AppraisalStatus
            var statusMap = new Dictionary<int, AppraisalStatus>
        {
            { 0, AppraisalStatus.NotStarted },
            { 1, AppraisalStatus.Started },
            { 4, AppraisalStatus.Completed }
        };

            // Validate each record
            foreach (var record in model.Records)
            {
                if (string.IsNullOrEmpty(record.ProductionItem))
                {
                    return BadRequest(new { error = true, message = "Production Item is required" });
                }


                if (record.TargetUnits.HasValue && record.TargetUnits < 0)
                {
                    return BadRequest(new { error = true, message = $"Target Units must be non-negative for production item: {record.ProductionItem}" });
                }

                if (record.TargetEfficiency.HasValue && (record.TargetEfficiency < 0 || record.TargetEfficiency > 100))
                {
                    return BadRequest(new { error = true, message = $"Target Efficiency must be between 0 and 100 for production item: {record.ProductionItem}" });
                }

                if (record.UnitsProduced.HasValue && record.UnitsProduced < 0)
                {
                    return BadRequest(new { error = true, message = $"Units Produced must be non-negative for production item: {record.ProductionItem}" });
                }

                if (record.EfficiencyRate.HasValue && (record.EfficiencyRate < 0 || record.EfficiencyRate > 100))
                {
                    return BadRequest(new { error = true, message = $"Efficiency Rate must be between 0 and 100 for production item: {record.ProductionItem}" });
                }

                // Validate Status
                if (!record.Status.HasValue)
                {
                    Console.WriteLine($"Validation failed: Status is null for production item: {record.ProductionItem}");
                    return BadRequest(new { error = true, message = $"Status is required for production item: {record.ProductionItem}" });
                }

                int clientStatus = (int)record.Status.Value;
                if (!statusMap.ContainsKey(clientStatus))
                {
                    Console.WriteLine($"Validation failed: Invalid Status {clientStatus} for production item: {record.ProductionItem}");
                    return BadRequest(new { error = true, message = $"Invalid status {clientStatus} for production item: {record.ProductionItem}" });
                }
            }

            // Validate total weightage (allow 0 or 100)
            var totalWeightage = model.Records.Sum(x => x.Weightage);

            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage for production records must be either 0% or exactly 100%. Current total: {totalWeightage}%"
                });
            }


            // File upload validation
            string folder = "Media/ProductionDocuments";
            const long maxSize = 10 * 1024 * 1024; // 10 MB

            foreach (var record in model.Records)
            {
                // Validate AdminDocumentFile
                if (record.AdminDocumentFile != null)
                {
                    Console.WriteLine($"AdminDocumentFile received: {record.AdminDocumentFile.FileName}, Size: {record.AdminDocumentFile.Length}");
                    if (record.AdminDocumentFile.Length > maxSize)
                    {
                        return BadRequest(new { error = true, message = $"Admin document for '{record.ProductionItem}' exceeds 10MB" });
                    }
                    record.AdminDocument = _fileService.FileUploadProcessing(record.AdminDocumentFile, folder);
                    Console.WriteLine($"AdminDocument saved as: {record.AdminDocument}");
                }

                // Validate UserDocumentFile
                if (record.UserDocumentFile != null)
                {
                    Console.WriteLine($"UserDocumentFile received: {record.UserDocumentFile.FileName}, Size: {record.UserDocumentFile.Length}");
                    if (record.UserDocumentFile.Length > maxSize)
                    {
                        return BadRequest(new { error = true, message = $"User document for '{record.ProductionItem}' exceeds 10MB" });
                    }
                    record.UserDocument = _fileService.FileUploadProcessing(record.UserDocumentFile, folder);
                }
            }

            // Fetch existing records for this employee & cycle
            var existingRecords = await _unitOfWork.empProductionRecordRepository.GetByConditionAsync(
                x => x.EmpID == model.EmpId && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete, token);

            // Find records to delete (soft delete)
            var submittedRecordIds = model.Records
                .Where(s => !string.IsNullOrEmpty(s.Id))
                .Select(s => s.Id)
                .ToHashSet();

            var recordsToDelete = existingRecords
                .Where(s => !submittedRecordIds.Contains(s.Id))
                .ToList();

            // Soft delete records not in the submitted list
            if (recordsToDelete.Any())
            {
                foreach (var recordToDelete in recordsToDelete)
                {
                    Console.WriteLine($"Soft deleting Production Record: {recordToDelete.ProductionItem}");
                    await _unitOfWork.empProductionRecordRepository.RemoveAsync(t => t.Id == recordToDelete.Id);
                }
            }

            // Insert or Update Records
            foreach (var record in model.Records)
            {
                // Map client-side Status to server-side AppraisalStatus
                var mappedStatus = statusMap[(int)record.Status.Value];

                if (string.IsNullOrEmpty(record.Id)) // New Record
                {
                    var newRecord = new ProductionRecord
                    {
                        Id = Guid.NewGuid().ToString(),
                        ProductionItem = record.ProductionItem,
                        UnitType = record.UnitType,
                        Weightage = record.Weightage,
                        TargetUnits = record.TargetUnits,
                        Empscore = record.Empscore,
                        TargetEfficiency = record.TargetEfficiency ?? 0m,
                        UnitsProduced = record.UnitsProduced,
                        EfficiencyRate = record.EfficiencyRate ?? 0m,
                        Remarks = record.Remarks,
                        AdminDocument = record.AdminDocument,
                        UserDocument = record.UserDocument,
                        EmployeeComments = record.EmployeeComments,
                        AdminRemarks = record.AdminRemarks,
                        AchievementPercentage = record.AchievementPercentage,
                        Status = mappedStatus,
                        AppraisalCycleId = model.AppraisalCycleId,
                        EmpID = model.EmpId,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        UpdateByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    };
                    Console.WriteLine($"Saving new Production Record: {record.ProductionItem}, Status: {(int)newRecord.Status} ({newRecord.Status}), AdminDocument: {newRecord.AdminDocument}, UserDocument: {newRecord.UserDocument}");
                    await _unitOfWork.empProductionRecordRepository.AddAsync(newRecord);
                }
                else // Update existing
                {
                    var existing = existingRecords.FirstOrDefault(s => s.Id == record.Id);
                    if (existing != null)
                    {
                        existing.ProductionItem = record.ProductionItem;
                        existing.UnitType = record.UnitType;
                        existing.Weightage = record.Weightage;
                        existing.Empscore = record.Empscore;
                        existing.TargetUnits = record.TargetUnits;
                        existing.TargetEfficiency = record.TargetEfficiency ?? 0m;
                        existing.UnitsProduced = record.UnitsProduced;
                        existing.EfficiencyRate = record.EfficiencyRate ?? 0m;
                        existing.Remarks = record.Remarks;
                        existing.AdminDocument = record.AdminDocument ?? existing.AdminDocument;
                        existing.UserDocument = record.UserDocument ?? existing.UserDocument;
                        existing.EmployeeComments = record.EmployeeComments;
                        existing.AdminRemarks = record.AdminRemarks;
                        existing.AchievementPercentage = record.AchievementPercentage;
                        existing.Status = mappedStatus;
                        existing.DateUpdated = DateTime.UtcNow;
                        existing.UpdateByUserId = userId;
                        Console.WriteLine($"Updating Production Record: {record.ProductionItem}, Status: {(int)existing.Status} ({existing.Status}), AdminDocument: {existing.AdminDocument}, UserDocument: {existing.UserDocument}");
                        await _unitOfWork.empProductionRecordRepository.EditAsync(existing);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"Production record with ID '{record.Id}' not found." });
                    }
                }
            }

            // Save changes
            Console.WriteLine("Saving changes to database...");
            await _unitOfWork.empProductionRecordRepository.SaveAsync();
            Console.WriteLine("Changes saved successfully.");

            return Ok(new { error = false, message = "Production records saved/updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"InvalidOperationException: {ex.Message}");
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
            return StatusCode(500, new { error = true, message = "An error occurred while saving production records" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> SearchSkillMasterList(string searchTerm, string selectedValue, CancellationToken token)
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

            var skillList = await _unitOfWork.skillMasterRepository.GetAllSkillMasterAsync(
                searchTerm,
                companyId,
                selectedValue,
                token
            );

            return Ok(skillList);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetDocumentsByAppraisalCycleAndEmp(string appraisalCycleId, string empId, CancellationToken token)
    {
        try
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();

            var documentData = await _unitOfWork.appraisalDocumentModuleRepository
                .GetEmployeeDocumentsAsync(appraisalCycleId, empId, comid, userid, token);

            return Ok(new { success = true, data = documentData });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveEmpDocuments([FromForm] AppraisalDocumentDto model, CancellationToken token)
    {
        if (model == null || !model.Documents.Any())
        {
            return BadRequest(new { error = true, message = "Invalid document data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Shared field validation
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
            {
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });
            }

            if (string.IsNullOrEmpty(model.EmpId))
            {
                return BadRequest(new { error = true, message = "Employee ID is required" });
            }

            // Validate appraisal cycle
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate employee
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpId && !x.IsDelete, token);
            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
            }

            // Define valid statuses (enum-based)
            var validStatuses = new HashSet<AppraisalStatus>
        {
            AppraisalStatus.NotStarted,
            AppraisalStatus.Started,
            AppraisalStatus.Completed
        };

            // Map client-side status values to server-side AppraisalStatus
            var statusMap = new Dictionary<int, AppraisalStatus>
        {
            { 0, AppraisalStatus.NotStarted },
            { 1, AppraisalStatus.Started },
            { 4, AppraisalStatus.Completed }
        };

            // Validate each document
            foreach (var doc in model.Documents)
            {
                if (string.IsNullOrEmpty(doc.DocumentName))
                {
                    return BadRequest(new { error = true, message = "Document Name is required" });
                }

                if (string.IsNullOrEmpty(doc.UserDocument) && doc.UserDocumentFile == null)
                {
                    return BadRequest(new { error = true, message = $"User Document is required for document: {doc.DocumentName}" });
                }

                if (!doc.Status.HasValue || !statusMap.ContainsKey((int)doc.Status.Value))
                {
                    return BadRequest(new { error = true, message = $"Invalid status for document: {doc.DocumentName}" });
                }
            }

            // File upload validation
            string folder = "Media/Documentation";
            const long maxSize = 10 * 1024 * 1024; // 10 MB

            foreach (var doc in model.Documents)
            {
                if (doc.UserDocumentFile != null)
                {
                    if (doc.UserDocumentFile.Length > maxSize)
                    {
                        return BadRequest(new { error = true, message = $"User document for '{doc.DocumentName}' exceeds 10MB" });
                    }
                    doc.UserDocument = _fileService.FileUploadProcessing(doc.UserDocumentFile, folder);
                }
            }

            // Fetch existing documents for this employee & cycle
            var existingDocuments = await _unitOfWork.appraisalDocumentModuleRepository.GetByConditionAsync(
                x => x.EmpID == model.EmpId && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete, token);

            // Find documents to delete (soft delete)
            var submittedDocumentIds = model.Documents
                .Where(s => !string.IsNullOrEmpty(s.Id))
                .Select(s => s.Id)
                .ToHashSet();

            var documentsToDelete = existingDocuments
                .Where(s => !submittedDocumentIds.Contains(s.Id))
                .ToList();

            if (documentsToDelete.Any())
            {
                foreach (var doc in documentsToDelete)
                {
                    await _unitOfWork.appraisalDocumentModuleRepository.RemoveAsync(t => t.Id == doc.Id);
                }
            }

            // Insert or Update Documents
            foreach (var doc in model.Documents)
            {
                var mappedStatus = statusMap[(int)doc.Status.Value];

                if (string.IsNullOrEmpty(doc.Id)) // New Document
                {
                    var newDocument = new AppraisalDocumentModule
                    {
                        Id = Guid.NewGuid().ToString(),
                        DocumentName = doc.DocumentName,
                        Empscore = doc.Empscore,
                        UserDocument = doc.UserDocument,
                        Status = mappedStatus,
                        AppraisalCycleId = model.AppraisalCycleId,
                        EmpID = model.EmpId,
                        EmployeeComments = doc.EmployeeComments,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        UpdateByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    };
                    await _unitOfWork.appraisalDocumentModuleRepository.AddAsync(newDocument);
                }
                else // Update existing
                {
                    var existing = existingDocuments.FirstOrDefault(s => s.Id == doc.Id);
                    if (existing != null)
                    {
                        existing.DocumentName = doc.DocumentName;
                        existing.Empscore = doc.Empscore;
                        existing.UserDocument = doc.UserDocument ?? existing.UserDocument; // Preserve existing if no new file
                        existing.Status = mappedStatus;
                        existing.EmployeeComments = doc.EmployeeComments;
                        existing.DateUpdated = DateTime.UtcNow;
                        existing.UpdateByUserId = userId;
                        await _unitOfWork.appraisalDocumentModuleRepository.EditAsync(existing);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"Document with ID '{doc.Id}' not found." });
                    }
                }
            }

            // Save changes
            await _unitOfWork.appraisalDocumentModuleRepository.SaveAsync();

            return Ok(new { error = false, message = "Documents saved/updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while saving documents" });
        }
    }
    [HttpPost]
    public async Task<IActionResult> SaveEmpCompetencies([FromForm] CompetencyEmployeeDto model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid competency data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Shared field validation
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });

            if (string.IsNullOrEmpty(model.EmpId))
                return BadRequest(new { error = true, message = "Employee ID is required" });

            // Validate appraisal cycle
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate employee
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpId && !x.IsDelete, token);
            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
            }

            // Allowed completion statuses (enum-based)
            var validStatuses = new HashSet<AppraisalStatus>
        {
            AppraisalStatus.NotStarted,
            AppraisalStatus.Started,
            AppraisalStatus.Completed
        };

            // Validate each competency
            foreach (var competency in model.Competencies)
            {
                if (string.IsNullOrEmpty(competency.CompetencyName))
                    return BadRequest(new { error = true, message = "Competency Name is required" });

                if (competency.Weightage < 0 || competency.Weightage > 100)
                    return BadRequest(new { error = true, message = $"Weightage must be between 0 and 100 for competency: {competency.CompetencyName}" });

                if (!competency.Status.HasValue || !validStatuses.Contains(competency.Status.Value))
                    return BadRequest(new { error = true, message = $"Invalid completion status for competency: {competency.CompetencyName}" });
            }

            // Validate total weightage (allow 0 or 100)
            var totalWeightage = model.Competencies.Sum(x => x.Weightage);

            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage for competencies must be either 0% or exactly 100%. Current total: {totalWeightage}%"
                });
            }


            // File upload validation
            string folder = "Media/CompetencyDocuments";
            const long maxSize = 10 * 1024 * 1024; // 10 MB

            foreach (var competency in model.Competencies)
            {
                // Validate AdminDocumentFile
                if (competency.AdminDocumentFile != null)
                {
                    Console.WriteLine($"AdminDocumentFile received: {competency.AdminDocumentFile.FileName}, Size: {competency.AdminDocumentFile.Length}");
                    if (competency.AdminDocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"Admin document for '{competency.CompetencyName}' exceeds 10MB" });

                    competency.AdminDocument = _fileService.FileUploadProcessing(competency.AdminDocumentFile, folder);
                    Console.WriteLine($"AdminDocument saved as: {competency.AdminDocument}");
                }

                // Validate UserDocumentFile
                if (competency.UserDocumentFile != null)
                {
                    if (competency.UserDocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"User document for '{competency.CompetencyName}' exceeds 10MB" });

                    competency.UserDocument = _fileService.FileUploadProcessing(competency.UserDocumentFile, folder);
                }
            }

            // Fetch existing competencies for this employee & cycle
            var existingCompetencies = await _unitOfWork.empCompetencyRepository.GetByConditionAsync(
                x => x.EmpID == model.EmpId && x.AppraisalCycleID == model.AppraisalCycleId && !x.IsDelete, token);

            // Find competencies to delete (soft delete)
            var submittedCompetencyIds = model.Competencies
                .Where(s => !string.IsNullOrEmpty(s.Id))
                .Select(s => s.Id)
                .ToHashSet();

            var competenciesToDelete = existingCompetencies
                .Where(s => !submittedCompetencyIds.Contains(s.Id))
                .ToList();

            // Soft delete competencies not in the submitted list
            if (competenciesToDelete.Any())
            {
                foreach (var competencyToDelete in competenciesToDelete)
                {
                    await _unitOfWork.empCompetencyRepository.RemoveAsync(t => t.Id == competencyToDelete.Id);
                }
            }

            // Insert or Update Competencies
            foreach (var competency in model.Competencies)
            {
                if (string.IsNullOrEmpty(competency.Id)) // New Competency
                {
                    var newCompetency = new EmployeeCompetency
                    {
                        Id = Guid.NewGuid().ToString(),
                        CompetencyName = competency.CompetencyName,
                        Weightage = competency.Weightage,
                        ExpectedLevel = competency.ExpectedLevel,
                        Empscore = competency.Empscore,
                        ActualLevel = competency.ActualLevel,
                        AdminDocument = competency.AdminDocument,
                        UserDocument = competency.UserDocument,
                        AdminRemarks = competency.AdminRemarks,
                        UserRemarks = competency.UserRemarks,
                        GapAnalysis = competency.GapAnalysis,
                        AchievementPercentage = competency.AchievementPercentage,
                        EmployeeComments = competency.EmployeeComments,
                        Status = competency.Status.Value,
                        AppraisalCycleID = model.AppraisalCycleId,
                        EmpID = model.EmpId,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        UpdateByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    };
                    await _unitOfWork.empCompetencyRepository.AddAsync(newCompetency);
                }
                else // Update existing
                {
                    var existing = existingCompetencies.FirstOrDefault(s => s.Id == competency.Id);
                    if (existing != null)
                    {
                        existing.CompetencyName = competency.CompetencyName;
                        existing.Weightage = competency.Weightage;
                        existing.ExpectedLevel = competency.ExpectedLevel;
                        existing.Empscore = competency.Empscore;
                        existing.ActualLevel = competency.ActualLevel;
                        existing.AdminDocument = competency.AdminDocument ?? existing.AdminDocument;
                        existing.UserDocument = competency.UserDocument ?? existing.UserDocument;
                        existing.AdminRemarks = competency.AdminRemarks;
                        existing.UserRemarks = competency.UserRemarks;
                        existing.GapAnalysis = competency.GapAnalysis;
                        existing.AchievementPercentage = competency.AchievementPercentage;
                        existing.EmployeeComments = competency.EmployeeComments;
                        existing.Status = competency.Status.Value;
                        existing.DateUpdated = DateTime.UtcNow;
                        existing.UpdateByUserId = userId;
                        await _unitOfWork.empCompetencyRepository.EditAsync(existing);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"Competency with ID '{competency.Id}' not found." });
                    }
                }
            }

            // Save changes
            await _unitOfWork.empCompetencyRepository.SaveAsync();

            return Ok(new { error = false, message = "Competencies saved/updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while saving competencies" });
        }
    }
    [HttpPost]
    public async Task<IActionResult> SaveEmpDisciplines([FromForm] DisciplineEmployeeDto model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { error = true, message = "Invalid discipline data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Shared field validation
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });

            if (string.IsNullOrEmpty(model.EmpId))
                return BadRequest(new { error = true, message = "Employee ID is required" });

            // Validate appraisal cycle
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate employee
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpId && !x.IsDelete, token);
            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Employee ID: {model.EmpId}" });
            }

            // Allowed completion statuses (enum-based)
            var validStatuses = new HashSet<AppraisalStatus>
        {
            AppraisalStatus.NotStarted,
            AppraisalStatus.Started,
            AppraisalStatus.Completed
        };

            // Validate each discipline
            foreach (var discipline in model.Disciplines)
            {
                if (string.IsNullOrEmpty(discipline.DisciplineName))
                    return BadRequest(new { error = true, message = "Discipline Name is required" });

                if (discipline.Weightage < 0 || discipline.Weightage > 100)
                    return BadRequest(new { error = true, message = $"Weightage must be between 0 and 100 for discipline: {discipline.DisciplineName}" });

                if (!discipline.Status.HasValue || !validStatuses.Contains(discipline.Status.Value))
                    return BadRequest(new { error = true, message = $"Invalid completion status for discipline: {discipline.DisciplineName}" });
            }

            // Validate total weightage (allow 0 or 100)
            var totalWeightage = model.Disciplines.Sum(x => x.Weightage);

            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100m) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage for disciplines must be either 0% or exactly 100%. Current total: {totalWeightage}%"
                });
            }


            // File upload validation
            string folder = "Media/DisciplineDocuments";
            const long maxSize = 10 * 1024 * 1024; // 10 MB

            foreach (var discipline in model.Disciplines)
            {
                // Validate AdminDocumentFile
                if (discipline.AdminDocumentFile != null)
                {
                    Console.WriteLine($"AdminDocumentFile received: {discipline.AdminDocumentFile.FileName}, Size: {discipline.AdminDocumentFile.Length}");
                    if (discipline.AdminDocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"Admin document for '{discipline.DisciplineName}' exceeds 10MB" });

                    discipline.AdminDocument = _fileService.FileUploadProcessing(discipline.AdminDocumentFile, folder);
                    Console.WriteLine($"AdminDocument saved as: {discipline.AdminDocument}");
                }

                // Validate UserDocumentFile
                if (discipline.UserDocumentFile != null)
                {
                    Console.WriteLine($"UserDocumentFile received: {discipline.UserDocumentFile.FileName}, Size: {discipline.UserDocumentFile.Length}");
                    if (discipline.UserDocumentFile.Length > maxSize)
                        return BadRequest(new { error = true, message = $"User document for '{discipline.DisciplineName}' exceeds 10MB" });

                    discipline.UserDocument = _fileService.FileUploadProcessing(discipline.UserDocumentFile, folder);
                    Console.WriteLine($"UserDocument saved as: {discipline.UserDocument}");
                }
            }

            // Fetch existing disciplines for this employee & cycle
            var existingDisciplines = await _unitOfWork.empDisciplineRepository.GetByConditionAsync(
                x => x.EmpID == model.EmpId && x.AppraisalCycleID == model.AppraisalCycleId && !x.IsDelete, token);

            // Find disciplines to delete (soft delete)
            var submittedDisciplineIds = model.Disciplines
                .Where(s => !string.IsNullOrEmpty(s.Id))
                .Select(s => s.Id)
                .ToHashSet();

            var disciplinesToDelete = existingDisciplines
                .Where(s => !submittedDisciplineIds.Contains(s.Id))
                .ToList();

            // Soft delete disciplines not in the submitted list
            if (disciplinesToDelete.Any())
            {
                foreach (var disciplineToDelete in disciplinesToDelete)
                {
                    await _unitOfWork.empDisciplineRepository.RemoveAsync(t => t.Id == disciplineToDelete.Id);
                }
            }

            // Insert or Update Disciplines
            foreach (var discipline in model.Disciplines)
            {
                if (string.IsNullOrEmpty(discipline.Id)) // New Discipline
                {
                    var newDiscipline = new EmployeeDiscipline
                    {
                        Id = Guid.NewGuid().ToString(),
                        DisciplineName = discipline.DisciplineName,
                        Weightage = discipline.Weightage,
                        AdminDocument = discipline.AdminDocument,
                        Empscore = discipline.Empscore,
                        UserDocument = discipline.UserDocument,
                        EmployeeComments = discipline.EmployeeComments,
                        AdminExpectation = discipline.AdminExpectation,
                        EmployeeResponse = discipline.EmployeeResponse,
                        Status = discipline.Status.Value,
                        AppraisalCycleID = model.AppraisalCycleId,
                        EmpID = model.EmpId,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        UpdateByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    };
                    await _unitOfWork.empDisciplineRepository.AddAsync(newDiscipline);
                }
                else // Update existing
                {
                    var existing = existingDisciplines.FirstOrDefault(s => s.Id == discipline.Id);
                    if (existing != null)
                    {
                        existing.DisciplineName = discipline.DisciplineName;
                        existing.Weightage = discipline.Weightage;
                        existing.Empscore = discipline.Empscore;
                        existing.AdminDocument = discipline.AdminDocument ?? existing.AdminDocument;
                        existing.UserDocument = discipline.UserDocument ?? existing.UserDocument;
                        existing.EmployeeComments = discipline.EmployeeComments;
                        existing.AdminExpectation = discipline.AdminExpectation;
                        existing.EmployeeResponse = discipline.EmployeeResponse;
                        existing.Status = discipline.Status.Value;
                        existing.DateUpdated = DateTime.UtcNow;
                        existing.UpdateByUserId = userId;
                        await _unitOfWork.empDisciplineRepository.EditAsync(existing);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"Discipline with ID '{discipline.Id}' not found." });
                    }
                }
            }

            // Save changes
            await _unitOfWork.empDisciplineRepository.SaveAsync();

            return Ok(new { error = false, message = "Disciplines saved/updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while saving disciplines" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveProjectContributors([FromForm] ProjectContributorUpdateDto model, CancellationToken token)
    {
        if (model == null || !model.Contributors.Any())
        {
            return BadRequest(new { error = true, message = "Invalid contributor data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { error = true, message = "Company or user information is missing" });
        }

        try
        {
            // Log incoming data for debugging
            Console.WriteLine($"Received Contributors Count: {model.Contributors.Count}");
            foreach (var contributor in model.Contributors)
            {
                Console.WriteLine($"Contributor: {contributor.ContributorId}, Project: {contributor.ProjectAppraisalId}, Status: {contributor.Status?.ToString()} ({(int?)contributor.Status})");
                if (contributor.ContributorDocumentsFile != null)
                {
                    Console.WriteLine($"File received: {contributor.ContributorDocumentsFile.FileName}, Size: {contributor.ContributorDocumentsFile.Length}");
                }
            }

            // Validate shared fields
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });

            if (string.IsNullOrEmpty(model.ContributorId))
                return BadRequest(new { error = true, message = "Contributor ID is required" });

            // Validate appraisal cycle existence
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete && x.CompanyId == companyId, token);
            if (!cycleExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate contributor (employee) existence
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.ContributorId && !x.IsDelete && x.CompanyId == companyId, token);
            if (!employeeExists)
            {
                return BadRequest(new { error = true, message = $"Invalid Contributor ID: {model.ContributorId}" });
            }

            // Define valid statuses
            var validStatuses = new HashSet<AppraisalStatus>
        {
            AppraisalStatus.NotStarted,
            AppraisalStatus.Started,
            AppraisalStatus.Completed
        };

            // Validate each contributor
            foreach (var contributor in model.Contributors)
            {
                if (string.IsNullOrEmpty(contributor.ProjectAppraisalId))
                {
                    Console.WriteLine($"Validation failed: ProjectAppraisalId is null or empty for contributor: {contributor.ContributorId}");
                    return BadRequest(new { error = true, message = "Project Appraisal ID is required" });
                }

                if (contributor.EffortPercentage.HasValue && (contributor.EffortPercentage < 0 || contributor.EffortPercentage > 100))
                {
                    Console.WriteLine($"Validation failed: Invalid EffortPercentage {contributor.EffortPercentage} for contributor: {contributor.ContributorId}");
                    return BadRequest(new { error = true, message = $"Effort Percentage must be between 0 and 100 for contributor in project: {contributor.ProjectAppraisalId}" });
                }

                if (contributor.HoursWorked.HasValue && contributor.HoursWorked < 0)
                {
                    Console.WriteLine($"Validation failed: Invalid HoursWorked {contributor.HoursWorked} for contributor: {contributor.ContributorId}");
                    return BadRequest(new { error = true, message = $"Hours Worked cannot be negative for contributor in project: {contributor.ProjectAppraisalId}" });
                }

                // Validate Status
                if (!contributor.Status.HasValue)
                {
                    Console.WriteLine($"Validation failed: Status is null for contributor: {contributor.ContributorId}");
                    return BadRequest(new { error = true, message = $"Status is required for contributor in project: {contributor.ProjectAppraisalId}" });
                }

                if (!validStatuses.Contains(contributor.Status.Value))
                {
                    Console.WriteLine($"Validation failed: Invalid Status {contributor.Status.Value} for contributor: {contributor.ContributorId}");
                    return BadRequest(new { error = true, message = $"Invalid status {contributor.Status.Value} for contributor in project: {contributor.ProjectAppraisalId}" });
                }

                // Validate project existence
                var projectExists = await _unitOfWork.projectappraisalRepository.AnyAsync(
                    x => x.Id == contributor.ProjectAppraisalId && !x.IsDelete && x.AppraisalCycle.CompanyId == companyId, token);
                if (!projectExists)
                {
                    Console.WriteLine($"Validation failed: Invalid ProjectAppraisalId {contributor.ProjectAppraisalId} for contributor: {contributor.ContributorId}");
                    return BadRequest(new { error = true, message = $"Invalid Project ID: {contributor.ProjectAppraisalId}" });
                }
            }

            // Handle file uploads
            string folder = "Media/ProjectDocuments";
            var allowedTypes = new[] {
            "application/pdf",
            "image/jpeg",
            "image/png",
            "image/gif",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", // .xlsx
            "application/vnd.ms-excel", // .xls
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document", // .docx
            "application/msword" // .doc
        };
            const long maxSize = 10 * 1024 * 1024; // 10MB

            foreach (var contributor in model.Contributors)
            {
                if (contributor.ContributorDocumentsFile != null)
                {
                    Console.WriteLine($"Processing file: {contributor.ContributorDocumentsFile.FileName}, Size: {contributor.ContributorDocumentsFile.Length}");

                    if (!allowedTypes.Contains(contributor.ContributorDocumentsFile.ContentType))
                    {
                        Console.WriteLine($"Validation failed: Invalid file type {contributor.ContributorDocumentsFile.ContentType} for contributor document in project: {contributor.ProjectAppraisalId}");
                        return BadRequest(new { error = true, message = $"Invalid file type for contributor document in project: {contributor.ProjectAppraisalId}. Allowed types: PDF, JPG, PNG, GIF, XLSX, XLS, DOCX, DOC" });
                    }

                    if (contributor.ContributorDocumentsFile.Length > maxSize)
                    {
                        Console.WriteLine($"Validation failed: Contributor document size {contributor.ContributorDocumentsFile.Length} exceeds 10MB for project: {contributor.ProjectAppraisalId}");
                        return BadRequest(new { error = true, message = $"Contributor document for project: {contributor.ProjectAppraisalId} exceeds 10MB limit" });
                    }

                    try
                    {
                        var uploadedFilePath = _fileService.FileUploadProcessing(contributor.ContributorDocumentsFile, folder);
                        if (!string.IsNullOrEmpty(uploadedFilePath))
                        {
                            contributor.ContributorDocuments = uploadedFilePath;
                            Console.WriteLine($"File uploaded successfully: {uploadedFilePath}");
                        }
                        else
                        {
                            Console.WriteLine($"File upload failed for project: {contributor.ProjectAppraisalId}");
                            return BadRequest(new { error = true, message = $"Failed to upload contributor document for project: {contributor.ProjectAppraisalId}" });
                        }
                    }
                    catch (Exception uploadEx)
                    {
                        Console.WriteLine($"File upload exception for project {contributor.ProjectAppraisalId}: {uploadEx.Message}");
                        return BadRequest(new { error = true, message = $"Error uploading contributor document for project: {contributor.ProjectAppraisalId}" });
                    }
                }
            }

            // Fetch existing contributors for the appraisal cycle and contributor
            var existingContributors = await _unitOfWork.projectcontributorRepository.GetByConditionAsync(
                x => x.ContributorId == model.ContributorId
                    && x.ProjectAppraisal.AppraisalCycleId == model.AppraisalCycleId
                    && x.ProjectAppraisal.AppraisalCycle.CompanyId == companyId
                    && !x.IsDelete, token);

            Console.WriteLine($"Found {existingContributors.Count()} existing contributors to update");

            // Update contributors
            int updatedCount = 0;
            foreach (var contributor in model.Contributors)
            {
                var existingContributor = existingContributors.FirstOrDefault(c =>
                    c.ProjectAppraisalId == contributor.ProjectAppraisalId && c.ContributorId == model.ContributorId);

                if (existingContributor != null)
                {
                    // Update all contributor fields
                    existingContributor.Role = contributor.Role;
                    existingContributor.ContributionDescription = contributor.ContributionDescription;
                    existingContributor.Deliverables = contributor.Deliverables;
                    existingContributor.TasksCompleted = contributor.TasksCompleted;
                    existingContributor.EffortPercentage = contributor.EffortPercentage;
                    existingContributor.HoursWorked = contributor.HoursWorked;
                    existingContributor.SkillsApplied = contributor.SkillsApplied;
                    existingContributor.Status = contributor.Status;
                    existingContributor.Empscore = contributor.Empscore;
                    existingContributor.DateUpdated = DateTime.UtcNow;

                    // Update document path if new file was uploaded, otherwise keep existing
                    if (!string.IsNullOrEmpty(contributor.ContributorDocuments))
                    {
                        existingContributor.ContributorDocuments = contributor.ContributorDocuments;
                    }

                    Console.WriteLine($"Updating Contributor: {contributor.ContributorId} in Project: {contributor.ProjectAppraisalId}");
                    await _unitOfWork.projectcontributorRepository.EditAsync(existingContributor);
                    updatedCount++;
                }
                else
                {
                    Console.WriteLine($"Contributor not found for ProjectAppraisalId: {contributor.ProjectAppraisalId}, ContributorId: {contributor.ContributorId}");
                    return BadRequest(new { error = true, message = $"Contributor not found for project: {contributor.ProjectAppraisalId}" });
                }
            }

            // Save changes
            Console.WriteLine($"Saving {updatedCount} contributor updates to database...");
            await _unitOfWork.projectcontributorRepository.SaveAsync();
            Console.WriteLine("Changes saved successfully.");

            return Ok(new
            {
                error = false,
                message = $"Successfully updated",
                updatedCount = updatedCount
            });
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"InvalidOperationException: {ex.Message}");
            return BadRequest(new { error = true, message = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}\nStackTrace: {ex.StackTrace}");
            return StatusCode(500, new { error = true, message = $"An error occurred while saving contributor details: {ex.Message}" });
        }
    }


    [HttpPost]
    public async Task<IActionResult> SaveDisciplineTemplates([FromForm] SaveDisciplineTemplatesModel model, CancellationToken token)
    {
        if (model == null || model.disciplineTemplates == null || !model.disciplineTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid discipline template data" });
        }

        try
        {
            // Retrieve company and user information
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { error = true, message = "Company or user information is missing" });
            }

            // Get designationId from the first template
            var designationId = model.disciplineTemplates.FirstOrDefault()?.DesignationID;
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { error = true, message = "Designation ID is required" });
            }

            // File upload validation (before processing templates)
            string folder = "Media/DisciplineTemplate";
            const long maxSize = 10 * 1024 * 1024; // 10 MB

            foreach (var disciplineTemplateDto in model.disciplineTemplates)
            {
                if (disciplineTemplateDto.DocumentFile != null && disciplineTemplateDto.DocumentFile.Length > 0)
                {
                    if (disciplineTemplateDto.DocumentFile.Length > maxSize)
                    {
                        return BadRequest(new { error = true, message = $"File for discipline '{disciplineTemplateDto.DisciplineName}' exceeds 10MB" });
                    }

                    // Upload file
                    disciplineTemplateDto.AdminDocument = _fileService.FileUploadProcessing(disciplineTemplateDto.DocumentFile, folder);
                }
            }

            // Validate total weightage
            decimal totalWeightage = model.disciplineTemplates.Sum(t => t.Weightage ?? 0);
            if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
            {
                return BadRequest(new
                {
                    error = true,
                    message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
                });
            }

            // Validate mode
            if (string.IsNullOrEmpty(model.mode) || (model.mode.ToLower() != "create" && model.mode.ToLower() != "edit"))
            {
                return BadRequest(new { error = true, message = "Invalid mode. Use 'Create' or 'Edit'." });
            }

            // Check if templates already exist for create mode
            if (model.mode?.ToLower() == "create")
            {
                bool templatesExist = await _unitOfWork.disciplineTemplatesRepository.AnyAsync(
                    t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);

                if (templatesExist)
                {
                    return BadRequest(new { error = true, message = "A discipline template already exists for this designation. Please edit the existing template." });
                }
            }

            // Get existing templates for this designation
            var existingTemplates = await _unitOfWork.disciplineTemplatesRepository
                .GetByConditionAsync(t => t.DesignationID == designationId &&
                                         t.CompanyId == companyId &&
                                         !t.IsDelete, token);

            var submittedIds = model.disciplineTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

            // Process new and updated templates
            foreach (var disciplineTemplateDto in model.disciplineTemplates)
            {
                // Validate required fields
                if (string.IsNullOrEmpty(disciplineTemplateDto.DisciplineName))
                {
                    return BadRequest(new { error = true, message = "Discipline Name is required." });
                }

                if (!disciplineTemplateDto.Weightage.HasValue || disciplineTemplateDto.Weightage < 0)
                {
                    return BadRequest(new { error = true, message = "Weightage must be greater than 0." });
                }

                bool isNew = string.IsNullOrEmpty(disciplineTemplateDto.Id);

                // Map DisciplineTemplateDto to DisciplineTemplate entity
                var disciplineTemplate = new DisciplineTemplate
                {
                    Id = isNew ? Guid.NewGuid().ToString() : disciplineTemplateDto.Id,
                    DesignationID = designationId,
                    DisciplineName = disciplineTemplateDto.DisciplineName,
                    Weightage = disciplineTemplateDto.Weightage ?? 0,
                    AppraisalCycleID = disciplineTemplateDto.AppraisalCycleID,
                    AdminDocument = disciplineTemplateDto.AdminDocument,
                    AdminExpectation = disciplineTemplateDto.AdminExpectation,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    IsActive = true, // Default, assuming similar to Competency
                    ActivationDate = DateTime.UtcNow, // Default, assuming similar
                    DeactivationDate = null, // Default
                    StatusReason = null // Default
                };

                if (isNew)
                {
                    // Check for duplicate DisciplineName
                    bool disciplineExists = await _unitOfWork.disciplineTemplatesRepository.AnyAsync(
                        t => t.DesignationID == designationId &&
                             t.DisciplineName == disciplineTemplate.DisciplineName &&
                             t.CompanyId == companyId &&
                             !t.IsDelete, token);

                    if (disciplineExists)
                    {
                        return BadRequest(new { error = true, message = $"Duplicate discipline '{disciplineTemplate.DisciplineName}' found for designation" });
                    }

                    await _unitOfWork.disciplineTemplatesRepository.AddAsync(disciplineTemplate);
                }
                else
                {
                    // Update existing - Fetch the existing record
                    var existingTemplate = await _unitOfWork.disciplineTemplatesRepository.GetByIdAsync(disciplineTemplateDto.Id, token);
                    if (existingTemplate != null)
                    {
                        // Check for duplicate DisciplineName if changed
                        if (existingTemplate.DisciplineName != disciplineTemplate.DisciplineName)
                        {
                            bool disciplineExists = await _unitOfWork.disciplineTemplatesRepository.AnyAsync(
                                t => t.DesignationID == designationId &&
                                     t.DisciplineName == disciplineTemplate.DisciplineName &&
                                     t.CompanyId == companyId &&
                                     t.Id != disciplineTemplateDto.Id &&
                                     !t.IsDelete, token);

                            if (disciplineExists)
                            {
                                return BadRequest(new { error = true, message = $"Duplicate discipline '{disciplineTemplate.DisciplineName}' found for designation" });
                            }
                        }

                        // Update fields
                        existingTemplate.DisciplineName = disciplineTemplate.DisciplineName;
                        existingTemplate.Weightage = disciplineTemplate.Weightage;
                        existingTemplate.AppraisalCycleID = disciplineTemplate.AppraisalCycleID;
                        existingTemplate.AdminDocument = disciplineTemplate.AdminDocument;
                        existingTemplate.AdminExpectation = disciplineTemplate.AdminExpectation;
                        existingTemplate.CompanyId = companyId;
                        existingTemplate.CreatedByUserId = userId;
                        existingTemplate.UpdateByUserId = userId;
                        existingTemplate.DateUpdated = DateTime.UtcNow;
                        existingTemplate.IsActive = true;
                        existingTemplate.ActivationDate = DateTime.UtcNow;

                        await _unitOfWork.disciplineTemplatesRepository.EditAsync(existingTemplate);
                    }
                    else
                    {
                        return BadRequest(new { error = true, message = $"Discipline template with ID '{disciplineTemplateDto.Id}' not found." });
                    }
                }
            }

            // Delete templates that are no longer in the request (soft delete)
            if (existingTemplates != null && existingTemplates.Any())
            {
                var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();

                foreach (var templateToDelete in templatesToDelete)
                {
                    // Use SoftDeleteAsync method from your repository
                    await _unitOfWork.disciplineTemplatesRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
                }
            }

            // Save changes to the database
            await _unitOfWork.disciplineTemplatesRepository.SaveAsync();

            return Ok(new { error = false, message = "Discipline templates saved successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }


    //[HttpPost]
    //public async Task<IActionResult> SaveDisciplineTemplates([FromForm] SaveDisciplineTemplatesModel model, CancellationToken token)
    //{
    //    if (model == null || model.disciplineTemplates == null || !model.disciplineTemplates.Any())
    //    {
    //        return BadRequest(new { error = true, message = "Invalid discipline template data" });
    //    }

    //    var companyId = User.GetCompanyId();
    //    var userId = User.GetUserId();

    //    if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //    {
    //        return BadRequest(new { error = true, message = "Company or user information is missing" });
    //    }

    //    try
    //    {
    //        // Audit logging setup
    //        var jsonOptions = new System.Text.Json.JsonSerializerOptions
    //        {
    //            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
    //            WriteIndented = true,
    //            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    //        };

    //        object? oldDetached = null;
    //        bool isUpdate = model.disciplineTemplates.Any(t => !string.IsNullOrEmpty(t.Id));

    //        if (isUpdate)
    //        {
    //            var existingTemplatesForAudit = new List<DisciplineTemplate>();

    //            foreach (var disciplineTemplateDto in model.disciplineTemplates)
    //            {
    //                if (!string.IsNullOrEmpty(disciplineTemplateDto.Id))
    //                {
    //                    var existing = await _unitOfWork.disciplineTemplatesRepository.GetByIdAsync(disciplineTemplateDto.Id, token);
    //                    if (existing != null)
    //                    {
    //                        existingTemplatesForAudit.Add(existing);
    //                    }
    //                }
    //            }

    //            oldDetached = existingTemplatesForAudit.Select(t => System.Text.Json.JsonSerializer.Deserialize<DisciplineTemplate>(
    //                System.Text.Json.JsonSerializer.Serialize(t, jsonOptions), jsonOptions
    //            )).ToList();
    //        }

            
    //        var designationId = model.disciplineTemplates.FirstOrDefault()?.DesignationID;
    //        if (string.IsNullOrEmpty(designationId))
    //        {
    //            return BadRequest(new { error = true, message = "Designation ID is required" });
    //        }

    //        // File upload validation (before processing templates)
    //        string folder = "Media/DisciplineTemplate";
    //        const long maxSize = 10 * 1024 * 1024; // 10 MB
    //        foreach (var disciplineTemplateDto in model.disciplineTemplates)
    //        {
    //            if (disciplineTemplateDto.DocumentFile != null && disciplineTemplateDto.DocumentFile.Length > 0)
    //            {
    //                if (disciplineTemplateDto.DocumentFile.Length > maxSize)
    //                {
    //                    return BadRequest(new { error = true, message = $"File for discipline '{disciplineTemplateDto.DisciplineName}' exceeds 10MB" });
    //                }
    //                disciplineTemplateDto.AdminDocument = _fileService.FileUploadProcessing(disciplineTemplateDto.DocumentFile, folder);
    //            }
    //        }

    //        // Validate total weightage
    //        decimal totalWeightage = model.disciplineTemplates.Sum(t => t.Weightage ?? 0);
    //        if (totalWeightage != 0 && Math.Abs(totalWeightage - 100) > 0.01m)
    //        {
    //            return BadRequest(new
    //            {
    //                error = true,
    //                message = $"Total weightage must be exactly 100% or 0%. Current: {totalWeightage}%"
    //            });
    //        }

    //        // Validate mode
    //        if (string.IsNullOrEmpty(model.mode) || (model.mode.ToLower() != "create" && model.mode.ToLower() != "edit"))
    //        {
    //            return BadRequest(new { error = true, message = "Invalid mode. Use 'Create' or 'Edit'." });
    //        }

    //        // Check if templates already exist for create mode
    //        if (model.mode?.ToLower() == "create")
    //        {
    //            bool templatesExist = await _unitOfWork.disciplineTemplatesRepository.AnyAsync(
    //                t => t.DesignationID == designationId && t.CompanyId == companyId && !t.IsDelete, token);
    //            if (templatesExist)
    //            {
    //                return BadRequest(new { error = true, message = "A discipline template already exists for this designation. Please edit the existing template." });
    //            }
    //        }

    //        // Get existing templates for this designation
    //        var existingTemplates = await _unitOfWork.disciplineTemplatesRepository
    //            .GetByConditionAsync(t => t.DesignationID == designationId &&
    //                                     t.CompanyId == companyId &&
    //                                     !t.IsDelete, token);

    //        var submittedIds = model.disciplineTemplates.Where(t => !string.IsNullOrEmpty(t.Id)).Select(t => t.Id).ToHashSet();

    //        foreach (var disciplineTemplateDto in model.disciplineTemplates)
    //        {
    //            // Validate required fields
    //            if (string.IsNullOrEmpty(disciplineTemplateDto.DisciplineName))
    //            {
    //                return BadRequest(new { error = true, message = "Discipline Name is required." });
    //            }

    //            if (!disciplineTemplateDto.Weightage.HasValue || disciplineTemplateDto.Weightage < 0)
    //            {
    //                return BadRequest(new { error = true, message = "Weightage must be greater than 0." });
    //            }

    //            bool isNew = string.IsNullOrEmpty(disciplineTemplateDto.Id);

    //            // Map DisciplineTemplateDto to DisciplineTemplate entity
    //            var disciplineTemplate = new DisciplineTemplate
    //            {
    //                Id = isNew ? Guid.NewGuid().ToString() : disciplineTemplateDto.Id,
    //                DesignationID = designationId,
    //                DisciplineName = disciplineTemplateDto.DisciplineName,
    //                Weightage = disciplineTemplateDto.Weightage ?? 0,
    //                AppraisalCycleID = disciplineTemplateDto.AppraisalCycleID,
    //                AdminDocument = disciplineTemplateDto.AdminDocument,
    //                AdminExpectation = disciplineTemplateDto.AdminExpectation,
    //                CompanyId = companyId,
    //                CreatedByUserId = userId,
    //                DateAdded = DateTime.UtcNow,
    //                DateUpdated = DateTime.UtcNow,
    //                IsActive = true,
    //                ActivationDate = DateTime.UtcNow,
    //                DeactivationDate = null,
    //                StatusReason = null
    //            };

    //            if (isNew)
    //            {
    //                // Check for duplicate DisciplineName
    //                bool disciplineExists = await _unitOfWork.disciplineTemplatesRepository.AnyAsync(
    //                    t => t.DesignationID == designationId &&
    //                         t.DisciplineName == disciplineTemplate.DisciplineName &&
    //                         t.CompanyId == companyId &&
    //                         !t.IsDelete, token);
    //                if (disciplineExists)
    //                {
    //                    return BadRequest(new { error = true, message = $"Duplicate discipline '{disciplineTemplate.DisciplineName}' found for designation" });
    //                }
    //                await _unitOfWork.disciplineTemplatesRepository.AddAsync(disciplineTemplate);
    //            }
    //            else
    //            {
    //                // Update existing - Fetch the existing record
    //                var existingTemplate = await _unitOfWork.disciplineTemplatesRepository.GetByIdAsync(disciplineTemplateDto.Id, token);
    //                if (existingTemplate != null)
    //                {
    //                    // Check for duplicate DisciplineName if changed
    //                    if (existingTemplate.DisciplineName != disciplineTemplate.DisciplineName)
    //                    {
    //                        bool disciplineExists = await _unitOfWork.disciplineTemplatesRepository.AnyAsync(
    //                            t => t.DesignationID == designationId &&
    //                                 t.DisciplineName == disciplineTemplate.DisciplineName &&
    //                                 t.CompanyId == companyId &&
    //                                 t.Id != disciplineTemplateDto.Id &&
    //                                 !t.IsDelete, token);
    //                        if (disciplineExists)
    //                        {
    //                            return BadRequest(new { error = true, message = $"Duplicate discipline '{disciplineTemplate.DisciplineName}' found for designation" });
    //                        }
    //                    }

    //                    // Update fields
    //                    existingTemplate.DisciplineName = disciplineTemplate.DisciplineName;
    //                    existingTemplate.Weightage = disciplineTemplate.Weightage;
    //                    existingTemplate.AppraisalCycleID = disciplineTemplate.AppraisalCycleID;
    //                    existingTemplate.AdminDocument = disciplineTemplate.AdminDocument;
    //                    existingTemplate.AdminExpectation = disciplineTemplate.AdminExpectation;
    //                    existingTemplate.CompanyId = companyId;
    //                    existingTemplate.CreatedByUserId = userId;
    //                    existingTemplate.UpdateByUserId = userId;
    //                    existingTemplate.DateUpdated = DateTime.UtcNow;
    //                    existingTemplate.IsActive = true;
    //                    existingTemplate.ActivationDate = DateTime.UtcNow;
    //                    await _unitOfWork.disciplineTemplatesRepository.EditAsync(existingTemplate);
    //                }
    //                else
    //                {
    //                    return BadRequest(new { error = true, message = $"Discipline template with ID '{disciplineTemplateDto.Id}' not found." });
    //                }
    //            }
    //        }

    //        // Delete templates that are no longer in the request (soft delete)
    //        if (existingTemplates != null && existingTemplates.Any())
    //        {
    //            var templatesToDelete = existingTemplates.Where(t => !submittedIds.Contains(t.Id)).ToList();
    //            foreach (var templateToDelete in templatesToDelete)
    //            {
    //                await _unitOfWork.disciplineTemplatesRepository.RemoveAsync(t => t.Id == templateToDelete.Id);
    //            }
    //        }

    //        // Save changes to the database — শুধুমাত্র একবার
    //        await _unitOfWork.SaveAsync(token);

            
    //        var newDetached = model.disciplineTemplates.Select(t => new
    //        {
    //            Id = t.Id,
    //            DisciplineName = t.DisciplineName,
    //            Weightage = t.Weightage,
    //            AppraisalCycleID = t.AppraisalCycleID
    //        }).ToList();

    //        // Audit log insert 
    //        await InsertIntoAuditLog(
    //            tableName: "DisciplineTemplate",
    //            action: isUpdate ? "Update" : "Create",
    //            oldValues: oldDetached,
    //            newValues: newDetached,
    //            changedColumns: $"DesignationId: {designationId ?? "N/A"} | Templates Count: {model.disciplineTemplates.Count}"
    //        );

    //        return Ok(new { error = false, message = "Discipline templates saved successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
    //    }
    //}


    [AllowAnonymous]
    public async Task<JsonResult> GetSubmittedEmployeeAppraisals(
        CancellationToken token,
        int filter = 0,           // 0 = Submitted, 1 = Pending, 2 = Finalized
        int page = 1,
        int size = 8,
        string searchQuery = "")
    {
        try
        {
            var reviewerEmployeeId = Request.GetEmployeeId();
            if (string.IsNullOrEmpty(reviewerEmployeeId))
            {
                return Json(new { success = false, message = "No Employee ID found for the current reviewer." });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "No Company ID found for the current user." });
            }

            var appraisals = await _unitOfWork.appraisalReviewerRepository
                .GetSubmittedEmployeeAppraisalsAsync(
                    reviewerEmployeeId,
                    companyId,
                    searchQuery,
                    filter,
                    token,
                    page,
                    size);

            var totalCount = await _unitOfWork.appraisalReviewerRepository
                .GetSubmittedAppraisalsCountAsync(
                    reviewerEmployeeId,
                    companyId,
                    searchQuery,
                    filter,
                    token);

            var submittedCount = await _unitOfWork.appraisalReviewerRepository
                .GetSubmittedAppraisalsCountAsync(reviewerEmployeeId, companyId, "", 0, token);
            var notSubmittedCount = await _unitOfWork.appraisalReviewerRepository
                .GetSubmittedAppraisalsCountAsync(reviewerEmployeeId, companyId, "", 1, token);
            var finalizedCount = await _unitOfWork.appraisalReviewerRepository
                .GetSubmittedAppraisalsCountAsync(reviewerEmployeeId, companyId, "", 2, token);

            if (appraisals == null || !appraisals.Any())
            {
                return Json(new
                {
                    success = true,
                    message = "No appraisals found.",
                    submittedCount,
                    notSubmittedCount,
                    finalizedCount
                });
            }

            var pageCount = (int)Math.Ceiling((decimal)totalCount / size);

            return Json(new
            {
                success = true,
                data = appraisals,
                totalRecordCount = totalCount,
                pageCount,
                submittedCount,
                notSubmittedCount,
                finalizedCount
            });
        }
        catch (OperationCanceledException)
        {
            return Json(new { success = false, message = "Request was cancelled." });
        }
        catch (Exception ex)
        {
            // Log exception here if needed
            return Json(new { success = false, message = "An error occurred while retrieving appraisals." });
        }
    }




    [AllowAnonymous]
    public async Task<JsonResult> GetEmployeeAppraisalByCycle(
        string appraisalCycleId,
        string employeeId,
        CancellationToken token)
    {
        try
        {
            var reviewerEmployeeId = Request.GetEmployeeId();

            if (string.IsNullOrEmpty(reviewerEmployeeId))
            {
                return Json(new
                {
                    success = false,
                    message = "No Employee ID found for the current reviewer."
                });
            }

            if (string.IsNullOrEmpty(appraisalCycleId) || string.IsNullOrEmpty(employeeId))
            {
                return Json(new
                {
                    success = false,
                    message = "Appraisal Cycle ID and Employee ID are required."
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

            var appraisalData = await _unitOfWork.appraisalReviewerRepository
                .GetEmployeeAppraisalByCycleAsync(
                    reviewerEmployeeId,
                    appraisalCycleId,
                    employeeId,
                    companyId,
                    token);

            if (appraisalData == null)
            {
                return Json(new
                {
                    success = false,
                    message = "No appraisal data found for the specified employee and cycle."
                });
            }

            return Json(new
            {
                success = true,
                data = appraisalData
            });
        }
        catch (OperationCanceledException ex)
        {
            return Json(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return Json(new
            {
                success = false,
                message = "An error occurred while retrieving appraisal data."
            });
        }
    }


    [HttpPost]
    public async Task<IActionResult> SaveAllReviewerScores([FromBody] AppraisalModuleScoreDetailBulkDto dto, CancellationToken token)
    {
        try
        {
            var reviewerEmployeeId = Request.GetEmployeeId();
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            // Validate input
            if (dto == null)
                return BadRequest(new { error = true, message = "Invalid data received." });
            if (string.IsNullOrEmpty(dto.AppraisalCycleId))
                return BadRequest(new { error = true, message = "AppraisalCycleId is required." });
            if (string.IsNullOrEmpty(dto.EmpId))
                return BadRequest(new { error = true, message = "EmpId is required." });
            if (dto.Items == null || !dto.Items.Any())
                return BadRequest(new { error = true, message = "No score items provided." });

            // Validate appraisal cycle
            var appraisalCycle = await _unitOfWork.appraisalCycleRepository.GetByIdAsync(dto.AppraisalCycleId, token);
            if (appraisalCycle == null || appraisalCycle.IsDelete)
                return NotFound(new { error = true, message = "Appraisal cycle not found." });

            // Validate employee
            var appraisalCycleEmployee = _unitOfWork.appraisalCycleEmployeeRepository.FindWhere(x =>
                x.AppraisalCycleId == dto.AppraisalCycleId && x.EmpId == dto.EmpId && !x.IsDelete);
            if (appraisalCycleEmployee == null)
                return NotFound(new { error = true, message = "Employee not found in this appraisal cycle." });

            // Validate reviewer
            var reviewer = _unitOfWork.appraisalReviewerRepository.FindWhere(x =>
                x.AppraisalCycleId == dto.AppraisalCycleId &&
                x.AppraisalCycleEmployeeId == appraisalCycleEmployee.Id &&
                x.ReviewerEmpId == reviewerEmployeeId &&
                !x.IsDelete);
            if (reviewer == null)
                return BadRequest(new { error = true, message = "Reviewer not authorized for this employee." });

            // Fetch module configs to check IsScore
            var moduleConfigs = await _unitOfWork.appraisalCycleModuleConfigRepository.GetByConditionAsync(c =>
                c.AppraisalCycleId == dto.AppraisalCycleId && c.IsInclude == true && !c.IsDelete, token);

            // Validate scores and module names
            foreach (var item in dto.Items)
            {
                if (string.IsNullOrEmpty(item.ItemId))
                    return BadRequest(new { error = true, message = "ItemId is required for all items." });
                if (item.Score < 0 || item.Score > 100)
                    return BadRequest(new { error = true, message = $"Invalid score for item {item.ItemId}. Score must be between 0 and 100." });
                if (!Enum.TryParse<AppraisalModule>(item.ModuleName, true, out var parsedModule))
                    return BadRequest(new { error = true, message = $"Invalid module name: {item.ModuleName}." });

                var config = moduleConfigs.FirstOrDefault(c => c.Module == parsedModule);
                if (config == null || config.IsScore != true)
                {
                    if (item.Score > 0)
                        return BadRequest(new { error = true, message = $"Module {item.ModuleName} is not scorable. Cannot provide score." });
                }
            }

            // Process AppraisalModuleScoreDetail
            var scoreDetailsToAdd = new List<AppraisalModuleScoreDetail>();
            var scoreDetailsToUpdate = new List<AppraisalModuleScoreDetail>();

            var existingScoreDetails = await _unitOfWork.appraisalModuleScoreDetailRepository.GetByConditionAsync(x =>
                x.AppraisalCycleId == dto.AppraisalCycleId &&
                x.EmpId == dto.EmpId &&
                x.ReviewerEmpId == reviewerEmployeeId &&
                !x.IsDelete, token);

            foreach (var item in dto.Items)
            {
                var parsedModule = Enum.Parse<AppraisalModule>(item.ModuleName, true);
                var config = moduleConfigs.FirstOrDefault(c => c.Module == parsedModule);
                if (config == null || config.IsScore != true) continue; // Skip non-scorable

                var existingScoreDetail = existingScoreDetails
                    .FirstOrDefault(x => x.ItemId == item.ItemId && x.ModuleName == parsedModule);

                if (existingScoreDetail != null)
                {
                    existingScoreDetail.Score = item.Score;
                    existingScoreDetail.ReviewerRating = item.ReviewerRating;
                    existingScoreDetail.Comments = item.Comments;
                    existingScoreDetail.Weightage = item.Weightage;
                    existingScoreDetail.DateGiven = DateTime.UtcNow;
                    existingScoreDetail.DateUpdated = DateTime.UtcNow;
                    existingScoreDetail.UpdateByUserId = userId;
                    scoreDetailsToUpdate.Add(existingScoreDetail);
                }
                else
                {
                    var scoreDetail = new AppraisalModuleScoreDetail
                    {
                        Id = Guid.NewGuid().ToString(),
                        AppraisalCycleId = dto.AppraisalCycleId,
                        EmpId = dto.EmpId,
                        ReviewerEmpId = reviewerEmployeeId,
                        ModuleName = parsedModule,
                        ItemId = item.ItemId,
                        Weightage = item.Weightage,
                        Score = item.Score,
                        ReviewerRating = item.ReviewerRating,
                        Comments = item.Comments,
                        DateGiven = DateTime.UtcNow,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        IsDelete = false
                    };
                    scoreDetailsToAdd.Add(scoreDetail);
                }
            }

            // Soft delete existing scores not in the updated list
            var incomingItemIds = dto.Items.Select(x => x.ItemId).ToList();
            var scoreDetailsToDelete = existingScoreDetails
                .Where(x => !incomingItemIds.Contains(x.ItemId))
                .ToList();
            if (scoreDetailsToDelete.Any())
            {
                foreach (var scoreDetail in scoreDetailsToDelete)
                {
                    scoreDetail.IsDelete = true;
                    scoreDetail.DateDeleted = DateTime.UtcNow;
                    scoreDetail.UpdateByUserId = userId;
                }
                await _unitOfWork.appraisalModuleScoreDetailRepository.EditRangeAsync(scoreDetailsToDelete);
            }

            // Save score details
            if (scoreDetailsToUpdate.Any())
                await _unitOfWork.appraisalModuleScoreDetailRepository.EditRangeAsync(scoreDetailsToUpdate);
            if (scoreDetailsToAdd.Any())
                await _unitOfWork.appraisalModuleScoreDetailRepository.AddRangeAsync(scoreDetailsToAdd);

            // Use frontend-provided module summaries for AppraisalEmployeeModuleScore
            var moduleNames = dto.Items.Select(x => x.ModuleName).Distinct().ToList();
            foreach (var moduleName in moduleNames)
            {
                var parsedModuleName = Enum.Parse<AppraisalModule>(moduleName, true);
                var config = moduleConfigs.FirstOrDefault(c => c.Module == parsedModuleName);
                if (config == null || config.IsScore != true) continue;

                var summary = dto.ModuleSummaries?.FirstOrDefault(m => m.ModuleName == moduleName);
                if (summary == null) continue;

                double averageScore = summary.AverageScore ?? 0;
                double totalWeightage = (double)(summary.TotalWeightage ?? 0);

                var moduleScore = _unitOfWork.appraisalEmployeeModuleScoreRepository.FindWhere(x =>
                    x.AppraisalCycleId == dto.AppraisalCycleId &&
                    x.EmpId == dto.EmpId &&
                    x.ModuleName == parsedModuleName &&
                    x.ReviewerEmpId == reviewerEmployeeId &&
                    !x.IsDelete);

                if (moduleScore != null)
                {
                    moduleScore.AverageScore = averageScore;
                    moduleScore.TotalWeightage = (decimal)totalWeightage;
                    moduleScore.DateUpdated = DateTime.UtcNow;
                    moduleScore.UpdateByUserId = userId;
                    await _unitOfWork.appraisalEmployeeModuleScoreRepository.EditAsync(moduleScore);
                }
                else
                {
                    moduleScore = new AppraisalEmployeeModuleScore
                    {
                        Id = Guid.NewGuid().ToString(),
                        AppraisalCycleId = dto.AppraisalCycleId,
                        EmpId = dto.EmpId,
                        ModuleName = parsedModuleName,
                        ReviewerEmpId = reviewerEmployeeId,
                        AverageScore = averageScore,
                        TotalWeightage = (decimal)totalWeightage,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        IsDelete = false
                    };
                    await _unitOfWork.appraisalEmployeeModuleScoreRepository.AddAsync(moduleScore);
                }
            }

            // Calculate AppraisalReviewerScore using dto.ModuleSummaries
            double totalWeightedModuleScore = 0;
            double totalModuleWeightage = 0;

            foreach (var moduleConfig in moduleConfigs.Where(c => c.IsScore == true && c.Weightage.HasValue))
            {
                var summary = dto.ModuleSummaries?.FirstOrDefault(m => m.ModuleName.Equals(moduleConfig.Module.ToString(), StringComparison.OrdinalIgnoreCase));
                if (summary != null)
                {
                    totalWeightedModuleScore += (summary.AverageScore ?? 0) * (double)moduleConfig.Weightage.Value;
                    totalModuleWeightage += (double)moduleConfig.Weightage.Value;
                }
            }

            double overallAverageScore = totalModuleWeightage > 0 ? totalWeightedModuleScore / totalModuleWeightage : 0;

            var existingReviewerScore = _unitOfWork.appraisalReviewerScoreRepository.FindWhere(r =>
                r.AppraisalCycleId == dto.AppraisalCycleId &&
                r.EmpId == dto.EmpId &&
                r.ReviewerEmpId == reviewerEmployeeId &&
                !r.IsDelete);

            if (existingReviewerScore != null)
            {
                existingReviewerScore.OverallAverageScore = overallAverageScore;
                existingReviewerScore.DateCalculated = DateTime.UtcNow;
                existingReviewerScore.UpdateByUserId = userId;
                existingReviewerScore.DateUpdated = DateTime.UtcNow;
                await _unitOfWork.appraisalReviewerScoreRepository.EditAsync(existingReviewerScore);
            }
            else
            {
                await _unitOfWork.appraisalReviewerScoreRepository.AddAsync(new AppraisalReviewerScore
                {
                    Id = Guid.NewGuid().ToString(),
                    AppraisalCycleId = dto.AppraisalCycleId,
                    EmpId = dto.EmpId,
                    ReviewerEmpId = reviewerEmployeeId,
                    OverallAverageScore = overallAverageScore,
                    DateCalculated = DateTime.UtcNow,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    IsDelete = false
                });
            }

            // Update or create AppraisalEmployeeScore with adjustment for pending changes
            var allReviewerScores = await _unitOfWork.appraisalReviewerScoreRepository.GetByConditionAsync(r =>
                r.AppraisalCycleId == dto.AppraisalCycleId && r.EmpId == dto.EmpId && !r.IsDelete, token);

            double sum = allReviewerScores.Sum(r => r.OverallAverageScore ?? 0);
            int count = allReviewerScores.Count;

            if (existingReviewerScore != null)
            {
                sum -= existingReviewerScore.OverallAverageScore ?? 0;
                sum += overallAverageScore;
                // count remains the same
            }
            else
            {
                sum += overallAverageScore;
                count++;
            }

            double employeeOverallAverage = count > 0 ? sum / count : 0;

            var employeeScore = _unitOfWork.appraisalEmployeeScoreRepository.FindWhere(e =>
                e.AppraisalCycleId == dto.AppraisalCycleId && e.EmpId == dto.EmpId && !e.IsDelete);

            if (employeeScore != null)
            {
                employeeScore.OverallAverageScore = employeeOverallAverage;
                employeeScore.DateCalculated = DateTime.UtcNow;
                employeeScore.UpdateByUserId = userId;
                employeeScore.DateUpdated = DateTime.UtcNow;
                await _unitOfWork.appraisalEmployeeScoreRepository.EditAsync(employeeScore);
            }
            else
            {
                employeeScore = new AppraisalEmployeeScore
                {
                    Id = Guid.NewGuid().ToString(),
                    AppraisalCycleId = dto.AppraisalCycleId,
                    EmpId = dto.EmpId,
                    OverallAverageScore = employeeOverallAverage,
                    DateCalculated = DateTime.UtcNow,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    IsDelete = false
                };
                await _unitOfWork.appraisalEmployeeScoreRepository.AddAsync(employeeScore);
            }

            await _unitOfWork.SaveAsync(token);

            return Ok(new
            {
                error = false,
                message = "All scores and comments saved successfully!"
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in SaveAllReviewerScores: {ex.Message}\nStackTrace: {ex.StackTrace}");
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }


    public async Task<JsonResult> GetPerformanceBoxSetupList(
    CancellationToken token,
    int page = 1,
    decimal size = 6,
    string searchquery = "")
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

            var performanceBoxSetupList = await _unitOfWork.performanceBoxSetupRepository
                .GetPerformanceBoxSetupListAsync(searchquery, companyId, token, page, (int)size);

            if (performanceBoxSetupList == null || !performanceBoxSetupList.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No performance box templates found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.performanceBoxSetupRepository
                .GetTotalRecordCountAsync(searchquery, companyId, token);

            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = performanceBoxSetupList,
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


    // In your PerformanceController.cs or similar

    [HttpGet]
    public async Task<JsonResult> GetPerformanceBoxSetupById(string id, CancellationToken token)
    {
        try
        {
            var dto = await _unitOfWork.performanceBoxSetupRepository.GetPerformanceBoxSetupByIdAsync(id, token);

            if (dto == null)
            {
                return Json(new { success = false, message = "Template not found." });
            }

            return Json(new { success = true, data = dto });
        }
        catch (InvalidOperationException ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SavePerformanceBoxSetup([FromForm] PerformanceBoxSetupDto dto, CancellationToken token)
    {
        try
        {
            if (dto == null)
                return BadRequest(new { error = true, message = "Invalid data received." });

            if (string.IsNullOrEmpty(dto.Id))
                return BadRequest(new { error = true, message = "Template ID is required." });

            var allowedBoxCounts = new[] { BoxCountType.Three, BoxCountType.Six, BoxCountType.Nine, BoxCountType.Twelve, BoxCountType.Sixteen };
            if (!allowedBoxCounts.Contains(dto.BoxCount))
                ModelState.AddModelError("BoxCount", $"Invalid BoxCount. Allowed: {string.Join(", ", allowedBoxCounts.Select(x => (int)x))}");

            if (dto.Boxes == null || dto.Boxes.Count == 0)
                return BadRequest(new { error = true, message = "Boxes are required." });

            if (dto.Boxes.Count != (int)dto.BoxCount)
                ModelState.AddModelError("BoxCount", $"Box count mismatch: expected {(int)dto.BoxCount}, got {dto.Boxes.Count}");

            foreach (var box in dto.Boxes)
            {
                if (string.IsNullOrEmpty(box.BoxName)) ModelState.AddModelError("", "Box Name is required");
                if (string.IsNullOrEmpty(box.BoxDescription)) ModelState.AddModelError("", "Box Description is required");
                if (string.IsNullOrEmpty(box.BoxColorCode)) ModelState.AddModelError("", "Color is required");
                if (box.StartValue == null || box.EndValue == null) ModelState.AddModelError("", "Start/End values required");
                if (box.StartValue != null && box.EndValue != null)
                {
                    if (box.StartValue < 0 || box.StartValue > 10) ModelState.AddModelError("", "Start value must be 0–10");
                    if (box.EndValue < 0 || box.EndValue > 10) ModelState.AddModelError("", "End value must be 0–10");
                    if (box.StartValue >= box.EndValue) ModelState.AddModelError("", "End must be > Start");
                }
            }

            var sorted = dto.Boxes.OrderBy(b => b.StartValue).ToList();
            if (sorted.FirstOrDefault()?.StartValue != 0) ModelState.AddModelError("", "First box must start at 0.00");
            if (sorted.LastOrDefault()?.EndValue != 10) ModelState.AddModelError("", "Last box must end at 10.00");
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                if (sorted[i + 1].StartValue.GetValueOrDefault() <= sorted[i].EndValue.GetValueOrDefault())
                    ModelState.AddModelError("", $"Box {i + 2} must start after Box {i + 1} ends. Please leave a gap.");
            }

            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(new { error = true, message = errors });
            }

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            var setup = await _unitOfWork.performanceBoxSetupRepository.GetByIdAsync(dto.Id, token);
            if (setup == null)
                return NotFound(new { error = true, message = "Template not found." });

            var originalCreator = setup.CreatedByUserId;
            var originalDate = setup.DateAdded;

            setup.BoxCount = dto.BoxCount;
            setup.DateUpdated = DateTime.UtcNow;
            setup.UpdateByUserId = userId;

            var existingBoxes = await _unitOfWork.performanceBoxConfigRepository
                .GetByConditionAsync(x => x.SetupId == dto.Id, token);

            var submittedIds = dto.Boxes.Where(b => !string.IsNullOrEmpty(b.Id)).Select(b => b.Id).ToList();
            var toDelete = existingBoxes.Where(x => !submittedIds.Contains(x.Id) && !x.IsDelete).ToList();
            foreach (var b in toDelete)
            {
                b.IsDelete = true;
                b.DateUpdated = DateTime.UtcNow;
                b.UpdateByUserId = userId;
                await _unitOfWork.performanceBoxConfigRepository.SoftDeleteAsync(b);
            }

            foreach (var boxDto in dto.Boxes.Where(b => !string.IsNullOrEmpty(b.Id)))
            {
                var box = existingBoxes.FirstOrDefault(x => x.Id == boxDto.Id);
                if (box != null)
                {
                    box.BoxName = boxDto.BoxName;
                    box.BoxDescription = boxDto.BoxDescription;
                    box.BoxColorCode = boxDto.BoxColorCode;
                    box.StartValue = boxDto.StartValue;
                    box.EndValue = boxDto.EndValue;
                    box.DateUpdated = DateTime.UtcNow;
                    box.UpdateByUserId = userId;
                    box.IsDelete = false;
                    await _unitOfWork.performanceBoxConfigRepository.EditAsync(box);
                }
            }

            setup.CreatedByUserId = originalCreator;
            setup.DateAdded = originalDate;

            await _unitOfWork.performanceBoxSetupRepository.EditAsync(setup);
            await _unitOfWork.SaveAsync(token);

            return Ok(new { error = false, message = "Template saved successfully!" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "Server error: " + ex.Message });
        }
    }
    [AllowAnonymous] // Remove if you want authentication
    public async Task<JsonResult> GetEmployeeAppraisalSummary(
    string appraisalCycleId,
    string employeeId,
    CancellationToken token = default)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return Json(new { success = false, message = "Unauthorized." });

            var result = await _unitOfWork.appraisalReviewerRepository
                .GetEmployeeAppraisalSummaryAsync(appraisalCycleId, employeeId, companyId, token);

            if (result == null)
                return Json(new { success = false, message = "No data found." });

            return Json(new { success = true, data = result });
        }
        catch (Exception)
        {
            return Json(new { success = false, message = "Error loading data." });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetBoxCounts(string cycleId, int boxCount, CancellationToken token)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { success = false, message = "Company ID is required." });
            }

            if (string.IsNullOrEmpty(cycleId) || !Enum.IsDefined(typeof(BoxCountType), boxCount))
            {
                return BadRequest(new { success = false, message = "Invalid parameters." });
            }

            var setup = await _unitOfWork.performanceBoxSetupRepository
                .GetDefaultBoxSetupAsync(companyId, (BoxCountType)boxCount, token);

            if (setup == null)
            {
                return Json(new { success = false, message = "No box setup found for the selected count." });
            }

            var scores = await _unitOfWork.appraisalEmployeeScoreRepository
                .GetEmployeeScoresByCycleAsync(cycleId, companyId, token);

            var orderedBoxes = setup.Boxes.OrderBy(b => b.StartValue).ToList();
            var boxResults = new List<BoxCountResultDto>();
            for (int i = 0; i < orderedBoxes.Count; i++)
            {
                var box = orderedBoxes[i];
                double start = box.StartValue ?? 0;
                double end = box.EndValue ?? 100;
                var employeesInBox = scores
                    .Where(s => s.Score >= start && s.Score <= end)
                    .ToList();

                boxResults.Add(new BoxCountResultDto
                {
                    BoxName = box.BoxName,
                    BoxColorCode = box.BoxColorCode,
                    StartValue = box.StartValue,
                    EndValue = box.EndValue,
                    Count = employeesInBox.Count,
                    Employees = employeesInBox
                });
            }

            return Json(new { success = true, boxes = boxResults });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "An error occurred while fetching box counts." });
        }
    }


    [AllowAnonymous]
    public async Task<JsonResult> GetEmployeeOwnAppraisalByCycle(string appraisalCycleId, string employeeId, CancellationToken token)
    {
        try
        {
            if (string.IsNullOrEmpty(employeeId))
            {
                return Json(new
                {
                    success = false,
                    message = "No Employee ID found for the current user."
                });
            }

            if (string.IsNullOrEmpty(appraisalCycleId) || string.IsNullOrEmpty(employeeId))
            {
                return Json(new
                {
                    success = false,
                    message = "Appraisal Cycle ID and Employee ID are required."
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

            var appraisalData = await _unitOfWork.appraisalReviewerRepository
                .GetEmployeeOwnAppraisalByCycleAsync(appraisalCycleId, employeeId, companyId, token);

            if (appraisalData == null)
            {
                return Json(new
                {
                    success = false,
                    message = "No appraisal data found for the specified employee and cycle."
                });
            }

            var summrayData = await _unitOfWork.appraisalReviewerRepository
    .LoadSummaryAndFeedbackForAllAsync(appraisalCycleId, employeeId, companyId, token);

            if (summrayData == null)
            {
                return Json(new
                {
                    success = false,
                    message = "No appraisal data found for the specified employee and cycle."
                });
            }

            return Json(new
            {
                success = true,
                data = appraisalData,
                summrayData = summrayData,
            });
        }
        catch (OperationCanceledException)
        {
            return Json(new
            {
                success = false,
                message = "The operation was canceled."
            });
        }
        catch (Exception ex)
        {
            return Json(new
            {
                success = false,
                message = $"An error occurred while retrieving appraisal data: {ex.Message}"
            });
        }
    }



    [HttpPost]
    public async Task<IActionResult> SaveKRATemplateList([FromBody] List<KRATemplateRequest> kraTemplates, CancellationToken token)
    {
        if (kraTemplates == null || !kraTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid KRA template data" });
        }

        try
        {
            // Retrieve company and user information
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            // Group templates by DepartmentName and DesignationName
            var templatesByDesignation = kraTemplates
                .GroupBy(t => new { t.DepartmentName, t.DesignationName })
                .ToDictionary(g => g.Key, g => g.ToList());

            var results = new List<string>();
            var skippedDesignations = new List<string>();
            var errorMessages = new List<string>();

            foreach (var designationGroup in templatesByDesignation)
            {
                var groupKey = designationGroup.Key;
                var departmentName = groupKey.DepartmentName ?? string.Empty;
                var designationName = groupKey.DesignationName ?? string.Empty;
                var kraTemplatesForDesignation = designationGroup.Value;

                // Identifier for messages
                var groupIdentifier = $"{designationName} ({departmentName})";

                // Collect errors for this group
                var groupErrors = new List<string>();

                // Validate department and designation names
                if (string.IsNullOrEmpty(departmentName) || departmentName == "N/A")
                {
                    groupErrors.Add("Department Name is required and cannot be 'N/A'");
                }

                if (string.IsNullOrEmpty(designationName))
                {
                    groupErrors.Add("Designation Name is required");
                }

                // Validate individual KRA fields
                if (kraTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.KRAName)))
                {
                    groupErrors.Add("All KRA Names are required");
                }

                if (kraTemplatesForDesignation.Any(t => t.Weightage < 0))
                {
                    groupErrors.Add("Weightage cannot be negative");
                }

                // Validate unique KRA names within the group
                var kraNames = kraTemplatesForDesignation.Select(t => t.KRAName).ToList();
                var distinctKraCount = kraNames.Distinct(StringComparer.OrdinalIgnoreCase).Count();
                if (distinctKraCount != kraNames.Count)
                {
                    groupErrors.Add("Duplicate KRA names found within the designation");
                }

                // Validate weightage sum
                var totalWeightage = kraTemplatesForDesignation.Sum(t => t.Weightage);
                if (Math.Abs(totalWeightage - 100) > 0.01m)
                {
                    groupErrors.Add($"Total weightage must be 100%, but was {totalWeightage}%");
                }

                if (groupErrors.Any())
                {
                    errorMessages.Add($"For {groupIdentifier}: {string.Join(", ", groupErrors)}");
                    continue;
                }

                // Get DepartmentId and DesignationId
                var departmentId = await _unitOfWork.departmentRepository.GetOrCreateDepartmentIdAsync(departmentName, companyId, token);
                var designationId = await _unitOfWork.designationRepository.GetOrCreateDesignationIdAsync(designationName, companyId, departmentId, token);

                // Check if templates already exist for this designation
                bool templatesExist = await _unitOfWork.kraTemplateRepository.AnyAsync(
                    x => x.DesignationId == designationId && x.CompanyId == companyId, token);

                if (templatesExist)
                {
                    skippedDesignations.Add(groupIdentifier);
                    continue; // Skip this designation
                }

                // Process each KRA
                foreach (var kraModel in kraTemplatesForDesignation)
                {
                    // Get or create KRAId
                    var kraId = await _unitOfWork.kraMasterRepository.GetOrCreateKRAIdAsync(kraModel.KRAName, companyId, token);

                    // Create new KRA template
                    var kraTemplate = new KRATemplate
                    {
                        Id = string.IsNullOrEmpty(kraModel.Id) ? Guid.NewGuid().ToString() : kraModel.Id,
                        DesignationId = designationId,
                        KRAId = kraId,
                        Weightage = kraModel.Weightage,
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    };

                    await _unitOfWork.kraTemplateRepository.AddAsync(kraTemplate);
                }

                results.Add($"KRA templates for {groupIdentifier} saved successfully.");
            }

            // Save changes to the database if any were added
            if (results.Any())
            {
                await _unitOfWork.SaveAsync(token);
            }

            // Construct response message
            var messageParts = new List<string>();

            if (results.Any())
            {
                messageParts.Add(string.Join(" ", results));
            }
            else if (!errorMessages.Any())
            {
                messageParts.Add("No new KRA templates were saved.");
            }

            if (skippedDesignations.Any())
            {
                messageParts.Add($"Designations with existing templates were skipped: {string.Join(", ", skippedDesignations)}. Please manually edit the existing templates.");
            }

            if (errorMessages.Any())
            {
                messageParts.Add($"Errors: {string.Join(" ", errorMessages)} Please recheck and upload the affected designations.");
            }

            var message = string.Join(" ", messageParts);

            // If there are errors or skipped designations, set error to true
            bool hasError = errorMessages.Any() || skippedDesignations.Any();

            return Ok(new { error = hasError, message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while processing KRA templates: " + ex.Message });
        }
    }


    [HttpPost]
    public async Task<IActionResult> SaveKPITemplateList([FromBody] List<KPITemplateRequest> kpiTemplates, CancellationToken token)
    {
        if (kpiTemplates == null || !kpiTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid KPI template data" });
        }

        try
        {
            // Retrieve company and user information
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            // Group templates by DepartmentName and DesignationName
            var templatesByDesignation = kpiTemplates
                .GroupBy(t => new { t.DepartmentName, t.DesignationName })
                .ToDictionary(g => g.Key, g => g.ToList());

            var results = new List<string>();
            var skippedDesignations = new List<string>();
            var errorMessages = new List<string>();

            foreach (var designationGroup in templatesByDesignation)
            {
                var groupKey = designationGroup.Key;
                var departmentName = groupKey.DepartmentName ?? string.Empty;
                var designationName = groupKey.DesignationName ?? string.Empty;
                var kpiTemplatesForDesignation = designationGroup.Value;

                // Identifier for messages
                var groupIdentifier = $"{designationName} ({departmentName})";

                // Collect errors for this group
                var groupErrors = new List<string>();

                // Validate department and designation names
                if (string.IsNullOrEmpty(departmentName) || departmentName == "N/A")
                {
                    groupErrors.Add("Department Name is required and cannot be 'N/A'");
                }

                if (string.IsNullOrEmpty(designationName))
                {
                    groupErrors.Add("Designation Name is required");
                }

                // Validate individual KPI fields
                if (kpiTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.KPIName)))
                {
                    groupErrors.Add("All KPI Names are required");
                }

                if (kpiTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.KRAName)))
                {
                    groupErrors.Add("All KRA Names are required");
                }

                if (kpiTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.Unit)))
                {
                    groupErrors.Add("All Units are required");
                }

                if (kpiTemplatesForDesignation.Any(t => !t.Weightage.HasValue))
                {
                    groupErrors.Add("Weightage is required for all KPIs");
                }

                if (kpiTemplatesForDesignation.Any(t => t.Weightage < 0))
                {
                    groupErrors.Add("Weightage cannot be negative");
                }

                if (kpiTemplatesForDesignation.Any(t => !t.DefaultTarget.HasValue))
                {
                    groupErrors.Add("Default Target is required for all KPIs");
                }

                if (kpiTemplatesForDesignation.Any(t => t.DefaultTarget < 0))
                {
                    groupErrors.Add("Default Target cannot be negative");
                }

                // Validate unique KPI names within the group
                var kpiNames = kpiTemplatesForDesignation.Select(t => t.KPIName).ToList();
                var distinctKpiCount = kpiNames.Distinct(StringComparer.OrdinalIgnoreCase).Count();
                if (distinctKpiCount != kpiNames.Count)
                {
                    groupErrors.Add("Duplicate KPI names found within the designation");
                }

                // Validate weightage sum
                var totalWeightage = kpiTemplatesForDesignation.Sum(t => t.Weightage ?? 0);
                if (Math.Abs(totalWeightage - 100) > 0.01m)
                {
                    groupErrors.Add($"Total weightage must be 100%, but was {totalWeightage}%");
                }

                if (groupErrors.Any())
                {
                    errorMessages.Add($"For {groupIdentifier}: {string.Join(", ", groupErrors)}");
                    continue;
                }

                // Get DepartmentId and DesignationId
                var departmentId = await _unitOfWork.departmentRepository.GetOrCreateDepartmentIdAsync(departmentName, companyId, token);
                var designationId = await _unitOfWork.designationRepository.GetOrCreateDesignationIdAsync(designationName, companyId, departmentId, token);

                // Check if templates already exist for this designation
                bool templatesExist = await _unitOfWork.kpiTemplateRepository.AnyAsync(
                    x => x.DesignationId == designationId && x.CompanyId == companyId, token);

                if (templatesExist)
                {
                    skippedDesignations.Add(groupIdentifier);
                    continue; // Skip this designation
                }

                // Process each KPI
                foreach (var kpiModel in kpiTemplatesForDesignation)
                {
                    // Get or create KPIId and KRAId
                    var kpiId = await _unitOfWork.kpiMasterRepository.GetOrCreateKPIIdAsync(kpiModel.KPIName, companyId, token);
                    var kraId = await _unitOfWork.kraMasterRepository.GetOrCreateKRAIdAsync(kpiModel.KRAName, companyId, token);

                    // Create new KPI template
                    var kpiTemplate = new KPITemplate
                    {
                        Id = string.IsNullOrEmpty(kpiModel.Id) ? Guid.NewGuid().ToString() : kpiModel.Id,
                        KPIId = kpiId,
                        KRAId = kraId,
                        DesignationId = designationId,
                        Unit = kpiModel.Unit,
                        Weightage = kpiModel.Weightage ?? 0, // Handle nullable decimal
                        DefaultTarget = kpiModel.DefaultTarget ?? 0, // Handle nullable decimal
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    };

                    await _unitOfWork.kpiTemplateRepository.AddAsync(kpiTemplate);
                }

                results.Add($"KPI templates for {groupIdentifier} saved successfully.");
            }

            // Save changes to the database if any were added
            if (results.Any())
            {
                await _unitOfWork.SaveAsync(token);
            }

            // Construct response message
            var messageParts = new List<string>();

            if (results.Any())
            {
                messageParts.Add(string.Join(" ", results));
            }
            else if (!errorMessages.Any())
            {
                messageParts.Add("No new KPI templates were saved.");
            }

            if (skippedDesignations.Any())
            {
                messageParts.Add($"Designations with existing templates were skipped: {string.Join(", ", skippedDesignations)}. Please manually edit the existing templates.");
            }

            if (errorMessages.Any())
            {
                messageParts.Add($"Errors: {string.Join(" ", errorMessages)} Please recheck and upload the affected designations.");
            }

            var message = string.Join(" ", messageParts);

            // If there are errors or skipped designations, set error to true
            bool hasError = errorMessages.Any() || skippedDesignations.Any();

            return Ok(new { error = hasError, message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while processing KPI templates: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveSkillTemplateList([FromBody] List<SkillTemplateRequest> skillTemplates, CancellationToken token)
    {
        if (skillTemplates == null || !skillTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid Skill template data" });
        }

        try
        {
            // Retrieve company and user information
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            // Group templates by DepartmentName and DesignationName
            var templatesByDesignation = skillTemplates
                .GroupBy(t => new { t.DepartmentName, t.DesignationName })
                .ToDictionary(g => g.Key, g => g.ToList());

            var results = new List<string>();
            var skippedDesignations = new List<string>();
            var errorMessages = new List<string>();

            foreach (var designationGroup in templatesByDesignation)
            {
                var groupKey = designationGroup.Key;
                var departmentName = groupKey.DepartmentName ?? string.Empty;
                var designationName = groupKey.DesignationName ?? string.Empty;
                var skillTemplatesForDesignation = designationGroup.Value;

                // Identifier for messages
                var groupIdentifier = $"{designationName} ({departmentName})";

                // Collect errors for this group
                var groupErrors = new List<string>();

                // Validate department and designation names
                if (string.IsNullOrEmpty(departmentName) || departmentName == "N/A")
                {
                    groupErrors.Add("Department Name is required and cannot be 'N/A'");
                }

                if (string.IsNullOrEmpty(designationName))
                {
                    groupErrors.Add("Designation Name is required");
                }

                // Validate individual Skill fields
                if (skillTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.SkillName)))
                {
                    groupErrors.Add("All Skill Names are required");
                }

                if (skillTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.Applicable)))
                {
                    groupErrors.Add("All Applicable fields are required");
                }

                if (skillTemplatesForDesignation.Any(t => !t.Weightage.HasValue))
                {
                    groupErrors.Add("Weightage is required for all Skills");
                }

                if (skillTemplatesForDesignation.Any(t => t.Weightage < 0))
                {
                    groupErrors.Add("Weightage cannot be negative");
                }

                // Validate unique Skill names within the group
                var skillNames = skillTemplatesForDesignation.Select(t => t.SkillName).ToList();
                var distinctSkillCount = skillNames.Distinct(StringComparer.OrdinalIgnoreCase).Count();
                if (distinctSkillCount != skillNames.Count)
                {
                    groupErrors.Add("Duplicate Skill names found within the designation");
                }

                // Validate weightage sum
                var totalWeightage = skillTemplatesForDesignation.Sum(t => t.Weightage ?? 0);
                if (Math.Abs(totalWeightage - 100) > 0.01m)
                {
                    groupErrors.Add($"Total weightage must be 100%, but was {totalWeightage}%");
                }

                if (groupErrors.Any())
                {
                    errorMessages.Add($"For {groupIdentifier}: {string.Join(", ", groupErrors)}");
                    continue;
                }

                // Get DepartmentId and DesignationId
                var departmentId = await _unitOfWork.departmentRepository.GetOrCreateDepartmentIdAsync(departmentName, companyId, token);
                var designationId = await _unitOfWork.designationRepository.GetOrCreateDesignationIdAsync(designationName, companyId, departmentId, token);

                // Check if templates already exist for this designation
                bool templatesExist = await _unitOfWork.skillTemplateRepository.AnyAsync(
                    x => x.DesignationID == designationId && x.CompanyId == companyId, token);

                if (templatesExist)
                {
                    skippedDesignations.Add(groupIdentifier);
                    continue; // Skip this designation
                }

                // Process each Skill
                foreach (var skillModel in skillTemplatesForDesignation)
                {
                    // Get or create SkillId
                    var skillId = await _unitOfWork.skillMasterRepository.GetOrCreateSkillIdAsync(skillModel.SkillName, companyId, token);

                    // Create new Skill template
                    var skillTemplate = new SkillTemplate
                    {
                        Id = string.IsNullOrEmpty(skillModel.Id) ? Guid.NewGuid().ToString() : skillModel.Id,
                        DesignationID = designationId,
                        SkillId = skillId,
                        DocumentFilePath = null, // Not included in Excel upload
                        Applicable = skillModel.Applicable,
                        Weightage = skillModel.Weightage ?? 0, // Handle nullable decimal
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    };

                    await _unitOfWork.skillTemplateRepository.AddAsync(skillTemplate);
                }

                results.Add($"Skill templates for {groupIdentifier} saved successfully.");
            }

            // Save changes to the database if any were added
            if (results.Any())
            {
                await _unitOfWork.SaveAsync(token);
            }

            // Construct response message
            var messageParts = new List<string>();

            if (results.Any())
            {
                messageParts.Add(string.Join(" ", results));
            }
            else if (!errorMessages.Any())
            {
                messageParts.Add("No new Skill templates were saved.");
            }

            if (skippedDesignations.Any())
            {
                messageParts.Add($"Designations with existing templates were skipped: {string.Join(", ", skippedDesignations)}. Please manually edit the existing templates.");
            }

            if (errorMessages.Any())
            {
                messageParts.Add($"Errors: {string.Join(" ", errorMessages)} Please recheck and upload the affected designations.");
            }

            var message = string.Join(" ", messageParts);

            // If there are errors or skipped designations, set error to true
            bool hasError = errorMessages.Any() || skippedDesignations.Any();

            return Ok(new { error = hasError, message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while processing Skill templates: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveCompetencyTemplateList([FromBody] List<CompetencyTemplateRequest> competencyTemplates, CancellationToken token)
    {
        if (competencyTemplates == null || !competencyTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid Competency template data" });
        }

        try
        {
            // Retrieve company and user information
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            // Group templates by DepartmentName and DesignationName
            var templatesByDesignation = competencyTemplates
                .GroupBy(t => new { t.DepartmentName, t.DesignationName })
                .ToDictionary(g => g.Key, g => g.ToList());

            var results = new List<string>();
            var skippedDesignations = new List<string>();
            var errorMessages = new List<string>();

            foreach (var designationGroup in templatesByDesignation)
            {
                var groupKey = designationGroup.Key;
                var departmentName = groupKey.DepartmentName ?? string.Empty;
                var designationName = groupKey.DesignationName ?? string.Empty;
                var competencyTemplatesForDesignation = designationGroup.Value;

                // Identifier for messages
                var groupIdentifier = $"{designationName} ({departmentName})";

                // Collect errors for this group
                var groupErrors = new List<string>();

                // Validate department and designation names
                if (string.IsNullOrEmpty(departmentName) || departmentName == "N/A")
                {
                    groupErrors.Add("Department Name is required and cannot be 'N/A'");
                }

                if (string.IsNullOrEmpty(designationName))
                {
                    groupErrors.Add("Designation Name is required");
                }

                // Validate individual Competency fields
                if (competencyTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.CompetencyName)))
                {
                    groupErrors.Add("All Competency Names are required");
                }

                if (competencyTemplatesForDesignation.Any(t => !t.Weightage.HasValue))
                {
                    groupErrors.Add("Weightage is required for all Competencies");
                }

                if (competencyTemplatesForDesignation.Any(t => t.Weightage < 0 || t.Weightage > 100))
                {
                    groupErrors.Add("Weightage must be between 0 and 100");
                }

                // Validate unique Competency names within the group
                var competencyNames = competencyTemplatesForDesignation.Select(t => t.CompetencyName).ToList();
                var distinctCompetencyCount = competencyNames.Distinct(StringComparer.OrdinalIgnoreCase).Count();
                if (distinctCompetencyCount != competencyNames.Count)
                {
                    groupErrors.Add("Duplicate Competency names found within the designation");
                }

                // Validate weightage sum
                var totalWeightage = competencyTemplatesForDesignation.Sum(t => t.Weightage ?? 0);
                if (Math.Abs(totalWeightage - 100) > 0.01m)
                {
                    groupErrors.Add($"Total weightage must be 100%, but was {totalWeightage}%");
                }

                if (groupErrors.Any())
                {
                    errorMessages.Add($"For {groupIdentifier}: {string.Join(", ", groupErrors)}");
                    continue;
                }

                // Get DepartmentId and DesignationId
                var departmentId = await _unitOfWork.departmentRepository.GetOrCreateDepartmentIdAsync(departmentName, companyId, token);
                var designationId = await _unitOfWork.designationRepository.GetOrCreateDesignationIdAsync(designationName, companyId, departmentId, token);

                // Check if templates already exist for this designation
                bool templatesExist = await _unitOfWork.competencyTemplatesRepository.AnyAsync(
                    x => x.DesignationID == designationId && x.CompanyId == companyId, token);

                if (templatesExist)
                {
                    skippedDesignations.Add(groupIdentifier);
                    continue; // Skip this designation
                }

                // Process each Competency
                foreach (var competencyModel in competencyTemplatesForDesignation)
                {
                    // Create new Competency template
                    var competencyTemplate = new CompetencyTemplate
                    {
                        Id = string.IsNullOrEmpty(competencyModel.Id) ? Guid.NewGuid().ToString() : competencyModel.Id,
                        DesignationID = designationId,
                        CompetencyName = competencyModel.CompetencyName,
                        Description = competencyModel.Description,
                        Weightage = competencyModel.Weightage ?? 0, // Handle nullable decimal
                        ExpectedLevel = competencyModel.ExpectedLevel,
                        AdminDocument = null, // Not included in Excel upload
                        AdminRemarks = null, // Not included in Excel upload
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    };

                    await _unitOfWork.competencyTemplatesRepository.AddAsync(competencyTemplate);
                }

                results.Add($"Competency templates for {groupIdentifier} saved successfully.");
            }

            // Save changes to the database if any were added
            if (results.Any())
            {
                await _unitOfWork.SaveAsync(token);
            }

            // Construct response message
            var messageParts = new List<string>();

            if (results.Any())
            {
                messageParts.Add(string.Join(" ", results));
            }
            else if (!errorMessages.Any())
            {
                messageParts.Add("No new Competency templates were saved.");
            }

            if (skippedDesignations.Any())
            {
                messageParts.Add($"Designations with existing templates were skipped: {string.Join(", ", skippedDesignations)}. Please manually edit the existing templates.");
            }

            if (errorMessages.Any())
            {
                messageParts.Add($"Errors: {string.Join(" ", errorMessages)} Please recheck and upload the affected designations.");
            }

            var message = string.Join(" ", messageParts);

            // If there are errors or skipped designations, set error to true
            bool hasError = errorMessages.Any() || skippedDesignations.Any();

            return Ok(new { error = hasError, message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while processing Competency templates: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveProductionTemplateList([FromBody] List<ProductionTemplateRequest> productionTemplates, CancellationToken token)
    {
        if (productionTemplates == null || !productionTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid Production template data" });
        }

        try
        {
            // Retrieve company and user information
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            // Group templates by DepartmentName and DesignationName
            var templatesByDesignation = productionTemplates
                .GroupBy(t => new { t.DepartmentName, t.DesignationName })
                .ToDictionary(g => g.Key, g => g.ToList());

            var results = new List<string>();
            var skippedDesignations = new List<string>();
            var errorMessages = new List<string>();

            foreach (var designationGroup in templatesByDesignation)
            {
                var groupKey = designationGroup.Key;
                var departmentName = groupKey.DepartmentName ?? string.Empty;
                var designationName = groupKey.DesignationName ?? string.Empty;
                var productionTemplatesForDesignation = designationGroup.Value;

                // Identifier for messages
                var groupIdentifier = $"{designationName} ({departmentName})";

                // Collect errors for this group
                var groupErrors = new List<string>();

                // Validate department and designation names
                if (string.IsNullOrEmpty(departmentName) || departmentName == "N/A")
                {
                    groupErrors.Add("Department Name is required and cannot be 'N/A'");
                }

                if (string.IsNullOrEmpty(designationName))
                {
                    groupErrors.Add("Designation Name is required");
                }

                // Validate individual Production fields
                if (productionTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.ProductionItem)))
                {
                    groupErrors.Add("All Production Items are required");
                }

                if (productionTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.UnitType)))
                {
                    groupErrors.Add("All Unit Types are required");
                }

                if (productionTemplatesForDesignation.Any(t => !t.Weightage.HasValue))
                {
                    groupErrors.Add("Weightage is required for all Production Items");
                }

                if (productionTemplatesForDesignation.Any(t => t.Weightage < 0 || t.Weightage > 100))
                {
                    groupErrors.Add("Weightage must be between 0 and 100");
                }

                if (productionTemplatesForDesignation.Any(t => t.TargetUnits.HasValue && t.TargetUnits < 0))
                {
                    groupErrors.Add("Target Units cannot be negative");
                }

                if (productionTemplatesForDesignation.Any(t => t.TargetEfficiency.HasValue && (t.TargetEfficiency < 0 || t.TargetEfficiency > 100)))
                {
                    groupErrors.Add("Target Efficiency must be between 0 and 100");
                }

                if (productionTemplatesForDesignation.Any(t => t.UnitsProduced.HasValue && t.UnitsProduced < 0))
                {
                    groupErrors.Add("Units Produced cannot be negative");
                }

                if (productionTemplatesForDesignation.Any(t => t.EfficiencyRate.HasValue && (t.EfficiencyRate < 0 || t.EfficiencyRate > 100)))
                {
                    groupErrors.Add("Efficiency Rate must be between 0 and 100");
                }

                // Validate unique Production Item names within the group
                var productionItems = productionTemplatesForDesignation.Select(t => t.ProductionItem).ToList();
                var distinctProductionItemCount = productionItems.Distinct(StringComparer.OrdinalIgnoreCase).Count();
                if (distinctProductionItemCount != productionItems.Count)
                {
                    groupErrors.Add("Duplicate Production Item names found within the designation");
                }

                // Validate weightage sum
                var totalWeightage = productionTemplatesForDesignation.Sum(t => t.Weightage ?? 0);
                if (Math.Abs(totalWeightage - 100) > 0.01m)
                {
                    groupErrors.Add($"Total weightage must be 100%, but was {totalWeightage}%");
                }

                if (groupErrors.Any())
                {
                    errorMessages.Add($"For {groupIdentifier}: {string.Join(", ", groupErrors)}");
                    continue;
                }

                // Get DepartmentId and DesignationId
                var departmentId = await _unitOfWork.departmentRepository.GetOrCreateDepartmentIdAsync(departmentName, companyId, token);
                var designationId = await _unitOfWork.designationRepository.GetOrCreateDesignationIdAsync(designationName, companyId, departmentId, token);

                // Check if templates already exist for this designation
                bool templatesExist = await _unitOfWork.productionTemplatesRepository.AnyAsync(
                    x => x.DesignationID == designationId && x.CompanyId == companyId, token);

                if (templatesExist)
                {
                    skippedDesignations.Add(groupIdentifier);
                    continue; // Skip this designation
                }

                // Process each Production Item
                foreach (var productionModel in productionTemplatesForDesignation)
                {
                    // Create new Production template
                    var productionTemplate = new ProductionTemplate
                    {
                        Id = string.IsNullOrEmpty(productionModel.Id) ? Guid.NewGuid().ToString() : productionModel.Id,
                        DesignationID = designationId,
                        ProductionItem = productionModel.ProductionItem,
                        UnitType = productionModel.UnitType,
                        Weightage = productionModel.Weightage ?? 0, // Handle nullable decimal
                        TargetUnits = productionModel.TargetUnits, // Nullable int
                        TargetEfficiency = productionModel.TargetEfficiency, // Nullable decimal
                        UnitsProduced = productionModel.UnitsProduced, // Nullable int
                        EfficiencyRate = productionModel.EfficiencyRate, // Nullable decimal
                        Remarks = productionModel.Remarks,
                        AdminDocuments = null, // Not included in Excel upload
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    };

                    await _unitOfWork.productionTemplatesRepository.AddAsync(productionTemplate);
                }

                results.Add($"Production templates for {groupIdentifier} saved successfully.");
            }

            // Save changes to the database if any were added
            if (results.Any())
            {
                await _unitOfWork.SaveAsync(token);
            }

            // Construct response message
            var messageParts = new List<string>();

            if (results.Any())
            {
                messageParts.Add(string.Join(" ", results));
            }
            else if (!errorMessages.Any())
            {
                messageParts.Add("No new Production templates were saved.");
            }

            if (skippedDesignations.Any())
            {
                messageParts.Add($"Designations with existing templates were skipped: {string.Join(", ", skippedDesignations)}. Please manually edit the existing templates.");
            }

            if (errorMessages.Any())
            {
                messageParts.Add($"Errors: {string.Join(" ", errorMessages)} Please recheck and upload the affected designations.");
            }

            var message = string.Join(" ", messageParts);

            // If there are errors or skipped designations, set error to true
            bool hasError = errorMessages.Any() || skippedDesignations.Any();

            return Ok(new { error = hasError, message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while processing Production templates: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveDisciplineTemplateList([FromBody] List<DisciplineTemplateRequest> disciplineTemplates, CancellationToken token)
    {
        if (disciplineTemplates == null || !disciplineTemplates.Any())
        {
            return BadRequest(new { error = true, message = "Invalid Discipline template data" });
        }

        try
        {
            // Retrieve company and user information
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            // Group templates by DepartmentName and DesignationName
            var templatesByDesignation = disciplineTemplates
                .GroupBy(t => new { t.DepartmentName, t.DesignationName })
                .ToDictionary(g => g.Key, g => g.ToList());

            var results = new List<string>();
            var skippedDesignations = new List<string>();
            var errorMessages = new List<string>();

            foreach (var designationGroup in templatesByDesignation)
            {
                var groupKey = designationGroup.Key;
                var departmentName = groupKey.DepartmentName ?? string.Empty;
                var designationName = groupKey.DesignationName ?? string.Empty;
                var disciplineTemplatesForDesignation = designationGroup.Value;

                // Identifier for messages
                var groupIdentifier = $"{designationName} ({departmentName})";

                // Collect errors for this group
                var groupErrors = new List<string>();

                // Validate department and designation names
                if (string.IsNullOrEmpty(departmentName) || departmentName == "N/A")
                {
                    groupErrors.Add("Department Name is required and cannot be 'N/A'");
                }

                if (string.IsNullOrEmpty(designationName))
                {
                    groupErrors.Add("Designation Name is required");
                }

                // Validate individual Discipline fields
                if (disciplineTemplatesForDesignation.Any(t => string.IsNullOrEmpty(t.DisciplineName)))
                {
                    groupErrors.Add("All Discipline Names are required");
                }

                if (disciplineTemplatesForDesignation.Any(t => !t.Weightage.HasValue))
                {
                    groupErrors.Add("Weightage is required for all Disciplines");
                }

                if (disciplineTemplatesForDesignation.Any(t => t.Weightage < 0 || t.Weightage > 100))
                {
                    groupErrors.Add("Weightage must be between 0 and 100");
                }

                // Validate unique Discipline names within the group
                var disciplineNames = disciplineTemplatesForDesignation.Select(t => t.DisciplineName).ToList();
                var distinctDisciplineCount = disciplineNames.Distinct(StringComparer.OrdinalIgnoreCase).Count();
                if (distinctDisciplineCount != disciplineNames.Count)
                {
                    groupErrors.Add("Duplicate Discipline names found within the designation");
                }

                // Validate weightage sum
                var totalWeightage = disciplineTemplatesForDesignation.Sum(t => t.Weightage ?? 0);
                if (Math.Abs(totalWeightage - 100) > 0.01m)
                {
                    groupErrors.Add($"Total weightage must be 100%, but was {totalWeightage}%");
                }

                if (groupErrors.Any())
                {
                    errorMessages.Add($"For {groupIdentifier}: {string.Join(", ", groupErrors)}");
                    continue;
                }

                // Get DepartmentId and DesignationId
                var departmentId = await _unitOfWork.departmentRepository.GetOrCreateDepartmentIdAsync(departmentName, companyId, token);
                var designationId = await _unitOfWork.designationRepository.GetOrCreateDesignationIdAsync(designationName, companyId, departmentId, token);

                // Check if templates already exist for this designation
                bool templatesExist = await _unitOfWork.disciplineTemplatesRepository.AnyAsync(
                    x => x.DesignationID == designationId && x.CompanyId == companyId, token);

                if (templatesExist)
                {
                    skippedDesignations.Add(groupIdentifier);
                    continue; // Skip this designation
                }

                // Process each Discipline
                foreach (var disciplineModel in disciplineTemplatesForDesignation)
                {
                    // Create new Discipline template
                    var disciplineTemplate = new DisciplineTemplate
                    {
                        Id = string.IsNullOrEmpty(disciplineModel.Id) ? Guid.NewGuid().ToString() : disciplineModel.Id,
                        DesignationID = designationId,
                        DisciplineName = disciplineModel.DisciplineName,
                        Weightage = disciplineModel.Weightage, // Nullable decimal
                        AdminDocument = null, // Not included in Excel upload
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    };

                    await _unitOfWork.disciplineTemplatesRepository.AddAsync(disciplineTemplate);
                }

                results.Add($"Discipline templates for {groupIdentifier} saved successfully.");
            }

            // Save changes to the database if any were added
            if (results.Any())
            {
                await _unitOfWork.SaveAsync(token);
            }

            // Construct response message
            var messageParts = new List<string>();

            if (results.Any())
            {
                messageParts.Add(string.Join(" ", results));
            }
            else if (!errorMessages.Any())
            {
                messageParts.Add("No new Discipline templates were saved.");
            }

            if (skippedDesignations.Any())
            {
                messageParts.Add($"Designations with existing templates were skipped: {string.Join(", ", skippedDesignations)}. Please manually edit the existing templates.");
            }

            if (errorMessages.Any())
            {
                messageParts.Add($"Errors: {string.Join(" ", errorMessages)} Please recheck and upload the affected designations.");
            }

            var message = string.Join(" ", messageParts);

            // If there are errors or skipped designations, set error to true
            bool hasError = errorMessages.Any() || skippedDesignations.Any();

            return Ok(new { error = hasError, message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "An error occurred while processing Discipline templates: " + ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> GetReportingBosses([FromBody] List<string> employeeIds, [FromServices] IUnitOfWork unitOfWork)
    {
        if (employeeIds == null || !employeeIds.Any())
        {
            return BadRequest(new { success = false, message = "No employee IDs provided" });
        }

        try
        {
            var bosses = await unitOfWork.appraisalCycleRepository.GetReportingBossesAsync(employeeIds);
            return Ok(new { success = true, data = bosses });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"An error occurred while fetching reporting bosses: {ex.Message}" });
        }
    }

    //Summary Template

    [AllowAnonymous]
    public async Task<JsonResult> GetSummaryTemplates(string appraisalCycleId, CancellationToken token)
    {
        try
        {
            if (string.IsNullOrEmpty(appraisalCycleId))
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid Appraisal Cycle ID."
                });
            }

            var summaryTemplates = await _unitOfWork.SummaryQuestionnaireTemplateRepository.GetSummaryTemplatesAsync(appraisalCycleId, token);

            if (summaryTemplates == null || !summaryTemplates.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No Summary templates found for the specified Appraisal Cycle ID."
                });
            }

            return Json(new
            {
                success = true,
                data = summaryTemplates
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

    [AllowAnonymous]
    public async Task<JsonResult> GetSummaryTemplatesByAppraisalCycle(CancellationToken token, string searchquery = "", int page = 1, decimal size = 5)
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

            var summaryTemplatesGrouped = await _unitOfWork.SummaryQuestionnaireTemplateRepository.GetSummaryTemplatesByAppraisalCycleAsync(searchquery, companyId, token, page, (int)size);
            if (summaryTemplatesGrouped == null || !summaryTemplatesGrouped.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No Summary templates found for the specified Company ID."
                });
            }

            var totalRecordCount = await _unitOfWork.SummaryQuestionnaireTemplateRepository.GetTotalSummaryRecordCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = summaryTemplatesGrouped,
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

    [HttpPost]
    public async Task<IActionResult> SaveSummaryTemplates([FromForm] SaveSummaryTemplatesModel model, CancellationToken token)
    {
        if (model == null || model.summaryQuestionnaireTemplate == null || !model.summaryQuestionnaireTemplate.Any())
        {
            return BadRequest(new { error = true, message = "Invalid Summary template data" });
        }

        try
        {
            // Retrieve company and user information
            string companyId = User.GetCompanyId();
            string userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { error = true, message = "Company or user information is missing" });
            }

            // Check if mode is Create and templates already exist for the appraisal cycle
            if (model.mode?.ToLower() == "create")
            {
                var appraisalCycleId = model.summaryQuestionnaireTemplate.FirstOrDefault()?.AppraisalCycleID;
                if (!string.IsNullOrEmpty(appraisalCycleId))
                {
                    bool templatesExist = await _unitOfWork.SummaryQuestionnaireTemplateRepository.Exists(
                        x => x.AppraisalCycleID == appraisalCycleId && x.CompanyId == companyId);

                    if (templatesExist)
                    {
                        return BadRequest(new { error = true, message = "A template already exists for this appraisal cycle. Please edit the existing template." });
                    }
                }
            }

            // Validate required fields
            if (model.summaryQuestionnaireTemplate.Any(t => string.IsNullOrEmpty(t.AppraisalCycleID) || string.IsNullOrEmpty(t.QuestionID)))
            {
                return BadRequest(new { error = true, message = "Appraisal Cycle ID and Question ID are required." });
            }

            foreach (var summaryTemplate in model.summaryQuestionnaireTemplate)
            {
                // Validate DisplayOrder
                if ((summaryTemplate.DisplayOrder ?? 0) < 0)
                {
                    return BadRequest(new { error = true, message = "Display Order must be a non-negative number" });
                }

                // Check if the model is new (Id is null or empty) or existing
                bool isNew = string.IsNullOrEmpty(summaryTemplate.Id);

                if (isNew)
                {
                    // Check for duplicate QuestionID within the same AppraisalCycleID for new entries
                    bool questionExists = await _unitOfWork.SummaryQuestionnaireTemplateRepository.Exists(
                        x => x.AppraisalCycleID == summaryTemplate.AppraisalCycleID &&
                             x.QuestionID == summaryTemplate.QuestionID &&
                             x.CompanyId == companyId);

                    if (questionExists)
                    {
                        return BadRequest(new { error = true, message = $"Duplicate Question found for this appraisal cycle" });
                    }

                    // Set new Id for the model (generate GUID)
                    summaryTemplate.Id = Guid.NewGuid().ToString();
                    summaryTemplate.CompanyId = companyId;
                    summaryTemplate.CreatedByUserId = userId;
                    summaryTemplate.DateAdded = DateTime.UtcNow;

                    // Add new Summary template to the database
                    await _unitOfWork.SummaryQuestionnaireTemplateRepository.AddAsync(summaryTemplate);
                }
                else
                {
                    // Check if the existing Summary template exists in the database
                    var existingTemplate = await _unitOfWork.SummaryQuestionnaireTemplateRepository.GetByIdAsync(summaryTemplate.Id, token);
                    if (existingTemplate == null)
                    {
                        return BadRequest(new { error = true, message = $"Summary template with ID '{summaryTemplate.Id}' not found." });
                    }

                    // Check for duplicate QuestionID if QuestionID or AppraisalCycleID is being changed
                    if (existingTemplate.QuestionID != summaryTemplate.QuestionID || existingTemplate.AppraisalCycleID != summaryTemplate.AppraisalCycleID)
                    {
                        bool questionExists = await _unitOfWork.SummaryQuestionnaireTemplateRepository.Exists(
                            x => x.AppraisalCycleID == summaryTemplate.AppraisalCycleID &&
                                 x.QuestionID == summaryTemplate.QuestionID &&
                                 x.CompanyId == companyId &&
                                 x.Id != summaryTemplate.Id);

                        if (questionExists)
                        {
                            return BadRequest(new { error = true, message = $"Duplicate Question '{summaryTemplate.QuestionID}' found under appraisal cycle '{summaryTemplate.AppraisalCycleID}'" });
                        }
                    }

                    // Update the existing template's fields
                    existingTemplate.QuestionID = summaryTemplate.QuestionID;
                    existingTemplate.DisplayOrder = summaryTemplate.DisplayOrder;
                    existingTemplate.IsMandatory = summaryTemplate.IsMandatory;
                    existingTemplate.AppraisalCycleID = summaryTemplate.AppraisalCycleID;
                    existingTemplate.DesignationId = summaryTemplate.DesignationId;
                    existingTemplate.CompanyId = companyId;
                    existingTemplate.CreatedByUserId = userId;
                    existingTemplate.DateUpdated = DateTime.UtcNow;

                    // Update the existing Summary template in the database
                    await _unitOfWork.SummaryQuestionnaireTemplateRepository.EditAsync(existingTemplate);
                }
            }

            // Save changes to the database
            await _unitOfWork.SaveAsync(token);

            return Ok(new { error = false, message = "Summary templates saved successfully" });
        }
        catch (Exception ex)
        {
            // Log the exception here if necessary
            return StatusCode(500, new { error = true, message = "An error occurred while saving Summary templates: " + ex.Message });
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteSummaryTemplatesByAppraisalCycleId(string appraisalCycleId, CancellationToken token)
    {
        try
        {
            // Ensure the appraisal cycle ID is valid and provided
            if (string.IsNullOrEmpty(appraisalCycleId))
            {
                return BadRequest(new { success = false, msg = "Appraisal Cycle ID is required" });
            }

            // Get all Summary templates for the given appraisalCycleId
            var summaryTemplates = await _unitOfWork.SummaryQuestionnaireTemplateRepository.GetSummaryTemplatesByAppraisalCycleIdAsync(appraisalCycleId, token);

            // If no Summary templates are found, return an error message
            if (summaryTemplates == null || !summaryTemplates.Any())
            {
                return NotFound(new { success = false, msg = "No Summary templates found for the specified appraisal cycle" });
            }

            // Remove all Summary templates for the given appraisalCycleId
            await _unitOfWork.SummaryQuestionnaireTemplateRepository.RemoveRangeAsync(summaryTemplates);
            await _unitOfWork.SaveAsync(token);

            return Ok(new { success = true, msg = "All Summary templates under the appraisal cycle have been deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, msg = "An error occurred while deleting the Summary templates", error = ex.Message });
        }
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteSummaryTemplate(string id, CancellationToken token)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { success = false, message = "Invalid Summary template ID." });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Unauthorized(new { success = false, message = "No Company ID found for the current user." });
            }

            var summaryTemplate = await _unitOfWork.SummaryQuestionnaireTemplateRepository.GetByIdAsync(id, token);
            if (summaryTemplate == null || summaryTemplate.CompanyId != companyId)
            {
                return NotFound(new { success = false, message = "Summary template not found or you do not have permission to delete it." });
            }

            await _unitOfWork.SummaryQuestionnaireTemplateRepository.RemoveAsync(id);
            await _unitOfWork.SaveAsync(token);

            return Ok(new { success = true, message = "Summary template deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Error deleting Summary template: {ex.Message}" });
        }
    }


    [HttpGet]
    public async Task<IActionResult> CheckAppraisalSubmission(
        string appraisalCycleId,
        string employeeId,
        CancellationToken token)
    {
        try
        {
            // 1. Company ID
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return Json(new { success = false, message = "No Company ID found." });

            // 2. Validation
            if (string.IsNullOrEmpty(appraisalCycleId))
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required" });
            if (string.IsNullOrEmpty(employeeId))
                return BadRequest(new { error = true, message = "Employee ID is required" });

            // 3. Employee record
            var ace = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetByConditionAsync(
                    x => x.AppraisalCycleId == appraisalCycleId
                         && x.EmpId == employeeId
                         && x.AppraisalCycle.CompanyId == companyId
                         && !x.IsDelete,
                    token);
            var employeeRecord = ace.FirstOrDefault();
            if (employeeRecord == null)
                return NotFound(new { error = true, message = "No appraisal record found." });

            // 4. Cycle details
            var cycle = await _unitOfWork.appraisalCycleRepository.GetByIdAsync(appraisalCycleId, token);
            if (cycle == null)
                return NotFound(new { error = true, message = "Appraisal cycle not found." });

            // -----------------------------------------------------------------
            // 5. **REAL TODAY** (UTC → BD time = +6h) – this fixes the days-left bug
            // -----------------------------------------------------------------
            var utcNow = DateTime.UtcNow;                     // 2025-11-10 09:46:00 UTC
            var bdZone = TimeZoneInfo.FindSystemTimeZoneById("Bangladesh Standard Time");
            var bdNow = TimeZoneInfo.ConvertTimeFromUtc(utcNow, bdZone); // 2025-11-10 15:46:00
            var today = DateOnly.FromDateTime(bdNow);        // 2025-11-10

            var hasSubmitted = employeeRecord.SelfSubmittedOn != null;
            bool isSubmittable = false;
            bool submissionExpired = false;
            string daysLeftText = "Not started yet";
            string? endPeriodFormatted = null;
            string statusMessage = "";
            string actionHint = "";

            string startPeriodFormatted = null;
            if (cycle.StartPeriod.HasValue)
            {
                startPeriodFormatted = cycle.StartPeriod.Value.ToString("d MMM yyyy");
            }

            if (cycle.StartPeriod.HasValue && cycle.EndPeriod.HasValue)
            {
                var start = cycle.StartPeriod.Value;
                var end = cycle.EndPeriod.Value;
                endPeriodFormatted = end.ToString("d MMM yyyy");   // 15 Nov 2025

                if (today >= start && today <= end)
                {
                    isSubmittable = true;
                    var days = (end.ToDateTime(TimeOnly.MinValue) - today.ToDateTime(TimeOnly.MinValue)).Days;
                    daysLeftText = days switch
                    {
                        0 => "Due today",
                        1 => "1 day left",
                        _ => $"{days} days left"
                    };
                }
                else if (today < start)
                {
                    daysLeftText = "Not started yet";
                }
                else // today > end
                {
                    daysLeftText = "Closed";
                    submissionExpired = true;
                }
            }

            // 6. Smart status + action hint (unchanged)
            if (hasSubmitted && submissionExpired)
            {
                statusMessage = "Submitted";
                actionHint = "Locked";
            }
            else if (hasSubmitted)
            {
                statusMessage = "Submitted – you may withdraw";
                actionHint = "Withdraw";
            }
            else if (submissionExpired)
            {
                statusMessage = "Submission period has ended";
                actionHint = "Expired";
            }
            else if (isSubmittable)
            {
                statusMessage = $"Open – {daysLeftText}";
                actionHint = "Submit";
            }
            else
            {
                statusMessage = "Not started yet";
                actionHint = "Pending";
            }

            // 7. FINAL JSON RESPONSE (unchanged – daysLeftText is now correct)
            return Ok(new
            {
                success = true,
                hasSubmitted,
                isSubmittable,
                submissionExpired,
                startPeriodFormatted,
                endPeriodFormatted,               // <-- now calculated with real BD date
                daysLeftText,
                statusMessage,
                actionHint,
                cycleName = cycle.CycleName ?? "Unnamed Cycle",
                cycleCode = cycle.CycleCode ?? "",
                // Optional debug
                debugToday = today.ToString("yyyy-MM-dd"),
                startPeriod = cycle.StartPeriod?.ToString("d MMM yyyy"),
                endPeriod = cycle.EndPeriod?.ToString("d MMM yyyy")
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployeeTemplateQuestions(string appraisalCycleId, CancellationToken token = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(appraisalCycleId))
                return BadRequest(new { success = false, message = "Appraisal Cycle ID is required." });

            var companyId = User.GetCompanyId();
            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest(new { success = false, message = "No Company ID found for the current user." });

            var questions = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .GetEmployeeTemplateQuestionsAsync(appraisalCycleId, companyId, token);

            return Ok(new { success = true, data = questions });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetViewerTemplateQuestions(
        string appraisalCycleId,
        string employeeId, // ← now required
        CancellationToken token = default)
    {
        try
        {
            #region Validation
            if (string.IsNullOrWhiteSpace(appraisalCycleId))
                return BadRequest(new { success = false, message = "Appraisal Cycle ID is required." });
            if (string.IsNullOrWhiteSpace(employeeId))
                return BadRequest(new { success = false, message = "Employee ID is required." });
            var companyId = User.GetCompanyId();
            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest(new { success = false, message = "No Company ID found." });
            #endregion

            // 1. Get viewer template questions (using new PMS template system)
            var questions = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .GetViewerTemplateQuestionsAsync(appraisalCycleId, companyId, token);

            // 2. Get employee summaries + overall (UNCHANGED - keep using old repository/method)
            var (employeeSummaries, employeeOverall) = await _unitOfWork.SummaryQuestionnaireTemplateRepository
                .GetEmployeeSummaryAndOverallAsync(appraisalCycleId, employeeId, companyId, token);

            return Ok(new
            {
                success = true,
                data = new
                {
                    questions,
                    employeeSummaries,
                    employeeOverall = new
                    {
                        comment = employeeOverall?.Comments ?? string.Empty,
                        rating = employeeOverall?.Rating
                    }
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    // ===================================================================
    // 1. SUBMIT APPRAISAL
    // ===================================================================
    [HttpPost]
    public async Task<IActionResult> SubmitAppraisal([FromBody] AppraisalSubmissionDto appraisalData, CancellationToken token)
    {
        try
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (appraisalData == null || string.IsNullOrEmpty(appraisalData.AppraisalCycleId) || string.IsNullOrEmpty(appraisalData.EmpId))
            {
                return BadRequest(new { success = false, message = "Invalid appraisal data: Appraisal Cycle ID or Employee ID is missing" });
            }

            var appraisalCycleEmployee = await _unitOfWork.appraisalCycleEmployeeRepository
                .Single(x => x.AppraisalCycleId == appraisalData.AppraisalCycleId && x.EmpId == appraisalData.EmpId);

            if (appraisalCycleEmployee == null)
            {
                return NotFound(new { success = false, message = "Appraisal record not found for the specified employee in this cycle" });
            }

            // Save responses
            foreach (var response in appraisalData.Responses)
            {
                var employeeSummary = new EmployeeSummary
                {
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    EmpID = appraisalData.EmpId,
                    AppraisalCycleID = appraisalData.AppraisalCycleId,
                    ReviewerID = appraisalData.EmpId,
                    QuestionText = response.QuestionText,
                    ResponseText = response.ResponseText,
                    IsVisibleToEmp = true,
                    IsEmpSummary = true,
                };
                await _unitOfWork.employeeSummaryRepository.AddAsync(employeeSummary);
            }

            // Save feedback
            if (appraisalData.Feedback != null)
            {
                var feedback = new Feedback
                {
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    EmpID = appraisalData.EmpId,
                    GivenByEmpID = appraisalData.EmpId,
                    AppraisalCycleID = appraisalData.AppraisalCycleId,
                    Comments = appraisalData.Feedback.Comments,
                    IsEmpFeedback = appraisalData.Feedback.IsEmpFeedback,
                    IsReviewerFeedback = appraisalData.Feedback.IsReviewerFeedback,
                    IsPublicFeedback = appraisalData.Feedback.IsPublicFeedback,
                    IsAnonymousFeedback = appraisalData.Feedback.IsAnonymousFeedback,
                    Rating = appraisalData.Feedback.Rating,
                    DateGiven = DateTime.UtcNow
                };
                await _unitOfWork.feedbackRepository.AddAsync(feedback);
            }

            // Update status
            appraisalCycleEmployee.Status = AppraisalStatus.Completed;
            appraisalCycleEmployee.SelfSubmittedOn = DateTime.UtcNow;

            await _unitOfWork.SaveAsync(token);

            // SEND EMAILS
            await SendAppraisalSubmittedEmailsAsync(appraisalData.AppraisalCycleId, appraisalData.EmpId, companyId, token);

            return Ok(new { success = true, message = "Appraisal and feedback submitted successfully" });
        }
        catch (Exception)
        {
            return StatusCode(500, new { success = false, message = "An error occurred while submitting the appraisal. Please try again later." });
        }
    }

    // ===================================================================
    // 2. WITHDRAW APPRAISAL
    // ===================================================================
    [HttpGet]
    public async Task<IActionResult> WithdrawAppraisal(
        string appraisalCycleId,
        string empId,
        CancellationToken token)
    {
        try
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(appraisalCycleId) || string.IsNullOrEmpty(empId))
                return BadRequest(new { success = "0", msg = "Appraisal Cycle ID or Employee ID is missing" });

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                return BadRequest(new { success = "0", msg = "Company ID or User ID is missing from user claims" });

            // -----------------------------------------------------------------
            // 1. Get AppraisalCycleEmployee  (using GetByConditionAsync + SingleOrDefaultAsync)
            // -----------------------------------------------------------------
            AppraisalCycleEmployee? appraisalCycleEmployee = null;

            var employeeRecords = await _unitOfWork.appraisalCycleEmployeeRepository
                .GetByConditionAsync(
                    x => x.AppraisalCycleId == appraisalCycleId
                         && x.EmpId == empId
                         && x.CompanyId == companyId,
                    token);

            // `employeeRecords` is an in-memory IEnumerable<TEntity>
            appraisalCycleEmployee = employeeRecords.SingleOrDefault();

            if (appraisalCycleEmployee == null)
                return NotFound(new { success = "0", msg = "Appraisal record not found" });

            if (appraisalCycleEmployee.SelfSubmittedOn == null)
                return BadRequest(new { success = "0", msg = "Appraisal has not been submitted yet" });

            // -----------------------------------------------------------------
            // 2. Get AppraisalCycle (you already have GetByIdAsync – keep it)
            // -----------------------------------------------------------------
            var appraisalCycle = await _unitOfWork.appraisalCycleRepository
                .GetByIdAsync(appraisalCycleId, token);

            if (appraisalCycle == null)
                return NotFound(new { success = "0", msg = "Appraisal cycle not found" });

            if (!appraisalCycle.StartPeriod.HasValue || !appraisalCycle.EndPeriod.HasValue)
                return BadRequest(new { success = "0", msg = "Appraisal cycle does not have valid start/end dates" });

            // -----------------------------------------------------------------
            // 3. BLOCK WITHDRAWAL IF NOT IN ACTIVE PERIOD
            // -----------------------------------------------------------------
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var start = appraisalCycle.StartPeriod.Value;
            var end = appraisalCycle.EndPeriod.Value;

            if (today < start || today > end)
                return BadRequest(new
                {
                    success = "0",
                    msg = "Withdrawal is only allowed during the active appraisal period."
                });

            // -----------------------------------------------------------------
            // 4. Proceed with withdrawal (unchanged)
            // -----------------------------------------------------------------
            await DeleteAppraisalRelatedDataAsync(appraisalCycleId, empId, companyId, token);

            appraisalCycleEmployee.Status = AppraisalStatus.Pending;
            appraisalCycleEmployee.SelfSubmittedOn = null;
            appraisalCycleEmployee.CreatedByUserId = userId;

            var reviewers = await _unitOfWork.appraisalReviewerRepository
                .GetByConditionAsync(
                    r => r.AppraisalCycleId == appraisalCycleId &&
                         r.AppraisalCycleEmployee.EmpId == empId &&
                         r.CompanyId == companyId,
                    token);

            foreach (var reviewer in reviewers)
                reviewer.Status = AppraisalStatus.Pending;

            if (reviewers.Any())
                await _unitOfWork.appraisalReviewerRepository.EditRangeAsync(reviewers);

            await _unitOfWork.SaveAsync(token);
            await SendAppraisalWithdrawnEmailsAsync(appraisalCycleId, empId, companyId, token);

            return Ok(new { success = "1", msg = "Appraisal submission withdrawn successfully" });
        }
        catch (Exception ex)
        {
            // TODO: ILogger
            return StatusCode(500, new { success = "0", msg = "An error occurred while withdrawing the appraisal." });
        }
    }

    // ===================================================================
    // EMAIL: SUBMITTED (REVIEWERS + EMPLOYEE)
    // ===================================================================
    private async Task SendAppraisalSubmittedEmailsAsync(string appraisalCycleId, string empId, string companyId, CancellationToken token)
    {
        try
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}".TrimEnd('/');
            var reviewLink = $"{baseUrl}/Performance/ReviewAnsScoreEmployee?appraisalCycleId={appraisalCycleId}&employeeId={empId}";

            var cycle = await _unitOfWork.appraisalCycleRepository
                .Single(c => c.Id == appraisalCycleId && c.CompanyId == companyId);
            if (cycle == null) return;

            var employee = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(empId, token);
            if (employee == null) return;

            var reviewers = await _unitOfWork.appraisalReviewerRepository
                .GetByConditionAsync(
                    r => r.AppraisalCycleId == appraisalCycleId &&
                         r.AppraisalCycleEmployee.EmpId == empId &&
                         r.CompanyId == companyId,
                    token);

            // Send to reviewers
            foreach (var rev in reviewers)
            {
                var reviewer = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(rev.ReviewerEmpId, token);
                if (reviewer == null || string.IsNullOrWhiteSpace(reviewer.PrimaryEmail)) continue;

                var subject = $"Appraisal Submitted: {cycle.CycleName} ({cycle.CycleCode}) – Action Required";
                var body = BuildSubmittedEmailBody(employee, reviewer, cycle, reviewLink, isReviewer: true);
                await _emailComService.SendEmailFromCompanyAsync(companyId, reviewer.PrimaryEmail, subject, body);
            }

            // Notify employee
            if (!string.IsNullOrWhiteSpace(employee.PrimaryEmail))
            {
                var subject = $"Your Appraisal Submitted: {cycle.CycleName} ({cycle.CycleCode})";
                var body = BuildSubmittedEmailBody(employee, employee, cycle, reviewLink, isReviewer: false);
                await _emailComService.SendEmailFromCompanyAsync(companyId, employee.PrimaryEmail, subject, body);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Submit Email Error] {ex.Message}");
        }
    }

    // ===================================================================
    // EMAIL: WITHDRAWN (EMPLOYEE + REVIEWERS)
    // ===================================================================
    private async Task SendAppraisalWithdrawnEmailsAsync(string appraisalCycleId, string empId, string companyId, CancellationToken token)
    {
        try
        {
            var cycle = await _unitOfWork.appraisalCycleRepository
                .Single(c => c.Id == appraisalCycleId && c.CompanyId == companyId);
            if (cycle == null) return;

            var employee = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(empId, token);
            if (employee == null) return;

            var reviewers = await _unitOfWork.appraisalReviewerRepository
                .GetByConditionAsync(
                    r => r.AppraisalCycleId == appraisalCycleId &&
                         r.AppraisalCycleEmployee.EmpId == empId &&
                         r.CompanyId == companyId,
                    token);

            // Notify employee
            if (!string.IsNullOrWhiteSpace(employee.PrimaryEmail))
            {
                var subject = $"Appraisal Withdrawn: {cycle.CycleName} ({cycle.CycleCode})";
                var body = BuildWithdrawnEmailBody(employee, employee, cycle, isEmployee: true);
                await _emailComService.SendEmailFromCompanyAsync(companyId, employee.PrimaryEmail, subject, body);
            }

            // Notify reviewers
            foreach (var rev in reviewers)
            {
                var reviewer = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(rev.ReviewerEmpId, token);
                if (reviewer == null || string.IsNullOrWhiteSpace(reviewer.PrimaryEmail)) continue;

                var subject = $"Appraisal Withdrawn: {cycle.CycleName} ({cycle.CycleCode}) – No Action Needed";
                var body = BuildWithdrawnEmailBody(employee, reviewer, cycle, isEmployee: false);
                await _emailComService.SendEmailFromCompanyAsync(companyId, reviewer.PrimaryEmail, subject, body);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Withdraw Email Error] {ex.Message}");
        }
    }

    // ===================================================================
    // HTML TEMPLATES
    // ===================================================================
    private string BuildSubmittedEmailBody(dynamic employee, dynamic recipient, dynamic cycle, string reviewLink, bool isReviewer)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; border: 1px solid #ddd; padding: 20px; border-radius: 8px;'>");
        sb.AppendLine($"<p style='font-size: 16px;'>Dear <strong>{recipient.FirstName}</strong>,</p>");

        if (isReviewer)
        {
            sb.AppendLine($"<p>The employee <strong>{employee.FirstName} {employee.LastName} ({employee.EmployeeCode})</strong> has submitted their self-appraisal for:</p>");
        }
        else
        {
            sb.AppendLine("<p>Your self-appraisal has been successfully submitted for:</p>");
        }

        sb.AppendLine("<table style='width:100%; border-collapse: collapse; margin: 15px 0;'>");
        sb.AppendLine($"<tr><td style='padding: 8px; background: #f8f9fa;'><strong>Cycle Name</strong></td><td style='padding: 8px;'>{cycle.CycleName ?? "N/A"}</td></tr>");
        sb.AppendLine($"<tr><td style='padding: 8px; background: #f8f9fa;'><strong>Cycle Code</strong></td><td style='padding: 8px;'>{cycle.CycleCode ?? "N/A"}</td></tr>");
        sb.AppendLine($"<tr><td style='padding: 8px; background: #f8f9fa;'><strong>Period</strong></td><td style='padding: 8px;'>{FormatDate(cycle.StartPeriod)} to {FormatDate(cycle.EndPeriod)}</td></tr>");
        sb.AppendLine("</table>");

        if (isReviewer)
        {
            sb.AppendLine("<p><strong>Action Required:</strong> Please review and score the appraisal.</p>");
            sb.AppendLine($"<p><a href='{reviewLink}' style='background:#4AA147; color:white; padding:12px 20px; text-decoration:none; border-radius:5px; display:inline-block;'>Review Appraisal</a></p>");
        }
        else
        {
            sb.AppendLine("<p>You will be notified once the review is complete.</p>");
        }

        sb.AppendLine("<hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;' />");
        sb.AppendLine("<small style='color: #777;'>This is a system-generated email. Please do not reply.</small>");
        sb.AppendLine("</div>");
        return sb.ToString();
    }

    private string BuildWithdrawnEmailBody(dynamic employee, dynamic recipient, dynamic cycle, bool isEmployee)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; border: 1px solid #ddd; padding: 20px; border-radius: 8px;'>");
        sb.AppendLine($"<p style='font-size: 16px;'>Dear <strong>{recipient.FirstName}</strong>,</p>");

        if (isEmployee)
        {
            sb.AppendLine("<p>Your self-appraisal submission has been <strong>withdrawn</strong> for:</p>");
        }
        else
        {
            sb.AppendLine($"<p>The self-appraisal for <strong>{employee.FirstName} {employee.LastName} ({employee.EmployeeCode})</strong> has been <strong>withdrawn</strong>. No action is required from you.</p>");
        }

        sb.AppendLine("<table style='width:100%; border-collapse: collapse; margin: 15px 0;'>");
        sb.AppendLine($"<tr><td style='padding: 8px; background: #f8f9fa;'><strong>Cycle Name</strong></td><td style='padding: 8px;'>{cycle.CycleName ?? "N/A"}</td></tr>");
        sb.AppendLine($"<tr><td style='padding: 8px; background: #f8f9fa;'><strong>Cycle Code</strong></td><td style='padding: 8px;'>{cycle.CycleCode ?? "N/A"}</td></tr>");
        sb.AppendLine("</table>");

        sb.AppendLine("<hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;' />");
        sb.AppendLine("<small style='color: #777;'>This is a system-generated email. Please do not reply.</small>");
        sb.AppendLine("</div>");
        return sb.ToString();
    }

    private string FormatDate(DateOnly? date) => date?.ToString("dd MMM yyyy") ?? "N/A";

    // ===================================================================
    // DELETE RELATED DATA (EXPLICIT – NO TUPLES)
    // ===================================================================
    private async Task DeleteAppraisalRelatedDataAsync(string appraisalCycleId, string empId, string companyId, CancellationToken token)
    {
        // Feedback
        var feedback = await _unitOfWork.feedbackRepository
            .GetByConditionAsync(f => f.AppraisalCycleID == appraisalCycleId && f.EmpID == empId && f.CompanyId == companyId, token);
        if (feedback?.Any() == true) await _unitOfWork.feedbackRepository.RemoveRangeAsync(feedback);

        // EmployeeSummary
        var summaries = await _unitOfWork.employeeSummaryRepository
            .GetByConditionAsync(s => s.AppraisalCycleID == appraisalCycleId && s.EmpID == empId && s.CompanyId == companyId, token);
        if (summaries?.Any() == true) await _unitOfWork.employeeSummaryRepository.RemoveRangeAsync(summaries);

        // AppraisalModuleScoreDetail
        var moduleDetails = await _unitOfWork.appraisalModuleScoreDetailRepository
            .GetByConditionAsync(s => s.AppraisalCycleId == appraisalCycleId && s.EmpId == empId && s.CompanyId == companyId, token);
        if (moduleDetails?.Any() == true) await _unitOfWork.appraisalModuleScoreDetailRepository.RemoveRangeAsync(moduleDetails);

        // AppraisalEmployeeModuleScore
        var empModuleScores = await _unitOfWork.appraisalEmployeeModuleScoreRepository
            .GetByConditionAsync(s => s.AppraisalCycleId == appraisalCycleId && s.EmpId == empId && s.CompanyId == companyId, token);
        if (empModuleScores?.Any() == true) await _unitOfWork.appraisalEmployeeModuleScoreRepository.RemoveRangeAsync(empModuleScores);

        // AppraisalReviewerScore
        var reviewerScores = await _unitOfWork.appraisalReviewerScoreRepository
            .GetByConditionAsync(s => s.AppraisalCycleId == appraisalCycleId && s.EmpId == empId && s.CompanyId == companyId, token);
        if (reviewerScores?.Any() == true) await _unitOfWork.appraisalReviewerScoreRepository.RemoveRangeAsync(reviewerScores);

        // AppraisalEmployeeScore
        var empScores = await _unitOfWork.appraisalEmployeeScoreRepository
            .GetByConditionAsync(s => s.AppraisalCycleId == appraisalCycleId && s.EmpId == empId && s.CompanyId == companyId, token);
        if (empScores?.Any() == true) await _unitOfWork.appraisalEmployeeScoreRepository.RemoveRangeAsync(empScores);
    }
    [HttpPost]
    public async Task<IActionResult> FinalizeReviewerScores([FromBody] AppraisalSubmissionDto finalizeData, CancellationToken token)
    {
        try
        {
            // Retrieve CompanyId, CreatedByUserId, and ReviewerId
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();
            var reviewerId = Request.GetEmployeeId();

            // Validate input data
            if (finalizeData == null || string.IsNullOrEmpty(finalizeData.AppraisalCycleId) || string.IsNullOrEmpty(finalizeData.EmpId))
            {
                return BadRequest(new { success = false, message = "Invalid data: Appraisal Cycle ID or Employee ID is missing" });
            }

            // Check if the employee is part of the appraisal cycle and reviewer is authorized
            var appraisalCycleEmployee = await _unitOfWork.appraisalCycleEmployeeRepository
                .Single(x => x.AppraisalCycleId == finalizeData.AppraisalCycleId && x.EmpId == finalizeData.EmpId);

            if (appraisalCycleEmployee == null)
            {
                return NotFound(new { success = false, message = "Appraisal record not found for the specified employee in this cycle" });
            }

            // Verify reviewer has permission to finalize for this employee
            var hasPermission = await _unitOfWork.appraisalReviewerRepository
                .AnyAsync(x => x.AppraisalCycleId == finalizeData.AppraisalCycleId &&
                              x.EmpId == finalizeData.EmpId &&
                              x.ReviewerEmpId == reviewerId);

            if (!hasPermission)
            {
                return BadRequest(new { success = false, message = "You are not authorized to finalize for this employee" });
            }

            var appraisalReviewer = await _unitOfWork.appraisalReviewerRepository
    .Single(x => x.AppraisalCycleId == finalizeData.AppraisalCycleId &&
                 x.EmpId == finalizeData.EmpId &&
                 x.ReviewerEmpId == reviewerId);

            if (appraisalReviewer == null)
            {
                return BadRequest(new { success = false, message = "Reviewer assignment not found" });
            }

            appraisalReviewer.Status = AppraisalStatus.Finalized;
            appraisalReviewer.DateUpdated = DateTime.UtcNow;
            appraisalReviewer.UpdateByUserId = userId;

            await _unitOfWork.appraisalReviewerRepository.EditAsync(appraisalReviewer);

            // ✅ Save reviewer summary responses
            foreach (var response in finalizeData.Responses)
            {
                var reviewerSummary = new EmployeeSummary
                {
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    EmpID = finalizeData.EmpId,
                    AppraisalCycleID = finalizeData.AppraisalCycleId,
                    ReviewerID = reviewerId, // Reviewer summary (not self-review)
                    QuestionText = response.QuestionText,
                    ResponseText = response.ResponseText,
                    IsVisibleToEmp = response.IsVisibleToEmp,
                    IsEmpSummary = false,
                };

                await _unitOfWork.employeeSummaryRepository.AddAsync(reviewerSummary);
            }

            // ✅ Save reviewer feedback if provided
            if (finalizeData.Feedback != null)
            {
                var feedback = new Feedback
                {
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    EmpID = finalizeData.EmpId,
                    GivenByEmpID = reviewerId, // Reviewer providing feedback
                    AppraisalCycleID = finalizeData.AppraisalCycleId,
                    Comments = finalizeData.Feedback.Comments,
                    IsEmpFeedback = false,
                    IsReviewerFeedback = true,
                    IsPublicFeedback = finalizeData.Feedback.IsPublicFeedback,
                    IsAnonymousFeedback = finalizeData.Feedback.IsAnonymousFeedback,
                    Rating = finalizeData.Feedback.Rating,
                    DateGiven = DateTime.UtcNow
                };

                await _unitOfWork.feedbackRepository.AddAsync(feedback);
            }


            // ✅ After saving all reviewer data, check if all reviewers have finalized
            // Get all reviewers for this employee in this appraisal cycle
            var allReviewersQuery = await _unitOfWork.appraisalReviewerRepository
                .Where(x => x.AppraisalCycleId == finalizeData.AppraisalCycleId &&
                            x.EmpId == finalizeData.EmpId &&
                !x.IsDelete);

            var allReviewers = allReviewersQuery.ToList();

            // Check if there are any reviewers
            if (allReviewers == null || !allReviewers.Any())
            {
                // No reviewers found, update AppraisalCycleEmployee status to Finalized
                appraisalCycleEmployee.Status = AppraisalStatus.Finalized;
                appraisalCycleEmployee.DateUpdated = DateTime.UtcNow;
                appraisalCycleEmployee.UpdateByUserId = userId;
                await _unitOfWork.appraisalCycleEmployeeRepository.EditAsync(appraisalCycleEmployee);
            }
            else
            {
                // Check if all reviewers have finalized
                var allFinalized = allReviewers.All(r => r.Status == AppraisalStatus.Finalized);

                if (allFinalized)
                {
                    // All reviewers have finalized, update AppraisalCycleEmployee status to Finalized
                    appraisalCycleEmployee.Status = AppraisalStatus.Finalized;
                    appraisalCycleEmployee.DateUpdated = DateTime.UtcNow;
                    appraisalCycleEmployee.UpdateByUserId = userId;
                    await _unitOfWork.appraisalCycleEmployeeRepository.EditAsync(appraisalCycleEmployee);
                }
            }



            // ✅ Save all changes
            await _unitOfWork.SaveAsync(token);

            return Ok(new
            {
                success = true,
                message = "Reviewer summary and feedback finalized successfully",
                data = new
                {
                    employeeId = finalizeData.EmpId,
                    cycleId = finalizeData.AppraisalCycleId,
                    finalizedBy = reviewerId,
                    finalizedOn = DateTime.UtcNow
                }
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while finalizing reviewer summary and feedback. Please try again later."
            });
        }
    }


    [HttpGet]
    public async Task<IActionResult> GetAttendance(string appraisalCycleId, string empId, CancellationToken token)
    {
        try
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();

            if (string.IsNullOrEmpty(empId))
            {
                return BadRequest(new { success = false, message = "Employee ID is required" });
            }

            var attendanceData = await _unitOfWork.attendanceRecordRepository
                .GetEmployeeAttendanceAsync(appraisalCycleId, empId, comid, userid, token);

            return Ok(new { success = true, data = attendanceData });
        }
        catch (Exception)
        {
            throw;
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAttendancePMS(
       string appraisalCycleId,
       string empId,
       CancellationToken cancellationToken)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(appraisalCycleId))
            return BadRequest(new { success = false, message = "Appraisal Cycle ID is required." });

        if (string.IsNullOrWhiteSpace(empId))
            return BadRequest(new { success = false, message = "Employee ID is required." });

        var companyId = User.GetCompanyId();
        //var companyId = "e9f5604f-9829-4399-9b0d-fec74950b328";
        if (string.IsNullOrWhiteSpace(companyId))
            return Unauthorized(new { success = false, message = "Company information not found." });

        try
        {
            // Base Repository দিয়ে AppraisalCycle থেকে FromDate & ToDate নেওয়া হচ্ছে
            var cycle = await _unitOfWork.appraisalCycleRepository.GetByConditionAsync(
                ac => ac.Id == appraisalCycleId && ac.CompanyId == companyId,
                cancellationToken
            );

            var appraisalCycle = cycle.FirstOrDefault();
            if (appraisalCycle == null)
                return NotFound(new { success = false, message = "Appraisal cycle not found or access denied." });

            var fromDate = appraisalCycle.StartPeriod.Value.ToDateTime(TimeOnly.MinValue).Date;
            var toDate = appraisalCycle.EndPeriod.Value.ToDateTime(TimeOnly.MinValue).Date;

            // PostgreSQL Function কল (raw query)
            var sql = @"
            SELECT * FROM public.fetch_attendancerecord_for_pms(
                @companyId,
                @fromDate::date,
                @toDate::date,
                @appraisalCycleId,
                @empId
            );";

            var parameters = new
            {
                companyId,
                fromDate,
                toDate,
                appraisalCycleId,
                empId
            };


            var attendanceData = (await _rawQueryHelper.QueryAsync<AttendancePmsDto>(
                sql, parameters, cancellationToken)).FirstOrDefault();

            // যদি কোনো data না পাওয়া যায়
            if (attendanceData == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "No data found form Attendance module",
                    appraisalCycleId,
                    employeeId = empId,
                    fromDate = fromDate.ToString("yyyy-MM-dd"),
                    toDate = toDate.ToString("yyyy-MM-dd"),
                    data = attendanceData
                });
            }

            // যদি data পাওয়া যায় তবেই upsert করো
            await _unitOfWork.attendanceRecordRepository.UpsertFromPmsAsync(
                companyId: companyId,
                appraisalCycleId: appraisalCycleId,
                empId: empId,
                dto: attendanceData,
                cancellationToken: cancellationToken);

            await _unitOfWork.SaveAsync(cancellationToken);

            // সফলভাবে data পাওয়া গেছে
            return Ok(new
            {
                success = true,
                message = "Attendance synced successfully from PMS!", // optional, frontend এ ব্যবহার করতে পারো
                appraisalCycleId,
                employeeId = empId,
                fromDate = fromDate.ToString("yyyy-MM-dd"),
                toDate = toDate.ToString("yyyy-MM-dd"),
                data = attendanceData
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveAttendance([FromForm] AttendanceRecordPMSDto model, CancellationToken token)
    {
        if (model == null)
        {
            return BadRequest(new { success = false, message = "Invalid attendance data" });
        }

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new { success = false, message = "Company or user information is missing" });
        }

        try
        {
            // Validation
            if (string.IsNullOrEmpty(model.AppraisalCycleId))
            {
                return BadRequest(new { success = false, message = "Appraisal Cycle ID is required" });
            }

            if (string.IsNullOrEmpty(model.EmpID))
            {
                return BadRequest(new { success = false, message = "Employee ID is required" });
            }

            // Validate appraisal cycle
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                x => x.Id == model.AppraisalCycleId && !x.IsDelete, token);
            if (!cycleExists)
            {
                return BadRequest(new { success = false, message = $"Invalid Appraisal Cycle ID: {model.AppraisalCycleId}" });
            }

            // Validate employee
            var appraisalCycle = await _unitOfWork.appraisalCycleRepository.GetByIdAsync(model.AppraisalCycleId, token);
            if (appraisalCycle == null)
            {
                return BadRequest(new { success = false, message = "Invalid Appraisal Cycle." });
            }
            if (appraisalCycle.StartPeriod.HasValue && appraisalCycle.EndPeriod.HasValue)
            {
                var totalDaysInCycle = (appraisalCycle.EndPeriod.Value.ToDateTime(TimeOnly.MinValue) - appraisalCycle.StartPeriod.Value.ToDateTime(TimeOnly.MinValue)).Days + 1;
                if (model.TotalWorkingDays > totalDaysInCycle)
                {
                    return BadRequest(new { success = false, message = $"Total working days ({model.TotalWorkingDays}) cannot exceed the cycle duration of {totalDaysInCycle} days." });
                }
            }

            //var sumOfDays = (model.PresentDays ?? 0) + (model.AbsentDays ?? 0) + (model.Weekends ?? 0) + (model.Holidays ?? 0)+ (model.LeaveDays ?? 0);
            //if (model.TotalWorkingDays.HasValue && sumOfDays != model.TotalWorkingDays)
            //{
            //    return BadRequest(new { success = false, message = "The sum of Present, Absent, Weekends, Leaves and Holidays must equal Total Working Days." });
            //}

            if (model.LateDays > model.PresentDays)
            {
                return BadRequest(new { success = false, message = "Late days cannot be greater than present days." });
            }
            var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                x => x.Id == model.EmpID && !x.IsDelete, token);
            if (!employeeExists)
            {
                return BadRequest(new { success = false, message = $"Invalid Employee ID: {model.EmpID}" });
            }

            // Validate numeric fields
            var numericProperties = new[]
            {
            model.TotalWorkingDays, model.PresentDays, model.AbsentDays,
            model.Weekends, model.Holidays, model.LateDays, model.LeaveDays,
            model.TotalLateDuration, model.TotalOvertimeDuration
        };

            if (numericProperties.Any(p => p.HasValue && p.Value < 0))
            {
                return BadRequest(new { success = false, message = "All numeric fields must be 0 or positive" });
            }

            // File upload validation
            string userDocumentPath = model.UserDocument;
            if (model.UserDocumentFile != null)
            {
                string folder = "Media/Attendance";
                var allowedTypes = new[] { "application/pdf", "image/jpeg", "image/png", "image/jpg" };
                const long maxSize = 5 * 1024 * 1024; // 5 MB

                if (!allowedTypes.Contains(model.UserDocumentFile.ContentType))
                {
                    return BadRequest(new { success = false, message = "Invalid file type. Allowed: PDF, JPG, PNG" });
                }

                if (model.UserDocumentFile.Length > maxSize)
                {
                    return BadRequest(new { success = false, message = "File size exceeds 5MB limit" });
                }

                userDocumentPath = _fileService.FileUploadProcessing(model.UserDocumentFile, folder);
            }

            // Get existing attendance record - FIXED: Use attendanceRecordRepository
            var existingAttendance = await _unitOfWork.attendanceRecordRepository.GetByConditionAsync(
                x => x.EmpID == model.EmpID && x.AppraisalCycleId == model.AppraisalCycleId && !x.IsDelete, token);

            AttendanceRecord attendanceRecord;

            if (existingAttendance.Any())
            {
                // Update existing
                attendanceRecord = existingAttendance.First();
                attendanceRecord.TotalWorkingDays = model.TotalWorkingDays;
                attendanceRecord.PresentDays = model.PresentDays;
                attendanceRecord.AbsentDays = model.AbsentDays;
                attendanceRecord.Weekends = model.Weekends;
                attendanceRecord.Holidays = model.Holidays;
                attendanceRecord.LateDays = model.LateDays;
                attendanceRecord.LeaveDays = model.LeaveDays;
                attendanceRecord.TotalLateDuration = model.TotalLateDuration;
                attendanceRecord.TotalOvertimeDuration = model.TotalOvertimeDuration;
                attendanceRecord.UserDocument = userDocumentPath ?? attendanceRecord.UserDocument;
                attendanceRecord.UserRemarks = model.UserRemarks;
                attendanceRecord.DateUpdated = DateTime.UtcNow;
                attendanceRecord.CreatedByUserId = userId;
                attendanceRecord.Status = 4;
                await _unitOfWork.attendanceRecordRepository.EditAsync(attendanceRecord); // FIXED
            }
            else
            {
                // Create new
                attendanceRecord = new AttendanceRecord
                {
                    EmpID = model.EmpID,
                    AppraisalCycleId = model.AppraisalCycleId,
                    TotalWorkingDays = model.TotalWorkingDays,
                    PresentDays = model.PresentDays,
                    AbsentDays = model.AbsentDays,
                    Weekends = model.Weekends,
                    Holidays = model.Holidays,
                    LateDays = model.LateDays,
                    LeaveDays = model.LeaveDays,
                    TotalLateDuration = model.TotalLateDuration,
                    TotalOvertimeDuration = model.TotalOvertimeDuration,
                    UserDocument = userDocumentPath,
                    UserRemarks = model.UserRemarks,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    Status = 4,
                    IsDelete = false
                };

                await _unitOfWork.attendanceRecordRepository.AddAsync(attendanceRecord); // FIXED
            }

            await _unitOfWork.attendanceRecordRepository.SaveAsync(); // Use unit of work SaveAsync

            return Ok(new { success = true, message = "Attendance saved/updated successfully" });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving attendance: {ex.Message}");
            return StatusCode(500, new { success = false, message = "An error occurred while saving attendance" });
        }
    }


    [HttpGet]
    public async Task<JsonResult> GetEmployeesByCycleForSalaryImpact(
    string cycleId,
    string statusFilter = "NotProcessed",
    CancellationToken token = default,
    int page = 1,
    int size = 10,
    string searchTerm = "")
    {
        try
        {
            if (string.IsNullOrEmpty(cycleId))
            {
                return Json(new
                {
                    success = false,
                    message = "Appraisal cycle ID is required."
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

            var employeeData = await _unitOfWork.salaryImpactRepository.GetEmployeesByCycleAsync(
                cycleId,
                companyId,
                statusFilter,
                searchTerm,
                token,
                page,
                size);

            if (employeeData == null || !employeeData.Any())
            {
                return Json(new
                {
                    success = true,
                    data = new List<EmployeeSalaryImpactDto>(),
                    totalRecordCount = 0,
                    pageCount = 0
                });
            }

            var totalRecordCount = await _unitOfWork.salaryImpactRepository.GetTotalEmployeeCountByCycleAsync(
                cycleId,
                companyId,
                statusFilter,
                searchTerm,
                token);

            var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = employeeData,
                totalRecordCount,
                pageCount
            });
        }
        catch (OperationCanceledException ex)
        {
            return Json(new
            {
                success = false,
                message = "Operation was cancelled: " + ex.Message
            });
        }
        catch (Exception ex)
        {
            // Log the exception
            return Json(new
            {
                success = false,
                message = "An error occurred while retrieving employees: " + ex.Message
            });
        }
    }

    [HttpPost]
    public async Task<JsonResult> ProcessSalaryImpact([FromBody] ProcessSalaryImpactRequest request, CancellationToken token = default)
    {
        try
        {
            if (string.IsNullOrEmpty(request.CycleId))
            {
                return Json(new { success = false, message = "Appraisal cycle ID is required." });
            }
            if (request.Employees == null || !request.Employees.Any())
            {
                return Json(new { success = false, message = "No employees selected for processing." });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "No Company ID found for the current user." });
            }

            var result = await _unitOfWork.salaryImpactRepository.ProcessSalaryImpactsAsync(
                request.CycleId,
                companyId,
                request.Employees,
                token);

            if (result.Success)
            {
                await _unitOfWork.SaveAsync(token);
                return Json(new
                {
                    success = true,
                    message = $"Successfully processed {result.ProcessedCount} employee(s)."
                });
            }

            return Json(new { success = false, message = result.Message });
        }
        catch (Exception ex)
        {
            // Log exception
            return Json(new
            {
                success = false,
                message = "An error occurred while processing salary impacts: " + ex.Message
            });
        }
    }

    [HttpPost]
    public async Task<JsonResult> WithdrawSalaryImpact([FromBody] WithdrawSalaryImpactRequest request, CancellationToken token = default)
    {
        try
        {
            if (string.IsNullOrEmpty(request.CycleId))
            {
                return Json(new { success = false, message = "Appraisal cycle ID is required." });
            }

            if (request.EmployeeIds == null || !request.EmployeeIds.Any())
            {
                return Json(new { success = false, message = "No employees selected for withdrawal." });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "No Company ID found for the current user." });
            }

            var result = await _unitOfWork.salaryImpactRepository.WithdrawSalaryImpactsAsync(
                request.CycleId,
                companyId,
                request.EmployeeIds,
                token);

            if (result.Success)
            {
                await _unitOfWork.SaveAsync(token);
                return Json(new
                {
                    success = true,
                    message = $"Successfully withdrawn {result.WithdrawnCount} employee(s)."
                });
            }

            return Json(new { success = false, message = result.Message });
        }
        catch (Exception ex)
        {
            // Log exception
            return Json(new
            {
                success = false,
                message = "An error occurred while withdrawing salary impacts: " + ex.Message
            });
        }
    }

    // ===================================================================
    // ===================================================================
    // ACTION METHOD: SEND REMINDER EMAIL
    // ===================================================================
    [HttpPost]
    public async Task<IActionResult> SendAppraisalReminder(
        [FromBody] List<AppraisalReminderRequestDto> requests, // Changed to accept a list of DTOs
        CancellationToken token)
    {
        try
        {
            if (requests == null || !requests.Any())
                return BadRequest(new { success = false, message = "No appraisal reminder requests provided." });

            var companyId = User.GetCompanyId();
            var reviewerEmployeeId = Request.GetEmployeeId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(reviewerEmployeeId))
                return BadRequest(new { success = false, message = "Company ID or Reviewer ID is missing from user claims" });

            var successfulSends = 0;
            var failedSends = new List<string>();

            foreach (var request in requests)
            {
                if (string.IsNullOrEmpty(request.AppraisalCycleId) || string.IsNullOrEmpty(request.EmpId))
                {
                    failedSends.Add($"Invalid request: Appraisal Cycle ID or Employee ID is missing for an item.");
                    continue;
                }

                // Verify that the current user is actually a reviewer for this employee
                var isReviewer = await _unitOfWork.appraisalReviewerRepository
                    .GetByConditionAsync(
                        r => r.AppraisalCycleId == request.AppraisalCycleId &&
                             r.EmpId == request.EmpId &&
                             r.ReviewerEmpId == reviewerEmployeeId &&
                             r.CompanyId == companyId &&
                             !r.IsDelete,
                        token);

                if (isReviewer != null)
                {
                    await SendAppraisalReminderEmailAsync(request.AppraisalCycleId, request.EmpId, companyId, reviewerEmployeeId, token);
                    successfulSends++;
                }
                else
                {
                    failedSends.Add($"User is not a reviewer for Employee {request.EmpId} in Appraisal Cycle {request.AppraisalCycleId}.");
                }
            }

            if (successfulSends > 0)
            {
                var message = $"{successfulSends} reminder(s) sent successfully.";
                if (failedSends.Any())
                {
                    message += $" {failedSends.Count} reminder(s) failed: {string.Join(", ", failedSends)}";
                }
                return Json(new { success = true, message = message });
            }
            else
            {
                var message = "No reminders were sent.";
                if (failedSends.Any())
                {
                    message += $" All {failedSends.Count} reminder(s) failed: {string.Join(", ", failedSends)}";
                }
                return BadRequest(new { success = false, message = message });
            }
        }
        catch (Exception ex)
        {
            // Log exception
            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while sending appraisal reminders: " + ex.Message
            });
        }
    }

    // ===================================================================
    // EMAIL: REMINDER (TO EMPLOYEE)
    // ===================================================================
    private async Task SendAppraisalReminderEmailAsync(
        string appraisalCycleId,
        string empId,
        string companyId,
        string reviewerEmpId,
        CancellationToken token)
    {
        try
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}".TrimEnd('/');
            var appraisalLink = $"{baseUrl}/Performance/MyAppraisalcycleDetails?appraisalCycleId={appraisalCycleId}";

            // Get cycle details
            var cycle = await _unitOfWork.appraisalCycleRepository
                .Single(c => c.Id == appraisalCycleId && c.CompanyId == companyId);
            if (cycle == null) return;

            // Get employee details
            var employee = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(empId, token);
            if (employee == null || string.IsNullOrWhiteSpace(employee.PrimaryEmail)) return;

            // Get reviewer details (for email signature)
            var reviewer = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(reviewerEmpId, token);
            if (reviewer == null) return;

            var subject = $"Reminder: Complete Your Self-Appraisal – {cycle.CycleName} ({cycle.CycleCode})";
            var body = BuildReminderEmailBody(employee, reviewer, cycle, appraisalLink);

            await _emailComService.SendEmailFromCompanyAsync(companyId, employee.PrimaryEmail, subject, body);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Reminder Email Error] {ex.Message}");
        }
    }

    // ===================================================================
    // HTML TEMPLATE: REMINDER EMAIL
    // ===================================================================
    private string BuildReminderEmailBody(dynamic employee, dynamic reviewer, dynamic cycle, string appraisalLink)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; border: 1px solid #ddd; padding: 20px; border-radius: 8px;'>");

        // Header with attention icon
        sb.AppendLine("<div style='background: #fff3cd; padding: 15px; border-radius: 5px; margin-bottom: 20px; border-left: 4px solid #ffc107;'>");
        sb.AppendLine("<p style='margin: 0; font-size: 16px; color: #856404;'><strong>⏰ Reminder: Action Required</strong></p>");
        sb.AppendLine("</div>");

        sb.AppendLine($"<p style='font-size: 16px;'>Dear <strong>{employee.FirstName}</strong>,</p>");

        sb.AppendLine("<p>This is a friendly reminder to complete your self-appraisal for the following cycle:</p>");

        // Cycle details table
        sb.AppendLine("<table style='width:100%; border-collapse: collapse; margin: 15px 0;'>");
        sb.AppendLine($"<tr><td style='padding: 8px; background: #f8f9fa;'><strong>Cycle Name</strong></td><td style='padding: 8px;'>{cycle.CycleName ?? "N/A"}</td></tr>");
        sb.AppendLine($"<tr><td style='padding: 8px; background: #f8f9fa;'><strong>Cycle Code</strong></td><td style='padding: 8px;'>{cycle.CycleCode ?? "N/A"}</td></tr>");
        sb.AppendLine($"<tr><td style='padding: 8px; background: #f8f9fa;'><strong>Period</strong></td><td style='padding: 8px;'>{FormatDate(cycle.StartPeriod)} to {FormatDate(cycle.EndPeriod)}</td></tr>");

        // Add deadline if available
        if (cycle.EndPeriod != null)
        {
            sb.AppendLine($"<tr><td style='padding: 8px; background: #fff3cd;'><strong>Deadline</strong></td><td style='padding: 8px; color: #856404;'><strong>{FormatDate(cycle.EndPeriod)}</strong></td></tr>");
        }
        sb.AppendLine("</table>");

        sb.AppendLine("<p><strong>Your self-appraisal is pending.</strong> Please complete it at your earliest convenience to ensure timely review and feedback.</p>");

        // Call-to-action button
        sb.AppendLine("<div style='text-align: center; margin: 25px 0;'>");
        sb.AppendLine($"<a href='{appraisalLink}' style='background:#4AA147; color:white; padding:14px 28px; text-decoration:none; border-radius:5px; display:inline-block; font-size:16px; font-weight:600;'>Complete Self-Appraisal</a>");
        sb.AppendLine("</div>");

        // Additional information
        sb.AppendLine("<div style='background: #e7f3ff; padding: 12px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #2196F3;'>");
        sb.AppendLine("<p style='margin: 0; font-size: 14px; color: #0d47a1;'><strong>💡 Tip:</strong> Ensure you provide detailed and honest feedback to help facilitate a meaningful performance review.</p>");
        sb.AppendLine("</div>");

        // Footer with reviewer info
        sb.AppendLine("<p style='margin-top: 25px; font-size: 14px; color: #666;'>If you have any questions or concerns, please reach out to your reviewer.</p>");
        sb.AppendLine($"<p style='font-size: 14px; color: #666;'><strong>Your Reviewer:</strong> {reviewer.FirstName} {reviewer.LastName}</p>");

        sb.AppendLine("<hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;' />");
        sb.AppendLine("<small style='color: #777;'>This is a system-generated reminder. Please do not reply to this email.</small>");
        sb.AppendLine("</div>");

        return sb.ToString();
    }

    [HttpGet]
    public async Task<JsonResult> GetRatingConfigs(CancellationToken token = default)
    {
        var companyId = User.GetCompanyId();
        if (string.IsNullOrEmpty(companyId))
            return Json(new { success = false, message = "Company not found" });

        var configs = await _unitOfWork.ratingConfigsRepository
            .GetByConditionAsync(r => r.CompanyId == companyId, token);

        var list = configs.OrderBy(x => x.Value).ToList();

        if (!list.Any())
        {
            var defaults = new[]
            {
new RatingConfig { Value = 1, Label = "Developing",            Icon = "hgi-developer" },
new RatingConfig { Value = 2, Label = "Successful",            Icon = "hgi-tick-03" },
new RatingConfig { Value = 3, Label = "Strong",                Icon = "hgi-atomic-power" },
new RatingConfig { Value = 4, Label = "Exceptional",           Icon = "hgi-medal-star" },
new RatingConfig { Value = 5, Label = "Role Model",            Icon = "hgi-star" }
        };

            foreach (var item in defaults)
            {
                item.Id = Guid.NewGuid().ToString();
                item.CompanyId = companyId;
                item.CreatedByUserId = User.GetUserId();
                await _unitOfWork.ratingConfigsRepository.AddAsync(item);
            }
            await _unitOfWork.SaveAsync(token);
            list = defaults.ToList();
        }

        var result = list.Select(c => new
        {
            value = c.Value,
            label = c.Label,
            icon = c.Icon ?? GetDefaultIcon(c.Value)
        });

        return Json(new { success = true, data = result });
    }

    private string GetDefaultIcon(int value) => value switch
    {
        1 => "hgi-thumbs-down",
        2 => "hgi-thumbs-down",
        3 => "hgi-chart-average",
        4 => "hgi-honour-star",
        5 => "hgi-star-award-01",
        _ => "hgi-star"
    };

    //[HttpPost]
    //public async Task<IActionResult> SaveAllRatingConfigs([FromBody] List<RatingConfigSaveDto> models, CancellationToken token = default)
    //{
    //    var companyId = User.GetCompanyId();
    //    if (string.IsNullOrEmpty(companyId))
    //        return BadRequest(new { error = true, message = "Company not found" });

    //    if (models == null || models.Count != 5 ||
    //        models.Any(m => m.Value < 1 || m.Value > 5 ||
    //                       string.IsNullOrWhiteSpace(m.Label) ||
    //                       string.IsNullOrWhiteSpace(m.Icon)))
    //        return BadRequest(new { error = true, message = "Invalid data" });

    //    foreach (var model in models)
    //    {
    //        var existing = await _unitOfWork.ratingConfigsRepository
    //            .GetByConditionAsync(r => r.CompanyId == companyId && r.Value == model.Value, token)
    //            .ContinueWith(t => t.Result.FirstOrDefault());

    //        if (existing != null)
    //        {
    //            existing.Label = model.Label.Trim();
    //            existing.Icon = model.Icon.Trim();
    //            existing.UpdateByUserId = User.GetUserId();
    //            existing.DateUpdated = DateTime.UtcNow;
    //            await _unitOfWork.ratingConfigsRepository.EditAsync(existing);
    //        }
    //        else
    //        {
    //            var newConfig = new RatingConfig
    //            {
    //                Id = Guid.NewGuid().ToString(),
    //                CompanyId = companyId,
    //                Value = model.Value,
    //                Label = model.Label.Trim(),
    //                Icon = model.Icon.Trim(),
    //                CreatedByUserId = User.GetUserId()
    //            };
    //            await _unitOfWork.ratingConfigsRepository.AddAsync(newConfig);
    //        }
    //    }

    //    await _unitOfWork.SaveAsync(token);
    //    return Ok(new { error = false, message = "Saved successfully" });
    //}

    [HttpPost]
    public async Task<IActionResult> SaveAllRatingConfigs([FromBody] List<RatingConfigSaveDto> models, CancellationToken token = default)
    {
        var companyId = User.GetCompanyId();
        if (string.IsNullOrEmpty(companyId))
            return BadRequest(new { error = true, message = "Company not found" });

        if (models == null || models.Count != 5 ||
            models.Any(m => m.Value < 1 || m.Value > 5 ||
                           string.IsNullOrWhiteSpace(m.Label) ||
                           string.IsNullOrWhiteSpace(m.Icon)))
            return BadRequest(new { error = true, message = "Invalid data" });

        try
        {
            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };


            var newDetached = models.Select(m => new
            {
                Value = m.Value,
                Label = m.Label?.Trim(),
                Icon = m.Icon?.Trim()
            }).ToList();

            foreach (var model in models)
            {
                var existing = await _unitOfWork.ratingConfigsRepository
                    .GetByConditionAsync(r => r.CompanyId == companyId && r.Value == model.Value, token)
                    .ContinueWith(t => t.Result.FirstOrDefault());

                if (existing != null)
                {
                    existing.Label = model.Label.Trim();
                    existing.Icon = model.Icon.Trim();
                    existing.UpdateByUserId = User.GetUserId();
                    existing.DateUpdated = DateTime.UtcNow;
                    await _unitOfWork.ratingConfigsRepository.EditAsync(existing);
                }
                else
                {
                    var newConfig = new RatingConfig
                    {
                        Id = Guid.NewGuid().ToString(),
                        CompanyId = companyId,
                        Value = model.Value,
                        Label = model.Label.Trim(),
                        Icon = model.Icon.Trim(),
                        CreatedByUserId = User.GetUserId()
                    };
                    await _unitOfWork.ratingConfigsRepository.AddAsync(newConfig);
                }
            }

            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "RatingConfig",
                action: "Update",
                oldValues: null,
                newValues: newDetached,
                changedColumns: $"CompanyId: {companyId ?? "N/A"} | Configs Count: {models.Count}"
            );

            return Ok(new { error = false, message = "Saved successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> SearchAppraisalCycle(string searchTerm, string selectedvalue, CancellationToken token)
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

            var appraisalCycles = await _unitOfWork.appraisalCycleRepository
                .GetAllAppraisalCycle(searchTerm, companyId, selectedvalue, token);

            return Ok(appraisalCycles);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }


    [HttpGet]
    public async Task<IActionResult> SearchEmployeesByAppraisalCycle(
     string appraisalCycleId,
     string searchTerm,
     CancellationToken token)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "No Company ID found for the current user." });
            }

            // Optional: Verify cycle belongs to company
            var cycleExists = await _unitOfWork.appraisalCycleRepository
                .AnyAsync(c => c.Id == appraisalCycleId && c.CompanyId == companyId && !c.IsDelete, token);

            if (!cycleExists)
            {
                return Json(new { success = false, message = "Invalid or unauthorized appraisal cycle." });
            }

            var employees = await _unitOfWork.appraisalCycleRepository
                .GetEmployeesByAppraisalCycleAsync(appraisalCycleId, companyId, searchTerm, token);

            return Ok(employees);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }



    public async Task<IActionResult> PerformanceDashboard(CancellationToken token)
    {
        var companyId = User.GetCompanyId();

        var chartTypes = new List<DropdownModel>
            {
                new DropdownModel { Id = "bar", Text = "Bar Chart" },
                new DropdownModel { Id = "line", Text = "Line Chart" },
                new DropdownModel { Id = "pie", Text = "Pie Chart" },
                new DropdownModel { Id = "doughnut", Text = "Doughnut Chart" },
                new DropdownModel { Id = "radar", Text = "Radar Chart" }
            };

        return View(chartTypes);
    }



    [HttpGet]
    public async Task<IActionResult> GetDashboardSummary(string appraisalCycleId, CancellationToken token)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(appraisalCycleId))
            {
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required." });
            }

            var summary = await _unitOfWork.performanceDashboardRepository
                .GetDashboardSummaryCards(appraisalCycleId, companyId, token);

            return Ok(summary);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetChartData(
        string chartType,
        string appraisalCycleId,
        string employeeId,
        string employeeIds,
        CancellationToken token)
    {
        try
        {
            var companyId = User.GetCompanyId();
            ChartDataResponse data = null;

            if (string.IsNullOrEmpty(appraisalCycleId))
            {
                return BadRequest(new { error = true, message = "Appraisal Cycle ID is required." });
            }

            var empIdsList = !string.IsNullOrEmpty(employeeIds)
                ? employeeIds.Split(',').ToList()
                : new List<string>();

            switch (chartType)
            {
                case "AppraisalStatus":
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetAppraisalStatusDistribution(appraisalCycleId, companyId, token);
                    break;

                case "ModuleWiseScore":
                    if (string.IsNullOrEmpty(employeeId))
                        return BadRequest(new { error = true, message = "Employee ID is required for this chart type." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetModuleWiseScoreDistribution(appraisalCycleId, companyId, employeeId, token);
                    break;

                case "EmployeeComparison":
                    if (!empIdsList.Any())
                        return BadRequest(new { error = true, message = "At least one employee must be selected." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetEmployeePerformanceComparison(appraisalCycleId, companyId, empIdsList, token);
                    break;

                case "ReviewerScores":
                    if (string.IsNullOrEmpty(employeeId))
                        return BadRequest(new { error = true, message = "Employee ID is required for this chart type." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetReviewerWiseScores(appraisalCycleId, employeeId, companyId, token);
                    break;

                case "PerformanceBox":
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetPerformanceBoxDistribution(appraisalCycleId, companyId, token);
                    break;

                case "Attendance":
                    if (!empIdsList.Any())
                        return BadRequest(new { error = true, message = "At least one employee must be selected." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetAttendanceMetrics(appraisalCycleId, companyId, empIdsList, token);
                    break;

                case "KPIAchievement":
                    if (string.IsNullOrEmpty(employeeId))
                        return BadRequest(new { error = true, message = "Employee ID is required for this chart type." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetKPIAchievementRate(appraisalCycleId, companyId, employeeId, token);
                    break;

                case "SkillRadar":
                    if (string.IsNullOrEmpty(employeeId))
                        return BadRequest(new { error = true, message = "Employee ID is required for this chart type." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetSkillPerformanceRadar(appraisalCycleId, employeeId, companyId, token);
                    break;

                case "KRAPerformance":
                    if (string.IsNullOrEmpty(employeeId))
                        return BadRequest(new { error = true, message = "Employee ID is required for this chart type." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetKRAPerformance(appraisalCycleId, companyId, employeeId, token);
                    break;

                case "GoalsProgress":
                    if (string.IsNullOrEmpty(employeeId))
                        return BadRequest(new { error = true, message = "Employee ID is required for this chart type." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetGoalsProgress(appraisalCycleId, companyId, employeeId, token);
                    break;

                case "CompetencyAnalysis":
                    if (string.IsNullOrEmpty(employeeId))
                        return BadRequest(new { error = true, message = "Employee ID is required for this chart type." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetCompetencyAnalysis(appraisalCycleId, companyId, employeeId, token);
                    break;

                case "ProjectContributions":
                    if (string.IsNullOrEmpty(employeeId))
                        return BadRequest(new { error = true, message = "Employee ID is required for this chart type." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetProjectContributions(appraisalCycleId, companyId, employeeId, token);
                    break;

                case "ProductionMetrics":
                    if (string.IsNullOrEmpty(employeeId))
                        return BadRequest(new { error = true, message = "Employee ID is required for this chart type." });
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetProductionMetrics(appraisalCycleId, companyId, employeeId, token);
                    break;

                case "ModuleScoreComparison":
                    data = await _unitOfWork.performanceDashboardRepository
                        .GetModuleScoreComparison(appraisalCycleId, companyId, token);
                    break;

                default:
                    return BadRequest(new { error = true, message = "Invalid chart type." });
            }

            if (data == null || !data.Label.Any())
            {
                return Ok(new ChartDataResponse
                {
                    Label = new List<string>(),
                    Sets = new List<DataSet>()
                });
            }

            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveDashboardLayout([FromBody] List<PerformanceDashboardConfig> configs)
    {
        try
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (configs == null || !configs.Any())
            {
                return BadRequest(new { error = true, message = "No configuration data provided." });
            }

            foreach (var config in configs)
            {
                config.CompanyId = companyId;
                config.CreatedBy = userId;
                config.CreatedAt = DateTime.UtcNow;
            }

            // TODO: Implement save logic to database
            // await _unitOfWork.performanceDashboardConfigRepository.AddRangeAsync(configs);
            // await _unitOfWork.SaveAsync();

            return Ok(new { success = true, message = "Dashboard layout saved successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<JsonResult> GetPMSCommonData(
        CancellationToken token,
        string searchquery = "",
        int page = 1,
        int size = 10,
        string type = "")
    {
        try
        {
            var companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new
                {
                    success = false,
                    message = "No Company ID found."
                });
            }

            var data = await _unitOfWork.variableRepository.GetCommonDataListAsync(
                searchquery, companyId, token, page, size, type);

            if (data == null || !data.Any())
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

            var pageCount = size <= 0 ? 1 :
                (int)Math.Ceiling((decimal)totalRecordCount / size);

            return Json(new
            {
                success = true,
                data = data,
                totalRecordCount = totalRecordCount,
                pageCount = pageCount
            });
        }
        catch (Exception ex)
        {
            return Json(new
            {
                success = false,
                message = "Error occurred fetching PMS common data."
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAppraisalCycleDocuments(
        string appraisalCycleId,
        string type,
        CancellationToken token)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Unauthorized(new { success = false, message = "User is not associated with a company." });
            }

            if (string.IsNullOrEmpty(appraisalCycleId) || string.IsNullOrEmpty(type))
            {
                return BadRequest(new { success = false, message = "Appraisal cycle ID and type are required." });
            }

            var lowerCaseType = type.ToLowerInvariant();

            // Use Where() to get IQueryable instead of GetAll() which returns IList
            var baseQuery = await _unitOfWork.appraisalCycleDocumentRepository.Where(
                d => d.CompanyId == companyId
                     && d.AppraisalCycleId == appraisalCycleId
                     && !d.IsDelete);

            // Apply visibility filter based on type
            switch (lowerCaseType)
            {
                case "admin":
                    baseQuery = baseQuery.Where(d => d.IsVisibleToAdmin);
                    break;
                case "employee":
                    baseQuery = baseQuery.Where(d => d.IsVisibleToEmployee);
                    break;
                case "reviewer":
                    baseQuery = baseQuery.Where(d => d.IsVisibleToReviewer);
                    break;
                default:
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid type parameter. Allowed values are: admin, employee, reviewer."
                    });
            }

            // Now ToListAsync works because baseQuery is IQueryable
            var documents = await baseQuery
                .Select(d => new AppraisalCycleDocumentDto
                {
                    Id = d.Id,
                    DocumentName = d.DocumentName,
                    DocumentPath = d.DocumentPath,
                    IsVisibleToAdmin = d.IsVisibleToAdmin,
                    IsVisibleToEmployee = d.IsVisibleToEmployee,
                    IsVisibleToReviewer = d.IsVisibleToReviewer
                })
                .ToListAsync(token);

            return Ok(new { success = true, data = documents });
        }
        catch (Exception ex)
        {
            // TODO: Log the exception (e.g., using ILogger)
            return StatusCode(500, new { success = false, message = "An error occurred while fetching documents." });
        }
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<JsonResult> GetAllTemplates(
           string searchquery = "",
           int page = 1,
           int size = 10,
           CancellationToken token = default)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return new JsonResult(new { success = false, message = "Company ID not found." });
            var templates = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .GetAllTemplatesAsync(searchquery, companyId, page, size, token);
            var totalCount = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .GetTotalTemplateCountAsync(searchquery, companyId, token);
            var pageCount = (int)Math.Ceiling((double)totalCount / size);
            return new JsonResult(new
            {
                success = true,
                data = templates,
                totalRecordCount = totalCount,
                pageCount = pageCount
            });
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = ex.Message });
        }
    }
    [AllowAnonymous]
    [HttpGet]
    public async Task<JsonResult> GetTemplateById(string templateId, CancellationToken token = default)
    {
        try
        {
            if (string.IsNullOrEmpty(templateId))
                return new JsonResult(new { success = false, message = "Template ID is required." });
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return new JsonResult(new { success = false, message = "Company ID not found." });
            var template = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .GetTemplateByIdAsync(templateId, companyId, token);
            if (template == null)
                return new JsonResult(new { success = false, message = "Template not found." });
            return new JsonResult(new { success = true, data = template });
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = ex.Message });
        }
    }
    //[HttpPost]
    //public async Task<IActionResult> SaveTemplate([FromBody] SavePmsQuestionnaireTemplateDto dto,CancellationToken token = default)
    //{
    //    try
    //    {
    //        if (dto == null)
    //            return BadRequest(new { error = true, message = "Invalid data received." });
    //        if (string.IsNullOrWhiteSpace(dto.Name))
    //            ModelState.AddModelError("Name", "Template Name is required.");
    //        if (dto.Questions == null || !dto.Questions.Any())
    //            ModelState.AddModelError("Questions", "At least one question is required.");
    //        var companyId = User.GetCompanyId();
    //        var userId = User.GetUserId();
    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //            return BadRequest(new { error = true, message = "User/Company information missing." });
    //        var isCreate = string.IsNullOrEmpty(dto.Id);
    //        // === Auto-generate Code if not provided (only on Create) ===
    //        if (isCreate && (string.IsNullOrWhiteSpace(dto.Code) || dto.Code.Trim() == "N/A"))
    //        {
    //            var doctypeId = _unitOfWork.docTypeRepository.GetAll()
    //                .Where(x => x.DocType == "PMS Questionnaire Template")
    //                .Select(x => x.Id)
    //                .FirstOrDefault();
    //            if (doctypeId == null)
    //                return Ok(new { error = true, message = "Document type for PMS Questionnaire Template not configured. Code is required." });
    //            var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
    //                .Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
    //                .FirstOrDefault();
    //            if (docPrefix == null)
    //                return Ok(new { error = true, message = "Document prefix not configured for PMS Questionnaire Template. Code is required." });
    //            // Assuming you have a method to generate next code using prefix
    //            dto.Code = GetDocprefixCode(doctypeId);
    //        }
    //        else
    //        {
    //            // On edit or manual code: validate uniqueness
    //            var codeExists = await _unitOfWork.pmsQuestionnaireTemplateRepository
    //                .IsTemplateCodeExistsAsync(dto.Code.Trim(), companyId, dto.Id, token);
    //            if (codeExists)
    //                return Ok(new { error = true, message = "Template Code must be unique." });
    //        }
    //        // Validate Name uniqueness
    //        var nameExists = await _unitOfWork.pmsQuestionnaireTemplateRepository
    //            .IsTemplateNameExistsAsync(dto.Name.Trim(), companyId, dto.Id, token);
    //        if (nameExists)
    //            return Ok(new { error = true, message = "Template Name must be unique." });
    //        // Validate only one default template per company
    //        if (dto.IsDefault)
    //        {
    //            var hasDefault = await _unitOfWork.pmsQuestionnaireTemplateRepository
    //                .HasDefaultTemplateAsync(companyId, dto.Id, token);
    //            if (hasDefault)
    //                return Ok(new { error = true, message = "A default template already exists. Please unset the current default first." });
    //        }
    //        // === Save Template (Create or Update) ===
    //        var templateId = await _unitOfWork.pmsQuestionnaireTemplateRepository
    //            .SaveTemplateAsync(dto, companyId, userId, token);
    //        await _unitOfWork.SaveAsync(token);
    //        return Ok(new
    //        {
    //            error = false,
    //            templateId = templateId,
    //            message = isCreate ? "Template created successfully." : "Template updated successfully."
    //        });
    //    }
    //    catch (Exception ex)
    //    {
    //        // Optional: log exception here
    //        return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> SaveTemplate([FromBody] SavePmsQuestionnaireTemplateDto dto, CancellationToken token = default)
    {
        try
        {
            if (dto == null)
                return BadRequest(new { error = true, message = "Invalid data received." });

            if (string.IsNullOrWhiteSpace(dto.Name))
                ModelState.AddModelError("Name", "Template Name is required.");

            if (dto.Questions == null || !dto.Questions.Any())
                ModelState.AddModelError("Questions", "At least one question is required.");

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                return BadRequest(new { error = true, message = "User/Company information missing." });

            var isCreate = string.IsNullOrEmpty(dto.Id);

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;

            if (!isCreate)
            {
                // Update case — existing template 
                var existingTemplate = await _unitOfWork.pmsQuestionnaireTemplateRepository.GetByIdAsync(dto.Id, token);
                if (existingTemplate != null)
                {
                    oldDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                        System.Text.Json.JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
                    );
                }
            }

            // === Auto-generate Code if not provided (only on Create) ===
            if (isCreate && (string.IsNullOrWhiteSpace(dto.Code) || dto.Code.Trim() == "N/A"))
            {
                var doctypeId = _unitOfWork.docTypeRepository.GetAll()
                    .Where(x => x.DocType == "PMS Questionnaire Template")
                    .Select(x => x.Id)
                    .FirstOrDefault();

                if (doctypeId == null)
                    return Ok(new { error = true, message = "Document type for PMS Questionnaire Template not configured. Code is required." });

                var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
                    .Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
                    .FirstOrDefault();

                if (docPrefix == null)
                    return Ok(new { error = true, message = "Document prefix not configured for PMS Questionnaire Template. Code is required." });

                dto.Code = GetDocprefixCode(doctypeId);
            }
            else
            {
                // On edit or manual code: validate uniqueness
                var codeExists = await _unitOfWork.pmsQuestionnaireTemplateRepository
                    .IsTemplateCodeExistsAsync(dto.Code.Trim(), companyId, dto.Id, token);

                if (codeExists)
                    return Ok(new { error = true, message = "Template Code must be unique." });
            }

            // Validate Name uniqueness
            var nameExists = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .IsTemplateNameExistsAsync(dto.Name.Trim(), companyId, dto.Id, token);

            if (nameExists)
                return Ok(new { error = true, message = "Template Name must be unique." });

            // Validate only one default template per company
            if (dto.IsDefault)
            {
                var hasDefault = await _unitOfWork.pmsQuestionnaireTemplateRepository
                    .HasDefaultTemplateAsync(companyId, dto.Id, token);

                if (hasDefault)
                    return Ok(new { error = true, message = "A default template already exists. Please unset the current default first." });
            }


            var templateId = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .SaveTemplateAsync(dto, companyId, userId, token);

            await _unitOfWork.SaveAsync(token);


            var newDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(dto, jsonOptions), jsonOptions
            );

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "PmsQuestionnaireTemplate",
                action: isCreate ? "Create" : "Update",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"CycleName: {dto.Name ?? "N/A"} | CycleCode: {dto.Code ?? "N/A"}"
            );

            return Ok(new
            {
                error = false,
                templateId = templateId,
                message = isCreate ? "Template created successfully." : "Template updated successfully."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }

    //[HttpPost]
    //public async Task<IActionResult> DeleteTemplate(string templateId, CancellationToken token = default)
    //{
    //    if (string.IsNullOrEmpty(templateId))
    //        return BadRequest(new { success = false, message = "Template ID is required." });
    //    var companyId = User.GetCompanyId();
    //    if (string.IsNullOrEmpty(companyId))
    //        return BadRequest(new { success = false, message = "Company ID not found." });
    //    try
    //    {
    //        var hasAssignments = await _unitOfWork.pmsQuestionnaireTemplateRepository
    //            .HasActiveAssignmentsAsync(templateId, token);
    //        if (hasAssignments)
    //            return Ok(new { success = false, message = "Cannot delete template. It has active assignments. Please remove assignments first." });
    //        await _unitOfWork.pmsQuestionnaireTemplateRepository
    //            .DeleteTemplateAsync(templateId, companyId, token);
    //        await _unitOfWork.SaveAsync(token);
    //        return Ok(new { success = true, message = "Template deleted successfully." });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> DeleteTemplate(string templateId, CancellationToken token = default)
    {
        if (string.IsNullOrEmpty(templateId))
            return BadRequest(new { success = false, message = "Template ID is required." });

        var companyId = User.GetCompanyId();
        if (string.IsNullOrEmpty(companyId))
            return BadRequest(new { success = false, message = "Company ID not found." });

        try
        {
            // Fetch the existing template for audit
            var existingTemplate = await _unitOfWork.pmsQuestionnaireTemplateRepository.GetByIdAsync(templateId, token);
            if (existingTemplate == null)
            {
                return NotFound(new { success = false, message = "Template not found" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
            );


            var hasAssignments = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .HasActiveAssignmentsAsync(templateId, token);

            if (hasAssignments)
                return Ok(new { success = false, message = "Cannot delete template. It has active assignments. Please remove assignments first." });

            await _unitOfWork.pmsQuestionnaireTemplateRepository
                .DeleteTemplateAsync(templateId, companyId, token);

            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "PmsQuestionnaireTemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"TemplateId: {templateId} | TemplateName: {existingTemplate.Name ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
            );

            return Ok(new { success = true, message = "Template deleted successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
        }
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<JsonResult> GetAllAssignments(
        string templateId = "",
        string searchquery = "",
        int page = 1,
        int size = 10,
        CancellationToken token = default)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return new JsonResult(new { success = false, message = "Company ID not found." });
            var assignments = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .GetAllAssignmentsAsync(companyId, templateId, searchquery, page, size, token);
            var totalCount = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .GetTotalAssignmentCountAsync(companyId, templateId, searchquery, token);
            var pageCount = (int)Math.Ceiling((double)totalCount / size);
            return new JsonResult(new
            {
                success = true,
                data = assignments,
                totalRecordCount = totalCount,
                pageCount = pageCount
            });
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = ex.Message });
        }
    }
    [HttpPost]
    public async Task<IActionResult> AssignTemplate(
        [FromForm] SavePmsQuestionnaireTemplateAssignmentDto dto,
        CancellationToken token = default)
    {
        if (!ModelState.IsValid || dto == null)
            return BadRequest(new { error = true, message = "Invalid data." });

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();
        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            return BadRequest(new { error = true, message = "User/Company info missing." });

        try
        {
            if (string.IsNullOrEmpty(dto.TemplateId))
                return Ok(new { error = true, message = "Template ID is required." });

            if (string.IsNullOrEmpty(dto.AppraisalCycleId))
                return Ok(new { error = true, message = "Appraisal Cycle is required." });

            // Verify template exists
            var templateExists = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .AnyAsync(t => t.Id == dto.TemplateId && t.CompanyId == companyId && !t.IsDelete, token);
            if (!templateExists)
                return NotFound(new { error = true, message = "Template not found or access denied." });

            // Validate appraisal cycle exists
            var cycleExists = await _unitOfWork.appraisalCycleRepository
                .AnyAsync(c => c.Id == dto.AppraisalCycleId && c.CompanyId == companyId && !c.IsDelete, token);
            if (!cycleExists)
                return Ok(new { error = true, message = "Selected Appraisal Cycle not found." });

            // NEW VALIDATION: Check if this cycle is already assigned to another template
            var cycleAlreadyAssigned = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .IsCycleAssignedToAnotherTemplateAsync(dto.AppraisalCycleId, dto.TemplateId, companyId, token);

            if (cycleAlreadyAssigned)
                return Ok(new { error = true, message = "This appraisal cycle is already assigned to another template." });

            // Check for duplicate on same template (optional, but safe)
            var isDuplicate = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .IsDuplicateAssignmentAsync(dto.TemplateId, dto.AppraisalCycleId, companyId, token);
            if (isDuplicate)
                return Ok(new { error = true, message = "This assignment already exists." });

            var assignmentId = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .AssignTemplateAsync(dto, companyId, userId, token);

            await _unitOfWork.SaveAsync(token);

            return Ok(new
            {
                error = false,
                message = "Template assigned successfully.",
                assignmentId = assignmentId
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }
    [HttpPost]
    public async Task<IActionResult> DeleteAssignment(string assignmentId, CancellationToken token = default)
    {
        if (string.IsNullOrEmpty(assignmentId))
            return BadRequest(new { success = false, message = "Assignment ID is required." });

        var companyId = User.GetCompanyId();
        if (string.IsNullOrEmpty(companyId))
            return BadRequest(new { success = false, message = "Company ID not found." });

        try
        {
            // Use IBaseRepository.AnyAsync to check if assignment exists for this company and is not deleted
            var assignmentExists = await _unitOfWork.pmsQuestionnaireTemplateAssignmentRepository.AnyAsync(a => a.Id == assignmentId &&
                              a.CompanyId == companyId &&
                              !a.IsDelete, token);

            if (!assignmentExists)
                return NotFound(new { success = false, message = "Assignment not found or already deleted." });

            // Perform soft delete
            await _unitOfWork.pmsQuestionnaireTemplateRepository
                .DeleteAssignmentAsync(assignmentId, companyId, token);

            await _unitOfWork.SaveAsync(token);

            return Ok(new { success = true, message = "Assignment deleted successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
        }
    }
    [HttpGet]
    public async Task<IActionResult> SearchQuestionnaireTemplates(
    string searchTerm,
    string selectedValue,
    CancellationToken token = default)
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
            var templateList = await _unitOfWork.pmsQuestionnaireTemplateRepository
                .GetAllQuestionnaireTemplatesAsync(searchTerm, companyId, selectedValue, token);
            return Ok(templateList);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = ex.Message });
        }
    }


    // ========================================
    // CONTROLLER: SalaryIncrementTemplateController
    // ========================================

    [AllowAnonymous]
    [HttpGet]
    public async Task<JsonResult> GetAllIncrementTemplates(
        string searchquery = "",
        int page = 1,
        int size = 10,
        CancellationToken token = default)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return new JsonResult(new { success = false, message = "Company ID not found." });

            var templates = await _unitOfWork.SalaryIncrementTemplateRepository
                .GetAllIncrementTemplatesAsync(searchquery, companyId, page, size, token);

            var totalCount = await _unitOfWork.SalaryIncrementTemplateRepository
                .GetTotalIncrementTemplateCountAsync(searchquery, companyId, token);

            var pageCount = (int)Math.Ceiling((double)totalCount / size);

            return new JsonResult(new
            {
                success = true,
                data = templates,
                totalRecordCount = totalCount,
                pageCount = pageCount
            });
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<JsonResult> GetIncrementTemplateById(string templateId, CancellationToken token = default)
    {
        try
        {
            if (string.IsNullOrEmpty(templateId))
                return new JsonResult(new { success = false, message = "Template ID is required." });

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return new JsonResult(new { success = false, message = "Company ID not found." });

            var template = await _unitOfWork.SalaryIncrementTemplateRepository
                .GetIncrementTemplateByIdAsync(templateId, companyId, token);

            if (template == null)
                return new JsonResult(new { success = false, message = "Template not found." });

            return new JsonResult(new { success = true, data = template });
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = ex.Message });
        }
    }

    //[HttpPost]
    //public async Task<IActionResult> SaveIncrementTemplate([FromBody] SaveSalaryIncrementTemplateDto dto, CancellationToken token = default)
    //{
    //    try
    //    {
    //        if (dto == null)
    //            return BadRequest(new { error = true, message = "Invalid data received." });

    //        if (string.IsNullOrWhiteSpace(dto.Name))
    //            ModelState.AddModelError("Name", "Template Name is required.");

    //        if (dto.Rules == null || !dto.Rules.Any())
    //            ModelState.AddModelError("Rules", "At least one increment rule is required.");

    //        var companyId = User.GetCompanyId();
    //        var userId = User.GetUserId();

    //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
    //            return BadRequest(new { error = true, message = "User/Company information missing." });

    //        var isCreate = string.IsNullOrEmpty(dto.Id);

    //        // === Auto-generate Code if not provided (only on Create) ===
    //        if (isCreate && (string.IsNullOrWhiteSpace(dto.Code) || dto.Code.Trim() == "N/A"))
    //        {
    //            var doctypeId = _unitOfWork.docTypeRepository.GetAll()
    //                .Where(x => x.DocType == "Salary Increment Template")
    //                .Select(x => x.Id)
    //                .FirstOrDefault();

    //            if (doctypeId == null)
    //                return Ok(new { error = true, message = "Document type for Salary Increment Template not configured. Code is required." });

    //            var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
    //                .Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
    //                .FirstOrDefault();

    //            if (docPrefix == null)
    //                return Ok(new { error = true, message = "Document prefix not configured for Salary Increment Template. Code is required." });

    //            dto.Code = GetDocprefixCode(doctypeId);
    //        }
    //        else
    //        {
    //            // On edit or manual code: validate uniqueness
    //            var codeExists = await _unitOfWork.SalaryIncrementTemplateRepository
    //                .IsIncrementTemplateCodeExistsAsync(dto.Code.Trim(), companyId, dto.Id, token);

    //            if (codeExists)
    //                return Ok(new { error = true, message = "Template Code must be unique." });
    //        }

    //        // Validate Name uniqueness
    //        var nameExists = await _unitOfWork.SalaryIncrementTemplateRepository
    //            .IsIncrementTemplateNameExistsAsync(dto.Name.Trim(), companyId, dto.Id, token);

    //        if (nameExists)
    //            return Ok(new { error = true, message = "Template Name must be unique." });

    //        // Validate only one default template per company
    //        if (dto.IsDefault)
    //        {
    //            var hasDefault = await _unitOfWork.SalaryIncrementTemplateRepository
    //                .HasDefaultIncrementTemplateAsync(companyId, dto.Id, token);

    //            if (hasDefault)
    //                return Ok(new { error = true, message = "A default template already exists. Please unset the current default first." });
    //        }

    //        // Validate score ranges don't overlap
    //        var hasOverlap = ValidateScoreRangeOverlap(dto.Rules);
    //        if (hasOverlap)
    //            return Ok(new { error = true, message = "Score ranges cannot overlap. Please check your rules." });

    //        // === Save Template (Create or Update) ===
    //        var templateId = await _unitOfWork.SalaryIncrementTemplateRepository
    //            .SaveIncrementTemplateAsync(dto, companyId, userId, token);

    //        await _unitOfWork.SaveAsync(token);

    //        return Ok(new
    //        {
    //            error = false,
    //            templateId = templateId,
    //            message = isCreate ? "Increment template created successfully." : "Increment template updated successfully."
    //        });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> SaveIncrementTemplate([FromBody] SaveSalaryIncrementTemplateDto dto, CancellationToken token = default)
    {
        try
        {
            if (dto == null)
                return BadRequest(new { error = true, message = "Invalid data received." });

            if (string.IsNullOrWhiteSpace(dto.Name))
                ModelState.AddModelError("Name", "Template Name is required.");

            if (dto.Rules == null || !dto.Rules.Any())
                ModelState.AddModelError("Rules", "At least one increment rule is required.");

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                return BadRequest(new { error = true, message = "User/Company information missing." });

            var isCreate = string.IsNullOrEmpty(dto.Id);

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;

            if (!isCreate)
            {
                // Update case — existing template 
                var existingTemplate = await _unitOfWork.SalaryIncrementTemplateRepository.GetByIdAsync(dto.Id, token);
                if (existingTemplate != null)
                {
                    oldDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                        System.Text.Json.JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
                    );
                }
            }

            // === Auto-generate Code if not provided (only on Create) ===
            if (isCreate && (string.IsNullOrWhiteSpace(dto.Code) || dto.Code.Trim() == "N/A"))
            {
                var doctypeId = _unitOfWork.docTypeRepository.GetAll()
                    .Where(x => x.DocType == "Salary Increment Template")
                    .Select(x => x.Id)
                    .FirstOrDefault();

                if (doctypeId == null)
                    return Ok(new { error = true, message = "Document type for Salary Increment Template not configured. Code is required." });

                var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
                    .Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
                    .FirstOrDefault();

                if (docPrefix == null)
                    return Ok(new { error = true, message = "Document prefix not configured for Salary Increment Template. Code is required." });

                dto.Code = GetDocprefixCode(doctypeId);
            }
            else
            {
                // On edit or manual code: validate uniqueness
                var codeExists = await _unitOfWork.SalaryIncrementTemplateRepository
                    .IsIncrementTemplateCodeExistsAsync(dto.Code.Trim(), companyId, dto.Id, token);

                if (codeExists)
                    return Ok(new { error = true, message = "Template Code must be unique." });
            }

            // Validate Name uniqueness
            var nameExists = await _unitOfWork.SalaryIncrementTemplateRepository
                .IsIncrementTemplateNameExistsAsync(dto.Name.Trim(), companyId, dto.Id, token);

            if (nameExists)
                return Ok(new { error = true, message = "Template Name must be unique." });

            // Validate only one default template per company
            if (dto.IsDefault)
            {
                var hasDefault = await _unitOfWork.SalaryIncrementTemplateRepository
                    .HasDefaultIncrementTemplateAsync(companyId, dto.Id, token);

                if (hasDefault)
                    return Ok(new { error = true, message = "A default template already exists. Please unset the current default first." });
            }

            // Validate score ranges don't overlap
            var hasOverlap = ValidateScoreRangeOverlap(dto.Rules);
            if (hasOverlap)
                return Ok(new { error = true, message = "Score ranges cannot overlap. Please check your rules." });

            // === Save Template (Create or Update) ===
            var templateId = await _unitOfWork.SalaryIncrementTemplateRepository
                .SaveIncrementTemplateAsync(dto, companyId, userId, token);

            await _unitOfWork.SaveAsync(token);


            var newDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(dto, jsonOptions), jsonOptions
            );

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "SalaryIncrementTemplate",
                action: isCreate ? "Create" : "Update",
                oldValues: oldDetached,
                newValues: newDetached,
                changedColumns: $"TemplateName: {dto.Name ?? "N/A"} | TemplateCode: {dto.Code ?? "N/A"}"
            );

            return Ok(new
            {
                error = false,
                templateId = templateId,
                message = isCreate ? "Increment template created successfully." : "Increment template updated successfully."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }

    //[HttpPost]
    //public async Task<IActionResult> DeleteIncrementTemplate(string templateId, CancellationToken token = default)
    //{
    //    if (string.IsNullOrEmpty(templateId))
    //        return BadRequest(new { success = false, message = "Template ID is required." });

    //    var companyId = User.GetCompanyId();
    //    if (string.IsNullOrEmpty(companyId))
    //        return BadRequest(new { success = false, message = "Company ID not found." });

    //    try
    //    {
    //        var hasAssignments = await _unitOfWork.SalaryIncrementTemplateRepository
    //            .HasActiveIncrementAssignmentsAsync(templateId, token);

    //        if (hasAssignments)
    //            return Ok(new { success = false, message = "Cannot delete template. It has active assignments. Please remove assignments first." });

    //        await _unitOfWork.SalaryIncrementTemplateRepository
    //            .DeleteIncrementTemplateAsync(templateId, companyId, token);

    //        await _unitOfWork.SaveAsync(token);

    //        return Ok(new { success = true, message = "Increment template deleted successfully." });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
    //    }
    //}

    [HttpPost]
    public async Task<IActionResult> DeleteIncrementTemplate(string templateId, CancellationToken token = default)
    {
        if (string.IsNullOrEmpty(templateId))
            return BadRequest(new { success = false, message = "Template ID is required." });

        var companyId = User.GetCompanyId();
        if (string.IsNullOrEmpty(companyId))
            return BadRequest(new { success = false, message = "Company ID not found." });

        try
        {
            // Fetch the existing template for audit
            var existingTemplate = await _unitOfWork.SalaryIncrementTemplateRepository.GetByIdAsync(templateId, token);
            if (existingTemplate == null)
            {
                return NotFound(new { success = false, message = "Increment template not found" });
            }

            // Audit logging setup 
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // old values capture (deep copy)
            var oldDetached = System.Text.Json.JsonSerializer.Deserialize<object>(
                System.Text.Json.JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
            );


            var hasAssignments = await _unitOfWork.SalaryIncrementTemplateRepository
                .HasActiveIncrementAssignmentsAsync(templateId, token);

            if (hasAssignments)
                return Ok(new { success = false, message = "Cannot delete template. It has active assignments. Please remove assignments first." });

            await _unitOfWork.SalaryIncrementTemplateRepository
                .DeleteIncrementTemplateAsync(templateId, companyId, token);

            await _unitOfWork.SaveAsync(token);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "SalaryIncrementTemplate",
                action: "Delete",
                oldValues: oldDetached,
                newValues: null,
                changedColumns: $"TemplateId: {templateId} | TemplateName: {existingTemplate.Name ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
            );

            return Ok(new { success = true, message = "Increment template deleted successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
        }
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<JsonResult> GetAllIncrementAssignments(
        string templateId = "",
        string searchquery = "",
        int page = 1,
        int size = 10,
        CancellationToken token = default)
    {
        try
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return new JsonResult(new { success = false, message = "Company ID not found." });

            var assignments = await _unitOfWork.SalaryIncrementTemplateRepository
                .GetAllIncrementAssignmentsAsync(companyId, templateId, searchquery, page, size, token);

            var totalCount = await _unitOfWork.SalaryIncrementTemplateRepository
                .GetTotalIncrementAssignmentCountAsync(companyId, templateId, searchquery, token);

            var pageCount = (int)Math.Ceiling((double)totalCount / size);

            return new JsonResult(new
            {
                success = true,
                data = assignments,
                totalRecordCount = totalCount,
                pageCount = pageCount
            });
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AssignIncrementTemplate(
        [FromForm] SaveSalaryIncrementTemplateAssignmentDto dto,
        CancellationToken token = default)
    {
        if (!ModelState.IsValid || dto == null)
            return BadRequest(new { error = true, message = "Invalid data." });

        var companyId = User.GetCompanyId();
        var userId = User.GetUserId();

        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            return BadRequest(new { error = true, message = "User/Company info missing." });

        try
        {
            if (string.IsNullOrEmpty(dto.TemplateId))
                return Ok(new { error = true, message = "Template ID is required." });

            if (string.IsNullOrEmpty(dto.AppraisalCycleId))
                return Ok(new { error = true, message = "Appraisal Cycle is required." });

            // Verify template exists
            var templateExists = await _unitOfWork.SalaryIncrementTemplateRepository
                .AnyAsync(t => t.Id == dto.TemplateId && t.CompanyId == companyId && !t.IsDelete, token);

            if (!templateExists)
                return NotFound(new { error = true, message = "Template not found or access denied." });

            // Validate appraisal cycle exists
            var cycleExists = await _unitOfWork.appraisalCycleRepository
                .AnyAsync(c => c.Id == dto.AppraisalCycleId && c.CompanyId == companyId && !c.IsDelete, token);

            if (!cycleExists)
                return Ok(new { error = true, message = "Selected Appraisal Cycle not found." });

            // Check if this cycle is already assigned to another template
            var cycleAlreadyAssigned = await _unitOfWork.SalaryIncrementTemplateRepository
                .IsCycleAssignedToAnotherIncrementTemplateAsync(dto.AppraisalCycleId, dto.TemplateId, companyId, token);

            if (cycleAlreadyAssigned)
                return Ok(new { error = true, message = "This appraisal cycle is already assigned to another increment template." });

            // Check for duplicate on same template
            var isDuplicate = await _unitOfWork.SalaryIncrementTemplateRepository
                .IsDuplicateIncrementAssignmentAsync(dto.TemplateId, dto.AppraisalCycleId, companyId, token);

            if (isDuplicate)
                return Ok(new { error = true, message = "This assignment already exists." });

            var assignmentId = await _unitOfWork.SalaryIncrementTemplateRepository
                .AssignIncrementTemplateAsync(dto, companyId, userId, token);

            await _unitOfWork.SaveAsync(token);

            return Ok(new
            {
                error = false,
                message = "Increment template assigned successfully.",
                assignmentId = assignmentId
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteIncrementAssignment(string assignmentId, CancellationToken token = default)
    {
        if (string.IsNullOrEmpty(assignmentId))
            return BadRequest(new { success = false, message = "Assignment ID is required." });

        var companyId = User.GetCompanyId();
        if (string.IsNullOrEmpty(companyId))
            return BadRequest(new { success = false, message = "Company ID not found." });

        try
        {
            var assignmentExists = await _unitOfWork.SalaryIncrementTemplateAssignmentRepository
                .AnyAsync(a => a.Id == assignmentId && a.CompanyId == companyId && !a.IsDelete, token);

            if (!assignmentExists)
                return NotFound(new { success = false, message = "Assignment not found or already deleted." });

            await _unitOfWork.SalaryIncrementTemplateRepository
                .DeleteIncrementAssignmentAsync(assignmentId, companyId, token);

            await _unitOfWork.SaveAsync(token);

            return Ok(new { success = true, message = "Increment assignment deleted successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
        }
    }

    // Helper method to validate score range overlaps
    private bool ValidateScoreRangeOverlap(List<SalaryIncrementTemplateRuleDto> rules)
    {
        for (int i = 0; i < rules.Count; i++)
        {
            for (int j = i + 1; j < rules.Count; j++)
            {
                var rule1 = rules[i];
                var rule2 = rules[j];

                // Check if ranges overlap
                if (rule1.MinScore <= rule2.MaxScore && rule2.MinScore <= rule1.MaxScore)
                    return true;
            }
        }
        return false;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployeeGeneralInfoReport(string appraisalCycleId,
        string reportType,
        CancellationToken cancellationToken)
    {
        // Input validation - appraisalCycleId
        if (string.IsNullOrWhiteSpace(appraisalCycleId))
            return BadRequest(new { success = false, message = "Appraisal Cycle ID is required." });

        // Input validation - reportType
        if (string.IsNullOrWhiteSpace(reportType))
            return BadRequest(new { success = false, message = "ReportType is required." });

        var normalizedReportType = reportType.Trim().ToLower();

        var validReportTypes = new HashSet<string> { "department", "designation", "section", "floor", "line" };
        if (!validReportTypes.Contains(normalizedReportType))
            return BadRequest(new
            {
                success = false,
                message = "Invalid reportType. Allowed values: department, designation, section, floor, line."
            });
        var companyId = User.GetCompanyId();
        //var companyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";
        if (string.IsNullOrWhiteSpace(companyId))
            return Unauthorized(new { success = false, message = "Company information not found." });

        try
        {
            // Cycle validate
            var cycle = await _unitOfWork.appraisalCycleRepository.GetByConditionAsync(
                ac => ac.Id == appraisalCycleId && ac.CompanyId == companyId && !ac.IsDelete,
                cancellationToken);

            var appraisalCycle = cycle.FirstOrDefault();
            if (appraisalCycle == null)
                return NotFound(new { success = false, message = "Appraisal cycle not found or access denied." });

            // PostgreSQL function call with both parameters
            var sql = @"SELECT * FROM public.fn_report_employee_general_info(@cycleId, @reportType);";
            var parameters = new
            {
                cycleId = appraisalCycleId,
                reportType = normalizedReportType
            };

            var reportData = await _rawQueryHelper.QueryAsync<dynamic>(
                sql, parameters, cancellationToken);

            var resultList = reportData.ToList();

            return Ok(new
            {
                success = true,
                message = "Employee general info report fetched successfully.",
                appraisalCycleId,
                cycleName = appraisalCycle.CycleName,
                reportType = normalizedReportType,
                data = resultList,
                totalGroups = resultList.Count,
                totalEmployeesInCycle = resultList.FirstOrDefault()?.total_employees_in_cycle ?? 0
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while fetching the report."
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployeeModuleScoresReport(
    string appraisalCycleId,
    int? module = null,
    CancellationToken cancellationToken = default)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(appraisalCycleId))
            return BadRequest(new { success = false, message = "Appraisal Cycle ID is required." });

        var companyId = User.GetCompanyId();
        if (string.IsNullOrWhiteSpace(companyId))
            return Unauthorized(new { success = false, message = "Company information not found." });

        try
        {
            // Security: Ensure the cycle belongs to the user's company
            var cycleExists = await _unitOfWork.appraisalCycleRepository.AnyAsync(
                ac => ac.Id == appraisalCycleId && ac.CompanyId == companyId && !ac.IsDelete,
                cancellationToken);

            if (!cycleExists)
                return NotFound(new { success = false, message = "Appraisal cycle not found or access denied." });

            // Raw SQL call to PostgreSQL function
            var sql = @"
            SELECT 
                sl_no,
                emp_id,
                employee_name,
                department,
                designation,
                date_of_joining,
                module_type,
                module_name,
                average_score,
                total_weightage,
                weighted_score
            FROM public.rpt_employee_module_scores(
                @appraisalCycleId,
                @module
            )
            ORDER BY employee_name, module_type;";

            var parameters = new
            {
                appraisalCycleId,
                module // NULL means all modules
            };

            var scores = await _rawQueryHelper.QueryAsync<EmployeeModuleScoreReportDto>(
                sql, parameters, cancellationToken);

            var scoreList = scores.ToList();

            if (!scoreList.Any())
            {
                return Ok(new
                {
                    success = true,
                    message = "No module scores found for the given criteria.",
                    appraisalCycleId,
                    module,
                    data = new List<EmployeeModuleScoreReportDto>()
                });
            }

            return Ok(new
            {
                success = true,
                message = "Employee module scores report retrieved successfully.",
                appraisalCycleId,
                module,
                totalRecords = scoreList.Count,
                data = scoreList
            });
        }
        catch (Exception ex)
        {
            // TODO: Log exception (e.g., using ILogger or Serilog)
            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while generating the module scores report.",
                error = ex.Message // Remove in production if sensitive
            });
        }
    }
}

