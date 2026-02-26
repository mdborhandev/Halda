using Halda.Application.AuthorizationAttribute;
using Halda.Core.Enums;
using Halda.Core.Models.Process;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Halda.Application.Controllers
{
    //  [ChitraAuthorization]
    public class EarnedLeaveController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        public EarnedLeaveController(IUnitOfWork unitOfWork, IConfiguration configuration, ILogger<EarnedLeaveController> logger)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _logger = logger;
        }

        public IActionResult EarnedLeave()
        {
            ViewBag.CompanyId = User?.FindFirst("CompanyId")?.Value ?? "defaultCompanyId";
            return View("~/Views/processIndex/EarnedLeave.cshtml");
        }

        public IActionResult EarnedLeaveSetup()
        {
            ViewBag.CompanyId = User?.FindFirst("CompanyId")?.Value ?? "defaultCompanyId";
            return View("~/Views/processSetup/EarnedLeaveSetup.cshtml");
        }

        public IActionResult EarnedLeaveView()
        {
            ViewBag.CompanyId = User?.FindFirst("CompanyId")?.Value ?? "defaultCompanyId";
            return View("~/Views/processIndex/EarnedLeaveView.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetEarnedLeaveList(
            string companyId,
            string filterType = "monthly",
            int? year = null,
            int? month = null,
            string quarter = null)
        {
            try
            {
                _logger.LogInformation(
                    "Fetching earned leave list for company {CompanyId} with filter: {FilterType}, Year: {Year}, Month: {Month}, Quarter: {Quarter}",
                    companyId, filterType, year, month, quarter);

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "Company ID is required." });
                }

                // Use repository method to get filtered data with navigation properties
                var earnedLeaveList = await _unitOfWork.earnedLeaveRepository.GetEarnedLeaveListAsync(
                    companyId,
                    filterType,
                    year,
                    month,
                    quarter);

                if (earnedLeaveList == null || !earnedLeaveList.Any())
                {
                    _logger.LogInformation("No earned leave records found for the specified filters.");
                    return Ok(new { success = true, data = new List<object>() });
                }

                _logger.LogInformation("Retrieved {Count} records", earnedLeaveList.Count);

                // Map to DTO with employee details
                var result = earnedLeaveList.Select(el => new
                {
                    id = el.Id,
                    companyId = el.CompanyId,
                    employeeId = el.EmployeeId,
                    employeeName = el.Employee != null
                        ? $"{el.Employee.FirstName ?? ""} {el.Employee.LastName ?? ""}".Trim()
                        : "N/A",
                    empCode = el.EmpCode ?? "N/A",
                    empType = el.EmpType ?? "N/A",
                    dtJoin = el.DtJoin,
                    designationId = el.DesignationId,
                    designationName = el.Designation?.DesigName ?? "N/A",
                    sectionId = el.SectionId,
                    sectionName = el.Section?.SecName ?? "N/A",
                    dtInput = el.DtInput,
                    prossType = el.ProssType,
                    paySource = el.PaySource,
                    payMode = el.PayMode,
                    gs = el.GS,
                    bs = el.BS,
                    elYear = el.ELYear,
                    dtEffective = el.DtEffective,
                    serviceAge = el.ServiceAge,
                    isReleased = el.IsReleased,
                    dtReleased = el.DtReleased,
                    present = el.Present,
                    absent = el.Absent,
                    cl = el.CL,
                    el = el.EL,
                    sl = el.SL,
                    ml = el.ML,
                    spl = el.SPL,
                    hDay = el.HDay,
                    wDay = el.WDay,
                    elAdjust = el.ELAdjust,
                    totalWorkDay = el.TotalWorkDay,
                    actWorkDay = el.ActWorkDay,
                    ttlActWorkDay = el.TtlActWorkDay,
                    elBal = el.ELBal,
                    prevELBl = el.PrevELBl,
                    ttlELBal = el.TtlELBal,
                    elAvail = el.ELAvail,
                    ttlELAvail = el.TtlELAvail,
                    totalEL = el.TotalEL,
                    totalELHalf = el.TotalELHalf,
                    netELBalCurr = el.NetELBalCurr,
                    elAmount = el.ELAmount,
                    netPayable = el.NetPayable,
                    remarks = el.Remarks
                }).ToList();

                _logger.LogInformation("Successfully mapped {Count} earned leave records for company {CompanyId}",
                    result.Count, companyId);

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error fetching earned leave list for company {CompanyId}. Message: {Message}, StackTrace: {StackTrace}",
                    companyId, ex.Message, ex.StackTrace);
                return StatusCode(500, new { success = false, message = $"Error fetching data: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessEarnedLeave([FromBody] EarnedLeaveRequest request)
        {
            try
            {
                _logger.LogInformation("Starting ProcessEarnedLeave for CompanyId: {CompanyId}", request?.CompanyId);

                if (request == null)
                {
                    return BadRequest(new { success = false, message = "Request body is missing or invalid." });
                }

                if (string.IsNullOrEmpty(request.CompanyId) || request.EmployeeIds == null || !request.EmployeeIds.Any())
                {
                    return BadRequest(new { success = false, message = "Company ID and employee IDs are required." });
                }

                if (string.IsNullOrWhiteSpace(request.DateRange))
                {
                    return BadRequest(new { success = false, message = "Date range is required." });
                }

                // Parse dates
                var dates = request.DateRange.Split(" - ");
                if (dates.Length != 2)
                {
                    return BadRequest(new { success = false, message = "Invalid date range format." });
                }

                string[] dateFormats = { "d M yyyy", "d MMM yyyy", "d MMMM yyyy" };
                DateTime firstDate, lastDate;

                if (!DateTime.TryParseExact(dates[0].Trim(), dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out firstDate) ||
                    !DateTime.TryParseExact(dates[1].Trim(), dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out lastDate))
                {
                    return BadRequest(new { success = false, message = "Invalid date format in date range." });
                }

                if (firstDate > lastDate)
                {
                    return BadRequest(new { success = false, message = "First date must be before or equal to last date." });
                }

                // Use Find from base repository (returns IEnumerable)
                var settingsList = await _unitOfWork.earnedLeaveSettingsRepository
                    .Find(e => e.CompanyId == request.CompanyId);

                var savedSettings = settingsList?.FirstOrDefault();

                if (savedSettings == null)
                {
                    _logger.LogWarning("No settings found for CompanyId: {CompanyId}", request.CompanyId);
                    return BadRequest(new { success = false, message = "No settings found for the specified company. Please save settings first." });
                }

                _logger.LogInformation("Settings found: ELDivisor={ELDivisor}, SalaryType={SalaryType}",
                    savedSettings.ELDivisor, savedSettings.SalaryType);

                // Prepare parameters for stored procedure
                var connectionString = _configuration.GetConnectionString("DefaultConnection");

                using (var connection = new NpgsqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var commandText = @"CALL hr_process_earnleave(
                        @p_com_id, @p_first_date, @p_last_date, @p_payment_date, @p_pross_type, 
                        @p_el_divisor, @p_carry_forward, @p_multiplier_enabled, @p_multiplier_factor, 
                        @p_multiplier_service_years, @p_payment_policy, @p_custom_split_percentage, 
                        @p_is_monthly, @p_attendance_statuses, @p_pay_mode, @p_emp_ids, @p_salary_type
                    )";

                    using (var cmd = new NpgsqlCommand(commandText, connection))
                    {
                        cmd.CommandTimeout = 300;

                        cmd.Parameters.AddWithValue("p_com_id", request.CompanyId);
                        cmd.Parameters.AddWithValue("p_first_date", firstDate);
                        cmd.Parameters.AddWithValue("p_last_date", lastDate);
                        cmd.Parameters.AddWithValue("p_payment_date", lastDate);
                        cmd.Parameters.AddWithValue("p_pross_type", request.ProcessType == 1 ? "Advance" : "Final");
                        cmd.Parameters.AddWithValue("p_el_divisor", savedSettings.ELDivisor);
                        cmd.Parameters.AddWithValue("p_carry_forward", savedSettings.CarryForwardUnusedEL);
                        cmd.Parameters.AddWithValue("p_multiplier_enabled", savedSettings.MultiplierEnabled);
                        cmd.Parameters.AddWithValue("p_multiplier_factor", savedSettings.MultiplierFactor ?? 1);
                        cmd.Parameters.AddWithValue("p_multiplier_service_years", savedSettings.MultiplierServiceYears ?? 0);
                        cmd.Parameters.AddWithValue("p_payment_policy", savedSettings.PaymentPolicy ?? "HalfPayHalfCarry");
                        cmd.Parameters.AddWithValue("p_custom_split_percentage", savedSettings.CustomSplitPercentage ?? 0.5m);
                        cmd.Parameters.AddWithValue("p_is_monthly", savedSettings.ProcessingMode);
                        cmd.Parameters.AddWithValue("p_attendance_statuses", savedSettings.AttendanceStatuses ?? "P,L,SLH,CLH,ELH,SPL,ACCL,CPL,SRL,EO,LEO");
                        cmd.Parameters.AddWithValue("p_pay_mode", request.PaymentType ?? "Bank");
                        cmd.Parameters.AddWithValue("p_emp_ids", string.Join(",", request.EmployeeIds));
                        cmd.Parameters.AddWithValue("p_salary_type", savedSettings.SalaryType.ToString());

                        _logger.LogInformation("Executing stored procedure for company {CompanyId} with {EmployeeCount} employees",
                            request.CompanyId, request.EmployeeIds.Count);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                _logger.LogInformation("Earned leave processed successfully for company {CompanyId}", request.CompanyId);
                return Ok(new { success = true, message = "Earned Leave Processed Successfully!" });
            }
            catch (PostgresException pgEx)
            {
                _logger.LogError(pgEx, "PostgreSQL error: {ErrorCode} - {Message}", pgEx.SqlState, pgEx.MessageText);
                return StatusCode(500, new { success = false, message = $"Database error: {pgEx.MessageText}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing earned leave: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveEarnedLeaveSettings([FromBody] EarnedLeaveSettings settings)
        {
            try
            {
                _logger.LogInformation("Received SaveEarnedLeaveSettings request for company {CompanyId}", settings?.CompanyId);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    _logger.LogWarning("Model binding failed: {Errors}", string.Join(", ", errors));
                    return BadRequest(new { success = false, message = "Invalid model state", errors });
                }

                if (settings == null || string.IsNullOrEmpty(settings.CompanyId) || settings.ELDivisor < 1)
                {
                    return BadRequest(new { success = false, message = "Invalid settings data." });
                }

                settings.DateUpdated = DateTime.UtcNow;

                // Use Find from base repository
                var settingsList = await _unitOfWork.earnedLeaveSettingsRepository
                    .Find(e => e.CompanyId == settings.CompanyId);

                var existingSettings = settingsList?.FirstOrDefault();

                if (existingSettings != null)
                {
                    _logger.LogInformation("Updating existing settings for company {CompanyId}", settings.CompanyId);

                    existingSettings.ELDivisor = settings.ELDivisor;
                    existingSettings.CarryForwardUnusedEL = settings.CarryForwardUnusedEL;
                    existingSettings.MultiplierEnabled = settings.MultiplierEnabled;
                    existingSettings.MultiplierFactor = settings.MultiplierFactor;
                    existingSettings.MultiplierServiceYears = settings.MultiplierServiceYears;
                    existingSettings.PaymentPolicy = settings.PaymentPolicy;
                    existingSettings.CustomSplitPercentage = settings.CustomSplitPercentage;
                    existingSettings.ProcessingMode = settings.ProcessingMode;
                    existingSettings.AttendanceStatuses = settings.AttendanceStatuses;
                    existingSettings.DateRange = settings.DateRange;
                    existingSettings.SalaryType = settings.SalaryType;
                    existingSettings.DateUpdated = DateTime.UtcNow;
                    existingSettings.UpdateByUserId = settings.UpdateByUserId;

                    await _unitOfWork.earnedLeaveSettingsRepository.EditAsync(existingSettings);
                    _logger.LogInformation("Updated settings for company {CompanyId}", settings.CompanyId);
                }
                else
                {
                    _logger.LogInformation("Creating new settings for company {CompanyId}", settings.CompanyId);

                    settings.Id = Guid.NewGuid().ToString();
                    settings.DateAdded = DateTime.UtcNow;

                    await _unitOfWork.earnedLeaveSettingsRepository.AddAsync(settings);
                    _logger.LogInformation("Created new settings for company {CompanyId}", settings.CompanyId);
                }

                await _unitOfWork.SaveAsync(CancellationToken.None);

                return Ok(new { success = true, message = "Settings saved successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving settings for company {CompanyId}. Message: {Message}, StackTrace: {Stack}",
                    settings?.CompanyId, ex.Message, ex.StackTrace);
                return StatusCode(500, new { success = false, message = $"Error saving settings: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEarnedLeaveSettings(string companyId)
        {
            try
            {
                _logger.LogInformation("Fetching settings for company {CompanyId}", companyId);

                // Use Find from base repository
                var settingsList = await _unitOfWork.earnedLeaveSettingsRepository
                    .Find(e => e.CompanyId == companyId);

                var settings = settingsList?.FirstOrDefault();

                if (settings == null)
                {
                    _logger.LogWarning("No settings found for company {CompanyId}", companyId);
                    return Ok(new { success = false, data = (object)null, message = "No settings found" });
                }

                _logger.LogInformation("Settings found for company {CompanyId}: ELDivisor={ELDivisor}, SalaryType={SalaryType}",
                    companyId, settings.ELDivisor, settings.SalaryType);

                return Ok(new { success = true, data = settings });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching settings for company {CompanyId}. Message: {Message}, StackTrace: {Stack}",
                    companyId, ex.Message, ex.StackTrace);
                return StatusCode(500, new { success = false, message = $"Error fetching settings: {ex.Message}" });
            }
        }
    }

    public class EarnedLeaveRequest
    {
        public string CompanyId { get; set; }
        public List<string> EmployeeIds { get; set; }
        public int ELDivisor { get; set; }
        public bool CarryForwardUnusedEL { get; set; }
        public bool MultiplierEnabled { get; set; }
        public int? MultiplierFactor { get; set; }
        public int? MultiplierServiceYears { get; set; }
        public string PaymentPolicy { get; set; }
        public decimal? CustomSplitPercentage { get; set; }
        public bool ProcessingMode { get; set; }
        public string DateRange { get; set; }
        public string PaymentType { get; set; }
        public int ProcessType { get; set; }
        public string AttendanceStatuses { get; set; }
        public SalaryType SalaryType { get; set; }
    }
}