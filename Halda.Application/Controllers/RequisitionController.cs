using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.Requisitions;
using Halda.Core.Models.Budgeting;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence; // Added for AuditLog
using Halda.DataAccess.Repositories;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization; // Added for JsonSerializer

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class RequisitionController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuditLogDbContext _auditContext;

        public RequisitionController(IUnitOfWork unitOfWork, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) 
            : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _auditContext = auditContext;
        }
        public IActionResult Index()
        {
            return View();
        }

        // Method to fetch new requisition data
        [HttpGet]
        public async Task<IActionResult> GetNewRequisitionData()
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            var data = await _unitOfWork.requisitionRepository.GetNewRequisitionDataAsync(companyId, HttpContext.RequestAborted);
            return Json(data);
        }

        // Method to fetch requisition approval data
        [HttpGet]
        public async Task<IActionResult> GetRequisitionApprovalData()
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            var data = await _unitOfWork.requisitionRepository.GetRequisitionApprovalDataAsync(companyId, HttpContext.RequestAborted);
            return Json(data);
        }

        // Method to load Create Requisition page
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            // Get default template questions
            var defaultQuestions = await _unitOfWork.requisitionRepository
                .GetActiveQuestionsAsync(companyId);

            ViewBag.DefaultQuestions = defaultQuestions;

            var viewModel = new CreateRequisitionViewModel { };
            return View("Create", viewModel);  // Explicitly specify the view name "Create"
        }

        // Method to create requisition from forecast
        [HttpGet]
        public async Task<IActionResult> CreateFromForecast(string forecastId)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            // Get default template questions
            var defaultQuestions = await _unitOfWork.requisitionRepository
                .GetActiveQuestionsAsync(companyId);

            ViewBag.DefaultQuestions = defaultQuestions;

            var viewModel = new CreateRequisitionViewModel { ForecastId = forecastId };
            return View("Create", viewModel);  // Explicitly specify the view name "Create"
        }

        // Method to get forecast data
        [HttpGet]
        public async Task<IActionResult> GetForecastData(string forecastId)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            // Get default template questions
            var forecastData = await _unitOfWork.requisitionRepository
                .GetForecastDataAsync(companyId, forecastId);

            return Json(forecastData);
        }

        // Method to create requisition from hiring budget template
        [HttpPost]
        public async Task<IActionResult> Create(string jsonData, CancellationToken token)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            try
            {
                
                var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var rawDict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonData, jsonOptions);

                if (rawDict == null)
                {
                    return Json(new { success = false, message = "Invalid JSON format" });
                }

                
                List<string> channels = new List<string>();
                if (rawDict.TryGetValue("Channel", out var channelElement) && channelElement.ValueKind == JsonValueKind.String)
                {
                    string? channelStr = channelElement.GetString();
                    if (!string.IsNullOrWhiteSpace(channelStr))
                    {
                        channels = channelStr
                            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .ToList();
                    }
                }
               
                else if (channelElement.ValueKind == JsonValueKind.Array)
                {
                    channels = channelElement.EnumerateArray()
                        .Select(e => e.GetString())
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Select(s => s!)
                        .ToList();
                }

                
                rawDict.Remove("Channel");
                string modifiedJson = JsonSerializer.Serialize(rawDict);

                var dto = JsonSerializer.Deserialize<CreateRequisitionViewModel>(modifiedJson, jsonOptions);

                if (dto == null)
                {
                    return Json(new { success = false, message = "Failed to deserialize requisition data" });
                }

                
                dto.Channel = channels;

               

                // Check duplicate requisition code
                Requisition? existingRequisition = await _unitOfWork.requisitionRepository
                    .GetTheFirstRequisitionWithTheSameRequisitionCodeAndCompanyIdAsync(dto.RequisitionCode, companyId);

                if (existingRequisition != null)
                {
                    return Json(new { success = false, message = "A requisition with the same requisition code already exists" });
                }

                // Doc Prefix logic
                string uniqueNumber = "MnpwrReq-" + DateTime.Now.Date.ToString("ddMMMyyyy") + "-" + DateTime.Now.ToString("HHmmss");
                var doctypeId = _unitOfWork.docTypeRepository.GetAll()
                    .Where(x => x.DocType == "Requisition")
                    .Select(x => x.Id)
                    .FirstOrDefault();

                if (doctypeId != null)
                {
                    var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
                        .Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
                        .FirstOrDefault();

                    if (docPrefix != null)
                    {
                        uniqueNumber = GetSalesCode(doctypeId);
                    }
                }

                if (string.IsNullOrEmpty(dto.RequisitionCode) || dto.RequisitionCode == "N/A")
                {
                    dto.RequisitionCode = uniqueNumber;
                }

                // Create Requisition
                var requisition = new Requisition
                {
                    ForecastId = dto.ForecastId,
                    HiringBudgetTemplateId = dto.HiringBudgetTemplateId,
                    RequisitionCode = dto.RequisitionCode,
                    JobTitle = dto.JobTitle,
                    JobDescription = dto.JobDescription,
                    PositionId = dto.PositionId,
                    Position = dto.Position,
                    DepartmentId = dto.DepartmentId,
                    Department = dto.Department,
                    Vacancy = dto.Vacancy,
                    ContractType = dto.ContractType,
                    HiringProcess = dto.HiringProcess,
                    ProposedRole = dto.ProposedRole,
                    MinimumSalary = dto.MinimumSalary,
                    MaximumSalary = dto.MaximumSalary,
                    SalaryEstimate = dto.SalaryEstimate,
                    BudgetEstimate = dto.BudgetEstimate,
                    CostPerHire = dto.CostPerHire,
                    FiscalYear = dto.FiscalYear,
                    EstimatedEndDate = dto.EstimatedEndDate.HasValue
                        ? DateTime.SpecifyKind(dto.EstimatedEndDate.Value, DateTimeKind.Utc)
                        : null,
                    Duration = dto.Duration,
                    AverageTimeToHire = dto.AverageTimeToHire,
                    Channel = dto.Channel,  // এখানে আমরা manually set করেছি
                    Status = Halda.Core.Enums.Status.Pending,
                    CompanyId = companyId
                };

                await _unitOfWork.requisitionRepository.AddAsync(requisition);

                // Hiring Budget
                var hiringBudget = new HiringBudget
                {
                    RequisitionId = requisition.Id,
                    InternalBudget = dto.InternalBudget,
                    ExternalBudget = dto.ExternalBudget,
                    EventBudget = dto.EventBudget,
                    CompanyId = companyId
                };
                await _unitOfWork.requisitionRepository.SaveHiringBudgetAsync(hiringBudget);

                // Requisition Questions
                if (dto.QuestionAnswers?.Any() == true)
                {
                    var serialNo = 1;
                    foreach (var qa in dto.QuestionAnswers.Where(x => !string.IsNullOrWhiteSpace(x.Value)))
                    {
                        var question = await _unitOfWork.requisitionRepository
                            .GetAssociatedQuestionByIdAsync(qa.Key, companyId);

                        if (question != null)
                        {
                            var requisitionQuestion = new RequisitionQuestion
                            {
                                RequisitionId = requisition.Id,
                                QuestionId = qa.Key,
                                Question = question.Question,
                                DefaultType = question.DefaultType,
                                Answer = qa.Value,
                                SerialNo = serialNo++,
                                CompanyId = companyId
                            };
                            await _unitOfWork.requisitionRepository.SaveRequisitionQuestionAsync(requisitionQuestion);
                        }
                    }
                }

                // Approval logic
                var approvalLevels = await _unitOfWork.approvalLevelRepository
                    .GetApprovalLevelsByTypeAndCompanyId("Requisition", companyId, token);

                bool hasApprovalLevels = approvalLevels?.Any() == true;

                List<ApprovalData> currentRequisitionApprovals = new List<ApprovalData>();

                if (hasApprovalLevels)
                {
                    foreach (var level in approvalLevels!.Where(l => l.ApprovalType == "Requisition"))
                    {
                        bool isMatching = false;
                        var associatedType = level.AssociatedType ?? string.Empty;

                        switch (associatedType)
                        {
                            case "All":
                                isMatching = true;
                                break;
                            case "Department":
                                isMatching = level.AssociatedId == dto.DepartmentId;
                                break;
                            case "Designation":
                                isMatching = level.AssociatedId == dto.PositionId;
                                break;
                        }

                        if (isMatching)
                        {
                            var approval = new ApprovalData
                            {
                                Id = Guid.NewGuid().ToString(),
                                ApprovalType = level.ApprovalType,
                                ApprovaerID = level.ApproverId,
                                Status = Core.Enums.Status.Pending,
                                tblvalueid = requisition.Id,
                                CompanyId = requisition.CompanyId,
                                CreatedByUserId = requisition.CreatedByUserId  // assuming it's set somewhere
                            };

                            currentRequisitionApprovals.Add(approval);
                        }
                    }

                    if (currentRequisitionApprovals.Any())
                    {
                        await _unitOfWork.approvalDataReposiotry.AddRangeAsync(currentRequisitionApprovals);
                    }
                }

                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

                // Audit Log
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var detachedRequisition = JsonSerializer.Deserialize<Requisition>(
                    JsonSerializer.Serialize(requisition, options), options);

                await InsertIntoAuditLog(
                    tableName: "Requisition",
                    action: "Create",
                    oldValues: null,
                    newValues: detachedRequisition
                );

                return Json(new { success = true, message = "Requisition created successfully" });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while saving the requisition",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        // Method to update the approval status of a requisition
        [HttpPost]
        public async Task<IActionResult> UpdateApprovalStatus(string id, string status)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "Company ID not found in user claims" });
                }
                else if (string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "User ID not found in user claims" });
                }

                if (!Enum.TryParse(status, true, out Halda.Core.Enums.Status parsedStatus))
                {
                    return BadRequest(new { success = false, message = "Invalid status value" });
                }

                await _unitOfWork.requisitionRepository.UpdateApprovalStatusAsync(id, parsedStatus, companyId, userId);
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);
                return Ok(new { success = true, message = "Status updated successfully" });
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("already exists") == true)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "duplicate_key",
                        message = "A budget for this designation of similar period already exists."
                    });
                }
                return StatusCode(500, new { success = false, message = "A database error occurred while updating" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while updating the status", error = ex.Message });
            }
        }

        // View method to display the question template page
        [HttpGet]
        public IActionResult QuestionTemplate()
        {
            return View();
        }

        // Method to fetch all question templates
        [HttpGet]
        public async Task<IActionResult> GetQuestionTemplates()
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }
            var templates = await _unitOfWork.requisitionRepository.GetQuestionTemplatesAsync(companyId);
            return Json(templates);
        }

        // Method to fetch a specific question template by ID
        [HttpGet]
        public async Task<IActionResult> GetQuestionTemplateById(string id)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            try
            {
                var template = await _unitOfWork.requisitionRepository.GetQuestionTemplateByIdAsync(id, companyId);
                if (template == null)
                {
                    return NotFound($"Template with ID {id} not found.");
                }
                return Json(new
                {
                    id = template.Id,
                    templateName = template.TemplateName,
                    description = template.Description,
                    isActive = template.IsActive,
                    questions = template.Questions
                        .Select(q => new
                        {
                            id = q.Id,
                            question = q.Question,
                            answer = q.Answer,
                            serialNo = q.SerialNo,
                            defaultType = q.DefaultType
                        })
                        .OrderBy(q => q.serialNo)
                });
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving template: {ex.Message}");
            }
        }

        // Method to save or update a question template
        [HttpPost]
        public async Task<IActionResult> SaveQuestionTemplate([FromBody] QuestionTemplateDTO templateDto)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            try
            {
                // For Audit Log
                object? oldTemplate = null;
                string action = "Create";
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };

                if (!string.IsNullOrEmpty(templateDto.Id))
                {
                    // This is an update
                    action = "Update";
                    var existingTemplate = await _unitOfWork.requisitionRepository.GetQuestionTemplateByIdAsync(templateDto.Id, companyId);
                    if (existingTemplate != null)
                    {
                        oldTemplate = JsonSerializer.Deserialize<object>(JsonSerializer.Serialize(existingTemplate, options));
                    }
                    await _unitOfWork.requisitionRepository.UpdateQuestionTemplateAsync(companyId, templateDto);
                }
                else
                {
                    // This is a create
                    templateDto.Id = Guid.NewGuid().ToString(); // Ensure new DTO has an ID to fetch it later
                    await _unitOfWork.requisitionRepository.SaveQuestionTemplateAsync(companyId, templateDto);
                }

                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

                // Audit Log: Fetch the new state and log
                var newTemplate = await _unitOfWork.requisitionRepository.GetQuestionTemplateByIdAsync(templateDto.Id, companyId);
                var detachedNewTemplate = JsonSerializer.Deserialize<object>(JsonSerializer.Serialize(newTemplate, options));

                await InsertIntoAuditLog(
                    tableName: "QuestionTemplate",
                    action: action,
                    oldValues: oldTemplate,
                    newValues: detachedNewTemplate
                );

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error saving template: {ex.Message}");
            }
        }

        // Method to update the active status of a question template
        [HttpPost]
        public async Task<IActionResult> UpdateQuestionTemplateActiveStatus(string id, bool isActive)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            try
            {
                // Audit Log: Get old state
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var oldTemplate = await _unitOfWork.requisitionRepository.GetQuestionTemplateByIdAsync(id, companyId);
                var detachedOldTemplate = oldTemplate != null ? JsonSerializer.Deserialize<object>(JsonSerializer.Serialize(oldTemplate, options)) : null;

                await _unitOfWork.requisitionRepository.UpdateQuestionTemplateActiveStatusAsync(id, isActive, companyId);
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);
                
                // Audit Log: Get new state and log
                var newTemplate = await _unitOfWork.requisitionRepository.GetQuestionTemplateByIdAsync(id, companyId);
                var detachedNewTemplate = newTemplate != null ? JsonSerializer.Deserialize<object>(JsonSerializer.Serialize(newTemplate, options)) : null;
                
                if(detachedOldTemplate != null)
                {
                    await InsertIntoAuditLog(
                        tableName: "QuestionTemplate",
                        action: "Update",
                        oldValues: detachedOldTemplate,
                        newValues: detachedNewTemplate
                    );
                }

                return Ok(new { message = "Active status updated successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { message = "An error occurred while updating the active status", error = ex.Message });
            }
        }

        // Method to delete a question template
        [HttpPost]
        public async Task<IActionResult> DeleteQuestionTemplate([FromBody] DeleteTemplateDTO request)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            try
            {
                if (string.IsNullOrEmpty(request.Id))
                {
                    return BadRequest("Template ID is required");
                }

                // Audit Log: Get old state
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var oldTemplate = await _unitOfWork.requisitionRepository.GetQuestionTemplateByIdAsync(request.Id, companyId);
                var detachedOldTemplate = oldTemplate != null ? JsonSerializer.Deserialize<object>(JsonSerializer.Serialize(oldTemplate, options)) : null;

                await _unitOfWork.requisitionRepository.DeleteQuestionTemplateAsync(companyId, request.Id);
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

                // Audit Log: Log the deletion
                if(detachedOldTemplate != null)
                {
                    await InsertIntoAuditLog(
                        tableName: "QuestionTemplate",
                        action: "Delete",
                        oldValues: detachedOldTemplate,
                        newValues: null
                    );
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error deleting template: {ex.Message}");
            }
        }

        // Method to view requisition details
        [HttpGet]
        public IActionResult Details(string id)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            var viewModel = new RequisitionDetailsViewModel { Id = id };
            return View("Details", viewModel);  // Explicitly specify the view name "Details"
        }

        // Method to get requisition details by ID
        [HttpGet]
        public async Task<IActionResult> GetDetails(string id)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }
            // Get requisition details
            var requisition = await _unitOfWork.requisitionRepository
                .GetRequisitionDetailsByIdAsync(id, companyId);

            if (requisition == null)
            {
                return NotFound(new { message = "Requisition not found" });
            }


            var viewModel = requisition.Adapt<RequisitionDetailsViewModel>(TypeAdapterConfig<Requisition, RequisitionDetailsViewModel>.NewConfig()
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
                // Map the associated string value for the Enum Status
                .Map(dest => dest.Status,
                    src => src.Status.ToString())
            .Config);
            return Ok(viewModel);
        }

        // Method to get department names
        //[HttpGet]
        //public async Task<IActionResult> GetDepartmentNames()
        //{
        //    string? companyId = User.GetCompanyId();
        //    if (companyId == null)
        //    {
        //        return Json(new { success = false, message = "An error occurred while determining company" });
        //    }
        //    List<DepartmentViewModel> deptNames = await _unitOfWork.requisitionRepository.GetDepartmentNamesAsync(companyId);
        //    return Json(deptNames);
        //}
        [HttpGet]
        public async Task<IActionResult> GetDepartmentNames(string search)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            var departments = await _unitOfWork.requisitionRepository.GetDepartmentNamesAsync(companyId);

            if (!string.IsNullOrEmpty(search))
            {
                departments = departments
                    .Where(d => d.DeptName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(d => d.DeptName)
                    .Take(50)
                    .ToList();
            }
            else
            {
                departments = departments.OrderBy(d => d.DeptName).ToList();
            }

            return Json(departments.Select(d => new { id = d.Id, deptName = d.DeptName }));
        }

        // Method to get minimum and maximum salary by designation
        [HttpGet]
        public async Task<IActionResult> GetMinMaxSalaryByDesignation(string designation, CancellationToken token)
        {
            string? companyId = User.GetCompanyId();
            var salaryData = await _unitOfWork.requisitionRepository.GetMinMaxSalaryByDesignationAsync(companyId, designation, token);

            return Json(salaryData);
        }

        // Method to get designation IDs
        [HttpGet]
        public async Task<IActionResult> GetDesignationIds()
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }
            List<DesignationViewModel> deptNames = await _unitOfWork.requisitionRepository.GetDesignationIdsAsync(companyId);
            return Json(deptNames);
        }

        // Method to delete a requisition by ID
        [HttpGet]
        public async Task<IActionResult> Delete(string id, CancellationToken token)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            try
            {
                var requisition = await _unitOfWork.requisitionRepository.GetByIdAsync(id, token);
                if (requisition == null || requisition.CompanyId != companyId)
                    return NotFound();

                // Audit Log: Capture old state before deleting
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var oldRequisition = JsonSerializer.Deserialize<Requisition>(JsonSerializer.Serialize(requisition, options));

                _unitOfWork.requisitionRepository.Remove(requisition);
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

                // Audit Log: Log the deletion
                await InsertIntoAuditLog(
                    tableName: "Requisition",
                    action: "Delete",
                    oldValues: oldRequisition,
                    newValues: null
                );

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { error = "Failed to delete requisition", details = ex.Message });
            }
        }

        // Method to update requisition details
        [HttpPost]
        public async Task<IActionResult> Update(string jsonData, CancellationToken token)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid model state", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            try
            {
                RequisitionDetailsViewModel? dto = System.Text.Json.JsonSerializer.Deserialize<RequisitionDetailsViewModel>(jsonData, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (dto == null)
                {
                    return Json(new { success = false, message = "An error occurred while receiving data" });
                }

                // Audit Log: Get original state
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var existingRequisitionForLog = await _unitOfWork.requisitionRepository.GetRequisitionDetailsByIdAsync(dto.Id, companyId);
                if (existingRequisitionForLog == null)
                {
                    return NotFound(new { message = "Requisition not found for auditing." });
                }
                var oldRequisition = JsonSerializer.Deserialize<Requisition>(JsonSerializer.Serialize(existingRequisitionForLog, options));


                // Fetch existing requisition startdate
                DateTime? existingRequisitionStartDate = await _unitOfWork.requisitionRepository
                    .GetStartDateByIdAsync(dto.Id, companyId, token);
               
                if (existingRequisitionStartDate == null)
                {
                    return NotFound(new { message = "Requisition not found" });
                }

                dto.DateAdded = ConvertToUtc(existingRequisitionStartDate);
                if (dto.EstimatedEndDate.HasValue)
                {
                    dto.EstimatedEndDate = ConvertToUtc(dto.EstimatedEndDate);
                }

                // Update main requisition properties
                var updatedRequisition = dto.Adapt<Requisition>();

                // Update Hiring Budget
                if (dto.InternalBudget > 0 ||
                    dto.ExternalBudget > 0 ||
                    dto.EventBudget > 0)
                {
                    // Check if existing hiring budget exists
                    var existingHiringBudget = await _unitOfWork.requisitionRepository
                        .GetHiringBudgetByRequisitionIdAsync(dto.Id, companyId);

                    if (existingHiringBudget != null)
                    {
                        // Update existing hiring budget
                        existingHiringBudget.InternalBudget = dto.InternalBudget;
                        existingHiringBudget.ExternalBudget = dto.ExternalBudget;
                        existingHiringBudget.EventBudget = dto.EventBudget;

                        await _unitOfWork.requisitionRepository.UpdateHiringBudgetAsync(existingHiringBudget);
                    }
                    else
                    {
                        // Create new hiring budget
                        var newHiringBudget = new HiringBudget
                        {
                            RequisitionId = dto.Id,
                            InternalBudget = dto.InternalBudget,
                            ExternalBudget = dto.ExternalBudget,
                            EventBudget = dto.EventBudget,
                            CompanyId = companyId
                        };
                        await _unitOfWork.requisitionRepository.SaveHiringBudgetAsync(newHiringBudget);
                    }
                }

                // Update Requisition Questions
                if (dto.QuestionAnswers != null && dto.QuestionAnswers.Any())
                {
                    // Check if existing requisition question exists
                    var existingRequisitionQuestions = await _unitOfWork.requisitionRepository
                        .GetQuestionsByRequisitionIdAsync(dto.Id, companyId);

                    if (existingRequisitionQuestions != null)
                    {
                        foreach (RequisitionQuestion rq in existingRequisitionQuestions)
                        {
                            rq.Answer = dto.QuestionAnswers[rq.Question];
                            await _unitOfWork.requisitionRepository.UpdateRequisitionQuestionAsync(rq);
                        }
                    }
                    else
                    {
                        // Add new questions
                        int serialNo = 1;
                        foreach (var qa in dto.QuestionAnswers)
                        {
                            var newQuestion = new RequisitionQuestion
                            {
                                RequisitionId = dto.Id,
                                Question = qa.Key,
                                Answer = qa.Value,
                                SerialNo = serialNo++,
                                DefaultType = true, // You might want to adjust this based on your logic
                                CompanyId = companyId
                            };
                            await _unitOfWork.requisitionRepository.SaveRequisitionQuestionAsync(newQuestion);
                        }
                    }
                }

                // Set the Company ID
                updatedRequisition.CompanyId = companyId;

                // Update the main requisition
                _unitOfWork.requisitionRepository.Update(updatedRequisition);

                // Save all changes
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);
                
                // Audit Log: Get new state and log
                var newRequisition = JsonSerializer.Deserialize<Requisition>(JsonSerializer.Serialize(updatedRequisition, options));
                await InsertIntoAuditLog(
                    tableName: "Requisition",
                    action: "Update",
                    oldValues: oldRequisition,
                    newValues: newRequisition
                );

                return Ok(new { success = true, message = "Requisition updated successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { message = "An error occurred while updating the requisition", error = ex.Message });
            }
        }

        // Helper method to convert DateTime to UTC
        private DateTime? ConvertToUtc(DateTime? dateTime)
        {
            if (!dateTime.HasValue)
                return null;

            return dateTime.Value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc)
                : dateTime.Value.ToUniversalTime();
        }

        // Doc Prefix function //
        public string GetSalesCode(string doctypeId)
        {
            string? companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(companyId))
            {
                return "REQ-TEMP-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            }

            
            var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
                .FirstOrDefault(x => x.CompanyId == companyId && x.DocTypeId == doctypeId);

            
            if (docPrefix == null)
            {
                
                int fallbackNo = new Random().Next(1000, 9999);
                return "GTRMnpwrReq_" + fallbackNo;
            }

            DateTimeOffset currentDate = DateTimeOffset.Now;
            string code = string.Empty;

            try
            {
                // No suffix (just sequential)
                if (docPrefix.MonthSuffix == false && docPrefix.YearSuffix == false && docPrefix.DateSuffix == false)
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    code = docPrefix.DocPrefix + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                }
                // Year Suffix
                else if (docPrefix.YearSuffix == true)
                {
                    string yearFormat = docPrefix.Format.Contains("yyyy") ? "yyyy" : "yy";
                    int currentYear = int.Parse(currentDate.ToString(yearFormat));

                    if (docPrefix.LastGeneratedCode == null)
                    {
                        var docNo = docPrefix.LastDocNo + 1;
                        code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();
                        docPrefix.LastDocNo += 1;
                    }
                    else
                    {
                        
                        int firstUnderscoreIndex = docPrefix.LastGeneratedCode.IndexOf('_');
                        int secondUnderscoreIndex = docPrefix.LastGeneratedCode.IndexOf('_', firstUnderscoreIndex + 1);
                        string yearStr = docPrefix.LastGeneratedCode.Substring(firstUnderscoreIndex + 1, secondUnderscoreIndex - firstUnderscoreIndex - 1);
                        int lastYear = int.Parse(yearStr);

                        if (yearFormat == "yy" && lastYear > 100)
                        {
                            lastYear = lastYear % 100;
                        }

                        if (lastYear < currentYear)
                        {
                            var docNo = docPrefix.FirstDocNo + 1;
                            code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();
                            docPrefix.LastDocNo = docPrefix.FirstDocNo;
                            docPrefix.LastDocNo += 1;
                        }
                        else
                        {
                            var docNo = docPrefix.LastDocNo + 1;
                            code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();
                            docPrefix.LastDocNo += 1;
                        }
                    }

                    docPrefix.LastGeneratedCode = code;
                }
                // Month Suffix
                else if (docPrefix.MonthSuffix == true)
                {
                    DateTime currentDateLocal = DateTime.Now;
                    string[] formatparts = docPrefix.Format.Split('/');
                    int currentYear = int.Parse(currentDateLocal.ToString(formatparts[1]));
                    int currentMonth = int.Parse(currentDateLocal.ToString(formatparts[0]));

                    if (docPrefix.LastGeneratedCode == null)
                    {
                        var docNo = docPrefix.LastDocNo + 1;
                        code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();
                        docPrefix.LastDocNo += 1;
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
                            code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();
                            docPrefix.LastDocNo = docPrefix.FirstDocNo;
                            docPrefix.LastDocNo += 1;
                        }
                        else
                        {
                            var docNo = docPrefix.LastDocNo + 1;
                            code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();
                            docPrefix.LastDocNo += 1;
                        }
                    }

                    docPrefix.LastGeneratedCode = code;
                }
                // Date Suffix
                else if (docPrefix.DateSuffix == true)
                {
                    var dateFormat = docPrefix.Format;
                    string formattedDate = currentDate.ToString(dateFormat);

                    if (docPrefix.LastGeneratedCode == null)
                    {
                        var docNo = docPrefix.LastDocNo + 1;
                        code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();
                        docPrefix.LastDocNo += 1;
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
                            code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();
                            docPrefix.LastDocNo = docPrefix.FirstDocNo;
                            docPrefix.LastDocNo += 1;
                        }
                        else
                        {
                            var docNo = docPrefix.LastDocNo + 1;
                            code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();
                            docPrefix.LastDocNo += 1;
                        }
                    }

                    docPrefix.LastGeneratedCode = code;
                }

                
                _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);

                return code;
            }
            catch
            {
                
                return "GTRMnpwrReq_" + new Random().Next(1000, 9999);
            }
        }

        [HttpGet]
        public async Task<object?> GetDocPrefixForRequisition(CancellationToken token)
        {
            string? companyId = User.GetCompanyId();
            if (companyId == null)
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }
            
            var docPrefix = await _unitOfWork.documentPrefixRepository.GetDocPrefixForEntityAsync("Requisition", companyId, token);

            return docPrefix;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMultipleFromForecasts([FromBody] MultipleForecastRequest request, CancellationToken token)
        {
            string? companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "An error occurred while determining company" });
            }

            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "User ID not found in user claims" });
            }

            if (request?.forecastIds == null || !request.forecastIds.Any())
            {
                return Json(new { success = false, message = "No forecasts selected" });
            }

            int createdCount = 0;
            var errors = new List<string>();

            var docTypeId = _unitOfWork.docTypeRepository.GetAll()
                .FirstOrDefault(x => x.DocType == "Requisition")?.Id;

            // Fetch approval levels once outside the loop
            var approvalLevels = await _unitOfWork.approvalLevelRepository
                .GetApprovalLevelsByTypeAndCompanyId("Requisition", companyId, token);

            bool hasApprovalLevels = approvalLevels != null && approvalLevels.Any();

            // Collect all new approvals to add in batch
            var allNewApprovals = new List<ApprovalData>();

            foreach (var forecastId in request.forecastIds)
            {
                try
                {
                    var forecast = await _unitOfWork.requisitionRepository.GetForecastDataAsync(companyId, forecastId);
                    if (forecast == null)
                    {
                        errors.Add($"Forecast not found: {forecastId}");
                        continue;
                    }

                    // Hiring Budget Template lookup
                    var allTemplates = await _unitOfWork.hiringBudgetTemplateRepository.GetAllAsync(companyId);

                    var selectedTemplate = allTemplates?
                        .Where(t => t.DesignationId == forecast.DesgId  // ← change to t.DesgId if needed
                                 && !t.IsDelete)
                        .OrderByDescending(t => t.Id)  // safe ordering by Id
                        .FirstOrDefault();

                    string hiringBudgetTemplateId = selectedTemplate?.Id ?? string.Empty;

                    string requisitionCode = "N/A";
                    if (docTypeId != null)
                    {
                        requisitionCode = GetSalesCode(docTypeId);
                    }

                    var requisition = new Requisition
                    {
                        ForecastId = forecastId,
                        RequisitionCode = requisitionCode,
                        JobTitle = forecast.DesignationName,
                        HiringBudgetTemplateId = hiringBudgetTemplateId,
                        JobDescription = "",
                        PositionId = forecast.DesgId,
                        Position = forecast.DesignationName,
                        DepartmentId = forecast.DeptId,
                        Department = forecast.DepartmentName,
                        Vacancy = forecast.ForecastedManPower,
                        ContractType = "Full-time",
                        HiringProcess = "Standard",
                        ProposedRole = "",
                        MinimumSalary = 0m,
                        MaximumSalary = 0m,
                        SalaryEstimate = (decimal)forecast.ForecastedSalary,
                        BudgetEstimate = 0,
                        CostPerHire = 0,
                        FiscalYear = forecast.FiscalYear,
                        EstimatedEndDate = forecast.EndDate,
                        Duration = "",
                        AverageTimeToHire = 0,
                        Channel = new List<string>(),
                        Status = Halda.Core.Enums.Status.Pending,
                        CompanyId = companyId,
                        // Set CreatedByUserId for consistency (assuming it's needed; adjust if auto-handled)
                        CreatedByUserId = userId
                    };

                    await _unitOfWork.requisitionRepository.AddAsync(requisition);

                    var hiringBudget = new HiringBudget
                    {
                        RequisitionId = requisition.Id,
                        InternalBudget = 0,
                        ExternalBudget = 0,
                        EventBudget = 0,
                        CompanyId = companyId
                    };
                    await _unitOfWork.requisitionRepository.SaveHiringBudgetAsync(hiringBudget);

                    // Approval logic (similar to single Create)
                    List<ApprovalData> currentRequisitionApprovals = new List<ApprovalData>();

                    if (hasApprovalLevels)
                    {
                        foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Requisition"))
                        {
                            var associatedType = level.AssociatedType ?? string.Empty;
                            bool isMatching = false;

                            switch (associatedType)
                            {
                                case "All":
                                    isMatching = true;
                                    break;

                                case "Department":
                                    isMatching = level.AssociatedId == forecast.DeptId;
                                    break;

                                case "Designation":
                                    isMatching = level.AssociatedId == forecast.DesgId;
                                    break;

                                default:
                                    isMatching = false;
                                    break;
                            }

                            if (isMatching)
                            {
                                var approval = new ApprovalData
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    ApprovalType = level.ApprovalType,
                                    ApprovaerID = level.ApproverId,
                                    Status = Core.Enums.Status.Pending,
                                    tblvalueid = requisition.Id,
                                    CompanyId = requisition.CompanyId,
                                    CreatedByUserId = requisition.CreatedByUserId ?? userId  // Fallback to current userId
                                };

                                currentRequisitionApprovals.Add(approval);
                            }
                        }

                        if (currentRequisitionApprovals.Any())
                        {
                            allNewApprovals.AddRange(currentRequisitionApprovals);
                        }
                    }

                    // Note: Status remains Pending regardless of approvals

                    createdCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Forecast {forecastId}: {ex.Message}");
                }
            }

            // Add all collected approvals in batch
            if (allNewApprovals.Any())
            {
                await _unitOfWork.approvalDataReposiotry.AddRangeAsync(allNewApprovals);
            }

            await _unitOfWork.SaveAsync(token);

            if (errors.Any())
            {
                return Json(new
                {
                    success = false,
                    message = $"Created {createdCount} requisition(s) with some errors",
                    count = createdCount,
                    details = errors
                });
            }

            return Json(new
            {
                success = true,
                message = "All requisitions created successfully",
                count = createdCount
            });
        }
        public class MultipleForecastRequest
        {
            public List<string> forecastIds { get; set; } = new();
        }
    }
}