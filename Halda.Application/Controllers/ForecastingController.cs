using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Budgeting;
using Halda.Core.Enums;
using Halda.Core.Models.Budgeting;
using Halda.Core.Models.Variable;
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
    public class ForecastingController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuditLogDbContext _auditContext;
        public ForecastingController(IUnitOfWork unitOfWork, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _auditContext = auditContext;
        }

        public IActionResult Index()
        {
            return View();
        }
        private string GetCompanyId()
        {
            var companyId =  User.GetCompanyId();;
            if (string.IsNullOrEmpty(companyId))
            {
                throw new UnauthorizedAccessException("Company ID not found in user claims");
            }
            return companyId;
        }

        [HttpGet]
        public IActionResult Simulation(string? batchId)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (!string.IsNullOrEmpty(batchId))
                {
                    var forecasts = _unitOfWork.forecastingRepository.GetByBatchId(batchId)
                        .Where(f => f.CompanyId == companyId);

                    if (forecasts.Any())
                    {
                        var firstForecast = forecasts.First();
                        var viewModel = new ForecastingViewModel
                        {
                            BatchId = batchId,
                            Growth = firstForecast.Growth,
                            FiscalYear = firstForecast.FiscalYear,
                            frequency = firstForecast.Frequency,
                            StartDate = firstForecast.StartDate,
                            EndDate = firstForecast.EndDate,
                            dept_type = firstForecast.DeptType,
                            chart_type = firstForecast.ChartType
                        };
                        return View(viewModel);
                    }
                }
                return View(new ForecastingViewModel { IsNew = true });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        [Route("Forecasting/GetForecastsByBatchId")]
        public IActionResult GetForecastsByBatchId(string batchId)
        {
            try
            {
                var companyId = User.GetCompanyId();

                var forecasts = _unitOfWork.forecastingRepository.GetByBatchId(batchId)
                    .Where(f => f.CompanyId == companyId);

                if (!forecasts.Any())
                    return NotFound();

                return Json(new { success = true, data = forecasts });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to load forecast data", error = ex.Message });
            }
        }

        [HttpPost]
        [Route("Forecasting/DeleteForecastBatch")]
        public async Task<IActionResult> DeleteForecastBatch(string batchId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(batchId))
                {
                    return Json(new { success = false, message = "Invalid batch ID" });
                }

               
                var forecastsToDelete = await _unitOfWork.forecastingRepository
                    .GetForecastsByBatchIdAsync(batchId, GetCompanyId(), token);

                var forecastList = forecastsToDelete.ToList();

                
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var oldValuesList = forecastList.Select(f =>
                    JsonSerializer.Deserialize<Forecasting>(
                        JsonSerializer.Serialize(f, options), options)
                ).ToList();

                // Delete logic
                var result = await _unitOfWork.forecastingRepository.DeleteBatchAsync(batchId, token);
                if (result)
                {
                    await _unitOfWork.SaveAsync(token);

                    
                    await InsertIntoAuditLog(
                        tableName: "Forecasting",
                        action: "Delete",
                        oldValues: oldValuesList,               // list of old entities
                        newValues: null,
                        changedColumns: $"BatchId: {batchId}"
                    );

                    return Json(new { success = true, message = "Forecast batch deleted successfully" });
                }

                return Json(new { success = false, message = "Failed to delete forecast batch" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while deleting", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetForecastData()
        {
            try
            {
                var companyId = User.GetCompanyId();

                var empSalaries = await _unitOfWork.forecastingRepository.GetEmpSalaryViewModelsAsync(HttpContext.RequestAborted);
                
                // Filter employee salaries by company
                empSalaries = empSalaries.Where(e => e.CompanyId == companyId);

                var forecastData = CalculateForecast(empSalaries);
                return Json(forecastData);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { error = true, message = ex.Message });
            }
        }

        private object CalculateForecast(IEnumerable<EmpSalaryViewModel> empSalaries)
        {
            var companyGroups = empSalaries.GroupBy(e => e.CompanyName);
            var forecastData = new List<object>();
            foreach (var company in companyGroups)
            {
                var companyData = new
                {
                    Company = company.Key,
                    Previous = company.Count(),
                    PreviousBaseSalary = company.Sum(c => c.BaseSalary),
                    MaxSalary = company.Max(c => c.MaxSalary),
                    MinSalary = company.Min(c => c.MinSalary),
                    Departments = company.GroupBy(e => new { e.DeptId, e.DepartmentName }).Select(dept =>
                    {
                        var deptData = new Dictionary<string, object>
                        {
                            ["Department"] = dept.Key.DepartmentName,
                            ["DepartmentId"] = dept.Key.DeptId,
                            ["Previous"] = dept.Count(),
                            ["PreviousBaseSalary"] = dept.Sum(e => e.BaseSalary),
                            ["MaxSalary"] = dept.Max(e => e.MaxSalary),
                            ["MinSalary"] = dept.Min(e => e.MinSalary)
                        };
                        deptData["Designations"] = dept.GroupBy(e => new { e.DesgId, e.DesignationName }).Select(g =>
                        {
                            return new Dictionary<string, object>
                            {
                                ["Designation"] = g.Key.DesignationName,
                                ["DesignationId"] = g.Key.DesgId,
                                ["DepartmentId"] = dept.Key.DeptId,
                                ["Previous"] = g.Count(),
                                ["PreviousBaseSalary"] = g.Average(e => e.BaseSalary),
                                ["MaxSalary"] = g.Max(e => e.MaxSalary),
                                ["MinSalary"] = g.Min(e => e.MinSalary)
                            };
                        });
                        return deptData;
                    })
                };
                forecastData.Add(companyData);
            }
            return forecastData;
        }

        [HttpPost]
        public async Task<IActionResult> SaveForecasts([FromBody] List<Forecasting> forecasts, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "Company ID not found in user claims" });
                }

                var userId = User.GetUserId();

                Forecasting? firstForecast = forecasts.FirstOrDefault();
                if (firstForecast == null || forecasts.Count == 0)
                {
                    return BadRequest(new { error = true, message = "No forecast data provided" });
                }

                var batchId = firstForecast.BatchId;
                var batchName = firstForecast.BatchName;

                if (string.IsNullOrEmpty(batchId))
                    return BadRequest(new { error = true, message = "BatchId is required" });

                if (string.IsNullOrEmpty(batchName))
                    return BadRequest(new { error = true, message = "BatchName is required" });

                // Duplicate batch name check (company-wise)
                var duplicateForecasts = await _unitOfWork.forecastingRepository
                    .GetForecastsByBatchNameAsync(batchName, companyId, token);

                var firstDuplicate = duplicateForecasts.FirstOrDefault();
                if (duplicateForecasts.Any() && firstDuplicate?.BatchId != batchId)
                {
                    return BadRequest(new
                    {
                        error = true,
                        message = "A forecast with the same Batch Name already exists",
                        batchId = firstDuplicate?.BatchId
                    });
                }

                
                var existingForecasts = await _unitOfWork.forecastingRepository
                    .GetForecastsByBatchIdAsync(batchId, companyId, token);

                var existingForecastsList = existingForecasts.ToList();

                bool isNewBatch = existingForecastsList.Count == 0;
                bool isUpdate = !isNewBatch;

                
                JsonSerializerOptions jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true
                };

                List<Forecasting>? oldDetached = null;

                if (isUpdate)
                {
                    oldDetached = existingForecastsList.Select(f =>
                        JsonSerializer.Deserialize<Forecasting>(
                            JsonSerializer.Serialize(f, jsonOptions), jsonOptions)
                    ).ToList();
                }

                // Approval logic
                var approvalLevels = await _unitOfWork.approvalLevelRepository
                    .GetApprovalLevelsByTypeAndCompanyId("Forecasting", companyId, token);

                Status forecastStatus = Core.Enums.Status.Approved;
                bool needsApproval = false;

                if (approvalLevels != null && approvalLevels.Any())
                {
                    bool hasAllAssociation = approvalLevels.Any(l => (l.AssociatedType ?? "") == "All");
                    if (hasAllAssociation)
                    {
                        forecastStatus = Core.Enums.Status.NotStarted;
                        needsApproval = true;
                    }
                }

                
                if (isUpdate)
                {
                    await _unitOfWork.forecastingRepository.RemoveRangeAsync(existingForecastsList);
                }

                
                foreach (var forecast in forecasts)
                {
                    forecast.Id = Guid.NewGuid().ToString();
                    forecast.CompanyId = companyId;
                    forecast.DateAdded = DateTime.UtcNow;
                    forecast.DateUpdated = DateTime.UtcNow;
                    forecast.IsDelete = false;
                    forecast.status = forecastStatus;
                    forecast.StartDate = DateTime.SpecifyKind(forecast.StartDate, DateTimeKind.Utc);
                    forecast.EndDate = DateTime.SpecifyKind(forecast.EndDate, DateTimeKind.Utc);

                    await _unitOfWork.forecastingRepository.AddAsync(forecast);
                }

               
                if (needsApproval && isNewBatch)
                {
                    await CreateBatchApprovalData(batchId, approvalLevels, companyId, userId, token);
                }

                
                await _unitOfWork.SaveAsync(token);

                
                var newDetached = forecasts.Select(f =>
                    JsonSerializer.Deserialize<Forecasting>(
                        JsonSerializer.Serialize(f, jsonOptions), jsonOptions)
                ).ToList();

                string auditAction = isNewBatch ? "Create" : "Update";

                await InsertIntoAuditLog(
                    tableName: "Forecasting",
                    action: auditAction,
                    oldValues: isUpdate ? oldDetached : null,
                    newValues: newDetached,
                    changedColumns: $"Batch: {batchName} | Records: {forecasts.Count}"
                );

                return Ok(new { error = false, message = "Forecasts saved successfully" });
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, new { error = true, message = "Operation cancelled" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = true,
                    message = "An error occurred while saving the forecast data",
                    detail = ex.Message,
                    innerDetail = ex.InnerException?.Message
                });
            }
        }
        private async Task CreateBatchApprovalData(
            string batchId,
            IEnumerable<dynamic> approvalLevels,
            string companyId,
            string userId,
            CancellationToken token)
        {
            
            List<ApprovalData> batchApprovals = new List<ApprovalData>();

            foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Forecasting"))
            {
                var associatedType = level.AssociatedType ?? string.Empty;

                // Since you mentioned associate will be only "All" for forecasting
                if (associatedType == "All")
                {
                    var approval = new ApprovalData
                    {
                        Id = Guid.NewGuid().ToString(),
                        ApprovalType = level.ApprovalType,
                        ApprovaerID = level.ApproverId,
                        Status = Status.Pending,
                        tblvalueid = batchId, // Use BatchId as the table value ID
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    };

                    batchApprovals.Add(approval);
                }
            }

            // Add the approval records for this batch
            if (batchApprovals.Any())
            {
                await _unitOfWork.approvalDataReposiotry.AddRangeAsync(batchApprovals);
            }

            // Send email notification for batch forecasting approval if needed
            // await SendBatchForecastingApprovalEmailsAsync(batchId, batchApprovals, companyId, token);
        }

        [HttpGet]
        public async Task<IActionResult> GetForecastingList(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                var forecasts = await _unitOfWork.forecastingRepository.GetAllAsync(token);
                
                // Filter forecasts by company
                forecasts = forecasts.Where(f => f.CompanyId == companyId);

                //var designations = await _unitOfWork.designationRepository.GetAllAsync(token);

                var designations = await (await _unitOfWork.designationRepository.Where(f => f.CompanyId == companyId)).ToListAsync();
                TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Asia Standard Time");

                var formattedForecasts = forecasts.Select(f => new ForecastingDTO
                {
                    Id = f.Id,
                    FiscalYear = f.FiscalYear,
                    StartDate = f.StartDate,
                    EndDate = f.EndDate,
                    CreateDate = f.DateAdded?.ToString("dd-MM-yyyy") ?? "N/A",
                    //Status = f.status ?? Status.Pending,
                    Status = f.status.HasValue
                             ? f.status.Value
                             : Status.Pending,
                    BatchId = f.BatchId,
                    BatchName = f.BatchName,
                    ApprovedBy = f.approved_by ?? "N/A",
                    DesignationName = designations.FirstOrDefault(d => d.Id == f.DesgId)?.DesigName ?? "N/A",
                    Growth = f.Growth
                }).ToList();

                return Json(new { error = false, data = formattedForecasts });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { error = true, message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log the exception here
                return StatusCode(500, new { error = true, message = "An error occurred while fetching forecasting data" });
            }
        }

        [HttpGet]
        public async Task<ActionResult> FetchDesignations(CancellationToken token)
        {
            // Retrieve companyId from user claims
            var companyId =  User.GetCompanyId();;

            // Fetch designations from the repository
            var designations = await _unitOfWork.budgetingRepository.GetAllDesignation(null, companyId, null, token);

            // Return designations as JSON
            return Json(designations);
        }
    }
}
