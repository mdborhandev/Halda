using Dapper;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Email;
using Halda.Application.Handler;
using Halda.Core.DTO;
using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.DashBoard;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTO.Payroll;
using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.AttendanceTemp;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.Utilities.FileUpload;
using Halda.Utilities.Report;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Data;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class AttendanceController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IEmailComService _emailComService;
        private readonly IRawQueryHelper _rawQueryHelper;
        private readonly IReportService _reportService;
        private readonly IWebHostEnvironment _webhost;
        private readonly AuditLogDbContext _auditContext;

        public AttendanceController(IUnitOfWork unitOfWork, IFileService fileService, IEmailComService emailComService,
            IRawQueryHelper rawQueryHelper, IWebHostEnvironment webhost, IReportService reportService, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _emailComService = emailComService;
            _rawQueryHelper = rawQueryHelper;
            _reportService = reportService;
            _webhost = webhost;
            _auditContext = auditContext;
        }

        //Action method for shift

        // Function to save or update shift details
        //[HttpPost]
        //public async Task<IActionResult> SaveShift([FromBody] Shift model, CancellationToken token)
        //{
        //    // Validate the model
        //    if (model == null)
        //    {
        //        return BadRequest(new { success = false, message = "Invalid shift data" });
        //    }

        //    try
        //    {
        //        // Get CompanyId and CreatedByUserId from claims
        //        ViewBag.CompanyId = User.GetCompanyId();
        //        ViewBag.UserId = User.GetUserId();

        //        // Compute the break out times
        //        if (model.BreakIn != null && model.BreakDuration != null)
        //        {
        //            // Fix for CS0030: Cannot convert type 'System.TimeOnly' to 'System.TimeSpan'
        //            // Updated the code to use TimeOnly.ToTimeSpan() to convert TimeOnly to TimeSpan.

        //            model.BreakOut = model.BreakIn.Value.Add(model.BreakDuration.Value.ToTimeSpan());
        //        }
        //        if (model.SecondBreakIn != null && model.SecondBreakDuration != null)
        //        {
        //            model.SecondBreakOut = model.SecondBreakIn.Value.Add(model.SecondBreakDuration.Value.ToTimeSpan());
        //        }
        //        if (model.ThirdBreakIn != null && model.ThirdBreakDuration != null)
        //        {
        //            model.ThirdBreakOut = model.ThirdBreakIn.Value.Add(model.ThirdBreakDuration.Value.ToTimeSpan());
        //        }
        //        if (model.DinnerBreakIn != null && model.DinnerBreakDuration != null)
        //        {
        //            model.DinnerBreakOut = model.DinnerBreakIn.Value.Add(model.DinnerBreakDuration.Value.ToTimeSpan());
        //        }

        //        if (!string.IsNullOrEmpty(model.Id))
        //        {
        //            // Update existing entry
        //            await _unitOfWork.shiftRepository.EditAsync(model);
        //            await _unitOfWork.SaveAsync(token);
        //            return Ok(new { error = false, message = "Updated successfully" });
        //        }
        //        else
        //        {
        //            // Create new entry
        //            model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
        //            await _unitOfWork.shiftRepository.AddAsync(model);
        //            await _unitOfWork.SaveAsync(token);
        //            return Ok(new { error = false, message = "Saved successfully" });
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> SaveShift([FromBody] Shift model, CancellationToken token)
        {
            // Validate the model
            if (model == null)
            {
                return BadRequest(new { success = false, message = "Invalid shift data" });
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
                bool isUpdate = !string.IsNullOrEmpty(model.Id);

                Shift entityToSave;

                if (isUpdate)
                {
                    // Update case — existing shift
                    var existingShift = await _unitOfWork.shiftRepository.GetByIdAsync(model.Id, token);
                    if (existingShift == null)
                    {
                        return NotFound(new { error = true, message = "Shift not found" });
                    }

                    // old values capture (deep copy)
                    oldDetached = JsonSerializer.Deserialize<Shift>(
                        JsonSerializer.Serialize(existingShift, jsonOptions), jsonOptions
                    );

                    
                    entityToSave = existingShift;

                    // Update properties from incoming model
                    entityToSave.ShiftName = model.ShiftName;
                    entityToSave.ShiftType = model.ShiftType;
                    entityToSave.ShiftIn = model.ShiftIn;
                    entityToSave.ShiftOut = model.ShiftOut;
                    entityToSave.EarlyEntryMarginTime = model.EarlyEntryMarginTime;
                    entityToSave.ShiftLate = model.ShiftLate;
                    entityToSave.LateEntryMarginTime = model.LateEntryMarginTime;
                    entityToSave.BreakDuration = model.BreakDuration;
                    entityToSave.BreakIn = model.BreakIn;
                    entityToSave.BreakOut = model.BreakOut;
                    entityToSave.SecondBreakDuration = model.SecondBreakDuration;
                    entityToSave.SecondBreakIn = model.SecondBreakIn;
                    entityToSave.SecondBreakOut = model.SecondBreakOut;
                    entityToSave.ThirdBreakDuration = model.ThirdBreakDuration;
                    entityToSave.ThirdBreakIn = model.ThirdBreakIn;
                    entityToSave.ThirdBreakOut = model.ThirdBreakOut;
                    entityToSave.DinnerBreakDuration = model.DinnerBreakDuration;
                    entityToSave.DinnerBreakIn = model.DinnerBreakIn;
                    entityToSave.DinnerBreakOut = model.DinnerBreakOut;
                    entityToSave.EarlyExitMarginTime = model.EarlyExitMarginTime;
                    entityToSave.LateExitMarginTime = model.LateExitMarginTime;
                    entityToSave.NightCross = model.NightCross;
                    entityToSave.WeekendAllowTime = model.WeekendAllowTime;
                    entityToSave.TotalHour = model.TotalHour;
                    entityToSave.Location = model.Location;
                    entityToSave.isActive = model.isActive;
                    entityToSave.Serial = model.Serial;
                    entityToSave.DateUpdated = DateTime.UtcNow;
                    entityToSave.UpdateByUserId = User.GetUserId();
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString();
                    entityToSave = model;
                }

                
                if (entityToSave.BreakIn != null && entityToSave.BreakDuration != null)
                {
                    entityToSave.BreakOut = entityToSave.BreakIn.Value.Add(entityToSave.BreakDuration.Value.ToTimeSpan());
                }
                if (entityToSave.SecondBreakIn != null && entityToSave.SecondBreakDuration != null)
                {
                    entityToSave.SecondBreakOut = entityToSave.SecondBreakIn.Value.Add(entityToSave.SecondBreakDuration.Value.ToTimeSpan());
                }
                if (entityToSave.ThirdBreakIn != null && entityToSave.ThirdBreakDuration != null)
                {
                    entityToSave.ThirdBreakOut = entityToSave.ThirdBreakIn.Value.Add(entityToSave.ThirdBreakDuration.Value.ToTimeSpan());
                }
                if (entityToSave.DinnerBreakIn != null && entityToSave.DinnerBreakDuration != null)
                {
                    entityToSave.DinnerBreakOut = entityToSave.DinnerBreakIn.Value.Add(entityToSave.DinnerBreakDuration.Value.ToTimeSpan());
                }

                if (isUpdate)
                {
                    await _unitOfWork.shiftRepository.EditAsync(entityToSave);
                }
                else
                {
                    await _unitOfWork.shiftRepository.AddAsync(entityToSave);
                }

                await _unitOfWork.SaveAsync(token);

                
                var newDetached = JsonSerializer.Deserialize<Shift>(
                    JsonSerializer.Serialize(entityToSave, jsonOptions), jsonOptions
                );

                // Audit log insert
                await InsertIntoAuditLog(
                    tableName: "Shift",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"ShiftName: {entityToSave.ShiftName ?? "N/A"} | CompanyId: {entityToSave.CompanyId ?? "N/A"}"
                );

                return Ok(new { error = false, message = isUpdate ? "Updated successfully" : "Saved successfully" });
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Function to delete a shift by its ID


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteShift(string shiftId, CancellationToken token)
        {
            try
            {
                // Fetch the existing shift for audit
                var existingShift = await _unitOfWork.shiftRepository.GetByIdAsync(shiftId, token);
                if (existingShift == null)
                {
                    return NotFound(new { success = false, msg = "Shift not found" });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = JsonSerializer.Deserialize<Shift>(
                    JsonSerializer.Serialize(existingShift, jsonOptions), jsonOptions
                );

                // Remove the shift using the repository
                await _unitOfWork.shiftRepository.SoftDeleteAsync(shiftId);

                // Save changes to the database
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "Shift",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"ShiftId: {shiftId} | ShiftName: {existingShift.ShiftName ?? "N/A"}"
                );

                // Return success response
                return Ok(new { success = true, msg = "Deleted Successfully" });
            }
            // Catch foreign key constraint exceptions
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = true, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        // Function to delete multiple shifts by their IDs
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteMultipleShifts([FromBody] List<string> shiftIds, CancellationToken token)
        {
            try
            {
                
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture 
                var existingShifts = new List<Shift>();
                foreach (var shiftId in shiftIds)
                {
                    var existing = await _unitOfWork.shiftRepository.GetByIdAsync(shiftId, token);
                    if (existing != null)
                    {
                        existingShifts.Add(existing);
                    }
                }

                object? oldDetached = null;
                if (existingShifts.Any())
                {
                    oldDetached = existingShifts.Select(s => JsonSerializer.Deserialize<Shift>(
                        JsonSerializer.Serialize(s, jsonOptions), jsonOptions
                    )).ToList();
                }

                
                foreach (var shiftId in shiftIds)
                {
                    await _unitOfWork.shiftRepository.RemoveAsync(shiftId);
                }

                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "Shift",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"ShiftIds Count: {shiftIds.Count} | CompanyId: {User.GetCompanyId() ?? "N/A"}"
                );

                // Return success response
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Function to get a list of shifts with optional search query and pagination
        [AllowAnonymous]
        public async Task<JsonResult> GetShiftList(string searchQuery = "", int page = 1, decimal size = 5)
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

                // If size is 0 or less, fetch all records without pagination
                if (size <= 0)
                {
                    size = await _unitOfWork.shiftRepository.GetTotalRecordCountAsync(searchQuery, companyId, CancellationToken.None);
                }

                // Retrieve shift list based on the company ID and search query
                var shiftList = await _unitOfWork.shiftRepository.GetShiftListAsync(searchQuery, companyId, CancellationToken.None, page, (int)size);

                if (shiftList == null || !shiftList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No shifts found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.shiftRepository.GetTotalRecordCountAsync(searchQuery, companyId, CancellationToken.None);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the shift list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = shiftList,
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

        [HttpGet]
        public async Task<IActionResult> SearchShift(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                // Get CompanyId from claims
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                // Fetch shifts from the repository based on the search term
                var shifts = await _unitOfWork.shiftRepository.GetAllShifts(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(shifts);
            }
            catch (Exception)
            {
                throw;
            }
        }

        //-------------------------------------------------------------Leave related Api---------------------------------------------------------------------------------
        

        [HttpPost]
        public async Task<IActionResult> SaveLeave([FromBody] Leave model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Leave data" });
            }

            try
            {
                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = true, message = "Invalid user or company context" });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = !string.IsNullOrEmpty(model.Id);

                if (isUpdate)
                {
                    // Update case — existing leave 
                    var existingLeave = await _unitOfWork.leaveRepository.GetByIdAsync(model.Id, token);
                    if (existingLeave == null)
                    {
                        return NotFound(new { error = true, message = "Leave not found" });
                    }

                    // old values capture (deep copy)
                    oldDetached = JsonSerializer.Deserialize<Leave>(
                        JsonSerializer.Serialize(existingLeave, jsonOptions), jsonOptions
                    );

                    // Update properties - manual mapping to avoid tracking issues
                    existingLeave.LeaveName = model.LeaveName;
                    existingLeave.DisplayName = model.DisplayName;
                    existingLeave.Definition = model.Definition;
                    existingLeave.Color = model.Color;
                    existingLeave.LeavePerPeriod = model.LeavePerPeriod;
                    existingLeave.EmployeePreApply = model.EmployeePreApply;
                    existingLeave.MaximumDay = model.MaximumDay;
                    existingLeave.FutureAdjustable = model.FutureAdjustable;
                    existingLeave.PercentageLeaveCarriedForward = model.PercentageLeaveCarriedForward;
                    existingLeave.IsActive = model.IsActive;
                    existingLeave.EligibleAfterConfirmation = model.EligibleAfterConfirmation;
                    existingLeave.DaysForEligibility = model.DaysForEligibility;
                    existingLeave.AdminAssignToEmployee = model.AdminAssignToEmployee;
                    existingLeave.Gender = model.Gender;
                    existingLeave.HasSeparatePayment = model.HasSeparatePayment;
                    existingLeave.LeaveOptions = model.LeaveOptions;
                    existingLeave.IsFullday = model.IsFullday;
                    existingLeave.IsHalfday = model.IsHalfday;
                    existingLeave.IsHourly = model.IsHourly;
                    existingLeave.PaidTimeOff = model.PaidTimeOff;
                    existingLeave.WithinDays = model.WithinDays;
                    existingLeave.MaximumHours = model.MaximumHours;
                    existingLeave.Proportionately = model.Proportionately;
                    existingLeave.HasProbationSetup = model.HasProbationSetup;
                    existingLeave.Proportionately2 = model.Proportionately2;
                    existingLeave.LeavePerPeriod2 = model.LeavePerPeriod2;
                    existingLeave.AutoProbationBalance = model.AutoProbationBalance;
                    existingLeave.ProbationDaysPerBalance = model.ProbationDaysPerBalance;
                    existingLeave.BalanceToAssign = model.BalanceToAssign;
                    existingLeave.ProbationDaysForEligibility = model.ProbationDaysForEligibility;
                    existingLeave.IsLieuType = model.IsLieuType;
                    existingLeave.IsElType = model.IsElType;
                    existingLeave.IsParentalType = model.IsParentalType;
                    existingLeave.AutoAssignBalace = model.AutoAssignBalace;
                    existingLeave.CountActiveDays = model.CountActiveDays;
                    existingLeave.AttendanceStatuses = model.AttendanceStatuses;
                    existingLeave.ActiveDays = model.ActiveDays;
                    existingLeave.ElBalance = model.ElBalance;
                    existingLeave.IsAfterConfirmation = model.IsAfterConfirmation;
                    existingLeave.IsFixedElPayment = model.IsFixedElPayment;
                    existingLeave.ElFixedAmount = model.ElFixedAmount;
                    existingLeave.ElSalaryFormula = model.ElSalaryFormula;
                    existingLeave.ElSalaryColumnFormula = model.ElSalaryColumnFormula;
                    existingLeave.IsFestiveBonusAllowed = model.IsFestiveBonusAllowed;
                    existingLeave.IsFixedPLPayment = model.IsFixedPLPayment;
                    existingLeave.PlFixedAmount = model.PlFixedAmount;
                    existingLeave.PlSalaryFormula = model.PlSalaryFormula;
                    existingLeave.PlSalaryColumnFormula = model.PlSalaryColumnFormula;
                    existingLeave.CalculateFromJoiningYear = model.CalculateFromJoiningYear;
                    existingLeave.ApplicableYearForEl = model.ApplicableYearForEl;
                    existingLeave.EligibilityTimeFrame = model.EligibilityTimeFrame;
                    existingLeave.HasFixedFiscalYearCalculation = model.HasFixedFiscalYearCalculation;
                    existingLeave.FromMonth1 = model.FromMonth1;
                    existingLeave.ToMonth1 = model.ToMonth1;
                    existingLeave.Balance1 = model.Balance1;
                    existingLeave.FromMonth2 = model.FromMonth2;
                    existingLeave.ToMonth2 = model.ToMonth2;
                    existingLeave.Balance2 = model.Balance2;
                    existingLeave.FromMonth3 = model.FromMonth3;
                    existingLeave.ToMonth3 = model.ToMonth3;
                    existingLeave.Balance3 = model.Balance3;
                    existingLeave.FromMonth4 = model.FromMonth4;
                    existingLeave.ToMonth4 = model.ToMonth4;
                    existingLeave.Balance4 = model.Balance4;
                    existingLeave.FromMonth5 = model.FromMonth5;
                    existingLeave.ToMonth5 = model.ToMonth5;
                    existingLeave.Balance5 = model.Balance5;
                    existingLeave.FromMonth6 = model.FromMonth6;
                    existingLeave.ToMonth6 = model.ToMonth6;
                    existingLeave.Balance6 = model.Balance6;
                    existingLeave.EmployeeType = model.EmployeeType;
                    existingLeave.EmployeeStatus = model.EmployeeStatus;

                    await _unitOfWork.leaveRepository.EditAsync(existingLeave);
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.leaveRepository.AddAsync(model);
                }

                await _unitOfWork.SaveAsync(token);

               
                var newDetached = JsonSerializer.Deserialize<Leave>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "Leave",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"LeaveName: {model.LeaveName ?? "N/A"} | DisplayName: {model.DisplayName ?? "N/A"}"
                );

                return Ok(new { error = false, message = isUpdate ? "Updated successfully" : "Saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }
        [AllowAnonymous]
        public async Task<JsonResult> GetLeaveDevList(string searchQuery = "", int page = 1, decimal size = 5, string Id = null)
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

                if (!string.IsNullOrEmpty(Id))
                {
                    // Fetch single leave by Id
                    var leaveList = await _unitOfWork.leavesDevRepository.GetLeaveListAsync(Id, companyId, CancellationToken.None);
                    var singleLeave = leaveList?.FirstOrDefault();
                    if (singleLeave == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No leave found for the specified Id."
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        data = singleLeave
                    });
                }
                else
                {
                    // If size is 0 or less, fetch all records without pagination
                    if (size <= 0)
                    {
                        size = await _unitOfWork.leavesDevRepository.GetTotalRecordCountAsync(searchQuery, companyId, CancellationToken.None);
                    }

                    // Retrieve leave list based on the company ID and search query
                    var leaveList = await _unitOfWork.leavesDevRepository.GetLeaveListAsync(searchQuery, companyId, CancellationToken.None, page, (int)size);

                    if (leaveList == null || !leaveList.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No leaves found for the specified Company ID."
                        });
                    }

                    var totalRecordCount = await _unitOfWork.leavesDevRepository.GetTotalRecordCountAsync(searchQuery, companyId, CancellationToken.None);
                    var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                    // Return the leave list and pagination info in JSON format
                    return Json(new
                    {
                        success = true,
                        data = leaveList,
                        totalRecordCount = totalRecordCount,
                        pageCount = pageCount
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
        public async Task<IActionResult> GetLeaveById(string id, CancellationToken token)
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

            
                var leave = await _unitOfWork.leavesDevRepository.GetByIdAsync(id, token);

                if (leave == null || leave.CompanyId != companyId)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Leave not found for the specified ID or Company."
                    });
                }

                
                return Json(new
                {
                    success = true,
                    data = leave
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
        public async Task<IActionResult> Deleteleave(string id, CancellationToken token)
        {
            try
            {

                await _unitOfWork.leavesDevRepository.SoftDeleteAsync(id);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while deleting the leave" });
            }
        }

        

        [AllowAnonymous]
        public async Task<JsonResult> GetLeaveList(string searchQuery = "", int page = 1, decimal size = 5)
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

                // If size is 0 or less, fetch all records without pagination
                if (size <= 0)
                {
                    size = await _unitOfWork.leaveRepository.GetTotalRecordCountAsync(searchQuery, companyId, CancellationToken.None);
                }

                // Retrieve leave list based on the company ID and search query
                var leaveList = await _unitOfWork.leaveRepository.GetLeaveListAsync(searchQuery, companyId, CancellationToken.None, page, (int)size);

                if (leaveList == null || !leaveList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No leaves found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.leaveRepository.GetTotalRecordCountAsync(searchQuery, companyId, CancellationToken.None);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the leave list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = leaveList,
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

        [HttpGet]
        public async Task<IActionResult> SearchLeave(string searchTerm, CancellationToken token)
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
                var leaves = await _unitOfWork.leaveRepository.GetAllLeaves(searchTerm, companyId, token);

                // Return the search result in the response
                return Ok(leaves);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaveTypeDetails(string leaveTypeId, CancellationToken token)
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

                // Query the leave details based on leaveTypeId and CompanyId
                var leaveDetails = await _unitOfWork.leaveRepository.GetLeaveDetailsById(leaveTypeId, companyId, token);

                if (leaveDetails == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Leave type not found."
                    });
                }

                // Return the leave details in the response
                return Ok(leaveDetails);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        // this api will return the leaves allowed for the employee and some validation parameter like eligible after confirmation , after joning date and all to apply on employee
        public async Task<IActionResult> GetLeavesByEmployeeType(string emptype, string empst, string empId, CancellationToken token)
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

                var result = await _unitOfWork.leaveRepository.GetLeavesByEmployeeType(emptype, empst, empId, companyId, token);

                // Return the search result in the response
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        //Action method for holiday

        // Function to save or update holiday details
        //[HttpPost]
        //public async Task<IActionResult> SaveHoliday([FromBody] List<Holidays> models, CancellationToken token)
        //{
        //    if (models == null || !models.Any())
        //    {
        //        return BadRequest(new { error = true, message = "Invalid holiday data" });
        //    }

        //    try
        //    {
        //        // Retrieve CompanyId and CreatedByUserId from the user's claims
        //        var companyId = User.GetCompanyId(); ;
        //        ViewBag.CompanyId = companyId;
        //        ViewBag.UserId = User.GetUserId();

        //        // Iterate through each holiday model
        //        foreach (var model in models)
        //        {
        //            if (model == null)
        //            {
        //                return BadRequest(new { error = true, message = "Invalid holiday entry" });
        //            }

        //            // Get the existing holiday entry to check for overlaps
        //            var existingHoliday = await _unitOfWork.holidayRepository.SingleOrDefaultAsync(
        //                h => new
        //                {
        //                    h.Id,
        //                    h.CompanyId,
        //                    h.FromDate,
        //                    h.ToDate
        //                },
        //                token,
        //                predicate: h =>
        //                    h.CompanyId == companyId &&
        //                    (
        //                        (model.FromDate >= h.FromDate && model.FromDate <= h.ToDate) ||
        //                        (model.ToDate >= h.FromDate && model.ToDate <= h.ToDate) ||
        //                        (model.FromDate <= h.FromDate && model.ToDate >= h.ToDate)
        //                    ) &&
        //                    h.Id != model.Id // Exclude the current holiday when updating
        //            );

        //            if (existingHoliday != null)
        //            {
        //                // Check if one range is completely within another
        //                bool isOverlap = (model.FromDate <= existingHoliday.ToDate && model.ToDate >= existingHoliday.FromDate);
        //                if (isOverlap)
        //                {
        //                    return BadRequest(new { error = true, message = "Holiday date range overlaps with an existing holiday" });
        //                }
        //            }

        //            if (!string.IsNullOrEmpty(model.Id))
        //            {
        //                // Update existing entry
        //                await _unitOfWork.holidayRepository.EditAsync(model);
        //            }
        //            else
        //            {
        //                // Create new entry
        //                model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
        //                await _unitOfWork.holidayRepository.AddAsync(model);
        //            }
        //        }

        //        // Save all changes at once
        //        await _unitOfWork.SaveAsync(token);
        //        return Ok(new { error = false, message = "Saved successfully" });
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> SaveHoliday([FromBody] List<Holidays> models, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return BadRequest(new { error = true, message = "Invalid holiday data" });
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

                
                var newDetached = models.Select(m => JsonSerializer.Deserialize<Holidays>(
                    JsonSerializer.Serialize(m, jsonOptions), jsonOptions
                )).ToList();

                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                
                foreach (var model in models)
                {
                    if (model == null)
                    {
                        return BadRequest(new { error = true, message = "Invalid holiday entry" });
                    }

                    // Get the existing holiday entry to check for overlaps
                    var existingHoliday = await _unitOfWork.holidayRepository.SingleOrDefaultAsync(
                        h => new
                        {
                            h.Id,
                            h.CompanyId,
                            h.FromDate,
                            h.ToDate
                        },
                        token,
                        predicate: h =>
                            h.CompanyId == companyId &&
                            (
                                (model.FromDate >= h.FromDate && model.FromDate <= h.ToDate) ||
                                (model.ToDate >= h.FromDate && model.ToDate <= h.ToDate) ||
                                (model.FromDate <= h.FromDate && model.ToDate >= h.ToDate)
                            ) &&
                            h.Id != model.Id // Exclude the current holiday
                    );

                    if (existingHoliday != null)
                    {
                        // Check if one range is completely within another
                        bool isOverlap = (model.FromDate <= existingHoliday.ToDate && model.ToDate >= existingHoliday.FromDate);
                        if (isOverlap)
                        {
                            return BadRequest(new { error = true, message = "Holiday date range overlaps with an existing holiday" });
                        }
                    }

                    
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.holidayRepository.AddAsync(model);
                }

                // Save all changes at once
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "Holidays",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"CompanyId: {companyId ?? "N/A"} | Holidays Count: {models.Count}"
                );

                return Ok(new { error = false, message = "Saved successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        // Function to get a list of public holidays with optional search term
        [HttpGet]
        public async Task<IActionResult> GetHolidays(string searchTerm, CancellationToken token, string fromDate = "", string toDate = "", float timezoneOffset = 6)
        {
            var companyid = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyid))
            {
                return BadRequest(new { error = true, message = "Company ID is required." });
            }

            try
            {
                // Retrieve public holidays based on the company ID and optional search term
                var holidays = await _unitOfWork.holidayRepository.GetPublicHolidaysByCompanyIdAsync(companyid, searchTerm, fromDate, toDate, timezoneOffset, token);
                return Ok(holidays);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Function to delete a holiday by its ID
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteHoliday(string holidayid, CancellationToken token)
        {
            try
            {
                // Remove the holiday using the repository
                await _unitOfWork.holidayRepository.RemoveAsync(holidayid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        //Action method for holiday end

        // start of leave adjsut

        //[HttpPost]
        //public async Task<IActionResult> SaveLeaveAdjust([FromBody] LeaveAdjustmentDto model, CancellationToken token)
        //{
        //    if (model == null)
        //    {
        //        return BadRequest(new { error = true, message = "Invalid leave adjustment data" });
        //    }

        //    try
        //    {
        //        // Retrieve CompanyId and CreatedByUserId from the user's claims
        //        var companyId = User.GetCompanyId(); ;
        //        var userId = User.GetUserId();

        //        // Call the repository method to handle leave adjustments
        //        await _unitOfWork.leaveAdjustRepository.AddLeaveAdjustmentsAsync(model, companyId, userId, token);

        //        // Define the condition to update leave balances
        //        async Task UpdateLeaveBalanceForEmployees(IEnumerable<Employee> employees)
        //        {
        //            foreach (var employee in employees)
        //            {
        //                var balance = _unitOfWork.empLeaveBalanceRepository.FindWhere(predicate: u => u.EmpId == employee.Id &&
        //                u.LeaveTypeId == model.AdjustLeaveId);
        //                if (balance != null)
        //                {
        //                    balance.Available -= 1;
        //                    balance.Used += 1;
        //                    await _unitOfWork.empLeaveBalanceRepository.EditAsync(balance);
        //                }
        //            }
        //        }

        //        switch (model)
        //        {
        //            case { EmpID: not null, DepartmentId: null, DesignationId: null }:
        //                // Update based on EmpID
        //                var balance = _unitOfWork.empLeaveBalanceRepository.FindWhere(predicate: u => u.EmpId == model.EmpID &&
        //                u.LeaveTypeId == model.AdjustLeaveId);
        //                if (balance != null)
        //                {
        //                    balance.Available -= 1;
        //                    balance.Used += 1;
        //                    await _unitOfWork.empLeaveBalanceRepository.EditAsync(balance);
        //                }
        //                break;

        //            case { DepartmentId: not null, DesignationId: null, EmpID: null }:
        //                // Update based on DepartmentId
        //                var employeesByDept = await _unitOfWork.employeeRepository.GetByConditionAsync(
        //                    predicate: u => u.DepartmentId == model.DepartmentId, token);
        //                await UpdateLeaveBalanceForEmployees(employeesByDept);
        //                break;

        //            case { DesignationId: not null, DepartmentId: null, EmpID: null }:
        //                // Update based on DesignationId
        //                var employeesByDesignation = await _unitOfWork.employeeRepository.GetByConditionAsync(
        //                    predicate: u => u.DesignationId == model.DesignationId, token);
        //                await UpdateLeaveBalanceForEmployees(employeesByDesignation);
        //                break;

        //            default:
        //                return BadRequest(new { error = true, message = "Invalid conditions for leave adjustment" });
        //        }

        //        // Save changes to the database
        //        await _unitOfWork.SaveAsync(token);

        //        return Ok(new { error = false, message = "Leave adjustment saved successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Return 500 on error
        //        return StatusCode(500, new { error = true, message = "An error occurred while saving the leave adjustment", details = ex.Message });
        //    }
        //}


        [HttpPost]
        public async Task<IActionResult> SaveLeaveAdjust([FromBody] LeaveAdjustmentDto model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid leave adjustment data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Audit logging setup
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;

                await _unitOfWork.leaveAdjustRepository.AddLeaveAdjustmentsAsync(model, companyId, userId, token);

                async Task UpdateLeaveBalanceForEmployees(IEnumerable<Employee> employees)
                {
                    foreach (var employee in employees)
                    {
                        var balance = _unitOfWork.empLeaveBalanceRepository.FindWhere(predicate: u => u.EmpId == employee.Id &&
                        u.LeaveTypeId == model.AdjustLeaveId);
                        if (balance != null)
                        {
                            balance.Available -= 1;
                            balance.Used += 1;
                            await _unitOfWork.empLeaveBalanceRepository.EditAsync(balance);
                        }
                    }
                }

                switch (model)
                {
                    case { EmpID: not null, DepartmentId: null, DesignationId: null }:
                        var balance = _unitOfWork.empLeaveBalanceRepository.FindWhere(predicate: u => u.EmpId == model.EmpID &&
                        u.LeaveTypeId == model.AdjustLeaveId);
                        if (balance != null)
                        {
                            balance.Available -= 1;
                            balance.Used += 1;
                            await _unitOfWork.empLeaveBalanceRepository.EditAsync(balance);
                        }
                        break;

                    case { DepartmentId: not null, DesignationId: null, EmpID: null }:
                        var employeesByDept = await _unitOfWork.employeeRepository.GetByConditionAsync(
                            predicate: u => u.DepartmentId == model.DepartmentId, token);
                        await UpdateLeaveBalanceForEmployees(employeesByDept);
                        break;

                    case { DesignationId: not null, DepartmentId: null, EmpID: null }:
                        var employeesByDesignation = await _unitOfWork.employeeRepository.GetByConditionAsync(
                            predicate: u => u.DesignationId == model.DesignationId, token);
                        await UpdateLeaveBalanceForEmployees(employeesByDesignation);
                        break;

                    default:
                        return BadRequest(new { error = true, message = "Invalid conditions for leave adjustment" });
                }

                await _unitOfWork.SaveAsync(token);


                var newDetached = JsonSerializer.Deserialize<LeaveAdjustmentDto>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "LeaveAdjustment",
                    action: "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"AdjustLeaveId: {model.AdjustLeaveId ?? "N/A"} | EmployeeId: {model.EmpID ?? model.DepartmentId ?? model.DesignationId ?? "N/A"}"
                );

                return Ok(new { error = false, message = "Leave adjustment saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while saving the leave adjustment", details = ex.Message });
            }
        }
        public async Task<JsonResult> GetLeaveAdjustList(string searchQuery = "", string startDate = "", string endDate = "", int page = 1, int size = 10)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "No Company ID found for the current user." });
                }

                var leaveAdjustList = await _unitOfWork.leaveAdjustRepository.GetLeaveAdjustListAsync(searchQuery, startDate, endDate, companyId, CancellationToken.None, page, size);

                if (leaveAdjustList == null || !leaveAdjustList.Any())
                {
                    return Json(new { success = false, message = "No leave adjustments found for the specified criteria." });
                }

                var totalRecordCount = await _unitOfWork.leaveAdjustRepository.GetTotalRecordCountAsync(searchQuery, startDate, endDate, companyId, CancellationToken.None);
                var pageCount = size > 0 ? (int)Math.Ceiling((decimal)totalRecordCount / size) : 1;

                return Json(new
                {
                    success = true,
                    data = leaveAdjustList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LeaveAdjustDelete(string adjustleaveid, CancellationToken token)
        {
            try
            {
                // Fetch the existing leave adjustment for audit
                var adjustLeave = await _unitOfWork.leaveAdjustRepository.GetByIdAsync(adjustleaveid, token);
                if (adjustLeave == null)
                {
                    return NotFound(new { success = "0", msg = "Leave adjustment not found" });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = JsonSerializer.Deserialize<object>(
                    JsonSerializer.Serialize(adjustLeave, jsonOptions), jsonOptions
                );

                
                var balance = _unitOfWork.empLeaveBalanceRepository.FindWhere(predicate: u => u.EmpId == adjustLeave.EmpID
                    && u.LeaveTypeId == adjustLeave.AdjustLeaveId);
                if (balance != null)
                {
                    balance.Available += 1;
                    balance.Used -= 1;
                    await _unitOfWork.empLeaveBalanceRepository.EditAsync(balance);
                }

                var leaveAdjust = await _unitOfWork.leaveAdjustRepository.GetByIdAsync(adjustleaveid, token);
                if (leaveAdjust != null)
                {
                    leaveAdjust.IsDelete = true;
                }

                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "LeaveAdjustment",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"AdjustLeaveId: {adjustleaveid} | EmpID: {adjustLeave.EmpID ?? "N/A"} | AdjustType: {adjustLeave.AdjustType ?? "N/A"}"
                );

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteLeaveAdjustments([FromBody] List<string> leaveAdjustIds, CancellationToken cancellationToken)
        {
            if (leaveAdjustIds == null || leaveAdjustIds.Count == 0)
            {
                return BadRequest("No leave adjustment IDs provided.");
            }

            try
            {
                foreach (var id in leaveAdjustIds)
                {
                    var leaveAdjust = await _unitOfWork.leaveAdjustRepository.GetByIdAsync(id, cancellationToken);

                    if (leaveAdjust != null)
                    {
                        // Remove without cancellation token
                        leaveAdjust.IsDelete = true;
                    }
                }

                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok(new { success = true, message = $"{leaveAdjustIds.Count} leave adjustments deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        

        [HttpPost]
        public async Task<IActionResult> EditLeaveAdjust([FromBody] LeaveAdjustmentDto model, CancellationToken token)
        {
            if (model == null || string.IsNullOrEmpty(model.EmpID) || model.AdjustDate == default)
            {
                return BadRequest(new { error = true, message = "Invalid leave adjustment data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // existing adjustment 
                var existingAdjustment = await _unitOfWork.leaveAdjustRepository.GetLeaveAdjustmentByIdAsync(model.EmpID, token);
                if (existingAdjustment == null)
                {
                    return NotFound(new { error = true, message = "Leave adjustment not found" });
                }

                // old values capture (deep copy)
                var oldDetached = JsonSerializer.Deserialize<object>(
                    JsonSerializer.Serialize(existingAdjustment, jsonOptions), jsonOptions
                );

                // Update properties 
                existingAdjustment.AdjustType = model.AdjustType;
                existingAdjustment.AdjustLeaveId = model.AdjustLeaveId;
                existingAdjustment.ReplaceDate = model.ReplaceDate;
                existingAdjustment.Remarks = model.Remarks;
                existingAdjustment.CreatedByUserId = userId;
                existingAdjustment.AdjustDate = model.AdjustDate;

                // Save changes to the database
                await _unitOfWork.SaveAsync(token);

                
                var newDetached = JsonSerializer.Deserialize<LeaveAdjustmentDto>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "LeaveAdjustment",
                    action: "Update",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmpID: {model.EmpID ?? "N/A"} | AdjustLeaveId: {model.AdjustLeaveId ?? "N/A"}"
                );

                return Ok(new { error = false, message = "Leave adjustment updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while updating the leave adjustment", details = ex.Message });
            }
        }
        // shift adjust action methods

        // Function to save or update shift adjustments



        [HttpPost]
        public async Task<IActionResult> SaveShiftAdjust([FromBody] ShiftAdjustDto model, CancellationToken token)
        {
            if (model == null || !model.EmpIds.Any())
            {
                return BadRequest(new { error = true, message = "Invalid shift adjustment data" });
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

                
                var newDetached = JsonSerializer.Deserialize<ShiftAdjustDto>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (companyId == null || userId == null)
                {
                    return Unauthorized(new { error = true, message = "User is not authorized" });
                }

                // Call the service method to handle shift adjustments
                var alreadyAdjustedEmpNames = await _unitOfWork.shiftAdjustRepository.AddShiftAdjustmentsAsync(model, companyId, userId, token);

                if (alreadyAdjustedEmpNames.Any())
                {
                    // Return a message listing the employees with conflicts
                    var message = "The following employees already have shift adjustments in the selected date range: " + string.Join(", ", alreadyAdjustedEmpNames);
                    return Conflict(new { error = true, message = message });
                }

                // Save changes to the database
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "ShiftAdjust",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"CompanyId: {companyId ?? "N/A"} | EmployeeIds Count: {model.EmpIds.Count}"
                );

                return Ok(new { error = false, message = "Shift adjustments saved successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Function to get a list of shift adjustments with optional search query and pagination
        public async Task<JsonResult> GetShiftAdjustList(string searchQuery = "", string startDate = "", string endDate = "", int page = 1, int size = 0)
        {
            try
            {
                // var companyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";
                var companyId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "No Company ID found for the current user." });
                }

                var shiftAdjustList = await _unitOfWork.shiftAdjustRepository.GetShiftAdjustListAsync(searchQuery, startDate, endDate, companyId, CancellationToken.None, page, size);

                // Get the total record count
                var totalRecordCount = await _unitOfWork.shiftAdjustRepository.GetTotalRecordCountAsync(searchQuery, startDate, endDate, companyId, CancellationToken.None);
                // Calculate the total number of pages
                int pageCount = size == 0? 1 : (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = shiftAdjustList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Function to edit or save a shift adjustment
        //[HttpPost]
        //public async Task<IActionResult> EditOrSaveShiftAdjust([FromBody] ShiftAdjust model, CancellationToken token)
        //{
        //    if (model == null)
        //    {
        //        return BadRequest(new { error = true, message = "Invalid shift data" });
        //    }

        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        var userId = User.GetUserId();

        //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        //        {
        //            return Unauthorized(new { error = true, message = "User is not authorized" });
        //        }

        //        // Check for overlapping shift adjustments in the same date range
        //        var existingAdjustment = await _unitOfWork.shiftAdjustRepository
        //            .FindExistingShiftAdjustAsync(model.EmpId, model.FromDate, model.ToDate, model.Id, token);

        //        if (existingAdjustment != null)
        //        {
        //            return Conflict(new
        //            {
        //                error = true,
        //                message = $"A shift adjustment already exists for the selected date range: {existingAdjustment.FromDate.ToShortDateString()} - {existingAdjustment.ToDate.ToShortDateString()}."
        //            });
        //        }

        //        if (!string.IsNullOrEmpty(model.Id))
        //        {
        //            // Update existing entry
        //            await _unitOfWork.shiftAdjustRepository.EditAsync(model);
        //        }
        //        else
        //        {
        //            // Create new entry
        //            model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
        //            model.CompanyId = companyId;
        //            model.CreatedByUserId = userId;
        //            await _unitOfWork.shiftAdjustRepository.AddAsync(model);
        //        }

        //        // Save changes to the database
        //        await _unitOfWork.SaveAsync(token);

        //        return Ok(new { error = false, message = model.Id != null ? "Updated successfully" : "Saved successfully" });
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> EditOrSaveShiftAdjust([FromBody] ShiftAdjust model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid shift data" });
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
                bool isUpdate = !string.IsNullOrEmpty(model.Id);

                ShiftAdjust entityToSave;

                if (isUpdate)
                {
                    // Update case — existing shift adjust 
                    var existing = await _unitOfWork.shiftAdjustRepository.GetByIdAsync(model.Id, token);
                    if (existing == null)
                    {
                        return NotFound(new { error = true, message = "Shift adjustment not found" });
                    }

                    // old values capture (deep copy) 
                    oldDetached = JsonSerializer.Deserialize<ShiftAdjust>(
                        JsonSerializer.Serialize(existing, jsonOptions), jsonOptions
                    );

                    
                    entityToSave = existing;

                    // Update properties from incoming model
                    entityToSave.EmpId = model.EmpId;
                    entityToSave.FromDate = model.FromDate;
                    entityToSave.ToDate = model.ToDate;
                    entityToSave.ShiftId = model.ShiftId;
                    entityToSave.DateUpdated = DateTime.UtcNow;
                    entityToSave.UpdateByUserId = User.GetUserId();
                    
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString();
                    model.CompanyId = User.GetCompanyId();
                    model.CreatedByUserId = User.GetUserId();
                    entityToSave = model;
                }

                // Check for overlapping shift adjustments in the same date range
                var existingAdjustment = await _unitOfWork.shiftAdjustRepository
                    .FindExistingShiftAdjustAsync(entityToSave.EmpId, entityToSave.FromDate, entityToSave.ToDate, entityToSave.Id, token);

                if (existingAdjustment != null)
                {
                    return Conflict(new
                    {
                        error = true,
                        message = $"A shift adjustment already exists for the selected date range: {existingAdjustment.FromDate.ToShortDateString()} - {existingAdjustment.ToDate.ToShortDateString()}."
                    });
                }

                if (isUpdate)
                {
                    await _unitOfWork.shiftAdjustRepository.EditAsync(entityToSave);
                }
                else
                {
                    await _unitOfWork.shiftAdjustRepository.AddAsync(entityToSave);
                }

                // Save changes to the database
                await _unitOfWork.SaveAsync(token);

                
                var newDetached = JsonSerializer.Deserialize<ShiftAdjust>(
                    JsonSerializer.Serialize(entityToSave, jsonOptions), jsonOptions
                );

                // Audit log insert
                await InsertIntoAuditLog(
                    tableName: "ShiftAdjust",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmpId: {entityToSave.EmpId ?? "N/A"} | FromDate: {entityToSave.FromDate.ToShortDateString()} | ToDate: {entityToSave.ToDate.ToShortDateString()}"
                );

                return Ok(new { error = false, message = isUpdate ? "Updated successfully" : "Saved successfully" });
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Function to delete a shift adjustment by its ID
        


        [HttpDelete]
        [AllowAnonymous]
        public async Task<IActionResult> ShiftAdjustDelete(string shiftleaveid, CancellationToken token)
        {
            try
            {
                // Fetch the existing shift adjustment for audit
                var existingShiftAdjust = await _unitOfWork.shiftAdjustRepository.GetByIdAsync(shiftleaveid, token);
                if (existingShiftAdjust == null)
                {
                    return NotFound(new { success = "0", msg = "Shift adjustment not found" });
                }

                // Audit logging setup
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = JsonSerializer.Deserialize<ShiftAdjust>(
                    JsonSerializer.Serialize(existingShiftAdjust, jsonOptions), jsonOptions
                );

                
                await _unitOfWork.shiftAdjustRepository.RemoveAsync(shiftleaveid);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "ShiftAdjust",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"ShiftAdjustId: {shiftleaveid} | EmpId: {existingShiftAdjust.EmpId ?? "N/A"} | FromDate: {existingShiftAdjust.FromDate.ToShortDateString() ?? "N/A"}"
                );

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        // Function to delete multiple shift adjustments by their IDs
        //[HttpPost]
        //public async Task<IActionResult> DeleteShiftAdjustments([FromBody] List<string> shiftAdjustIds, CancellationToken cancellationToken)
        //{
        //    if (shiftAdjustIds == null || shiftAdjustIds.Count == 0)
        //    {
        //        return BadRequest("No leave adjustment IDs provided.");
        //    }

        //    try
        //    {
        //        foreach (var id in shiftAdjustIds)
        //        {
        //            await _unitOfWork.shiftAdjustRepository.RemoveAsync(id);
        //        }

        //        await _unitOfWork.SaveAsync(cancellationToken);

        //        return Ok(new { success = true, message = $"{shiftAdjustIds.Count} leave adjustments deleted successfully." });
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}


        [HttpPost]
        public async Task<IActionResult> DeleteShiftAdjustments([FromBody] List<string> shiftAdjustIds, CancellationToken cancellationToken)
        {
            if (shiftAdjustIds == null || shiftAdjustIds.Count == 0)
            {
                return BadRequest("No leave adjustment IDs provided.");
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

                // old values capture 
                var existingAdjustments = new List<ShiftAdjust>();
                foreach (var id in shiftAdjustIds)
                {
                    var existing = await _unitOfWork.shiftAdjustRepository.GetByIdAsync(id, cancellationToken);
                    if (existing != null)
                    {
                        existingAdjustments.Add(existing);
                    }
                }

                object? oldDetached = null;
                if (existingAdjustments.Any())
                {
                    oldDetached = existingAdjustments.Select(sa => JsonSerializer.Deserialize<ShiftAdjust>(
                        JsonSerializer.Serialize(sa, jsonOptions), jsonOptions
                    )).ToList();
                }

                
                foreach (var id in shiftAdjustIds)
                {
                    await _unitOfWork.shiftAdjustRepository.RemoveAsync(id);
                }

                await _unitOfWork.SaveAsync(cancellationToken);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "ShiftAdjust",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"ShiftAdjustIds Count: {shiftAdjustIds.Count} | CompanyId: {User.GetCompanyId() ?? "N/A"}"
                );

                return Ok(new { success = true, message = $"{shiftAdjustIds.Count} leave adjustments deleted successfully." });
            }
            catch (Exception)
            {
                throw;
            }
        }
        // Action method to get a paginated list of employees and their weekdays data with optional filters
        [HttpGet]
        public async Task<IActionResult> GetEmployeeListWithWeekdays(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 0, string searchquery = "", string filterData = null, string isActive = "")
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No Company ID found for the current user.",
                        data = new List<object>(),
                        last_page = 0,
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
                        return BadRequest(new
                        {
                            success = false,
                            message = "Invalid filter format: " + ex.Message
                        });
                    }
                }

                // Fetch filtered data
                var employeeList = await _unitOfWork.empweekdaysRepository.GetEmployeeListWithWeekdaysAsync(
                    searchquery,
                    companyId,
                    token,
                    page,
                    (int)size,
                    filters,
                    isActive);  // Pass filters to repository

                employeeList ??= new List<EmpListResponseWithWeekdaysDTO>(); // Ensure it's never null

                // Calculate total record count with filters applied
                var totalRecordCount = await _unitOfWork.employeeRepository.GetTotalRecordCountAsync(
                    searchquery,
                    companyId,
                    token,
                    filters,
                    isActive);  // Pass filters to count method as well

                int pageCount = size == 0? 1 : (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Ok(new
                {
                    success = true,
                    data = employeeList,
                    last_page = pageCount,
                    totalRecordCount,
                    pageCount
                });
            }
            catch (Exception ex)
            {
                // Log the exception here
                Console.WriteLine("Error processing employee list: " + ex.Message);
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while fetching employee data.",
                    data = new List<object>(),
                    last_page = 0,
                    totalRecordCount = 0,
                    pageCount = 0
                });
            }
        }

        //Action method for Shift Adjustments end

        ///Keeping this commented code for Borhan for his approval process integration
        //Action method For Leaveable Action method start

        //[HttpPost]
        //public async Task<IActionResult> SaveEmployeeLeaveable([FromForm] List<EmpLeaveAvailDto> model, CancellationToken token)
        //{
        //    if (model == null || !model.Any())
        //    {
        //        return BadRequest(new { error = true, message = "Invalid leave data" });
        //    }

        //    foreach (var leaveDto in model)
        //    {
        //        leaveDto.LeaveStatus = Core.Enums.Status.Request;

        //        // Check for overlapping leave dates
        //        bool isOverlapping = await _unitOfWork.empLeaveableRepository.ExistsInDateRangeAsync(
        //            leaveDto.EmployeeId, leaveDto.FromDate, leaveDto.ToDate, leaveDto.Id);

        //        if (isOverlapping)
        //        {
        //            var empName = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
        //                selector: u => u.FirstName + " " + u.LastName, // Combine FirstName and LastName
        //                predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
        //                token: token // Pass the cancellation token
        //            );

        //            return BadRequest(new
        //            {
        //                error = true,
        //                message = $"Leave period overlaps with an existing leave for Employee: {empName}."
        //            });
        //        }

        //        if (!string.IsNullOrEmpty(leaveDto.Id))
        //        {
        //            // Update existing leave record
        //            var existingLeave = await _unitOfWork.empLeaveableRepository.GetByIdAsync(leaveDto.Id, token);
        //            if (existingLeave == null)
        //            {
        //                return NotFound(new { error = true, message = $"Leave record with Id {leaveDto.Id} not found." });
        //            }

        //            // Handle file attachment update
        //            if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
        //            {
        //                // Delete the old file if it exists
        //                if (!string.IsNullOrEmpty(existingLeave.AttachDocument))
        //                {
        //                    _fileService.DeleteFile(existingLeave.AttachDocument);
        //                }

        //                // Save the new file
        //                var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
        //                existingLeave.AttachDocument = filePath;
        //            }

        //            // Update other properties
        //            existingLeave.TotalDays = leaveDto.TotalDays;
        //            existingLeave.LeaveTypeId = leaveDto.LeaveTypeId;
        //            existingLeave.FromDate = leaveDto.FromDate;
        //            existingLeave.ToDate = leaveDto.ToDate;
        //            existingLeave.Remarks = leaveDto.Remarks;
        //            existingLeave.Option = leaveDto.Option;
        //        }
        //        else
        //        {
        //            // Create new leave record
        //            var newLeave = leaveDto.Adapt<EmpLeaveAvail>();
        //            newLeave.Id = Guid.NewGuid().ToString();
        //            newLeave.IsDelete = false;

        //            if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
        //            {
        //                // Save the attached file
        //                var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
        //                newLeave.AttachDocument = filePath;
        //            }

        //            await _unitOfWork.empLeaveableRepository.AddAsync(newLeave);
        //        }
        //    }

        //    // Save changes to the database
        //    await _unitOfWork.Save(token);

        //    return Ok(new
        //    {
        //        error = false,
        //        message = "Leave records processed successfully."
        //    });
        //}

        //Code comment and bacupby borhan 

        //[HttpPost]
        //public async Task<IActionResult> SaveEmployeeLeaveable([FromForm] List<EmpLeaveAvailDto> model, CancellationToken token)
        //{
        //    if (model == null || !model.Any())
        //    {
        //        return BadRequest(new { error = true, message = "Invalid leave data" });
        //    }

        //    // Validate all leave requests for overlaps
        //    foreach (var leaveDto in model)
        //    {
        //        bool isOverlapping = await _unitOfWork.empLeaveableRepository.ExistsInDateRangeAsync(
        //            leaveDto.EmployeeId, leaveDto.FromDate, leaveDto.ToDate, leaveDto.Id);

        //        if (isOverlapping)
        //        {
        //            var empName = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
        //                selector: u => u.FirstName + " " + u.LastName,
        //                predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
        //                token: token
        //            );

        //            return BadRequest(new
        //            {
        //                error = true,
        //                message = $"Leave period overlaps with an existing leave for Employee: {empName}."
        //            });
        //        }
        //    }

        //    Dictionary<string, List<ApprovalData>> approvalsByApprover = new Dictionary<string, List<ApprovalData>>();

        //    foreach (var leaveDto in model)
        //    {
        //        var employee = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
        //            predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
        //            selector: u => new
        //            {
        //                u.DepartmentId,
        //                u.DesignationId,
        //                u.SectionId,
        //                u.LineId,
        //                u.FloorId,
        //                u.UnitId
        //            },
        //            token: token
        //        );

        //        if (employee == null)
        //        {
        //            return NotFound(new { error = true, message = $"Employee with ID {leaveDto.EmployeeId} not found." });
        //        }

        //        var approvalLevels = await _unitOfWork.approvalLevelRepository
        //            .GetApprovalLevelsByTypeAndCompanyId("Leave Request", leaveDto.CompanyId, token);

        //        string leaveRequestId;
        //        bool hasApprovalLevels = approvalLevels != null && approvalLevels.Any();

        //        if (!string.IsNullOrEmpty(leaveDto.Id))
        //        {
        //            var existingLeave = await _unitOfWork.empLeaveableRepository.GetByIdAsync(leaveDto.Id, token);
        //            if (existingLeave == null)
        //            {
        //                return NotFound(new { error = true, message = $"Leave record with Id {leaveDto.Id} not found." });
        //            }

        //            if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
        //            {
        //                if (!string.IsNullOrEmpty(existingLeave.AttachDocument))
        //                {
        //                    _fileService.DeleteFile(existingLeave.AttachDocument);
        //                }
        //                var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
        //                existingLeave.AttachDocument = filePath;
        //            }

        //            existingLeave.TotalDays = leaveDto.TotalDays;
        //            existingLeave.LeaveTypeId = leaveDto.LeaveTypeId;
        //            existingLeave.FromDate = leaveDto.FromDate;
        //            existingLeave.ToDate = leaveDto.ToDate;
        //            existingLeave.Remarks = leaveDto.Remarks;
        //            existingLeave.Option = leaveDto.Option;
        //            existingLeave.ReplaceDate = leaveDto.ReplaceDate;
        //            leaveRequestId = existingLeave.Id;
        //        }
        //        else
        //        {
        //            var newLeave = leaveDto.Adapt<EmpLeaveAvail>();
        //            leaveRequestId = Guid.NewGuid().ToString();
        //            newLeave.Id = leaveRequestId;
        //            newLeave.IsDelete = false;

        //            if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
        //            {
        //                var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
        //                newLeave.AttachDocument = filePath;
        //            }

        //            // Approval logic
        //            List<ApprovalData> currentLeaveApprovals = new List<ApprovalData>();

        //            if (hasApprovalLevels)
        //            {
        //                foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Leave Request"))
        //                {
        //                    var associatedType = level.AssociatedType ?? string.Empty;
        //                    bool isMatching = false;

        //                    switch (associatedType)
        //                    {
        //                        case "All":
        //                            isMatching = true;
        //                            break;

        //                        case "Department":
        //                            isMatching = level.AssociatedId == employee.DepartmentId;
        //                            break;

        //                        case "Designation":
        //                            isMatching = level.AssociatedId == employee.DesignationId;
        //                            break;

        //                        case "Section":
        //                            isMatching = level.AssociatedId == employee.SectionId;
        //                            break;

        //                        case "Line":
        //                            isMatching = level.AssociatedId == employee.LineId;
        //                            break;

        //                        case "Unit":
        //                            isMatching = level.AssociatedId == employee.UnitId;
        //                            break;

        //                        case "Floor":
        //                            isMatching = level.AssociatedId == employee.FloorId;
        //                            break;

        //                        default:
        //                            isMatching = false;
        //                            break;
        //                    }

        //                    if (isMatching)
        //                    {
        //                        var approval = new ApprovalData
        //                        {
        //                            Id = Guid.NewGuid().ToString(),
        //                            ApprovalType = level.ApprovalType,
        //                            ApprovaerID = level.ApproverId,
        //                            Status = Core.Enums.Status.Pending,
        //                            tblvalueid = leaveRequestId,
        //                            CompanyId = leaveDto.CompanyId,
        //                            CreatedByUserId = leaveDto.CreatedByUserId
        //                        };

        //                        currentLeaveApprovals.Add(approval);

        //                        if (!approvalsByApprover.ContainsKey(level.ApproverId))
        //                        {
        //                            approvalsByApprover[level.ApproverId] = new List<ApprovalData>();
        //                        }
        //                        approvalsByApprover[level.ApproverId].Add(approval);
        //                    }
        //                }

        //                if (currentLeaveApprovals.Any())
        //                {
        //                    await _unitOfWork.approvalDataReposiotry.AddRangeAsync(currentLeaveApprovals);
        //                }
        //            }

        //            // Set leave status based on whether approval data was actually created
        //            bool hasApprovalData = currentLeaveApprovals.Any();
        //            newLeave.LeaveStatus = hasApprovalData ? Core.Enums.Status.NotStarted : Core.Enums.Status.Request;

        //            // Save the new leave
        //            await _unitOfWork.empLeaveableRepository.AddAsync(newLeave);

        //            await SendLeaveRequestEmailsAsync(leaveDto, currentLeaveApprovals, employee, leaveRequestId, approvalLevels, hasApprovalData, token);
        //        }
        //    }

        //    await _unitOfWork.Save(token);

        //    return Ok(new
        //    {
        //        error = false,
        //        message = "Leave records processed successfully."
        //    });
        //}

        //private async Task SendLeaveRequestEmailsAsync(EmpLeaveAvailDto leaveDto, List<ApprovalData> approvalDataList, dynamic employee, string leaveRequestId, IEnumerable<ApprovalLevelDto> approvalLevels, bool hasApprovalData, CancellationToken token)
        //{
        //    var companyId = User.GetCompanyId();
        //    if (string.IsNullOrEmpty(companyId))
        //    {
        //        Console.WriteLine("❌ Company ID not found in user claims.");
        //        return;
        //    }

        //    // Get employee details for reference in emails
        //    var employeeDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leaveDto.EmployeeId, token);
        //    if (employeeDetails == null)
        //    {
        //        Console.WriteLine($"❌ Failed to fetch employee details for ID: {leaveDto.EmployeeId}");
        //        return;
        //    }

        //    var department = await _unitOfWork.departmentRepository.GetByIdAsync(employee.DepartmentId, token);
        //    var designation = await _unitOfWork.designationRepository.GetByIdAsync(employee.DesignationId, token);
        //    var leavename = await _unitOfWork.leaveRepository.GetByIdAsync(leaveDto.LeaveTypeId, token);

        //    // Fetch desk look-after employee details, if specified
        //    string deskLookAfterInfo = "None";
        //    if (!string.IsNullOrEmpty(leaveDto.DeskLookByEmployeeId))
        //    {
        //        var deskLookAfterDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leaveDto.DeskLookByEmployeeId, token);
        //        if (deskLookAfterDetails != null)
        //        {
        //            deskLookAfterInfo = $"{deskLookAfterDetails.FirstName} {deskLookAfterDetails.LastName} ({deskLookAfterDetails.EmployeeCode})";
        //        }
        //        else
        //        {
        //            Console.WriteLine($"❌ Failed to fetch desk look-after employee details for ID: {leaveDto.DeskLookByEmployeeId}");
        //        }
        //    }

        //    // Generate base URL dynamically
        //    string baseUrl = $"{Request.Scheme}://{Request.Host}";

        //    // 1. Send email to level 1 approver(s) if approval data was actually created
        //    if (approvalDataList.Any())
        //    {
        //        var levelOneApprovals = approvalDataList
        //            .Join(approvalLevels,
        //                ad => ad.ApprovaerID,
        //                al => al.ApproverId,
        //                (ad, al) => new { ApprovalData = ad, ApprovalLevel = al })
        //            .Where(x => x.ApprovalLevel.LevelOrder == 1 && IsMatchingAssociatedId(x.ApprovalLevel, employee))
        //            .Select(x => new { x.ApprovalData, x.ApprovalLevel });

        //        if (!levelOneApprovals.Any())
        //        {
        //            Console.WriteLine("✅ No level 1 approvers found with matching AssociatedId for this leave request.");
        //        }
        //        else
        //        {
        //            var approverGroups = levelOneApprovals.GroupBy(a => a.ApprovalData.ApprovaerID);

        //            foreach (var approverGroup in approverGroups)
        //            {
        //                var approverId = approverGroup.Key;
        //                var approverDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(approverId, token);

        //                if (approverDetails == null)
        //                {
        //                    Console.WriteLine($"❌ Failed to fetch approver details for ID: {approverId}");
        //                    continue;
        //                }

        //                if (string.IsNullOrEmpty(approverDetails.PrimaryEmail))
        //                {
        //                    Console.WriteLine($"❌ Approver {approverDetails.FirstName} {approverDetails.LastName} has no primary email.");
        //                    continue;
        //                }

        //                // Get first approval level for query parameters
        //                var firstApprovalLevel = approverGroup.First().ApprovalLevel;

        //                // Generate approval link for approver
        //                string approverLink = Url.Action("ApprovingList", "Administration", new
        //                {
        //                    type = firstApprovalLevel.ApprovalType,
        //                    associateType = firstApprovalLevel.AssociatedType,
        //                    associateId = firstApprovalLevel.AssociatedId,
        //                    associateName = firstApprovalLevel.AssociatedName
        //                }, protocol: null); // Relative URL

        //                approverLink = $"{baseUrl.TrimEnd('/')}{approverLink}";

        //                string approverSubject = "Leave Approval Request - Action Required";

        //                StringBuilder approverMessageBuilder = new StringBuilder();
        //                approverMessageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
        //                approverMessageBuilder.AppendLine($"<p>Dear {approverDetails.FirstName},</p>");
        //                approverMessageBuilder.AppendLine("<p>The following leave request requires your approval:</p>");
        //                approverMessageBuilder.AppendLine("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse;'>");
        //                approverMessageBuilder.AppendLine("<tr><th>Employee</th><th>Leave Type</th><th>From Date</th><th>To Date</th><th>Days</th><th>Desk Look-After</th><th>Remarks</th></tr>");
        //                approverMessageBuilder.AppendLine("<tr>");
        //                approverMessageBuilder.AppendLine($"<td>{employeeDetails.FirstName} {employeeDetails.LastName} ({employeeDetails.EmployeeCode})</td>");
        //                approverMessageBuilder.AppendLine($"<td>{leavename?.LeaveName ?? "N/A"}</td>");
        //                approverMessageBuilder.AppendLine($"<td>{leaveDto.FromDate:dd MMM yyyy}</td>");
        //                approverMessageBuilder.AppendLine($"<td>{leaveDto.ToDate:dd MMM yyyy}</td>");
        //                approverMessageBuilder.AppendLine($"<td>{leaveDto.TotalDays}</td>");
        //                approverMessageBuilder.AppendLine($"<td>{deskLookAfterInfo}</td>");
        //                approverMessageBuilder.AppendLine($"<td>{leaveDto.Remarks ?? "None"}</td>");
        //                approverMessageBuilder.AppendLine("</tr>");
        //                approverMessageBuilder.AppendLine("</table>");
        //                approverMessageBuilder.AppendLine("<p><strong>Employee Details:</strong></p>");
        //                approverMessageBuilder.AppendLine("<ul>");
        //                approverMessageBuilder.AppendLine($"<li>Department: {department?.DeptName ?? "N/A"}</li>");
        //                approverMessageBuilder.AppendLine($"<li>Designation: {designation?.DesigName ?? "N/A"}</li>");
        //                approverMessageBuilder.AppendLine("</ul>");
        //                approverMessageBuilder.AppendLine("<p><strong>Action Required:</strong></p>");
        //                approverMessageBuilder.AppendLine("<p>Please log in to the System to approve or reject this request.</p>");
        //                approverMessageBuilder.AppendLine($"<p><a href='{approverLink}'>Approve or Reject</a></p>");
        //                approverMessageBuilder.AppendLine("<p>This is a system generated email. Please contact your reporting manager or HR team for any questions</p>");
        //                approverMessageBuilder.AppendLine("</div>");

        //                try
        //                {
        //                    await _emailComService.SendEmailFromCompanyAsync(companyId, approverDetails.PrimaryEmail, approverSubject, approverMessageBuilder.ToString());
        //                    Console.WriteLine($"✅ Email sent to approver {approverDetails.FirstName} {approverDetails.LastName}.");
        //                }
        //                catch (Exception ex)
        //                {
        //                    Console.WriteLine($"❌ Failed to send email to approver: {ex.Message}");
        //                }
        //            }
        //        }
        //    }

        //    // 2. Send email to the employee who requested the leave
        //    if (!string.IsNullOrEmpty(employeeDetails.PrimaryEmail))
        //    {
        //        string employeeSubject = "Leave Request Submitted";

        //        StringBuilder employeeMessageBuilder = new StringBuilder();
        //        employeeMessageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
        //        employeeMessageBuilder.AppendLine($"<p>Dear {employeeDetails.FirstName},</p>");
        //        employeeMessageBuilder.AppendLine("<p>Your leave request has been successfully submitted and is awaiting approval.</p>");
        //        employeeMessageBuilder.AppendLine("<p><strong>Leave Details:</strong></p>");
        //        employeeMessageBuilder.AppendLine("<ul>");
        //        employeeMessageBuilder.AppendLine($"<li>Leave Type: {leavename?.LeaveName ?? "N/A"}</li>");
        //        employeeMessageBuilder.AppendLine($"<li>From Date: {leaveDto.FromDate:dd MMM yyyy}</li>");
        //        employeeMessageBuilder.AppendLine($"<li>To Date: {leaveDto.ToDate:dd MMM yyyy}</li>");
        //        employeeMessageBuilder.AppendLine($"<li>Total Days: {leaveDto.TotalDays}</li>");
        //        employeeMessageBuilder.AppendLine($"<li>Desk Look-After: {deskLookAfterInfo}</li>");
        //        employeeMessageBuilder.AppendLine($"<li>Remarks: {leaveDto.Remarks ?? "None"}</li>");
        //        employeeMessageBuilder.AppendLine("</ul>");
        //        employeeMessageBuilder.AppendLine("<p>You can check the status of your request in the System.</p>");
        //        employeeMessageBuilder.AppendLine("<p>This is a system generated email. Please contact your reporting manager or HR team for any questions</p>");
        //        employeeMessageBuilder.AppendLine("</div>");

        //        try
        //        {
        //            await _emailComService.SendEmailFromCompanyAsync(companyId, employeeDetails.PrimaryEmail, employeeSubject, employeeMessageBuilder.ToString());
        //            Console.WriteLine($"✅ Email sent to employee {employeeDetails.FirstName} {employeeDetails.LastName}.");
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"❌ Failed to send email to employee: {ex.Message}");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine($"❌ Employee {employeeDetails.FirstName} {employeeDetails.LastName} has no primary email.");
        //    }

        //    // 3. Send email to all HRs associated with the employee
        //    var hrMappings = await _unitOfWork.empHrMailRepository.GetByEmployeeIdAsync(leaveDto.EmployeeId, token);
        //    if (hrMappings == null || !hrMappings.Any())
        //    {
        //        Console.WriteLine($"✅ No HRs found for employee ID: {leaveDto.EmployeeId}");
        //        return;
        //    }

        //    foreach (var hrMapping in hrMappings)
        //    {
        //        var hrDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(hrMapping.HRId, token);
        //        if (hrDetails == null)
        //        {
        //            Console.WriteLine($"❌ Failed to fetch HR details for ID: {hrMapping.HRId}");
        //            continue;
        //        }

        //        if (string.IsNullOrEmpty(hrDetails.PrimaryEmail))
        //        {
        //            Console.WriteLine($"❌ HR {hrDetails.FirstName} {hrDetails.LastName} has no primary email.");
        //            continue;
        //        }

        //        // Fixed: HR email type based on hasApprovalData (whether data was inserted in approvaldata table)
        //        string hrSubject = hasApprovalData
        //            ? "Leave Request Notification"
        //            : "Leave Request - Action Required";

        //        StringBuilder hrMessageBuilder = new StringBuilder();
        //        hrMessageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
        //        hrMessageBuilder.AppendLine($"<p>Dear {hrDetails.FirstName},</p>");
        //        hrMessageBuilder.AppendLine(hasApprovalData
        //            ? "<p>A new leave request has been submitted for your information.</p>"
        //            : "<p>A new leave request has been submitted and requires your action.</p>");
        //        hrMessageBuilder.AppendLine("<p><strong>Leave Details:</strong></p>");
        //        hrMessageBuilder.AppendLine("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse;'>");
        //        hrMessageBuilder.AppendLine("<tr><th>Employee</th><th>Leave Type</th><th>From Date</th><th>To Date</th><th>Days</th><th>Desk Look-After</th><th>Remarks</th></tr>");
        //        hrMessageBuilder.AppendLine("<tr>");
        //        hrMessageBuilder.AppendLine($"<td>{employeeDetails.FirstName} {employeeDetails.LastName} ({employeeDetails.EmployeeCode})</td>");
        //        hrMessageBuilder.AppendLine($"<td>{leavename?.LeaveName ?? "N/A"}</td>");
        //        hrMessageBuilder.AppendLine($"<td>{leaveDto.FromDate:dd MMM yyyy}</td>");
        //        hrMessageBuilder.AppendLine($"<td>{leaveDto.ToDate:dd MMM yyyy}</td>");
        //        hrMessageBuilder.AppendLine($"<td>{leaveDto.TotalDays}</td>");
        //        hrMessageBuilder.AppendLine($"<td>{deskLookAfterInfo}</td>");
        //        hrMessageBuilder.AppendLine($"<td>{leaveDto.Remarks ?? "None"}</td>");
        //        hrMessageBuilder.AppendLine("</tr>");
        //        hrMessageBuilder.AppendLine("</table>");
        //        hrMessageBuilder.AppendLine("<p><strong>Employee Details:</strong></p>");
        //        hrMessageBuilder.AppendLine("<ul>");
        //        hrMessageBuilder.AppendLine($"<li>Department: {department?.DeptName ?? "N/A"}</li>");
        //        hrMessageBuilder.AppendLine($"<li>Designation: {designation?.DesigName ?? "N/A"}</li>");
        //        hrMessageBuilder.AppendLine("</ul>");

        //        // Fixed: Different content based on hasApprovalData (whether data was inserted in approvaldata table)
        //        if (!hasApprovalData)
        //        {
        //            // Action type mail - HR needs to take action (no approval data inserted)
        //            string hrLink = Url.Action("Leaves", "Attendance", null, protocol: null); // Relative URL
        //            hrLink = $"{baseUrl.TrimEnd('/')}{hrLink}";
        //            hrMessageBuilder.AppendLine("<p><strong>Action Required:</strong></p>");
        //            hrMessageBuilder.AppendLine("<p>Please log in to the System to approve or reject this request.</p>");
        //            hrMessageBuilder.AppendLine($"<p><a href='{hrLink}'>Approve or Reject</a></p>");
        //        }
        //        else
        //        {
        //            // Notify type mail - HR just needs to be informed (approval data was inserted)
        //            hrMessageBuilder.AppendLine("<p><strong>Note:</strong> This is a notification for your information only. The request will go through the approval workflow.</p>");
        //        }

        //        hrMessageBuilder.AppendLine("<p>This is a system generated email.</p>");
        //        hrMessageBuilder.AppendLine("</div>");

        //        try
        //        {
        //            await _emailComService.SendEmailFromCompanyAsync(companyId, hrDetails.PrimaryEmail, hrSubject, hrMessageBuilder.ToString());
        //            Console.WriteLine($"✅ Email sent to HR {hrDetails.FirstName} {hrDetails.LastName}.");
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"❌ Failed to send email to HR: {ex.Message}");
        //        }
        //    }
        //}

        //private bool IsMatchingAssociatedId(ApprovalLevelDto approvalLevel, dynamic employee)
        //{
        //    var associatedType = approvalLevel.AssociatedType ?? string.Empty;
        //    bool isMatching = false;

        //    switch (associatedType)
        //    {
        //        case "All":
        //            isMatching = true;
        //            break;

        //        case "Department":
        //            isMatching = approvalLevel.AssociatedId == employee.DepartmentId;
        //            break;

        //        case "Designation":
        //            isMatching = approvalLevel.AssociatedId == employee.DesignationId;
        //            break;

        //        case "Section":
        //            isMatching = approvalLevel.AssociatedId == employee.SectionId;
        //            break;

        //        case "Line":
        //            isMatching = approvalLevel.AssociatedId == employee.LineId;
        //            break;

        //        case "Unit":
        //            isMatching = approvalLevel.AssociatedId == employee.UnitId;
        //            break;

        //        case "Floor":
        //            isMatching = approvalLevel.AssociatedId == employee.FloorId;
        //            break;

        //        default:
        //            isMatching = false;
        //            break;
        //    }

        //    return isMatching;
        //}


        [HttpPost]
        public async Task<IActionResult> SaveEmployeeLeaveable([FromForm] List<EmpLeaveAvailDto> model, CancellationToken token)
        {
            if (model == null || !model.Any())
            {
                return BadRequest(new { error = true, message = "Invalid leave data" });
            }

            // Validate all leave requests for overlaps
            foreach (var leaveDto in model)
            {
                var empName = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                    selector: u => u.FirstName + " " + u.LastName,
                    predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
                    token: token
                );

                int currentYear = DateTime.UtcNow.Year;
                if (leaveDto.FromDate.Year != currentYear)
                {
                    return BadRequest(new
                    {
                        error = true,
                        message = $"Leave start date is not within the current year for Employee: {empName}."
                    });
                }
                else if (leaveDto.ToDate.Year != currentYear)
                {
                    return BadRequest(new
                    {
                        error = true,
                        message = $"Leave end date is not within the current year for Employee: {empName}."
                    });
                }

                bool isOverlapping = await _unitOfWork.empLeaveableRepository.ExistsInDateRangeAsync(
                    leaveDto.EmployeeId, leaveDto.FromDate, leaveDto.ToDate, leaveDto.Id);

                if (isOverlapping)
                {
                    return BadRequest(new
                    {
                        error = true,
                        message = $"Leave period overlaps with an existing leave for Employee: {empName}."
                    });
                }
            }

            Dictionary<string, List<ApprovalData>> approvalsByApprover = new Dictionary<string, List<ApprovalData>>();

            foreach (var leaveDto in model)
            {
                // Fetch approval levels from SubApprovalLevel for the specific employee
                var approvalLevels = await _unitOfWork.subapprovalLevelRepository
                    .GetSubApprovalLevelsByTypeAndEmployeeId("Leave Request", leaveDto.EmployeeId, leaveDto.CompanyId, token);

                string leaveRequestId;
                bool hasApprovalLevels = approvalLevels != null && approvalLevels.Any();

                if (!string.IsNullOrEmpty(leaveDto.Id))
                {
                    var existingLeave = await _unitOfWork.empLeaveableRepository.GetByIdAsync(leaveDto.Id, token);
                    if (existingLeave == null)
                    {
                        return NotFound(new { error = true, message = $"Leave record with Id {leaveDto.Id} not found." });
                    }

                    if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(existingLeave.AttachDocument))
                        {
                            _fileService.DeleteFile(existingLeave.AttachDocument);
                        }
                        var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
                        existingLeave.AttachDocument = filePath;
                    }

                    existingLeave.TotalDays = leaveDto.TotalDays;
                    existingLeave.LeaveTypeId = leaveDto.LeaveTypeId;
                    existingLeave.FromDate = leaveDto.FromDate;
                    existingLeave.ToDate = leaveDto.ToDate;
                    existingLeave.Remarks = leaveDto.Remarks;
                    existingLeave.Option = leaveDto.Option;
                    existingLeave.ReplaceDate = leaveDto.ReplaceDate;
                    leaveRequestId = existingLeave.Id;
                }
                else
                {
                    var newLeave = leaveDto.Adapt<EmpLeaveAvail>();
                    leaveRequestId = Guid.NewGuid().ToString();
                    newLeave.Id = leaveRequestId;
                    newLeave.IsDelete = false;

                    if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
                    {
                        var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
                        newLeave.AttachDocument = filePath;
                    }

                    // Approval logic
                    List<ApprovalData> currentLeaveApprovals = new List<ApprovalData>();

                    if (hasApprovalLevels)
                    {
                        foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Leave Request"))
                        {
                            var approval = new ApprovalData
                            {
                                Id = Guid.NewGuid().ToString(),
                                ApprovalType = level.ApprovalType,
                                ApprovaerID = level.ApproverId,
                                Status = Core.Enums.Status.Pending,
                                LevelOrder = level.LevelOrder,
                                tblvalueid = leaveRequestId,
                                CompanyId = leaveDto.CompanyId,
                                CreatedByUserId = leaveDto.UserId
                            };

                            currentLeaveApprovals.Add(approval);

                            if (!approvalsByApprover.ContainsKey(level.ApproverId))
                            {
                                approvalsByApprover[level.ApproverId] = new List<ApprovalData>();
                            }
                            approvalsByApprover[level.ApproverId].Add(approval);
                        }

                        if (currentLeaveApprovals.Any())
                        {
                            await _unitOfWork.approvalDataReposiotry.AddRangeAsync(currentLeaveApprovals);
                        }
                    }

                    // Set leave status based on whether approval data was actually created
                    bool hasApprovalData = currentLeaveApprovals.Any();
                    newLeave.LeaveStatus = hasApprovalData ? Core.Enums.Status.NotStarted : Core.Enums.Status.Request;

                    // Save the new leave
                    await _unitOfWork.empLeaveableRepository.AddAsync(newLeave);

                    await SendLeaveRequestEmailsAsync(leaveDto, currentLeaveApprovals, leaveRequestId, approvalLevels, hasApprovalData, token);
                }
            }

            await _unitOfWork.SaveAsync(token);

            return Ok(new
            {
                error = false,
                message = "Leave records processed successfully."
            });
        }

        private async Task SendLeaveRequestEmailsAsync(EmpLeaveAvailDto leaveDto, List<ApprovalData> approvalDataList, string leaveRequestId, IEnumerable<SubApprovalLevelDto> approvalLevels, bool hasApprovalData, CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                Console.WriteLine("❌ Company ID not found in user claims.");
                return;
            }

            // Get employee details for reference in emails
            var employeeDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leaveDto.EmployeeId, token);
            if (employeeDetails == null)
            {
                Console.WriteLine($"❌ Failed to fetch employee details for ID: {leaveDto.EmployeeId}");
                return;
            }

            var department = await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, token);
            var designation = await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, token);
            var leavename = await _unitOfWork.leaveRepository.GetByIdAsync(leaveDto.LeaveTypeId, token);

            // Fetch desk look-after employee details, if specified
            string deskLookAfterInfo = "None";
            if (!string.IsNullOrEmpty(leaveDto.DeskLookByEmployeeId))
            {
                var deskLookAfterDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leaveDto.DeskLookByEmployeeId, token);
                if (deskLookAfterDetails != null)
                {
                    deskLookAfterInfo = $"{deskLookAfterDetails.FirstName} {deskLookAfterDetails.LastName} ({deskLookAfterDetails.EmployeeCode})";
                }
                else
                {
                    Console.WriteLine($"❌ Failed to fetch desk look-after employee details for ID: {leaveDto.DeskLookByEmployeeId}");
                }
            }

            // Generate base URL dynamically
            string baseUrl = $"{Request.Scheme}://{Request.Host}";

            // 1. Send email to level 1 approver(s) if approval data was actually created
            if (approvalDataList.Any())
            {
                var levelOneApprovals = approvalDataList
                    .Join(approvalLevels,
                        ad => ad.ApprovaerID,
                        al => al.ApproverId,
                        (ad, al) => new { ApprovalData = ad, ApprovalLevel = al })
                    .Where(x => x.ApprovalLevel.LevelOrder == 1)
                    .Select(x => new { x.ApprovalData, x.ApprovalLevel });

                if (!levelOneApprovals.Any())
                {
                    Console.WriteLine("✅ No level 1 approvers found for this leave request.");
                }
                else
                {
                    var approverGroups = levelOneApprovals.GroupBy(a => a.ApprovalData.ApprovaerID);

                    foreach (var approverGroup in approverGroups)
                    {
                        var approverId = approverGroup.Key;
                        var approverDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(approverId, token);

                        if (approverDetails == null)
                        {
                            Console.WriteLine($"❌ Failed to fetch approver details for ID: {approverId}");
                            continue;
                        }

                        if (string.IsNullOrEmpty(approverDetails.PrimaryEmail))
                        {
                            Console.WriteLine($"❌ Approver {approverDetails.FirstName} {approverDetails.LastName} has no primary email.");
                            continue;
                        }

                        // Get first approval level for query parameters
                        var firstApprovalLevel = approverGroup.First().ApprovalLevel;

                        string approverLink = Url.Action("ApprovingList", "Administration", new
                        {
                            type = firstApprovalLevel.ApprovalType
                        }, protocol: null); // Relative URL

                        approverLink = $"{baseUrl.TrimEnd('/')}{approverLink}";

                        string approverSubject = "Leave Approval Request - Action Required";

                        StringBuilder approverMessageBuilder = new StringBuilder();
                        approverMessageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
                        approverMessageBuilder.AppendLine($"<p>Dear {approverDetails.FirstName},</p>");
                        approverMessageBuilder.AppendLine("<p>The following leave request requires your approval:</p>");
                        approverMessageBuilder.AppendLine("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse;'>");
                        approverMessageBuilder.AppendLine("<tr><th>Employee</th><th>Leave Type</th><th>From Date</th><th>To Date</th><th>Days</th><th>Desk Look-After</th><th>Remarks</th></tr>");
                        approverMessageBuilder.AppendLine("<tr>");
                        approverMessageBuilder.AppendLine($"<td>{employeeDetails.FirstName} {employeeDetails.LastName} ({employeeDetails.EmployeeCode})</td>");
                        approverMessageBuilder.AppendLine($"<td>{leavename?.LeaveName ?? "N/A"}</td>");
                        approverMessageBuilder.AppendLine($"<td>{leaveDto.FromDate:dd MMM yyyy}</td>");
                        approverMessageBuilder.AppendLine($"<td>{leaveDto.ToDate:dd MMM yyyy}</td>");
                        approverMessageBuilder.AppendLine($"<td>{leaveDto.TotalDays}</td>");
                        approverMessageBuilder.AppendLine($"<td>{deskLookAfterInfo}</td>");
                        approverMessageBuilder.AppendLine($"<td>{leaveDto.Remarks ?? "None"}</td>");
                        approverMessageBuilder.AppendLine("</tr>");
                        approverMessageBuilder.AppendLine("</table>");
                        approverMessageBuilder.AppendLine("<p><strong>Employee Details:</strong></p>");
                        approverMessageBuilder.AppendLine("<ul>");
                        approverMessageBuilder.AppendLine($"<li>Department: {department?.DeptName ?? "N/A"}</li>");
                        approverMessageBuilder.AppendLine($"<li>Designation: {designation?.DesigName ?? "N/A"}</li>");
                        approverMessageBuilder.AppendLine("</ul>");
                        approverMessageBuilder.AppendLine("<p><strong>Action Required:</strong></p>");
                        approverMessageBuilder.AppendLine("<p>Please log in to the System to approve or reject this request.</p>");
                        approverMessageBuilder.AppendLine($"<p><a href='{approverLink}'>Approve or Reject</a></p>");
                        approverMessageBuilder.AppendLine("<p>This is a system generated email. Please contact your reporting manager or HR team for any questions</p>");
                        approverMessageBuilder.AppendLine("</div>");

                        try
                        {
                           // await _emailComService.SendEmailFromCompanyAsync(companyId, approverDetails.PrimaryEmail, approverSubject, approverMessageBuilder.ToString());
                            await _emailComService.SendEmailFromCompanyAsync(companyId, approverDetails.PrimaryEmail, approverSubject, approverMessageBuilder.ToString());
                            Console.WriteLine($"✅ Email sent to approver {approverDetails.FirstName} {approverDetails.LastName}.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Failed to send email to approver: {ex.Message}");
                        }
                    }
                }
            }

            // 2. Send email to the employee who requested the leave
            if (!string.IsNullOrEmpty(employeeDetails.PrimaryEmail))
            {
                string employeeSubject = "Leave Request Submitted";

                StringBuilder employeeMessageBuilder = new StringBuilder();
                employeeMessageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
                employeeMessageBuilder.AppendLine($"<p>Dear {employeeDetails.FirstName},</p>");
                employeeMessageBuilder.AppendLine("<p>Your leave request has been successfully submitted and is awaiting approval.</p>");
                employeeMessageBuilder.AppendLine("<p><strong>Leave Details:</strong></p>");
                employeeMessageBuilder.AppendLine("<ul>");
                employeeMessageBuilder.AppendLine($"<li>Leave Type: {leavename?.LeaveName ?? "N/A"}</li>");
                employeeMessageBuilder.AppendLine($"<li>From Date: {leaveDto.FromDate:dd MMM yyyy}</li>");
                employeeMessageBuilder.AppendLine($"<li>To Date: {leaveDto.ToDate:dd MMM yyyy}</li>");
                employeeMessageBuilder.AppendLine($"<li>Total Days: {leaveDto.TotalDays}</li>");
                employeeMessageBuilder.AppendLine($"<li>Desk Look-After: {deskLookAfterInfo}</li>");
                employeeMessageBuilder.AppendLine($"<li>Remarks: {leaveDto.Remarks ?? "None"}</li>");
                employeeMessageBuilder.AppendLine("</ul>");
                employeeMessageBuilder.AppendLine("<p>You can check the status of your request in the System.</p>");
                employeeMessageBuilder.AppendLine("<p>This is a system generated email. Please contact your reporting manager or HR team for any questions</p>");
                employeeMessageBuilder.AppendLine("</div>");

                try
                {
                    await _emailComService.SendEmailFromCompanyAsync(companyId, employeeDetails.PrimaryEmail, employeeSubject, employeeMessageBuilder.ToString());
                    Console.WriteLine($"✅ Email sent to employee {employeeDetails.FirstName} {employeeDetails.LastName}.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to send email to employee: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"❌ Employee {employeeDetails.FirstName} {employeeDetails.LastName} has no primary email.");
            }

            // 3. Send email to all HRs associated with the employee
            var hrMappings = await _unitOfWork.empHrMailRepository.GetByEmployeeIdAsync(leaveDto.EmployeeId, token);
            if (hrMappings == null || !hrMappings.Any())
            {
                Console.WriteLine($"✅ No HRs found for employee ID: {leaveDto.EmployeeId}");
                return;
            }

            foreach (var hrMapping in hrMappings)
            {
                var hrDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(hrMapping.HRId, token);
                if (hrDetails == null)
                {
                    Console.WriteLine($"❌ Failed to fetch HR details for ID: {hrMapping.HRId}");
                    continue;
                }

                if (string.IsNullOrEmpty(hrDetails.PrimaryEmail))
                {
                    Console.WriteLine($"❌ HR {hrDetails.FirstName} {hrDetails.LastName} has no primary email.");
                    continue;
                }

                string hrSubject = hasApprovalData
                    ? "Leave Request Notification"
                    : "Leave Request - Action Required";

                StringBuilder hrMessageBuilder = new StringBuilder();
                hrMessageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
                hrMessageBuilder.AppendLine($"<p>Dear {hrDetails.FirstName},</p>");
                hrMessageBuilder.AppendLine(hasApprovalData
                    ? "<p>A new leave request has been submitted for your information.</p>"
                    : "<p>A new leave request has been submitted and requires your action.</p>");
                hrMessageBuilder.AppendLine("<p><strong>Leave Details:</strong></p>");
                hrMessageBuilder.AppendLine("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse;'>");
                hrMessageBuilder.AppendLine("<tr><th>Employee</th><th>Leave Type</th><th>From Date</th><th>To Date</th><th>Days</th><th>Desk Look-After</th><th>Remarks</th></tr>");
                hrMessageBuilder.AppendLine("<tr>");
                hrMessageBuilder.AppendLine($"<td>{employeeDetails.FirstName} {employeeDetails.LastName} ({employeeDetails.EmployeeCode})</td>");
                hrMessageBuilder.AppendLine($"<td>{leavename?.LeaveName ?? "N/A"}</td>");
                hrMessageBuilder.AppendLine($"<td>{leaveDto.FromDate:dd MMM yyyy}</td>");
                hrMessageBuilder.AppendLine($"<td>{leaveDto.ToDate:dd MMM yyyy}</td>");
                hrMessageBuilder.AppendLine($"<td>{leaveDto.TotalDays}</td>");
                hrMessageBuilder.AppendLine($"<td>{deskLookAfterInfo}</td>");
                hrMessageBuilder.AppendLine($"<td>{leaveDto.Remarks ?? "None"}</td>");
                hrMessageBuilder.AppendLine("</tr>");
                hrMessageBuilder.AppendLine("</table>");
                hrMessageBuilder.AppendLine("<p><strong>Employee Details:</strong></p>");
                hrMessageBuilder.AppendLine("<ul>");
                hrMessageBuilder.AppendLine($"<li>Department: {department?.DeptName ?? "N/A"}</li>");
                hrMessageBuilder.AppendLine($"<li>Designation: {designation?.DesigName ?? "N/A"}</li>");
                hrMessageBuilder.AppendLine("</ul>");

                if (!hasApprovalData)
                {
                    string hrLink = Url.Action("Leaves", "Attendance", null, protocol: null); // Relative URL
                    hrLink = $"{baseUrl.TrimEnd('/')}{hrLink}";
                    hrMessageBuilder.AppendLine("<p><strong>Action Required:</strong></p>");
                    hrMessageBuilder.AppendLine("<p>Please log in to the System to approve or reject this request.</p>");
                    hrMessageBuilder.AppendLine($"<p><a href='{hrLink}'>Approve or Reject</a></p>");
                }
                else
                {
                    hrMessageBuilder.AppendLine("<p><strong>Note:</strong> This is a notification for your information only. The request will go through the approval workflow.</p>");
                }

                hrMessageBuilder.AppendLine("<p>This is a system generated email.</p>");
                hrMessageBuilder.AppendLine("</div>");

                try
                {
                    await _emailComService.SendEmailFromCompanyAsync(companyId, hrDetails.PrimaryEmail, hrSubject, hrMessageBuilder.ToString());
                    Console.WriteLine($"✅ Email sent to HR {hrDetails.FirstName} {hrDetails.LastName}.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to send email to HR: {ex.Message}");
                }
            }
        }



        //[HttpGet]
        //public async Task<IActionResult> GetLeaveableById(string leaveableId, CancellationToken token)
        //{
        //    if (string.IsNullOrEmpty(leaveableId))
        //        return BadRequest(new { error = true, message = "Leaveable ID is required." });

        //    var leaveRecord = await _unitOfWork.empLeaveableRepository.GetLeaveableByIdAsync(leaveableId, token);

        //    if (leaveRecord == null)
        //        return NotFound(new { error = true, message = "Leave record not found." });

        //    return Ok(new
        //    {
        //        error = false,
        //        message = "Leave record retrieved successfully.",
        //        data = leaveRecord
        //    });
        //}


        [HttpGet]
        public async Task<IActionResult> ResendLeaveApprovalEmail(string leaveableId, CancellationToken token)
        {

            EmpLeaveAvailDto leaveDto = await _unitOfWork.empLeaveableRepository.GetLeaveableByIdAsync(leaveableId, token);
            if (leaveDto == null )
            {
                return BadRequest(new { error = true, message = "Invalid leave data" });
            }

           
                var empName = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                    selector: u => u.FirstName + " " + u.LastName,
                    predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
                    token: token
                );

                int currentYear = DateTime.UtcNow.Year;
                if (leaveDto.FromDate.Year != currentYear)
                {
                    return BadRequest(new
                    {
                        error = true,
                        message = $"Leave start date is not within the current year for Employee: {empName}."
                    });
                }
                else if (leaveDto.ToDate.Year != currentYear)
                {
                    return BadRequest(new
                    {
                        error = true,
                        message = $"Leave end date is not within the current year for Employee: {empName}."
                    });
                }

                bool isOverlapping = await _unitOfWork.empLeaveableRepository.ExistsInDateRangeAsync(
                    leaveDto.EmployeeId, leaveDto.FromDate, leaveDto.ToDate, leaveDto.Id);

                if (isOverlapping)
                {
                    return BadRequest(new
                    {
                        error = true,
                        message = $"Leave period overlaps with an existing leave for Employee: {empName}."
                    });
                }
            

            Dictionary<string, List<ApprovalData>> approvalsByApprover = new Dictionary<string, List<ApprovalData>>();

          
                // Fetch approval levels from SubApprovalLevel for the specific employee
                var approvalLevels = await _unitOfWork.subapprovalLevelRepository
                    .GetSubApprovalLevelsByTypeAndEmployeeId("Leave Request", leaveDto.EmployeeId, leaveDto.CompanyId, token);

                string leaveRequestId;
                bool hasApprovalLevels = approvalLevels != null && approvalLevels.Any();

                //if (!string.IsNullOrEmpty(leaveDto.Id))
                //{
                //    var existingLeave = await _unitOfWork.empLeaveableRepository.GetByIdAsync(leaveDto.Id, token);
                //    if (existingLeave == null)
                //    {
                //        return NotFound(new { error = true, message = $"Leave record with Id {leaveDto.Id} not found." });
                //    }

                //    if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
                //    {
                //        if (!string.IsNullOrEmpty(existingLeave.AttachDocument))
                //        {
                //            _fileService.DeleteFile(existingLeave.AttachDocument);
                //        }
                //        var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
                //        existingLeave.AttachDocument = filePath;
                //    }

                //    existingLeave.TotalDays = leaveDto.TotalDays;
                //    existingLeave.LeaveTypeId = leaveDto.LeaveTypeId;
                //    existingLeave.FromDate = leaveDto.FromDate;
                //    existingLeave.ToDate = leaveDto.ToDate;
                //    existingLeave.Remarks = leaveDto.Remarks;
                //    existingLeave.Option = leaveDto.Option;
                //    existingLeave.ReplaceDate = leaveDto.ReplaceDate;
                //    leaveRequestId = existingLeave.Id;
                //}
                //else
                //{
                    var newLeave = leaveDto.Adapt<EmpLeaveAvail>();
                    leaveRequestId = Guid.NewGuid().ToString();
                    newLeave.Id = leaveRequestId;
                    newLeave.IsDelete = false;

                    //if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
                    //{
                    //    var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
                    //    newLeave.AttachDocument = filePath;
                    //}

                    // Approval logic
                    List<ApprovalData> currentLeaveApprovals = new List<ApprovalData>();

                    if (hasApprovalLevels)
                    {
                        foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Leave Request"))
                        {
                            var approval = new ApprovalData
                            {
                                Id = Guid.NewGuid().ToString(),
                                ApprovalType = level.ApprovalType,
                                ApprovaerID = level.ApproverId,
                                Status = Core.Enums.Status.Pending,
                                LevelOrder = level.LevelOrder,
                                tblvalueid = leaveRequestId,
                                CompanyId = leaveDto.CompanyId,
                                CreatedByUserId = leaveDto.UserId
                            };

                            //currentLeaveApprovals.Add(approval);

                            if (!approvalsByApprover.ContainsKey(level.ApproverId))
                            {
                                approvalsByApprover[level.ApproverId] = new List<ApprovalData>();
                            }
                            //approvalsByApprover[level.ApproverId].Add(approval);
                        }

                        if (currentLeaveApprovals.Any())
                        {
                           // await _unitOfWork.approvalDataReposiotry.AddRangeAsync(currentLeaveApprovals);
                        }
                    }

                    // Set leave status based on whether approval data was actually created
                    bool hasApprovalData = currentLeaveApprovals.Any();
                    newLeave.LeaveStatus = hasApprovalData ? Core.Enums.Status.NotStarted : Core.Enums.Status.Request;

                    // Save the new leave
                   // await _unitOfWork.empLeaveableRepository.AddAsync(newLeave);

                    await SendLeaveRequestEmailsAsync(leaveDto, currentLeaveApprovals, leaveRequestId, approvalLevels, hasApprovalData, token);
                //}
            

           

            return Ok(new
            {
                error = false,
                message = "Leave records processed successfully."
            });
        }

        ////  for saving leave entry from excel file
        //[HttpPost]
        //public async Task<IActionResult> SaveEmployeeLeaveableFromExcel([FromForm] IFormFile excelFile, CancellationToken token)
        //{
        //    if (excelFile == null || excelFile.Length == 0)
        //    {
        //        return BadRequest(new { error = true, message = "Please select a valid Excel file" });
        //    }

        //    var allowedExtensions = new[] { ".xlsx", ".xls" };
        //    var fileExtension = Path.GetExtension(excelFile.FileName).ToLowerInvariant();
        //    if (!allowedExtensions.Contains(fileExtension))
        //    {
        //        return BadRequest(new { error = true, message = "Only Excel files (.xlsx, .xls) are allowed" });
        //    }

        //    try
        //    {
        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        //        List<EmpLeaveAvailDto> leaveDataList = new List<EmpLeaveAvailDto>();
        //        List<ExcelRowError> errors = new List<ExcelRowError>();
        //        var companyId = User.GetCompanyId();
        //        var userId = User.GetUserId();

        //        using (var stream = excelFile.OpenReadStream())
        //        using (var package = new ExcelPackage(stream))
        //        {
        //            var worksheet = package.Workbook.Worksheets.FirstOrDefault();
        //            if (worksheet == null)
        //                return BadRequest(new { error = true, message = "Excel file contains no worksheets" });

        //            var rowCount = worksheet.Dimension?.Rows ?? 0;
        //            if (rowCount <= 1)
        //                return BadRequest(new { error = true, message = "Excel file contains no data rows" });

        //            var allHolidays = await _unitOfWork.holidayRepository.GetAllAsync(token);
        //            var holidays = allHolidays.Where(h => h.CompanyId == companyId)
        //                .Select(h => new { h.FromDate, h.ToDate })
        //                .ToList();

        //            var rules = await _unitOfWork.attendanceAndLeaveSetupRepository.SingleOrDefaultAsync(
        //                predicate: l => l.CompanyId == companyId,
        //                selector: l => new { l.AbsentBeforeAfter, l.IsHolidaysExcluded, l.IsOffdaysExcluded },
        //                token: token
        //            );

        //            for (int row = 2; row <= rowCount; row++)
        //            {
        //                try
        //                {
        //                    var employeeCode = worksheet.Cells[row, 1].Value?.ToString()?.Trim();
        //                    var leaveTypeName = worksheet.Cells[row, 2].Value?.ToString()?.Trim();
        //                    var fromDateStr = worksheet.Cells[row, 3].Value?.ToString()?.Trim();
        //                    var toDateStr = worksheet.Cells[row, 4].Value?.ToString()?.Trim();
        //                    var totalDaysStr = worksheet.Cells[row, 5].Value?.ToString()?.Trim();
        //                    var remarks = worksheet.Cells[row, 6].Value?.ToString()?.Trim();
        //                    var option = worksheet.Cells[row, 7].Value?.ToString()?.Trim();
        //                    var hoursStr = worksheet.Cells[row, 8].Value?.ToString()?.Trim();
        //                    var deskLookupEmployeeCode = worksheet.Cells[row, 9].Value?.ToString()?.Trim();

        //                    if (string.IsNullOrEmpty(employeeCode) && string.IsNullOrEmpty(leaveTypeName))
        //                        continue;

        //                    if (string.IsNullOrEmpty(employeeCode))
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = "Employee Code is required" });
        //                        continue;
        //                    }

        //                    if (string.IsNullOrEmpty(leaveTypeName))
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = "Leave Type is required" });
        //                        continue;
        //                    }

        //                    var employee = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
        //                        predicate: e => e.EmployeeCode == employeeCode && e.CompanyId == companyId,
        //                        selector: e => new { e.Id, e.FirstName, e.LastName, e.EmployeeType, e.EmpStatus },
        //                        token: token
        //                    );

        //                    if (employee == null)
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = $"Employee with code '{employeeCode}' not found" });
        //                        continue;
        //                    }

        //                    var leaveType = await _unitOfWork.leaveRepository.SingleOrDefaultAsync(
        //                        predicate: l => l.LeaveName == leaveTypeName && l.CompanyId == companyId,
        //                        selector: l => new { l.Id },
        //                        token: token
        //                    );

        //                    if (leaveType == null)
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = $"Leave Type '{leaveTypeName}' not found" });
        //                        continue;
        //                    }

        //                    var weekends = await _unitOfWork.empweekdaysRepository.SingleOrDefaultAsync(
        //                        predicate: w => w.EmpId == employee.Id,
        //                        selector: w => new { w.Fri, w.Sat, w.Sun, w.Mon, w.Tue, w.Wed, w.Thu },
        //                        token: token
        //                    );

        //                    var eligibleLeaveIds = (await _unitOfWork.leaveRepository.GetLeavesByEmployeeType(employee.EmployeeType, employee.EmpStatus, employee.Id, companyId, token))
        //                        .Select(l => l.Id)
        //                        .ToList();

        //                    if (!eligibleLeaveIds.Contains(leaveType.Id.ToString()))
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = $"Leave Type '{leaveTypeName}' is not applicable for Employee Type '{employee.EmployeeType}'" });
        //                        continue;
        //                    }

        //                    var availableBalance = await _unitOfWork.empLeaveBalanceRepository.SingleOrDefaultAsync(
        //                        selector: u => u.Available,
        //                        token: token,
        //                        predicate: u => u.EmpId == employee.Id && u.LeaveTypeId == leaveType.Id && u.CompanyId == companyId
        //                    );

        //                    var maxDays = await _unitOfWork.leaveRepository.SingleOrDefaultAsync(
        //                        selector: u => u.MaximumDay,
        //                        token: token,
        //                        predicate: u => u.Id == leaveType.Id && u.CompanyId == companyId
        //                    );

        //                    DateTime fromDate, toDate;
        //                    if (worksheet.Cells[row, 3].Value is double fromDateDouble)
        //                    {
        //                        var parsed = DateTime.FromOADate(fromDateDouble);
        //                        fromDate = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
        //                    }
        //                    else if (DateTime.TryParse(fromDateStr, out var parsedFromDate))
        //                        fromDate = DateTime.SpecifyKind(parsedFromDate, DateTimeKind.Utc);
        //                    else
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = "Invalid From Date format. Use MM/DD/YYYY or DD/MM/YYYY" });
        //                        continue;
        //                    }

        //                    if (worksheet.Cells[row, 4].Value is double toDateDouble)
        //                    {
        //                        var parsed = DateTime.FromOADate(toDateDouble);
        //                        toDate = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
        //                    }
        //                    else if (DateTime.TryParse(toDateStr, out var parsedToDate))
        //                        toDate = DateTime.SpecifyKind(parsedToDate, DateTimeKind.Utc);
        //                    else
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = "Invalid To Date format. Use MM/DD/YYYY or DD/MM/YYYY" });
        //                        continue;
        //                    }

        //                    if (fromDate > toDate)
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = "From Date cannot be greater than To Date" });
        //                        continue;
        //                    }

        //                    var validOptions = new[] { "FullDay", "HalfDay", "Hourly" };
        //                    if (!string.IsNullOrEmpty(option) && !validOptions.Contains(option, StringComparer.OrdinalIgnoreCase))
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = "Invalid Option. Valid options are: FullDay, HalfDay, Hourly" });
        //                        continue;
        //                    }

        //                    if (string.IsNullOrEmpty(option))
        //                        option = "FullDay";

        //                    double? hours = null;
        //                    if (!string.IsNullOrEmpty(hoursStr))
        //                    {
        //                        if (double.TryParse(hoursStr, out double parsedHours))
        //                            hours = parsedHours;
        //                        else
        //                        {
        //                            errors.Add(new ExcelRowError { Row = row, Message = "Invalid Hours format" });
        //                            continue;
        //                        }
        //                    }
        //                    if (string.Equals(option, "Hourly", StringComparison.OrdinalIgnoreCase) && !hours.HasValue)
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = "Hours is required when Option is 'Hourly'" });
        //                        continue;
        //                    }

        //                    double totalDays = CalculateTotalLeaveDays(fromDate, toDate, option, hours, weekends, holidays, rules);

        //                    if (availableBalance < 0 || availableBalance < totalDays)
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = $"Employee '{employee.FirstName} {employee.LastName}' has insufficient balance. Available: {availableBalance}, Required: {totalDays}" });
        //                        continue;
        //                    }

        //                    if (maxDays < totalDays)
        //                    {
        //                        errors.Add(new ExcelRowError { Row = row, Message = $"Total Days '{totalDays}' exceeds maximum allowed days '{maxDays}' for Leave Type '{leaveTypeName}'" });
        //                        continue;
        //                    }

        //                    string deskLookupEmployeeId = null;
        //                    if (!string.IsNullOrEmpty(deskLookupEmployeeCode))
        //                    {
        //                        var deskLookupEmployee = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
        //                            predicate: e => e.EmployeeCode == deskLookupEmployeeCode && e.CompanyId == companyId,
        //                            selector: e => e.Id,
        //                            token: token
        //                        );

        //                        deskLookupEmployeeId = deskLookupEmployee;
        //                    }

        //                    var leaveDto = new EmpLeaveAvailDto
        //                    {
        //                        EmployeeId = employee.Id,
        //                        EmployeeCode = employeeCode,
        //                        LeaveTypeId = leaveType.Id,
        //                        FromDate = fromDate,
        //                        ToDate = toDate,
        //                        TotalDays = totalDays,
        //                        Remarks = remarks ?? string.Empty,
        //                        Option = option,
        //                        OptionId = option,
        //                        DeskLookByEmployeeId = deskLookupEmployeeId,
        //                        CompanyId = companyId,
        //                        CreatedByUserId = userId,
        //                        InputDate = DateTime.UtcNow,
        //                        LeaveStatus = Core.Enums.Status.Request,
        //                        isDelete = false
        //                    };

        //                    leaveDataList.Add(leaveDto);
        //                }
        //                catch (Exception ex)
        //                {
        //                    errors.Add(new ExcelRowError { Row = row, Message = $"Error processing data - {ex.Message}" });
        //                    continue;
        //                }
        //            }
        //        }

        //        if (!leaveDataList.Any())
        //        {
        //            return BadRequest(new { error = true, message = "No valid leave data found in Excel file", errors });
        //        }

        //        // Overlap check
        //        List<EmpLeaveAvailDto> validLeaveData = new List<EmpLeaveAvailDto>();
        //        foreach (var leaveDto in leaveDataList)
        //        {
        //            // Ensure dates are UTC
        //            if (leaveDto.FromDate.Kind == DateTimeKind.Unspecified)
        //                leaveDto.FromDate = DateTime.SpecifyKind(leaveDto.FromDate, DateTimeKind.Utc);
        //            if (leaveDto.ToDate.Kind == DateTimeKind.Unspecified)
        //                leaveDto.ToDate = DateTime.SpecifyKind(leaveDto.ToDate, DateTimeKind.Utc);

        //            if (leaveDto.FromDate.Kind == DateTimeKind.Local)
        //                leaveDto.FromDate = leaveDto.FromDate.ToUniversalTime();
        //            if (leaveDto.ToDate.Kind == DateTimeKind.Local)
        //                leaveDto.ToDate = leaveDto.ToDate.ToUniversalTime();

        //            bool isOverlapping = await _unitOfWork.empLeaveableRepository.ExistsInDateRangeAsync(
        //                leaveDto.EmployeeId, leaveDto.FromDate, leaveDto.ToDate, leaveDto.Id);

        //            if (isOverlapping)
        //            {
        //                var empName = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
        //                    selector: u => u.FirstName + " " + u.LastName,
        //                    predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
        //                    token: token
        //                );
        //                errors.Add(new ExcelRowError
        //                {
        //                    Row = -1,
        //                    Message = $"Leave period overlaps with an existing leave for Employee: {empName} ({leaveDto.EmployeeCode})"
        //                });
        //            }
        //            else
        //            {
        //                validLeaveData.Add(leaveDto);
        //            }
        //        }

        //        if (!validLeaveData.Any())
        //        {
        //            return BadRequest(new { error = true, message = "All provided leaves have errors and none processed.", errors });
        //        }

        //        // Approval logic for each leave
        //        Dictionary<string, List<ApprovalData>> approvalsByApprover = new Dictionary<string, List<ApprovalData>>();
        //        foreach (var leaveDto in validLeaveData)
        //        {
        //            var employeeDetails = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
        //                predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
        //                selector: u => new
        //                {
        //                    u.DepartmentId,
        //                    u.DesignationId,
        //                    u.SectionId,
        //                    u.LineId,
        //                    u.FloorId,
        //                    u.UnitId
        //                },
        //                token: token
        //            );

        //            if (employeeDetails == null)
        //            {
        //                errors.Add(new ExcelRowError { Row = -1, Message = $"Employee details not found for ID {leaveDto.EmployeeId}" });
        //                continue;
        //            }

        //            var approvalLevels = await _unitOfWork.approvalLevelRepository
        //                .GetApprovalLevelsByTypeAndCompanyId("Leave Request", leaveDto.CompanyId, token);

        //            var newLeave = leaveDto.Adapt<EmpLeaveAvail>();
        //            string leaveRequestId = Guid.NewGuid().ToString();
        //            newLeave.Id = leaveRequestId;
        //            newLeave.IsDelete = false;

        //            List<ApprovalData> currentLeaveApprovals = new List<ApprovalData>();
        //            bool hasApprovalLevels = approvalLevels != null && approvalLevels.Any();

        //            if (hasApprovalLevels)
        //            {
        //                foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Leave Request"))
        //                {
        //                    var associatedType = level.AssociatedType ?? string.Empty;
        //                    bool isMatching = false;
        //                    switch (associatedType)
        //                    {
        //                        case "All": isMatching = true; break;
        //                        case "Department": isMatching = level.AssociatedId == employeeDetails.DepartmentId; break;
        //                        case "Designation": isMatching = level.AssociatedId == employeeDetails.DesignationId; break;
        //                        case "Section": isMatching = level.AssociatedId == employeeDetails.SectionId; break;
        //                        case "Line": isMatching = level.AssociatedId == employeeDetails.LineId; break;
        //                        case "Unit": isMatching = level.AssociatedId == employeeDetails.UnitId; break;
        //                        case "Floor": isMatching = level.AssociatedId == employeeDetails.FloorId; break;
        //                    }

        //                    if (isMatching)
        //                    {
        //                        var approval = new ApprovalData
        //                        {
        //                            Id = Guid.NewGuid().ToString(),
        //                            ApprovalType = level.ApprovalType,
        //                            ApprovaerID = level.ApproverId,
        //                            Status = Core.Enums.Status.Pending,
        //                            tblvalueid = leaveRequestId,
        //                            CompanyId = leaveDto.CompanyId,
        //                            CreatedByUserId = leaveDto.CreatedByUserId
        //                        };

        //                        currentLeaveApprovals.Add(approval);

        //                        if (!approvalsByApprover.ContainsKey(level.ApproverId))
        //                        {
        //                            approvalsByApprover[level.ApproverId] = new List<ApprovalData>();
        //                        }
        //                        approvalsByApprover[level.ApproverId].Add(approval);
        //                    }
        //                }

        //                if (currentLeaveApprovals.Any())
        //                {
        //                    await _unitOfWork.approvalDataReposiotry.AddRangeAsync(currentLeaveApprovals);
        //                }
        //            }

        //            // Set leave status based on whether approval data was actually created
        //            bool hasApprovalData = currentLeaveApprovals.Any();
        //            newLeave.LeaveStatus = hasApprovalData ? Core.Enums.Status.NotStarted : Core.Enums.Status.Request;

        //            await _unitOfWork.empLeaveableRepository.AddAsync(newLeave);

        //            await SendLeaveRequestEmailsAsync(leaveDto, currentLeaveApprovals, employeeDetails, leaveRequestId, hasApprovalData, token);
        //        }

        //        await _unitOfWork.Save(token);

        //        return Ok(new
        //        {
        //            error = errors.Any(),
        //            message = $"Successfully processed {validLeaveData.Count} leave records from Excel file.",
        //            processedCount = validLeaveData.Count,
        //            errors
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new
        //        {
        //            error = true,
        //            message = $"Error processing Excel file: {ex.Message}"
        //        });
        //    }
        //}
        ////  Helper method to calculate total leave days


        private double CalculateTotalLeaveDays(DateTime fromDate, DateTime toDate, string option, double? hours,
            dynamic weekends, IEnumerable<dynamic> holidays, dynamic rules)
        {
            double totalDays = 0;
            const int Fullday = 0, Remote = 1, Halfday = 2, Closed = 3;
            for (DateTime date = fromDate; date <= toDate; date = date.AddDays(1))
            {
                bool isWorkingDay = true;
                if (rules?.IsOffdaysExcluded == true && weekends != null)
                {
                    DayOfWeek dayOfWeek = date.DayOfWeek;
                    int dayStatus = dayOfWeek switch
                    {
                        DayOfWeek.Sunday => (int)weekends.Sun,
                        DayOfWeek.Monday => (int)weekends.Mon,
                        DayOfWeek.Tuesday => (int)weekends.Tue,
                        DayOfWeek.Wednesday => (int)weekends.Wed,
                        DayOfWeek.Thursday => (int)weekends.Thu,
                        DayOfWeek.Friday => (int)weekends.Fri,
                        DayOfWeek.Saturday => (int)weekends.Sat,
                        _ => Fullday
                    };
                    if (dayStatus == Closed) isWorkingDay = false;
                }
                if (rules?.IsHolidaysExcluded == true && holidays != null)
                {
                    DateOnly dateOnly = DateOnly.FromDateTime(date);
                    bool isHoliday = holidays.Any(h =>
                        dateOnly >= h.FromDate && dateOnly <= h.ToDate);
                    if (isHoliday) isWorkingDay = false;
                }
                if (isWorkingDay)
                {
                    switch (option?.ToLower())
                    {
                        case "fullday": totalDays += 1.0; break;
                        case "halfday": totalDays += 0.5; break;
                        case "hourly": if (hours.HasValue) totalDays += hours.Value / 8.0; break;
                        default: totalDays += 1.0; break;
                    }
                }
            }
            return totalDays;
        }


        // for sample Upload - Leave entry
        [HttpPost]
        public async Task<IActionResult> UploadLeaveExcelTemplate(IFormFile file, CancellationToken token)
        {
            if (!User.IsInRole("SuperAdmin"))
            {
                return Unauthorized(new { error = true, message = "You do not have permission to upload templates." });
            }

            if (file == null || file.Length == 0)
                return BadRequest(new { error = true, message = "No file uploaded." });

            // Store file in a persistent location, e.g., wwwroot/templates, or a DB/blob storage.
            var uploads = Path.Combine(_webhost.WebRootPath, "templates");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);

            var filePath = Path.Combine(uploads, "Employee_Leave_Template.xlsx");
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, token);
            }

            return Ok(new { error = false, message = "Template uploaded successfully." });
        }

        // this is for downloading the excel template for leave entry
        [HttpGet]
        public IActionResult DownloadLeaveExcelTemplate()
        {
            var uploads = Path.Combine(_webhost.WebRootPath, "templates");
            var filePath = Path.Combine(uploads, "Employee_Leave_Template.xlsx");

            if (!System.IO.File.Exists(filePath))
                return NotFound(new { error = true, message = "Template not found. Please contact admin." });

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Employee_Leave_Template.xlsx");
        }

        // Get the requested leave list for the employees
        public async Task<JsonResult> GetLeaveAbleList(bool pending = false, string searchQuery = "", string startDate = "", string endDate = "", int page = 1, int size = 10)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "No Company ID found for the current user." });
                }

                var leaveAbleList = await _unitOfWork.empLeaveableRepository.GetLeaveAdjustListAsync(pending, searchQuery, startDate, endDate, companyId, CancellationToken.None, page, size);

                if (leaveAbleList == null || !leaveAbleList.Any())
                {
                    return Json(new { success = false, message = "No leave adjustments found for the specified criteria." });
                }

                int totalRecordCount = await _unitOfWork.empLeaveableRepository.GetTotalRecordCountAsync(pending, searchQuery, startDate, endDate, companyId, CancellationToken.None);

                var pageCount = size > 0 ? (int)Math.Ceiling((decimal)totalRecordCount / size) : 1;

                return Json(new
                {
                    success = true,
                    data = leaveAbleList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetEmployeeLeaveAvailList(
            string employeeId,
            string searchTerm = "",
            string startDate = "",
            string endDate = "",
            int page = 1,
            int size = 0)
        {
            try
            {
                if (string.IsNullOrEmpty(employeeId))
                {
                    return Json(new { success = false, message = "Employee ID is required." });
                }

                var companyId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "No Company ID found for the current user." });
                }

                var leaveAvailList = await _unitOfWork.empLeaveableRepository.GetEmployeeLeaveAvailListAsync(
                    employeeId,
                    searchTerm,
                    startDate,
                    endDate,
                    companyId,
                    CancellationToken.None,
                    page,
                    size);

                if (leaveAvailList == null || !leaveAvailList.Any())
                {
                    return Json(new { success = false, message = "No leave records found for the specified criteria." });
                }

                var totalRecordCount = await _unitOfWork.empLeaveableRepository.GetTotalRecordCountForEmployeeAsync(
                    employeeId,
                    searchTerm,
                    startDate,
                    endDate,
                    companyId,
                    CancellationToken.None);

                int pageCount = size == 0? 1 : (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = leaveAvailList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LeaveAbleDelete(string leaveableid, CancellationToken token)
        {
            try
            {
                var leaveAble = await _unitOfWork.empLeaveableRepository.GetByIdAsync(leaveableid, token);

                if (leaveAble.LeaveStatus == Core.Enums.Status.Approved)
                {
                    var balance = _unitOfWork.empLeaveBalanceRepository.FindWhere(predicate: u => u.EmpId == leaveAble.EmployeeId &&
                    u.LeaveTypeId == leaveAble.LeaveTypeId);
                    balance.Available += leaveAble.TotalDays;
                    balance.Used -= leaveAble.TotalDays;
                    await _unitOfWork.empLeaveBalanceRepository.EditAsync(balance);
                }

                var leave = await _unitOfWork.empLeaveableRepository.GetByIdAsync(leaveableid, token);
                leave.IsDelete = true;
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Holidays methods begin again

        // this is to get the public holidays for specific company
        [HttpGet]
        public async Task<IActionResult> GetHolidaysOldway(DateTime? fromDate, DateTime? toDate, CancellationToken token)
        {
            var companyId = User.GetCompanyId();

            // Get the holidays for the company
            var holidays = await _unitOfWork.holidayRepository
                .GetPublicHolidaysByCompanyIdAsync(companyId, token);

            // Filter holidays based on the provided date range
            if (fromDate.HasValue)
            {
                var fromDateOnly = DateOnly.FromDateTime(fromDate.Value);
                holidays = holidays.Where(h => h.FromDate >= fromDateOnly).ToList();
            }
            if (toDate.HasValue)
            {
                var toDateOnly = DateOnly.FromDateTime(toDate.Value);
                holidays = holidays.Where(h => h.ToDate <= toDateOnly).ToList();
            }

            return Ok(holidays);
        }

        // View method for the daily summary list page
        public ActionResult DailySummaryList()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        //done by fida
        public ActionResult DailySummaryListByFida()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        public ActionResult Leaves()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();


            return View();
        }

        // View method for the attendance page (Attendance Process and Fixed Attendance)
        public ActionResult Attendance()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // View method for the weekday and holiday setup page
        public ActionResult HolidaySetup()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // View method for the shift page
        public ActionResult Shift()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // View method for the Data Import page
        public ActionResult DataImport()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // View method for the Time Card page
        public ActionResult TimeCardView()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        public async Task<ActionResult> LeaveSetup()
        {
            var Comid = User.GetCompanyId(); ;
            ViewBag.CompanyId = Comid;
            ViewBag.UserId = User.GetUserId();

            ViewBag.EmployeeTypes = (await _unitOfWork.variableRepository
                .GetByConditionAsync(x => x.CompanyId == Comid && x.Type == "Employee Type", CancellationToken.None))
                .Select(x => x.Value)
                .ToList();

            ViewBag.Gender = (await _unitOfWork.variableRepository
                .GetByConditionAsync(x => x.CompanyId == Comid && x.Type == "Gender", CancellationToken.None))
                .Select(x => x.Value)
                .ToList();

            ViewBag.EmployeeStatus = (await _unitOfWork.variableRepository.GetByConditionAsync(x => x.CompanyId == Comid && x.Type == "Employee Status", CancellationToken.None))
                .Select(x => x.Value)
                .ToList();
            ViewBag.AttendanceStatuses = (await _unitOfWork.variableRepository.GetByConditionAsync(x => x.CompanyId == Comid && x.Type == "Attendance Status", CancellationToken.None))
                .Select(x => x.Value)
                .ToList();
            return View();
        }

        // View method for the user profile page
        public ActionResult UserProfile()
        {
            var employeeId = Request.GetEmployeeId(); //.Cookies.ge ["EmployeeId"];

            ViewBag.EmployeeId = employeeId;
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // Method to get the employee profile page by receiving a list of employee IDs, start date, and end date
        public ActionResult EmployeeProfile(string id, string startDate, string endDate)
        {
            if (!string.IsNullOrEmpty(id))
            {
                id = Uri.UnescapeDataString(id); // Decode %2C back to ,
                // Get the unique employee IDs from the comma-separated string
                List<string> employeeIds = id.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToList();
                // Convert the list to a comma-separated string before assigning to ViewBag
                ViewBag.EmployeeIds = string.Join(",", employeeIds);
                ViewBag.StartDate = startDate;
                ViewBag.EndDate = endDate;
                ViewBag.CompanyId = User.GetCompanyId();
                ViewBag.UserId = User.GetUserId();
                return View();
            }
            return View();
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetLeaveNamesByCompanyId()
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

                var leaves = await _unitOfWork.empLeaveBalanceRepository.GetLeavesByCompanyIdAsync(companyId, CancellationToken.None);

                if (leaves == null || !leaves.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No leaves found for the specified Company ID."
                    });
                }

                // Map to DTO, including new properties
                var leaveDtos = leaves.Select(leave => new LeaveDto
                {
                    Id = leave.Id,
                    LeaveName = leave.LeaveName,
                    DisplayName = leave.DisplayName, // New property
                    MaximumDays = leave.MaximumDay // New property
                }).ToList();

                return Json(new
                {
                    success = true,
                    data = leaveDtos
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

        // for leave balance list against employee
        public async Task<IActionResult> GetLeaveBalanceList(EmpBalanceRequest request,CancellationToken token)
       {
            try
            {
                var companyId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "No Company ID found for the current user." });
                }
                request.CompanyId= companyId;

                // Get paginated leave balances or all data if pageSize is 0
                var result = await _unitOfWork.empLeaveBalanceRepository.GetLeaveBalanceListAsync(request, token);
                return Ok(result);
                //            // Group leave balances by employee
                //            var groupedData = leaveBalances
                //                .Select(lb => new
                //                {
                //                    EmpId = lb.EmpId,
                //                    EmployeeCode = lb.Emp?.EmployeeCode,
                //                    FirstName = lb.Emp?.FirstName,
                //                    LastName = lb.Emp?.LastName,
                //                    DepartmentName = lb.Emp?.Department?.DeptName,
                //                    DesignationName = lb.Emp?.Designation?.DesigName,
                //                    Line = lb.Emp?.Line?.LineName,
                //                    Floor = lb.Emp?.Floor?.FloorName,
                //                    Section = lb.Emp?.Section?.SecName,
                //                    EmployeeType = lb.Emp?.EmployeeType,
                //                    EmployeeStatus = lb.Emp?.EmpStatus,
                //                    JoiningDate = (lb.Emp?.JoiningDate.HasValue ?? false)
                //                            ? lb.Emp.JoiningDate.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                //                    ConfirmationDate = (lb.Emp?.ConfirmationDate.HasValue ?? false)
                //? (lb.Emp.ConfirmationDate.Value.Date != new DateTime(1900, 1, 1)
                //    ? lb.Emp.ConfirmationDate.Value.ToLocalTime().ToString("dd MMM yyyy")
                //    : "N/A")
                //: "N/A",



                //            // A dictionary representing the number of currently available leaves for each leave type
                //            Remaining = leaveTypes.ToDictionary(
                //                        lt => lt.DisplayName,
                //                        lt =>
                //                        {
                //                            var leaveBalance = lb.LeaveBalances?.FirstOrDefault(x => x.LeaveTypeId == lt.Id);
                //                            return leaveBalance != null ? leaveBalance.Balance - leaveBalance.Used : 0;
                //                        }
                //                    ),
                //                    // A dictionary representing the number of used leaves for each leave type
                //                    Enjoyed = leaveTypes.ToDictionary(
                //                        lt => lt.DisplayName,
                //                        lt => lb.LeaveBalances?.FirstOrDefault(x => x.LeaveTypeId == lt.Id)?.Used ?? 0
                //                    ),
                //                    // A dictionary representing the total number of leaves for each leave type
                //                    LeaveBalances = leaveTypes.ToDictionary(
                //                        lt => lt.DisplayName,
                //                        lt => lb.LeaveBalances?.FirstOrDefault(x => x.LeaveTypeId == lt.Id)?.Balance ?? 0
                //                    ),
                //                    // A dictionary representing the color for each leave type
                //                    Colors = leaveTypes.ToDictionary(
                //                        lt => lt.DisplayName,
                //                        lt => lt.Color
                //                    ),
                //                    ActiveStatus = leaveTypes.ToDictionary(
                //                        lt => lt.DisplayName,
                //                        lt =>
                //                        {
                //                            var leaveBalance = lb.LeaveBalances?.FirstOrDefault(x => x.LeaveTypeId == lt.Id);
                //                            return leaveBalance != null ? lt.IsActive && (
                //                                leaveBalance.Balance != 0 || leaveBalance.Used != 0
                //                            ) : false;
                //                        }
                //                    )
                //                })
                //                .OrderBy(e => e.FirstName)
                //                .ToList();

                //            // Calculate last page only if pageSize is greater than 0
                //            double lastPage = pageSize > 0 ? Math.Ceiling((double)totalCount / pageSize) : 1;

                //            var result = (new
                //            {
                //                success = true,
                //                data = groupedData,
                //                leaveTypes = leaveTypes.Select(lt => new
                //                {
                //                    LeaveTypeId = lt.Id,
                //                    DisplayName = lt.DisplayName
                //                })
                //                .OrderBy(e => e.DisplayName)
                //                .ToList(),
                //                totalCount = totalCount,
                //                pageNumber = pageNumber,
                //                last_page = lastPage,
                //                pageSize = pageSize
                //            });

               // return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetEmployeeLeaveData(string empId, int year)
        {
            try
            {
                if (string.IsNullOrEmpty(empId))
                {
                    return Json(new { success = false, message = "Employee ID is required." });
                }

                var Comid = User.GetCompanyId();
                var leaveBalances = await _unitOfWork.empLeaveBalanceRepository
                    .GetLeaveBalanceByYearAsync(empId, Comid, year, CancellationToken.None);

                if (leaveBalances == null || !leaveBalances.Any())
                {
                    return Json(new { success = false, message = "No leave data found for the specified employee and year." });
                }

                var leaveData = leaveBalances.Select(lb => new
                {
                    lb.LeaveType.LeaveName,
                    lb.Available,
                    lb.Used,
                    lb.Balance,
                    ActiveStatus = lb.LeaveType.IsActive && (
                                    lb.Balance != 0 || lb.Used != 0
                    )
                }).ToList();

                return Json(new { success = true, data = leaveData });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }

        }

        // Method to get a list of employees, sections, departments, or a special case for "all" employees
        public async Task<IActionResult> GetList([FromQuery] string type, string comId, CancellationToken token)
        {
            List<object> data = new List<object>();

            try
            {
                switch (type)
                {
                    case "emp":
                        // Fetch employees based on company ID
                        var employees = await _unitOfWork.employeeRepository.GetAsync(token, u => u.CompanyId == comId);
                        data = employees.Select(e => new { value = e.Id, text = e.EmployeeCode }).Cast<object>().ToList(); // Cast to object
                        break;
                    case "section":
                        // Fetch sections baed on company ID
                        var sections = await _unitOfWork.sectionRepository.GetAsync(token, u => u.CompanyId == comId);
                        data = sections.Select(s => new { value = s.Id, text = s.SecName }).Cast<object>().ToList(); // Cast to object
                        break;
                    case "department":
                        // Fetch departments
                        var designations = await _unitOfWork.departmentRepository.GetAsync(token, u => u.CompanyId == comId);
                        data = designations.Select(d => new { value = d.Id, text = d.DeptName }).Cast<object>().ToList(); // Cast to object
                        break;
                    case "all":
                        // Special case for "all" type
                        data = new List<object>
                {
                    new { value = "allEmp", text = "All Employees" }
                }.Cast<object>().ToList(); // Cast to object
                        break;
                    default:
                        // Throw an exception for invalid criteria type
                        throw new Exception("Invalid criteria type.");
                }
                return Ok(data);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to get the raw data upload range
        [HttpGet]
        public async Task<RawDataRangeDto> GetRawDataUploadRange(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                RawDataRangeDto rawDataRange = await _unitOfWork.RawDataUploadRepository.GetRawDataRangeAsync(companyId, token);

                return rawDataRange;
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to upload files for raw data processing
        [HttpPost]
        public async Task<IActionResult> UploadFiles(IFormFile file, string timeZoneName, CancellationToken token)
        {
            if (file == null)
            {
                throw new BadHttpRequestException("File is required.");
            }

            var comid = User.GetCompanyId();
            var userid = Request.Cookies["UserId"];

            // Get the file extension
            string ext = Path.GetExtension(file.FileName);

            if (ext != ".txt")
            {
                throw new BadHttpRequestException("Only .txt files are allowed.");
            }

            try
            {
                // Get the file path
                var filePath = _fileService.FileUploadProcessing(file, $"Media/RawData/{comid}/{userid}");

                // Read the file content
                var readText = await System.IO.File.ReadAllLinesAsync(filePath, token);

                var newList = readText.ToList();
                var hr_RawDataList = new List<RawDataUpload>();

                // Get the list of employees with FingerId for the specified company
                var hr_emp = await _unitOfWork.employeeRepository.GetAsync(
                    selector: a => new { a.Id, a.FingerId }, // Use an anonymous object to return both Id and FingerId
                    predicate: a => a.CompanyId == comid && a.FingerId != null, // Filter for the specified conditions
                    cancellationToken: token // Ensure the cancellation token is passed
                );

                // Process each line in the file
                foreach (var item in newList)
                {
                    var data = item.Split(':');
                    var deviceNo = data[0];
                    var cardNo = data[1];
                    var punchDate = data[2];
                    var punchTime = string.Join(":", data.Skip(3));

                    // Parse the punchDate and punchTime
                    if (DateTime.TryParse(punchDate, out var parsedDate) &&
                        DateTime.TryParse(punchTime, out var parsedTime))
                    {
                        // Convert punchDate to UTC
                        var punchDateTimeUtc = parsedDate.Add(parsedTime.TimeOfDay).ToUniversalTime();
                        var punchTimeWithoutSeconds = new TimeSpan(punchDateTimeUtc.Hour, punchDateTimeUtc.Minute, 0);

                        // Find the employee ID based on FingerId and CardNo
                        var empId = hr_emp
                         .FirstOrDefault(x =>
                             int.TryParse(x.FingerId, out var fingerId) &&
                             int.TryParse(cardNo, out var cardNumber) &&
                             fingerId == cardNumber)?.Id;

                        // Get the country name
                        if (TimeZoneMapper.TimeZoneToCountryMap.TryGetValue(timeZoneName, out var countryName))
                        {
                            Console.WriteLine($"Country: {countryName}");
                        }
                        else
                        {
                            countryName = "Unknown";
                        }

                        // Add the raw data to the list
                        hr_RawDataList.Add(new RawDataUpload
                        {
                            EmployeeId = empId,
                            DeviceNo = deviceNo,
                            CardNo = cardNo,
                            PunchDate = punchDateTimeUtc.Date,
                            PunchTime = punchDateTimeUtc.Date.Add(punchTimeWithoutSeconds),
                            CompanyId = comid,
                            DataSource = "Device",
                            CountryOfOrigin = countryName
                        });
                    }
                }

                // Get the current date
                DateTime endDate = DateTime.UtcNow.Date;

                // Get raw data range
                RawDataRangeDto rawDataRange = await _unitOfWork.RawDataUploadRepository.GetRawDataRangeAsync(comid, token);

                // Calculate the start date based on the range
                DateTime startDate;
                switch (rawDataRange.RawDataRangeType.ToLower())
                {
                    case "days":
                        startDate = endDate.AddDays(-int.Parse(rawDataRange.RawDataRangeValue));
                        break;

                    case "months":
                        startDate = endDate.AddMonths(-int.Parse(rawDataRange.RawDataRangeValue));
                        break;

                    case "years":
                        startDate = endDate.AddYears(-int.Parse(rawDataRange.RawDataRangeValue));
                        break;

                    default:
                        startDate = endDate.AddDays(-30); // Default to 30 days
                        break;
                }

                // Filter duplicates (same cardNo and punchTime without seconds)
                hr_RawDataList = hr_RawDataList
                    .Where(x => startDate <= x.PunchDate && x.PunchDate <= endDate)
                    .GroupBy(x => new { x.CardNo, x.PunchTime })
                    .Select(g => g.First())
                    .ToList();

                // Batch data removal (in case of large datasets)
                // Get distinct dates from the raw data list
                var dates = hr_RawDataList.Select(x => x.PunchDate).Distinct().ToList();
                // Process each date separately to avoid loading all data into memory at once
                foreach (var item in dates)
                {
                    // Let the page size to be large enough to handle the data efficiently
                    var pageSize = 20000;
                    var pageNumber = 1;
                    // Calculate the total number of pages based on the page size
                    var pageCount = (hr_RawDataList.Count(x => x.PunchDate == item) + pageSize - 1) / pageSize;

                    // Process each page of data
                    for (int i = 0; i < pageCount; i++)
                    {
                        // Get the paginated data for the current date
                        var hr_RawDataListPaged = hr_RawDataList.Where(x => x.PunchDate == item)
                                                               .Skip((pageNumber - 1) * pageSize)
                                                               .Take(pageSize)
                                                               .ToList();
                        // Get distinct card numbers, device numbers, dates, and times from the paginated data
                        var cardNosToRemove = hr_RawDataListPaged.Select(x => x.CardNo).Distinct().ToList();
                        var deviceNosToRemove = hr_RawDataListPaged.Select(x => x.DeviceNo).Distinct().ToList();
                        var datesToRemove = hr_RawDataListPaged.Select(x => x.PunchDate).Distinct().ToList();
                        var dateTimesToRemove = hr_RawDataListPaged.Select(x => x.PunchTime.TimeOfDay).Distinct().ToList();

                        // Bulk delete previous records to avoid redundant data
                        var dataToRemove = await _unitOfWork.RawDataUploadRepository
                            .GetAsync(token, filter: x => x.CompanyId == comid &&
                                                          deviceNosToRemove.Contains(x.DeviceNo) &&
                                                          cardNosToRemove.Contains(x.CardNo) &&
                                                          datesToRemove.Contains(x.PunchDate) &&
                                                          dateTimesToRemove.Contains(x.PunchTime.ToUniversalTime().TimeOfDay));

                        if (dataToRemove.Any())
                        {
                            await _unitOfWork.RawDataUploadRepository.RemoveRangeAsync(dataToRemove);
                        }

                        // Add the new records
                        await _unitOfWork.RawDataUploadRepository.AddRangeAsync(hr_RawDataListPaged);
                        await _unitOfWork.SaveAsync(token);
                        pageNumber++;
                    }
                }

                return Ok();
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to process attendance based on the provided request
        [HttpPost]
        public async Task<IActionResult> ProcessAttendance([FromBody] SalaryProcessRequestDTO request, CancellationToken token)
        {
            // Declare variables
            string? companyId, userId, employeeId;
            string query, errorMessage;
            DateTime queryStartTime, queryEndTime;
            Status status = Status.Completed;
            // Initialize some variables for parameter passing
            companyId = userId = employeeId = query = errorMessage = string.Empty;
            queryStartTime = queryEndTime = DateTime.MinValue;
            // Parse the process date
            if (!DateOnly.TryParse(request.ProcessDate, out DateOnly parsedProcessDate))
            {
                return BadRequest(new { success = false, message = "Invalid process date format." });
            }
            try
            {
                companyId = User.GetCompanyId();
                userId = User.GetUserId();
                employeeId = Request.GetEmployeeId();

                // Get the last date for which attendance has been processed
                DateOnly? lastProcessDate = await _unitOfWork.queryProcessHistoryRepository.GetLastProcessedDateAsync("Attendance Procedure Call", companyId, token);
                // Check for dates not processed since last procedure call
                if (lastProcessDate.HasValue && parsedProcessDate > lastProcessDate.Value.AddDays(1))
                {
                    status = Status.NotStarted;
                    return BadRequest(new
                    {
                        success = false,
                        message = $"Please, process attendance for {lastProcessDate.Value.AddDays(1):dd-MMM-yyyy} before processing for {parsedProcessDate:dd-MMM-yyyy}."
                    });
                }
                // Update checklist status for attendance processing
                await _unitOfWork.salaryProcessedDataRepository.UpdateChecklistStatus(request.ChecklistStatuses, "Attendance", companyId, userId, token);

                // Prepare the query to call the stored procedure for attendance processing
                query = $@"CALL prc_attendanceprocess('{companyId}', '{request.ProcessDate}');";

                // Get the clock-time before procedure call
                queryStartTime = DateTime.UtcNow;
                // Execute the raw query to process attendance
                var result = await _rawQueryHelper.ExecuteAsync(query);
                // Get the clock-time after procedure call
                queryEndTime = DateTime.UtcNow;

                return Ok(new
                {
                    success = true,
                    message = $"Attendance on {request.ProcessDate} processed successfully"
                });
            }
            catch (Exception ex)
            {
                status = Status.Failed;
                errorMessage = $"{ex.Message} in {ex.Data["Where"]}";
                throw;
            }
            finally
            {
                try
                {
                    if (status != Status.NotStarted)
                    {
                        await _unitOfWork.queryProcessHistoryRepository.AddAsync(startDate: parsedProcessDate, endDate: parsedProcessDate, requestDate: DateOnly.FromDateTime(queryStartTime), query, queryType: "Attendance Procedure Call", queryStartTime, queryEndTime, status, errorMessage, companyId, userId, employeeId, token);
                        await _unitOfWork.SaveAsync(token);
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        // this is for getting the employee leave balance for a specific employee and leave type
        [HttpGet]
        public async Task<IActionResult> GetEmployeeLeaveBalance([FromQuery] string id, [FromQuery] string leaveType, CancellationToken token)
        {
            try
            {
                // Extract company ID from user claims
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    throw new Exception("Company ID is missing in user claims.");
                }

                var availableBalance = await _unitOfWork.empLeaveBalanceRepository.SingleOrDefaultAsync(
                    selector: u => u.Balance - u.Used,
                    token: token,
                    predicate: u => u.EmpId == id && u.LeaveTypeId == leaveType && u.CompanyId == companyId
                );

                // Fetch maximum days
                var maxDays = await _unitOfWork.leaveRepository.SingleOrDefaultAsync(
                    selector: u => u.MaximumDay,
                    token: token,
                    predicate: u => u.Id == leaveType && u.CompanyId == companyId
                );

                // Wrap results in an object to return them
                var response = new
                {
                    AvailableBalance = (double?)(availableBalance) ?? 0,
                    MaximumDays = (double?)(maxDays) ?? 0
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // Log the exception (consider adding logging here)
                throw ex;
            }
        }
        // updating leave status i.e approved or rejected
        [HttpPost]
        public async Task<IActionResult> UpdateLeaveStatus([FromBody] UpdateLeaveStatusDto request, CancellationToken token)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(request.Id) || string.IsNullOrEmpty(request.Status))
                {
                    return BadRequest(new { success = false, message = "Invalid input parameters." });
                }

                // Get the user ID from claims
                var userId = User.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { success = false, message = "User not authorized." });
                }

                // Fetch leave record
                var leaveRecord = await _unitOfWork.empLeaveableRepository.GetByIdAsync(request.Id, token);
                if (leaveRecord == null)
                {
                    return NotFound(new { success = false, message = "Leave record not found." });
                }

                leaveRecord.UpdateByUserId = userId;

                // Update remarks if provided
                if (!string.IsNullOrEmpty(request.Remarks))
                {
                    leaveRecord.Remarks = request.Remarks;
                }

                // Get company ID from user claims
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "Company ID not found in user claims." });
                }
                // Fetch leave type
                var leavetype = await _unitOfWork.leaveRepository.GetByIdAsync(leaveRecord.LeaveTypeId, token);
                if (leavetype == null)
                {
                    return BadRequest(new { success = false, message = "Leave type not found." });
                }
                // Fetch employee details for email
                var employeeDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leaveRecord.EmployeeId, token);
                if (employeeDetails == null)
                {
                    return BadRequest(new { success = false, message = $"Employee details not found for ID {leaveRecord.EmployeeId}." });
                }
                // Fetch department, designation, and leave type for email
                var department = await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, token);
                var designation = await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, token);
                var leaveType = await _unitOfWork.leaveRepository.GetByIdAsync(leaveRecord.LeaveTypeId, token);

                switch (request.Status)
                {
                    case "4": // Approved
                        leaveRecord.LeaveStatus = Core.Enums.Status.Approved;

                        // Only deduct balance if it's not a Lieu type leave
                        if (leaveType?.IsLieuType != true)
                        {
                            // Fetch leave balance
                            var leaveBalance = _unitOfWork.empLeaveBalanceRepository.FindWhere(
                                u => u.EmpId == leaveRecord.EmployeeId &&
                                     u.LeaveTypeId == leaveRecord.LeaveTypeId &&
                                     u.CompanyId == leaveRecord.CompanyId);
                            var available = leaveBalance.Balance - leaveBalance.Used;
                            if (leaveBalance == null)
                            {
                                return BadRequest(new { success = false, message = "Leave balance record not found." });
                            }

                            if (request.ReqDays > available)
                            {
                                return BadRequest(new { success = false, message = "Not enough available balance." });
                            }

                            // Update leave balance
                            leaveBalance.Available -= request.ReqDays;
                            leaveBalance.Used += request.ReqDays;
                            await _unitOfWork.empLeaveBalanceRepository.EditAsync(leaveBalance);
                        }
                        break;

                    case "3": // Rejected
                        if (leaveRecord.LeaveStatus == Core.Enums.Status.Approved)
                        {
                            var balance = _unitOfWork.empLeaveBalanceRepository.FindWhere(
                                u => u.EmpId == leaveRecord.EmployeeId &&
                                     u.LeaveTypeId == leaveRecord.LeaveTypeId &&
                                     u.CompanyId == leaveRecord.CompanyId);

                            if (balance != null)
                            {
                                balance.Available += request.ReqDays;
                                balance.Used -= request.ReqDays;
                                await _unitOfWork.empLeaveBalanceRepository.EditAsync(balance);
                            }
                        }

                        leaveRecord.LeaveStatus = Core.Enums.Status.Rejected;
                        break;

                    case "6": // Pending
                        leaveRecord.LeaveStatus = Core.Enums.Status.Pending;
                        break;

                    default:
                        return BadRequest(new { success = false, message = "Invalid status value." });
                }

                // Send emails only for Approved or Rejected status
                if (request.Status == "4" || request.Status == "3")
                {
                    // Generate base URL dynamically
                    string baseUrl = $"{Request.Scheme}://{Request.Host}";

                    // Fetch desk look-after employee details, if specified
                    string deskLookAfterInfo = "None";
                    if (!string.IsNullOrEmpty(leaveRecord.DeskLookByEmployeeId))
                    {
                        var deskLookAfterDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leaveRecord.DeskLookByEmployeeId, token);
                        if (deskLookAfterDetails != null)
                        {
                            deskLookAfterInfo = $"{deskLookAfterDetails.FirstName} {deskLookAfterDetails.LastName} ({deskLookAfterDetails.EmployeeCode})";
                        }
                        else
                        {
                            Console.WriteLine($"❌ Failed to fetch desk look-after employee details for ID: {leaveRecord.DeskLookByEmployeeId}");
                        }
                    }

                    // 1. Send email to the requesting employee
                    if (!string.IsNullOrEmpty(employeeDetails.PrimaryEmail))
                    {
                        string employeeSubject = $"Leave Request {(request.Status == "4" ? "Approved" : "Rejected")}";

                        StringBuilder employeeMessageBuilder = new StringBuilder();
                        employeeMessageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
                        employeeMessageBuilder.AppendLine($"<p>Dear {employeeDetails.FirstName},</p>");
                        if (request.Status == "4")
                        {
                            employeeMessageBuilder.AppendLine("<p>Congratulations! Your leave request has been approved.</p>");
                        }
                        else
                        {
                            employeeMessageBuilder.AppendLine($"<p>Your leave request has been rejected.</p>");
                        }
                        employeeMessageBuilder.AppendLine("<p><strong>Leave Details:</strong></p>");
                        employeeMessageBuilder.AppendLine("<ul>");
                        employeeMessageBuilder.AppendLine($"<li>Leave Type: {leaveType?.LeaveName ?? "N/A"}</li>");
                        employeeMessageBuilder.AppendLine($"<li>From Date: {leaveRecord.FromDate:dd MMM yyyy}</li>");
                        employeeMessageBuilder.AppendLine($"<li>To Date: {leaveRecord.ToDate:dd MMM yyyy}</li>");
                        employeeMessageBuilder.AppendLine($"<li>Total Days: {leaveRecord.TotalDays}</li>");
                        employeeMessageBuilder.AppendLine($"<li>Desk Look-After: {deskLookAfterInfo}</li>");
                        employeeMessageBuilder.AppendLine($"<li>Remarks: {leaveRecord.Remarks ?? "None"}</li>");
                        employeeMessageBuilder.AppendLine("</ul>");
                        employeeMessageBuilder.AppendLine("<p>You can check the status of your request in the System.</p>");
                        employeeMessageBuilder.AppendLine("<p>This is a system generated email. Please contact your reporting manager or HR team for any questions</p>");
                        employeeMessageBuilder.AppendLine("</div>");

                        try
                        {
                            await _emailComService.SendEmailFromCompanyAsync(companyId, employeeDetails.PrimaryEmail, employeeSubject, employeeMessageBuilder.ToString());
                            Console.WriteLine($"✅ Email sent to employee {employeeDetails.FirstName} {employeeDetails.LastName}.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Failed to send email to employee: {ex.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"❌ Employee {employeeDetails.FirstName} {employeeDetails.LastName} has no primary email.");
                    }

                    // 2. Send email to all HRs associated with the employee
                    var hrMappings = await _unitOfWork.empHrMailRepository.GetByEmployeeIdAsync(leaveRecord.EmployeeId, token);
                    if (hrMappings != null && hrMappings.Any())
                    {
                        foreach (var hrMapping in hrMappings)
                        {
                            var hrDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(hrMapping.HRId, token);
                            if (hrDetails == null)
                            {
                                Console.WriteLine($"❌ Failed to fetch HR details for ID: {hrMapping.HRId}");
                                continue;
                            }

                            if (string.IsNullOrEmpty(hrDetails.PrimaryEmail))
                            {
                                Console.WriteLine($"❌ HR {hrDetails.FirstName} {hrDetails.LastName} has no primary email.");
                                continue;
                            }

                            string hrSubject = $"Leave Request {(request.Status == "4" ? "Approved" : "Rejected")} Notification";

                            StringBuilder hrMessageBuilder = new StringBuilder();
                            hrMessageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
                            hrMessageBuilder.AppendLine($"<p>Dear {hrDetails.FirstName},</p>");
                            hrMessageBuilder.AppendLine($"<p>A leave request for {employeeDetails.FirstName} {employeeDetails.LastName} has been {(request.Status == "4" ? "approved" : "rejected")}.</p>");
                            hrMessageBuilder.AppendLine("<p><strong>Leave Details:</strong></p>");
                            hrMessageBuilder.AppendLine("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse;'>");
                            hrMessageBuilder.AppendLine("<tr><th>Employee</th><th>Department</th><th>Designation</th><th>Leave Type</th><th>From Date</th><th>To Date</th><th>Days</th><th>Desk Look-After</th><th>Remarks</th></tr>");
                            hrMessageBuilder.AppendLine("<tr>");
                            hrMessageBuilder.AppendLine($"<td>{employeeDetails.FirstName} {employeeDetails.LastName} ({employeeDetails.EmployeeCode})</td>");
                            hrMessageBuilder.AppendLine($"<td>{department?.DeptName ?? "N/A"}</td>");
                            hrMessageBuilder.AppendLine($"<td>{designation?.DesigName ?? "N/A"}</td>");
                            hrMessageBuilder.AppendLine($"<td>{leaveType?.LeaveName ?? "N/A"}</td>");
                            hrMessageBuilder.AppendLine($"<td>{leaveRecord.FromDate:dd MMM yyyy}</td>");
                            hrMessageBuilder.AppendLine($"<td>{leaveRecord.ToDate:dd MMM yyyy}</td>");
                            hrMessageBuilder.AppendLine($"<td>{leaveRecord.TotalDays}</td>");
                            hrMessageBuilder.AppendLine($"<td>{deskLookAfterInfo}</td>");
                            hrMessageBuilder.AppendLine($"<td>{leaveRecord.Remarks ?? "None"}</td>");
                            hrMessageBuilder.AppendLine("</tr>");
                            hrMessageBuilder.AppendLine("</table>");
                            hrMessageBuilder.AppendLine("<p><strong>Employee Details:</strong></p>");
                            hrMessageBuilder.AppendLine("<ul>");
                            hrMessageBuilder.AppendLine($"<li>Department: {department?.DeptName ?? "N/A"}</li>");
                            hrMessageBuilder.AppendLine($"<li>Designation: {designation?.DesigName ?? "N/A"}</li>");
                            hrMessageBuilder.AppendLine("</ul>");
                            hrMessageBuilder.AppendLine("<p><strong>Note:</strong> This is a notification for your information only.</p>");
                            hrMessageBuilder.AppendLine("<p>This is a system generated email.</p>");
                            hrMessageBuilder.AppendLine("</div>");

                            try
                            {
                                await _emailComService.SendEmailFromCompanyAsync(companyId, hrDetails.PrimaryEmail, hrSubject, hrMessageBuilder.ToString());
                                Console.WriteLine($"✅ Email sent to HR {hrDetails.FirstName} {hrDetails.LastName}.");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Failed to send email to HR: {ex.Message}");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"✅ No HRs found for employee ID: {leaveRecord.EmployeeId}");
                    }

                    // 3. Send email to desk look-after employee, if specified (only for Approved status)
                    if (request.Status == "4" && !string.IsNullOrEmpty(leaveRecord.DeskLookByEmployeeId))
                    {
                        var deskLookAfterDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(leaveRecord.DeskLookByEmployeeId, token);
                        if (deskLookAfterDetails != null)
                        {
                            if (!string.IsNullOrEmpty(deskLookAfterDetails.PrimaryEmail))
                            {
                                string deskLookAfterSubject = $"Leave Request Coverage Notification for {employeeDetails.FirstName} {employeeDetails.LastName}";

                                StringBuilder deskLookAfterMessageBuilder = new StringBuilder();
                                deskLookAfterMessageBuilder.AppendLine("<div style='font-family: Arial, sans-serif;'>");
                                deskLookAfterMessageBuilder.AppendLine($"<p>Dear {deskLookAfterDetails.FirstName},</p>");
                                deskLookAfterMessageBuilder.AppendLine($"<p>You have been assigned to cover the responsibilities of {employeeDetails.FirstName} {employeeDetails.LastName} during their leave, which has been approved.</p>");
                                deskLookAfterMessageBuilder.AppendLine("<p><strong>Leave Details:</strong></p>");
                                deskLookAfterMessageBuilder.AppendLine("<ul>");
                                deskLookAfterMessageBuilder.AppendLine($"<li>Employee: {employeeDetails.FirstName} {employeeDetails.LastName} ({employeeDetails.EmployeeCode})</li>");
                                deskLookAfterMessageBuilder.AppendLine($"<li>Leave Type: {leaveType?.LeaveName ?? "N/A"}</li>");
                                deskLookAfterMessageBuilder.AppendLine($"<li>From Date: {leaveRecord.FromDate:dd MMM yyyy}</li>");
                                deskLookAfterMessageBuilder.AppendLine($"<li>To Date: {leaveRecord.ToDate:dd MMM yyyy}</li>");
                                deskLookAfterMessageBuilder.AppendLine($"<li>Total Days: {leaveRecord.TotalDays}</li>");
                                deskLookAfterMessageBuilder.AppendLine($"<li>Remarks: {leaveRecord.Remarks ?? "None"}</li>");
                                deskLookAfterMessageBuilder.AppendLine("</ul>");
                                deskLookAfterMessageBuilder.AppendLine("<p>Please coordinate with your supervisor or HR for any additional instructions.</p>");
                                deskLookAfterMessageBuilder.AppendLine("<p>This is a system generated email. Please contact your reporting manager or HR team for any questions</p>");
                                deskLookAfterMessageBuilder.AppendLine("</div>");

                                try
                                {
                                    await _emailComService.SendEmailFromCompanyAsync(companyId, deskLookAfterDetails.PrimaryEmail, deskLookAfterSubject, deskLookAfterMessageBuilder.ToString());
                                    Console.WriteLine($"✅ Email sent to desk look-after employee {deskLookAfterDetails.FirstName} {deskLookAfterDetails.LastName}.");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"❌ Failed to send email to desk look-after employee: {ex.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"❌ Desk look-after employee {deskLookAfterDetails.FirstName} {deskLookAfterDetails.LastName} has no primary email.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"❌ Failed to fetch desk look-after employee details for ID: {leaveRecord.DeskLookByEmployeeId}");
                        }
                    }
                }
                // Save changes
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = true, message = "Updated successfully." });
            }
            catch (Exception ex)
            {
                // Log the exception (assuming a global exception handler or logger exists)
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveLeaveBalances([FromBody] LeaveBalanceSaveDTO request, CancellationToken token)
        {
            if (request?.LeaveBalanceUpdates == null || !request.LeaveBalanceUpdates.Any())
            {
                return BadRequest("No leave balance updates provided.");
            }

            var comId = User.GetCompanyId(); ;
            var userId = User.GetUserId();
            // Call the repository method to perform the bulk update
            var affectedRows = await _unitOfWork.empLeaveBalanceRepository.UpdateLeaveBalancesAsync(
                request.Year,
                request.LeaveBalanceUpdates,
                comId, userId
            );
            await _unitOfWork.SaveAsync(token);
            if (affectedRows == "Success")
            {
                return Ok(new { success = true, message = "leave balance(s) updated successfully." });
            }
            else
            {
                return NotFound("No leave balances were updated.");
            }
        }

        // Employee weekdays management

        //Method to save employee weekdays


        [HttpPost]
        public async Task<IActionResult> SaveEmpWeekdays([FromBody] WeekdaysApplyDto model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Unit data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { error = true, message = "Invalid user or company data" });
                }
                else if (model.EmpIds == null || !model.EmpIds.Any())
                {
                    return BadRequest(new { error = true, message = "Employee IDs are required" });
                }

                // Audit logging setup
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = true; 

                // existing entries 
                var existingEntries = await _unitOfWork.empweekdaysRepository.GetByConditionAsync(
                    e => e.CompanyId == companyId && model.EmpIds.Contains(e.EmpId),
                    token
                );

                if (existingEntries != null && existingEntries.Any())
                {
                    oldDetached = existingEntries.Select(e => JsonSerializer.Deserialize<Empweekdays>(
                        JsonSerializer.Serialize(e, jsonOptions), jsonOptions
                    )).ToList();
                }

                
                if (existingEntries != null && existingEntries.Any())
                {
                    await _unitOfWork.empweekdaysRepository.RemoveRangeAsync(existingEntries);
                }

                foreach (var empId in model.EmpIds)
                {
                    await _unitOfWork.empweekdaysRepository.AddAsync(new Empweekdays
                    {
                        EmpId = empId,
                        Sun = model.Sun,
                        Mon = model.Mon,
                        Tue = model.Tue,
                        Wed = model.Wed,
                        Thu = model.Thu,
                        Fri = model.Fri,
                        Sat = model.Sat,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        Id = Guid.NewGuid().ToString()
                    });
                }

                await _unitOfWork.SaveAsync(token);

                
                var newDetached = model.EmpIds.Select(empId => new
                {
                    EmpId = empId,
                    Sun = model.Sun,
                    Mon = model.Mon,
                    Tue = model.Tue,
                    Wed = model.Wed,
                    Thu = model.Thu,
                    Fri = model.Fri,
                    Sat = model.Sat,
                    CompanyId = companyId
                }).ToList();

                // Audit log insert
                await InsertIntoAuditLog(
                    tableName: "Empweekdays",
                    action: "Update", 
                    oldValues: oldDetached,  
                    newValues: newDetached,
                    changedColumns: $"CompanyId: {companyId} | EmployeeIds Count: {model.EmpIds?.Count() ?? 0}"

                );

                return Ok(new { error = false, message = "Saved successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }


        // Method to get employee weekdays by Employee ID
        [AllowAnonymous]
        public async Task<JsonResult> GetEmpWeekdays(CancellationToken token, string empId)
        {
            try
            {
                // Validate Employee ID
                if (string.IsNullOrEmpty(empId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Employee ID is required."
                    });
                }

                // Retrieve weekdays data for the specific employee
                var weekdaysList = await _unitOfWork.empweekdaysRepository.GetEmpWeekdaysByEmpIdAsync(empId, token);

                if (weekdaysList == null || !weekdaysList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No data found for the specified Employee ID."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = weekdaysList
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to get employee weekends by Employee ID
        public async Task<IActionResult> GetEmpWeekendsByEmpId(string empId, CancellationToken token)
        {
            try
            {
                // Validate Employee ID
                if (string.IsNullOrEmpty(empId))
                {
                    return BadRequest(new { error = true, message = "Employee ID is required." });
                }
                // Retrieve weekdays data for the specific employee
                var weekendsList = await _unitOfWork.empweekdaysRepository.GetEmpWeekendsByEmpIdAsync(empId, token);
                if (weekendsList == null || !weekendsList.Any())
                {
                    return NotFound(new { error = true, message = "No data found for the specified Employee ID." });
                }
                return Ok(new { error = false, data = weekendsList });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<bool> UploadExcel([FromForm] IFormFile excel, CancellationToken token)
        {
            string filePath = null;
            Console.WriteLine("ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd");
            try
            {
                if (excel == null || excel.Length == 0)
                {
                    return false;
                }

                var file = excel;
                string extension = Path.GetExtension(file.FileName).ToLower();
                if (extension != ".xls" && extension != ".xlsx")
                {
                    throw new Exception("Invalid file format");
                }

                filePath = _fileService.FileUploadProcessing(file, "Media/LeaveBalance");

                ExcelPackage.License.SetNonCommercialOrganization("GTR");

                DataTable dt = new DataTable();

                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var workbook = package.Workbook;
                    if (workbook.Worksheets.Count == 0)
                    {
                        throw new Exception("No sheet found in Excel file.");
                    }

                    var worksheet = workbook.Worksheets.First();
                    var columnCount = worksheet.Dimension.Columns;
                    var rowCount = worksheet.Dimension.Rows;

                    // Load columns
                    for (int col = 1; col <= columnCount; col++)
                    {
                        dt.Columns.Add(worksheet.Cells[1, col].Text.Trim());
                    }

                    // Load rows
                    for (int row = 2; row <= rowCount; row++)
                    {
                        var dataRow = dt.NewRow();
                        for (int col = 1; col <= columnCount; col++)
                        {
                            dataRow[col - 1] = worksheet.Cells[row, col].Text;
                        }
                        dt.Rows.Add(dataRow);
                    }
                }

                if (dt == null || dt.Rows.Count == 0)
                {
                    throw new Exception("No data found in Excel file.");
                }

                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                // Get all leave types for the company
                var leaves = (await _unitOfWork.leaveRepository.GetByConditionAsync(
                    predicate: u => u.CompanyId == companyId,
                    token
                )).Where(l => l != null).ToList();

                // Create a mapping of column names to leave types
                var leaveColumnMapping = leaves.ToDictionary(
                    l => l.DisplayName.ToLower().Trim(),
                    l => l
                );

                // Validate required columns exist
                if (!dt.Columns.Contains("EmpCode") || !dt.Columns.Contains("Year"))
                {
                    throw new Exception("Required columns 'EmpCode' and 'Year' must be present in the Excel file.");
                }

                var leaveBalances = new List<EmpLeaveBalance>();

                foreach (DataRow row in dt.Rows)
                {
                    string empCode = row["EmpCode"]?.ToString().Trim();
                    if (string.IsNullOrEmpty(empCode))
                    {
                        continue;
                    }

                    var empId = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                        selector: u => u.Id,
                        token,
                        predicate: u => u.EmployeeCode == empCode && u != null
                    );

                    if (empId == null)
                    {
                        throw new Exception("Employee not found!!");
                    }

                    int year = Convert.ToInt32(row["Year"]);

                    var employee = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                        selector: u => new { u.Id, u.JoiningDate },
                        token,
                        predicate: u => u.Id == empId && u != null
                    );

                    foreach (DataColumn column in dt.Columns)
                    {
                        string columnName = column.ColumnName.ToLower().Trim();
                        if (leaveColumnMapping.TryGetValue(columnName, out var leaveType))
                        {
                            if (!decimal.TryParse(row[column.ColumnName]?.ToString(), out decimal initialBalance))
                            {
                                continue;
                            }

                            double balanceValueAsDouble = Math.Round((double)initialBalance, MidpointRounding.AwayFromZero);

                            var existingBalance = _unitOfWork.empLeaveBalanceRepository.FindWhere(
                                predicate: elb => elb.EmpId == empId &&
                                                  elb.LeaveTypeId == leaveType.Id &&
                                                  elb.Year == year && elb != null);

                            if (existingBalance != null && existingBalance.Balance == balanceValueAsDouble)
                            {
                                continue;
                            }

                            if (balanceValueAsDouble == 0)
                            {
                                balanceValueAsDouble = Math.Round((double)leaveType.LeavePerPeriod, MidpointRounding.AwayFromZero);
                            }

                            double carryForwardedBalance = 0;
                            int previousYear = year - 1;
                            var previousYearBalance = _unitOfWork.empLeaveBalanceRepository.FindWhere(
                                predicate: elb => elb.EmpId == empId &&
                                                  elb.LeaveTypeId == leaveType.Id &&
                                                  elb.Year == previousYear && elb != null);

                            if (previousYearBalance != null)
                            {
                                double carryForwardPercentage = leaveType.PercentageLeaveCarriedForward / 100.0;
                                double maxCarryForwardDays = carryForwardPercentage * previousYearBalance.Balance;

                                carryForwardedBalance = previousYearBalance.Used >= maxCarryForwardDays
                                    ? previousYearBalance.Balance - previousYearBalance.Used
                                    : Math.Min(previousYearBalance.Balance, maxCarryForwardDays);

                                carryForwardedBalance = Math.Round(carryForwardedBalance, MidpointRounding.AwayFromZero);
                            }

                            double totalBalanceToUpdate = Math.Round(balanceValueAsDouble + carryForwardedBalance, MidpointRounding.AwayFromZero);
                            double monthlyLeave = Math.Round(totalBalanceToUpdate / 12, MidpointRounding.AwayFromZero);

                            if (leaveType.Proportionately.GetValueOrDefault() &&
                                employee.JoiningDate.HasValue &&
                                employee.JoiningDate.Value.Year == year)
                            {
                                int joiningMonth = employee.JoiningDate.Value.Month;
                                int monthsRemaining = 13 - joiningMonth;

                                totalBalanceToUpdate = Math.Round(monthlyLeave * monthsRemaining, MidpointRounding.AwayFromZero);
                                monthlyLeave = Math.Round(totalBalanceToUpdate / monthsRemaining, MidpointRounding.AwayFromZero);
                            }

                            double availableLeave = leaveType.Proportionately.GetValueOrDefault() ? monthlyLeave : totalBalanceToUpdate;

                            if (existingBalance == null)
                            {
                                var newBalance = new EmpLeaveBalance
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    EmpId = empId,
                                    LeaveTypeId = leaveType.Id,
                                    Year = year,
                                    Balance = totalBalanceToUpdate,
                                    Available = availableLeave,
                                    CompanyId = companyId,
                                    CreatedByUserId = userId,
                                    IsDelete = false
                                };

                                leaveBalances.Add(newBalance);
                            }
                            else
                            {
                                existingBalance.Balance = totalBalanceToUpdate;
                                existingBalance.Available = availableLeave;
                                _unitOfWork.empLeaveBalanceRepository.EditAsync(existingBalance);
                            }
                        }
                    }
                }

                if (leaveBalances.Any())
                {
                    await _unitOfWork.empLeaveBalanceRepository.AddRangeAsync(leaveBalances);
                }
                await _unitOfWork.SaveAsync(token);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (!string.IsNullOrEmpty(filePath))
                {
                    _fileService.DeleteFile(filePath);
                }
            }
        }

        [HttpGet]
        public async Task<IActionResult> SampleLeaveBalance(CancellationToken token)
        {
            ExcelPackage.License.SetNonCommercialOrganization("GTR");
            var companyId = User.GetCompanyId(); ;

            var leaves = await _unitOfWork.leaveRepository.GetAsync(
                filter: u => u.CompanyId == companyId,
                orderBy: u => u.OrderBy(y => y.DisplayName),
                isTrackingOff: true
            );

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet
                var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                // Modify column names (headers)
                worksheet.Cells[1, 1].Value = "EmpCode";
                worksheet.Cells[1, 2].Value = "Year";
                // Index of third column
                var n = 3;

                // Add leave names dynamically to the columns
                foreach (var leave in leaves)
                {
                    worksheet.Cells[1, n].Value = leave.DisplayName; // Assuming leave has a property DisplayName
                    n++;// Increment column index
                }

                // Add some rows of data (random data with all leave values as 0)
                var row = 2; // Start at row 2 for data
                for (int i = 0; i < 5; i++) // Generating 5 random rows
                {
                    // Get a random valid employee code from the database
                    var empcode = await _unitOfWork.employeeRepository
                        .SingleOrDefaultAsync(
                            selector: x => new { x.EmployeeCode, x.Id },  // Select the properties you want
                            token: token,
                            predicate: x => x.CompanyId == companyId && !string.IsNullOrEmpty(x.EmployeeCode),
                            orderBy: x => x.OrderBy(y => Guid.NewGuid()));  // Correcting the ordering expression

                    worksheet.Cells[row, 1].Value = empcode.EmployeeCode; // Set the valid empcode
                    worksheet.Cells[row, 2].Value = DateTime.UtcNow.Year; // Current year

                    // For each leave, set the value as 0
                    n = 3; // Start from the 3rd column for leave data
                    foreach (var leave in leaves)
                    {
                        worksheet.Cells[row, n].Value = 0; // All leaves set to 0
                        n++;
                    }

                    row++; // Move to the next row
                }

                // Set the content type for Excel
                var fileContent = package.GetAsByteArray();

                // Return the file as a stream (for download)
                return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "dynamic_excel_file.xlsx");
            }
        }

        // Method to get fixed attendance data based on the request
        [HttpPost]
        public async Task<IActionResult> GetFixedAttendanceData([FromBody] AttendanceDataRequest request, CancellationToken token)
        {
            try
            {
                // Validate request
                if (request == null)
                {
                    return BadRequest("Invalid request data");
                }

                // Get claims
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("Invalid company id");
                }

                // Prepare parameters for the stored procedure
                var parameters = new DynamicParameters();
                parameters.Add("process_date_start", request.ProcessDateStart, DbType.Date);
                parameters.Add("process_date_end", request.ProcessDateEnd, DbType.Date);
                parameters.Add("filter_type", request.Type, DbType.String);
                parameters.Add("filter_id", request.Id, DbType.String);
                parameters.Add("secondary_search_term", request.secondarySearchTerm, DbType.String);
                parameters.Add("page_number", request.PageNumber, DbType.Int16);
                parameters.Add("page_size", request.PageSize, DbType.Int16);
                parameters.Add("company_id", companyId, DbType.String);
                parameters.Add("total_records", dbType: DbType.Int32, direction: ParameterDirection.Output);

                // Prepare the SQL query to call the function
                const string sql = @"
            SELECT * FROM public.fn_get_fixedattendance_data(
                @process_date_start,
                @process_date_end,
                @filter_type,
                @filter_id,
                @page_number,
                @page_size,
                @company_id,
                @secondary_search_term
            );";

                // Execute the query and get the results
                var items = await _rawQueryHelper.QueryAsync<AttendanceDto>(sql, parameters);

                // Iterate through the items to fetch shift names
                foreach (var item in items)
                {
                    // Fetch the shift name based on the Shift_Id
                    var shiftName = await _unitOfWork.shiftRepository.SingleOrDefaultAsync(
                        selector: u => u.ShiftName,
                        token: token,
                        predicate: u => u.Id == item.Shift_Id
                    );

                    item.Shift_Name = shiftName;
                }

                // Get the total records from the output parameter
                var totalRecords = parameters.Get<int?>("total_records") ?? 0;

                var result = new PagedResultFx
                {
                    Items = items.ToList(),
                    TotalRecords = totalRecords,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }


        //Method to get employee job card data with analytics
        [HttpGet]
         public async Task<IActionResult> GetJobCardData(string employeeId, string companyId, string startDate, string endDate,
             double timezoneOffset, CancellationToken cancellationToken, bool includeStats = false)
        {
            try
            {
                // Input validation (existing code remains the same)
                if (string.IsNullOrWhiteSpace(employeeId) ||
                    string.IsNullOrWhiteSpace(companyId) ||
                    string.IsNullOrWhiteSpace(startDate) ||
                    string.IsNullOrWhiteSpace(endDate))
                {
                    return BadRequest("One or more required parameters are missing.");
                }

                // Date parsing (existing code remains the same)
                if (!DateTime.TryParse(startDate, out var parsedStartDate) ||
                    !DateTime.TryParse(endDate, out var parsedEndDate))
                {
                    return BadRequest("Invalid date format for startDate or endDate.");
                }

                parsedStartDate = parsedStartDate.Date;
                parsedEndDate = parsedEndDate.Date;

                // Get job card data using the raw query helper
                var query = $@"
                 SELECT *
                 FROM public.get_employee_jobcard(
                     '{employeeId}',
                     '{companyId}',
                     '{parsedStartDate:yyyy-MM-ddTHH:mm:ssZ}',
                     '{parsedEndDate:yyyy-MM-ddTHH:mm:ssZ}'
                 );";
                var jobCardData = await _rawQueryHelper.QueryAsync<dynamic>(query, cancellationToken);

                if (jobCardData == null || !jobCardData.Any())
                {
                    return NotFound("No job card data found for the specified parameters.");
                }

                var leaveList = await _unitOfWork.leaveRepository.GetLeaveListAsync("", companyId, CancellationToken.None, 1, 10);

                // Calculate analytics
                var analytics = new EmployeeShiftAttendanceSummaryDTO
                {
                    TotalDays = (parsedEndDate - parsedStartDate).Days + 1,
                    Present = jobCardData.Count(d => (string)d.defaultstatus == "P" || (string)d.defaultstatus == "L" ||
                        (((string)d.defaultstatus == "W" || (string)d.defaultstatus == "H" || (string)d.defaultstatus == "WH") && (d.inpunchtime.AddHours(timezoneOffset).TimeOfDay > new TimeSpan(0, 0, 0)))),
                    Absent = jobCardData.Count(d => (string)d.defaultstatus == "A"),
                    Weekends = jobCardData.Count(d => ((string)d.defaultstatus == "W" || (string)d.defaultstatus == "WH")),
                    Holidays = jobCardData.Count(d => ((string)d.defaultstatus == "H" || (string)d.defaultstatus == "WH")),

                    // Calculate total worked time
                    TotalWorkedTime = jobCardData
                        //.Where(d => d.workedtime != TimeSpan.Zero)
                        .Sum(d => d.workedtime == null? 0 : ((TimeSpan)d.workedtime).TotalHours),

                    // Calculate total overtime as a sum of floating point values
                    // Note: Ensure that the field 'payableovertimeinhours' is of a compatible type
                    // and that it can be summed directly.
                    TotalOvertime = jobCardData
                        .Sum(d => ((double)d.payableovertimeinhours)),

                    TotalLateDuration = jobCardData
                        .Sum(d => d.workedtime == null? 0 : ((TimeSpan)d.lateduration).TotalHours),

                    LateDays = jobCardData.Count(d => d.defaultstatus == "L"),
                    // Check if the status represents one of the display names for a leave practiced by the company
                    LeaveDays = jobCardData.Count(d => leaveList.Select(l => l.DisplayName).Contains((string)d.defaultstatus)),
                    // Calculate attendance percentage
                    AttendancePercentage = jobCardData.Count(d => ((string)d.defaultstatus == "P") || ((string)d.defaultstatus == "L")) * 100.0 /
                        ((parsedEndDate - parsedStartDate).Days + 1),
                    OvertimeDays = jobCardData.Count(d => ((double)d.payableovertimeinhours) > 0)
                };


                if (includeStats)
                {
                    var sql = $@"SELECT 
                         missed_shift_days AS missed_count, 
                         early_out_days AS early_out_count,
                         incomplete_days AS incomplete_count
                     FROM public.get_employee_shift_attendance_summary('{employeeId}',
                     '{companyId}',
                     '{parsedStartDate:yyyy-MM-ddTHH:mm:ssZ}',
                     '{parsedEndDate:yyyy-MM-ddTHH:mm:ssZ}'
                 );";

                    var parameters = new
                    {
                        emp_id = employeeId,
                        company_id = companyId,
                        from_date = parsedStartDate,
                        to_date = parsedEndDate
                    };
                    var jobCardDataStats = await _rawQueryHelper.QueryAsync<EmployeeShiftAttendanceStatsDTO>(sql, parameters);

                    var stats = jobCardDataStats.FirstOrDefault();
                    if (stats != null)
                    {
                        analytics.MissedShift = stats.missed_count;
                        analytics.DaysOut = stats.early_out_count;
                        analytics.IncompleteRecords = stats.incomplete_count;
                    }
                }
                // Return combined data
                return Ok(new
                {
                    JobCardData = jobCardData,
                    Analytics = analytics
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendComEmailTest([FromForm] EmailComRequestDto request)
        {
            try
            {
                Stream? fileStream = null;

                if (request.Attachment != null)
                {
                    fileStream = request.Attachment.OpenReadStream();
                }

                await _emailComService.SendEmailFromCompanyAsync(
                    request.CompanyId,
                    request.Email,
                    request.Subject,
                    request.HtmlMessage,
                    fileStream,
                    request.Attachment?.FileName
                );

                return Ok(new { message = "Email sent successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // Method to get employee job card information
        [HttpGet]
        public async Task<ActionResult<EmpJobCardInfoDto>> GetEmpJobCardInfo(string employeeId, string companyId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(employeeId) || string.IsNullOrWhiteSpace(companyId))
            {
                return BadRequest("EmployeeId and CompanyId are required.");
            }

            // Split the received employee ID(s) by ","
            List<string> particularEmployeeIds = employeeId.Split(",").ToList();
            // Initialize a list of particular employee data
            List<EmpJobCardInfoDto?> employeeData = new List<EmpJobCardInfoDto?>();
            // Initialize a counter to count the number of employees
            int count = 0;
            // Get the number of employee IDs passed
            int particularEmployeeIdCount = particularEmployeeIds.Count();
            foreach (string particularEmployeeId in particularEmployeeIds)
            {
                // Fetch employee data using the repository method
                EmpJobCardInfoDto? particularEmployeeData = await _unitOfWork.employeeRepository.GetEmpJobCardInfoAsync(particularEmployeeId, companyId, cancellationToken);
                count++;
                // Check if the received data is null
                if (particularEmployeeData == null)
                {
                    continue;
                }
                employeeData.Add(particularEmployeeData);
            }


            if (employeeData.Count() == 0)
            {
                return NotFound(particularEmployeeIdCount == 1 ? "Employee not found." : "The employees were not found.");
            }

            return Ok(employeeData);
        }

        // Method to update fixed attendance records
        [HttpPost]
        public async Task<IActionResult> UpdateFixedAttendance([FromBody] List<FxAttendanceDTO> request, CancellationToken token)
        {
            try
            {
                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();

                // Iterate through each item in the request
                foreach (var item in request)
                {
                    item.ComId = companyId;
                    item.UserId = userId;

                    await _unitOfWork.fixedAttendanceRepository.UpdateFixedAttendance(item, token);
                }

                // Call SaveChanges at the UnitOfWork level after processing all items.
                await _unitOfWork.SaveAsync(token);

                if (request.Count > 0)
                {
                    string query = $@"CALL prc_attendanceprocess('{companyId}', '{request[0].Punch_Date.ToString("dd-MMM-yyyy")}');";

                    var result = await _rawQueryHelper.ExecuteAsync(query);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return Ok();
        }

        // Method to get raw data main records
        [HttpGet]
        public async Task<IActionResult> GetRawDataMain(DateTime? From, DateTime To, int pageNumber = 1, int pageSize = 10, CancellationToken token = default)
        {
            try
            {
                var companyId = User.GetCompanyId();

                // Retrieve data and total count
                var (data, totalRecords) = await _unitOfWork.RawDataUploadRepository
                    .GetRawDataMain(From, To, companyId, pageNumber, pageSize, token);

                // Calculate the total number of pages
                int lastPage = (int)Math.Ceiling((double)totalRecords / pageSize);

                // Return data in the required format
                return Ok(new
                {
                    data,         // Paginated data
                    last_page = lastPage, // Total pages for Tabulator
                    pageNumber,   // Current page number (optional)
                    pageSize,      // Current page size (optional)
                    totalRecords
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to get raw data uploads based on the provided parameters
        [HttpGet]
        public async Task<IActionResult> GetRawDataUploads(DateTime? From, DateTime To, float timezoneOffset = 6, string searchQuery = "", int pageNumber = 1, int pageSize = 0, CancellationToken token = default)
        {
            try
            {
                var companyId = User.GetCompanyId();

                // Retrieve data and total count
                var (data, totalRecords) = await _unitOfWork.RawDataUploadRepository
                    .GetRawDataUploads(From, To, searchQuery, timezoneOffset, companyId, pageNumber, pageSize, token);

                // Calculate the total number of pages
                int lastPage = pageSize == 0 ? 1 : (int)Math.Ceiling((double)totalRecords / pageSize);

                // Return data in the required format
                return Ok(new
                {
                    data,         // Paginated data
                    last_page = lastPage, // Total pages for Tabulator
                    pageNumber,   // Current page number (optional)
                    pageSize,      // Current page size (optional)
                    totalRecords
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to get department based attendance statistics for a specific date
        public async Task<IActionResult> GetDailyAttendanceSummaryList(CancellationToken token, DateTime theDate, float timezoneOffset = 6, string searchQuery = "")
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                // Get the department statistics for the specified date
                var result = await _unitOfWork.employeeRepository.GetDepartmentStatisticsAsync(companyId, theDate, timezoneOffset, searchQuery, token);

                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // This method retrieves daily attendance records for employees within a specified date range.
        // It receives parameters such as From date, To date, search term, page size, page number, and time zone name.
        [HttpPost]
        public async Task<IActionResult> GetDailyAttendance(CancellationToken token, DateTime? From, DateTime To, string searchTerm = "", int pageSize = 0, int pageNumber = 1, float timezoneOffset = 6)
        {
            try
            {
                // Get the company ID from the user's claims
                var companyId = User.GetCompanyId(); ;

                // Get the daily attendance list from the repository
                var result = await _unitOfWork.employeeRepository.GetDailyAttendanceList(companyId, From, To, pageNumber, pageSize, searchTerm, timezoneOffset, token);

                // Return the result as a paginated response
                return Ok(result);
            }
            catch (Exception)
            {
                // Log the exception and rethrow it
                throw;
            }
        }

        // Method to get attendance statuses for a given search term
        [HttpGet]
        public async Task<List<SelectListdto>> GetAttendanceStatuses(string searchTerm, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                var result = await _unitOfWork.fixedAttendanceRepository.GetAttendanceStatusesAsync(searchTerm, companyId, token);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        // View method for Shift Adjust Upload page
        public ActionResult ShiftAdjustUpload()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // Method to get the count of shift adjustments from an uploaded Excel file
        [HttpPost]
        public async Task<IActionResult> GetShiftAdjustUploadCount([FromBody] List<ShiftAdjustUploadDto> shiftAdjustmentRequests, CancellationToken token)
        {
            if (shiftAdjustmentRequests == null || !shiftAdjustmentRequests.Any())
            {
                return BadRequest("The shift adjustment list is empty. Please check the Excel data again.");
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                // Get the employee Ids for the provided employee codes as a dictionary
                var employeeIdsForCodes = await _unitOfWork.shiftAdjustRepository.GetEmployeeIdsByCodesAndCompany(shiftAdjustmentRequests.Select(x => x.EmployeeCode).ToList(), companyId, token);

                // Get the shift Ids for the provided shift names as a dictionary
                var shiftIdsForShiftNames = await _unitOfWork.shiftAdjustRepository.GetShiftIdsByShiftNamesAndCompany(shiftAdjustmentRequests.Select(x => x.ShiftName.ToLower()).ToList(), companyId, token);

                var processedRequests = new List<ShiftAdjust>();

                List<string> outlierEmployeeCodes = new List<string>();

                foreach (var request in shiftAdjustmentRequests)
                {
                    // Validate Employee Code
                    if (string.IsNullOrEmpty(request.EmployeeCode))
                    {
                        return BadRequest($"Employee Code is required for all shift adjustment requests.");
                    }

                    // Check if the employee ID dictionary contains the employee code
                    if (!employeeIdsForCodes.ContainsKey(request.EmployeeCode))
                    {
                        outlierEmployeeCodes.Add(request.EmployeeCode);
                        continue; // Skip this request if the employee code is not found
                    }

                    // Validate and Convert Dates to UTC after converting to Datetime
                    var fromDate = request.FromDate.HasValue
                        ? DateTime.SpecifyKind(request.FromDate.Value, DateTimeKind.Utc)
                        : throw new ArgumentException($"From Date is required for employee {request.EmployeeCode}.");
                    var toDate = request.ToDate.HasValue
                        ? DateTime.SpecifyKind(request.FromDate.Value, DateTimeKind.Utc)
                        : throw new ArgumentException($"To Date is required for employee {request.EmployeeCode}.");

                    if (string.IsNullOrEmpty(employeeIdsForCodes[request.EmployeeCode]))
                    {
                        // Log detailed information about the failed employee lookup
                        return BadRequest($"Employee with code {request.EmployeeCode} not found in the company.");
                    }

                    // Create a new ShiftAdjust object for the request
                    var adjustmentRequest = new ShiftAdjust
                    {
                        Id = Guid.NewGuid().ToString(),
                        EmpId = employeeIdsForCodes[request.EmployeeCode],
                        CompanyId = companyId,
                        FromDate = fromDate,
                        ToDate = toDate,
                        ShiftId = shiftIdsForShiftNames[request.ShiftName],
                    };

                    processedRequests.Add(adjustmentRequest);
                }
                // Make the outlier employee codes distinct
                outlierEmployeeCodes = outlierEmployeeCodes.Distinct().ToList();

                return Ok(new
                {
                    Message = "Shift adjustment records counted successfully.\n\n" + (outlierEmployeeCodes.Count > 0 ?
                        (outlierEmployeeCodes.Count > 1 ?
                            $"Employees with codes {string.Join(", ", outlierEmployeeCodes)} not found in the company.\n\n" : $"Employee with code {outlierEmployeeCodes[0]} not found in the company.\n\n") : "\n"),
                    ProcessedCount = processedRequests.Count
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to save the shift adjustments from the uploaded Excel file
        [HttpPost]
        public async Task<IActionResult> SaveShiftAdjustUpload([FromBody] List<ShiftAdjustUploadDto> shiftAdjustmentRequests, CancellationToken token)
        {
            if (shiftAdjustmentRequests == null || !shiftAdjustmentRequests.Any())
            {
                return BadRequest("The shift adjustment list is empty. Please check the Excel data again.");
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                // Get the employee Ids for the provided employee codes as a dictionary
                var employeeIdsForCodes = await _unitOfWork.shiftAdjustRepository.GetEmployeeIdsByCodesAndCompany(shiftAdjustmentRequests.Select(x => x.EmployeeCode).ToList(), companyId, token);

                // Get the shift Ids for the provided shift names as a dictionary
                var shiftIdsForShiftNames = await _unitOfWork.shiftAdjustRepository.GetShiftIdsByShiftNamesAndCompany(shiftAdjustmentRequests.Select(x => x.ShiftName.ToLower()).ToList(), companyId, token);

                var processedRequests = new List<ShiftAdjust>();

                foreach (var request in shiftAdjustmentRequests)
                {
                    // Validate Employee Code
                    if (string.IsNullOrEmpty(request.EmployeeCode))
                    {
                        return BadRequest($"Employee Code is required for all shift adjustment requests.");
                    }

                    // Check if the employee ID dictionary contains the employee code
                    if (!employeeIdsForCodes.ContainsKey(request.EmployeeCode))
                    {
                        continue; // Skip this request if the employee code is not found
                    }

                    // Validate and Convert Dates to UTC after converting to Datetime
                    var fromDate = request.FromDate.HasValue
                        ? DateTime.SpecifyKind(request.FromDate.Value, DateTimeKind.Utc)
                        : throw new ArgumentException($"From Date is required for employee {request.EmployeeCode}.");
                    var toDate = request.ToDate.HasValue
                        ? DateTime.SpecifyKind(request.FromDate.Value, DateTimeKind.Utc)
                        : throw new ArgumentException($"To Date is required for employee {request.EmployeeCode}.");

                    if (string.IsNullOrEmpty(employeeIdsForCodes[request.EmployeeCode]))
                    {
                        // Log detailed information about the failed employee lookup
                        return BadRequest($"Employee with code {request.EmployeeCode} not found in the company.");
                    }

                    var adjustmentRequest = new ShiftAdjust
                    {
                        Id = Guid.NewGuid().ToString(),
                        EmpId = employeeIdsForCodes[request.EmployeeCode],
                        CompanyId = companyId,
                        FromDate = fromDate,
                        ToDate = toDate,
                        ShiftId = shiftIdsForShiftNames[request.ShiftName],
                    };

                    processedRequests.Add(adjustmentRequest);
                }

                // Bulk insert
                _unitOfWork.shiftAdjustRepository.AddRange(processedRequests);
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    Message = "Shift adjustment list saved successfully.",
                    ProcessedCount = processedRequests.Count
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // View method for Data Import Excel Upload page
        public ActionResult DataImportExcelUpload()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // Method to get the count of raw data records from an uploaded Excel file
        [HttpPost]
        public async Task<IActionResult> GetRawDataUploadCount([FromBody] List<RawDataExcelUploadDTO> rawDataRecords, CancellationToken token)
        {
            if (rawDataRecords == null || !rawDataRecords.Any())
            {
                return BadRequest("The raw data list is empty. Please check the Excel data again.");
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                // Get the employee Ids for the provided employee codes as a dictionary
                var employeeIdsForFingerIds = await _unitOfWork.RawDataUploadRepository
                    .GetEmployeeIdsByFingerIdsAndCompany(
                        rawDataRecords.Select(x => x.CardNo).Distinct().ToList(),
                        companyId,
                        token);

                var processedRecords = new List<FixedAttendance>();
                var outlierCardNos = new HashSet<string>();

                foreach (var request in rawDataRecords)
                {
                    // Validate Employee Code
                    if (string.IsNullOrEmpty(request.CardNo))
                    {
                        continue;
                    }

                    // Check if the employee ID dictionary contains the employee code
                    if (!employeeIdsForFingerIds.ContainsKey(request.CardNo) ||
                        string.IsNullOrEmpty(employeeIdsForFingerIds[request.CardNo]))
                    {
                        outlierCardNos.Add(request.CardNo);
                        continue;
                    }

                    // Validate and Convert Dates to UTC
                    var punchDate = DateTime.SpecifyKind(
                        request.PunchDate.ToDateTime(TimeOnly.MinValue),
                        DateTimeKind.Utc
                    );

                    var adjustmentRequest = new FixedAttendance
                    {
                        Id = Guid.NewGuid().ToString(),
                        EmpId = employeeIdsForFingerIds[request.CardNo],
                        CompanyId = companyId,
                        PunchDate = punchDate
                    };

                    processedRecords.Add(adjustmentRequest);
                }

                // Build message
                var messageBuilder = new System.Text.StringBuilder();
                messageBuilder.Append("Raw data for attendance records counted successfully.\n\n");

                if (outlierCardNos.Any())
                {
                    var sortedOutliers = outlierCardNos.OrderBy(x => x).ToList();
                    if (sortedOutliers.Count == 1)
                    {
                        messageBuilder.Append($"Employee with card no. {sortedOutliers[0]} not found in the company.\n\n");
                    }
                    else
                    {
                        messageBuilder.Append($"Employees with card nos. {string.Join(", ", sortedOutliers)} not found in the company.\n\n");
                    }
                }

                var response = new RawDataUploadCountResponse
                {
                    Message = messageBuilder.ToString(),
                    ProcessedCount = processedRecords.Count
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ErrorResponse
                {
                    Message = "An error occurred while counting raw data.",
                    Error = ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

        // Method to save the raw data records from the uploaded Excel file
        [HttpPost]
        public async Task<IActionResult> SaveRawDataUpload([FromBody] RawDataUploadRequest request, CancellationToken token)
        {
            if (request?.RawDataRecords == null || !request.RawDataRecords.Any())
            {
                return BadRequest("The raw data list is empty. Please check the Excel data again.");
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                // Get the employee Ids for the provided employee codes as a dictionary
                var employeeIdsForFingerIds = await _unitOfWork.RawDataUploadRepository
                    .GetEmployeeIdsByFingerIdsAndCompany(
                        request.RawDataRecords.Select(x => x.CardNo).Distinct().ToList(),
                        companyId,
                        token);

                var processedRecords = new List<RawDataUpload>();
                var notFoundCardNumbers = new HashSet<string>();

                foreach (var record in request.RawDataRecords)
                {
                    // Validate Card Number
                    if (string.IsNullOrEmpty(record.CardNo))
                    {
                        continue;
                    }

                    // Check if the card no. dictionary contains the employee code
                    if (!employeeIdsForFingerIds.ContainsKey(record.CardNo) ||
                        string.IsNullOrEmpty(employeeIdsForFingerIds[record.CardNo]))
                    {
                        notFoundCardNumbers.Add(record.CardNo);
                        continue;
                    }

                    // Create local datetime from DateOnly and TimeOnly (treated as local timezone)
                    var localPunchDateTime = new DateTime(
                        record.PunchDate.Year,
                        record.PunchDate.Month,
                        record.PunchDate.Day,
                        record.PunchTime.Hour,
                        record.PunchTime.Minute,
                        record.PunchTime.Second,
                        DateTimeKind.Unspecified
                    );

                    // Convert local time to UTC by subtracting the timezone offset
                    var utcPunchDateTime = DateTime.SpecifyKind(
                        localPunchDateTime.AddHours(-request.TimezoneOffset),
                        DateTimeKind.Utc
                    );

                    // Store just the date part (no time, no timezone conversion)
                    var punchDateOnly = DateTime.SpecifyKind(
                        new DateTime(record.PunchDate.Year, record.PunchDate.Month, record.PunchDate.Day),
                        DateTimeKind.Utc
                    );

                    var rawDataUpload = new RawDataUpload
                    {
                        EmployeeId = employeeIdsForFingerIds[record.CardNo],
                        PunchDate = punchDateOnly,
                        PunchTime = utcPunchDateTime,
                        CardNo = record.CardNo,
                        CompanyId = companyId
                    };

                    processedRecords.Add(rawDataUpload);
                    await _unitOfWork.RawDataUploadRepository.AddAsync(rawDataUpload);
                }

                // Save all records at once
                if (processedRecords.Any())
                {
                    await _unitOfWork.SaveAsync(token);
                }

                // Build message
                var messageBuilder = new System.Text.StringBuilder();
                messageBuilder.Append("Raw data records saved successfully.");

                if (notFoundCardNumbers.Any())
                {
                    var sortedNotFound = notFoundCardNumbers.OrderBy(x => x).ToList();
                    messageBuilder.Append($"\n\nEmployees with card nos. {string.Join(", ", sortedNotFound)} not found in the company.");
                }

                var response = new RawDataUploadResponse
                {
                    Message = messageBuilder.ToString(),
                    ProcessedCount = processedRecords.Count,
                    NotFoundCardNumbers = notFoundCardNumbers.OrderBy(x => x).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ErrorResponse
                {
                    Message = "An error occurred while saving raw data.",
                    Error = ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

        // View method for Fixed Attendance Upload page
        public ActionResult FixedAttendanceUpload()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // Method to get the count of fixed attendance records from an uploaded Excel file
        [HttpPost]
        public async Task<IActionResult> GetFixedAttendanceUploadCount([FromBody] List<FixedAttendanceUploadDto> fixedAttendanceRecords, CancellationToken token)
        {
            if (fixedAttendanceRecords == null || !fixedAttendanceRecords.Any())
            {
                return BadRequest("The fixed attendance list is empty. Please check the Excel data again.");
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                // Get the employee Ids for the provided employee codes as a dictionary
                var employeeIdsForCodes = await _unitOfWork.shiftAdjustRepository.GetEmployeeIdsByCodesAndCompany(fixedAttendanceRecords.Select(x => x.EmployeeCode).ToList(), companyId, token);

                // Get the shift Ids for the provided shift names as a dictionary
                var shiftIdsForShiftNames = await _unitOfWork.shiftAdjustRepository.GetShiftIdsByShiftNamesAndCompany(fixedAttendanceRecords.Select(x => x.ShiftName.ToLower()).ToList(), companyId, token);

                var processedRecords = new List<FixedAttendance>();

                List<string> outlierEmployeeCodes = new List<string>();

                foreach (var request in fixedAttendanceRecords)
                {
                    // Validate Employee Code
                    if (string.IsNullOrEmpty(request.EmployeeCode))
                    {
                        return BadRequest($"Employee Code is required for all fixed attendance requests.");
                    }

                    // Check if the employee ID dictionary contains the employee code
                    if (!employeeIdsForCodes.ContainsKey(request.EmployeeCode))
                    {
                        outlierEmployeeCodes.Add(request.EmployeeCode);
                        continue; // Skip this request if the employee code is not found
                    }

                    // Validate and Convert Dates to UTC after converting to Datetime
                    var punchDate = request.PunchDate.HasValue
                        ? DateTime.SpecifyKind(request.PunchDate.Value, DateTimeKind.Utc)
                        : throw new ArgumentException($"From Date is required for employee {request.EmployeeCode}.");

                    if (string.IsNullOrEmpty(employeeIdsForCodes[request.EmployeeCode]))
                    {
                        // Log detailed information about the failed employee lookup
                        return BadRequest($"Employee with code {request.EmployeeCode} not found in the company.");
                    }

                    var adjustmentRequest = new FixedAttendance
                    {
                        Id = Guid.NewGuid().ToString(),
                        EmpId = employeeIdsForCodes[request.EmployeeCode],
                        CompanyId = companyId,
                        PunchDate = punchDate,
                        ShiftId = shiftIdsForShiftNames[request.ShiftName],
                    };

                    processedRecords.Add(adjustmentRequest);
                }
                // Make the outlier employee codes distinct
                outlierEmployeeCodes = outlierEmployeeCodes.Distinct().ToList();

                return Ok(new
                {
                    Message = "Fixed attendance records counted successfully.\n\n" + (outlierEmployeeCodes.Count > 0 ?
                        (outlierEmployeeCodes.Count > 1 ?
                            $"Employees with codes {string.Join(", ", outlierEmployeeCodes)} not found in the company.\n\n" : $"Employee with code {outlierEmployeeCodes[0]} not found in the company.\n\n") : "\n"),
                    ProcessedCount = processedRecords.Count
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to save the fixed attendance records from the uploaded Excel file
        [HttpPost]
        public async Task<IActionResult> SaveFixedAttendanceUpload([FromBody] List<FixedAttendanceUploadDto> fixedAttendanceRecords, CancellationToken token)
        {
            if (fixedAttendanceRecords == null || !fixedAttendanceRecords.Any())
            {
                return BadRequest("The fixed attendance list is empty. Please check the Excel data again.");
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                // Get the employee Ids for the provided employee codes as a dictionary
                var employeeIdsForCodes = await _unitOfWork.shiftAdjustRepository.GetEmployeeIdsByCodesAndCompany(fixedAttendanceRecords.Select(x => x.EmployeeCode).ToList(), companyId, token);

                // Get the shift Ids for the provided shift names as a dictionary
                var shiftIdsForShiftNames = await _unitOfWork.shiftAdjustRepository.GetShiftIdsByShiftNamesAndCompany(fixedAttendanceRecords.Select(x => x.ShiftName.ToLower()).ToList(), companyId, token);

                var processedRequests = new List<FxAttendanceDTO>();

                foreach (var request in fixedAttendanceRecords)
                {
                    // Validate Employee Code
                    if (string.IsNullOrEmpty(request.EmployeeCode))
                    {
                        return BadRequest($"Employee Code is required for all fixed attendance requests.");
                    }

                    // Check if the employee ID dictionary contains the employee code
                    if (!employeeIdsForCodes.ContainsKey(request.EmployeeCode))
                    {
                        continue; // Skip this request if the employee code is not found
                    }

                    // Validate and Convert Dates to UTC after converting to Datetime
                    var punchDate = request.PunchDate.HasValue
                        ? DateTime.SpecifyKind(request.PunchDate.Value, DateTimeKind.Utc)
                        : throw new ArgumentException($"From Date is required for employee {request.EmployeeCode}.");

                    if (string.IsNullOrEmpty(employeeIdsForCodes[request.EmployeeCode]))
                    {
                        // Log detailed information about the failed employee lookup
                        return BadRequest($"Employee with code {request.EmployeeCode} not found in the company.");
                    }

                    var adjustmentRequest = new FxAttendanceDTO
                    {
                        Emp_Id = employeeIdsForCodes[request.EmployeeCode],
                        Punch_Date = punchDate,
                        In_Time = request.TimeIn != null ? request.TimeIn.Value.ToTimeSpan() : new TimeSpan(0),
                        Out_Time = request.TimeOut != null ? request.TimeOut.Value.ToTimeSpan() : new TimeSpan(0),
                        OverTime = request.Overtime.ToString(),
                        Status = request.Status,
                        Shift_Id = shiftIdsForShiftNames[request.ShiftName],
                        Remark = request.Remark,
                        ComId = companyId,
                        UserId = userId
                    };

                    // Add the processed request to the list
                    processedRequests.Add(adjustmentRequest);

                    await _unitOfWork.fixedAttendanceRepository.UpdateFixedAttendance(adjustmentRequest, token);
                    await _unitOfWork.SaveAsync(token);
                }

                return Ok(new
                {
                    Message = "fixed attendance list saved successfully.",
                    ProcessedCount = processedRequests.Count
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to get shift types based on a search term
        [HttpGet]
        public async Task<IActionResult> GetShiftTypes(string searchTerm, CancellationToken token)
        {
            try
            {
                var result = await _unitOfWork.shiftRepository.GetShiftTypesAsync(searchTerm, token);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to get the next serial number for shifts
        [HttpGet]
        public async Task<IActionResult> GetShiftSLNo(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var Sl = await _unitOfWork.shiftRepository.GetSLNo(companyId, token);

                return Ok(Sl);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        // Method to download current weeday data for all/some employees as an Excel file
        [HttpGet]
        public async Task<IActionResult> DownloadEmployeeWeekdays(CancellationToken token, int sampleSize = 0)
        {
            ExcelPackage.License.SetNonCommercialOrganization("GTR");
            var companyId = User.GetCompanyId(); ;

            // Prepare a dictionary to map lambda queries for each weekday
            Dictionary<string, Func<WeekdaysUploadDto, DayStatus>> weekdayMapping = new Dictionary<string, Func<WeekdaysUploadDto, DayStatus>>()
            {
                { "Sun", e => e.Sun },
                { "Mon", e => e.Mon },
                { "Tue", e => e.Tue },
                { "Wed", e => e.Wed },
                { "Thu", e => e.Thu },
                { "Fri", e => e.Fri },
                { "Sat", e => e.Sat }
            };

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a worksheet
                var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                // Modify column names (headers)
                worksheet.Cells[1, 1].Value = "EmployeeCode";
                // Index of the second column
                var n = 2;

                // Add leave names dynamically to the columns
                foreach (string weekDay in weekdayMapping.Keys)
                {
                    worksheet.Cells[1, n].Value = weekDay; // Assuming leave has a property DisplayName
                    n++;// Increment column index
                }

                // Get the employee weekdays for the company
                string query = $"SELECT * FROM fnc_getempweekdaysbycompanyid('{companyId}',{sampleSize})";
                IEnumerable<WeekdaysUploadDto> empWeekdays = await _rawQueryHelper.QueryAsync<WeekdaysUploadDto>(query);

                // Add some rows of data (random data with all weekday values as Full Day - 0)
                var row = 2; // Start at row 2 for data
                foreach (WeekdaysUploadDto empWeekday in empWeekdays) // Generating 5 random rows
                {
                    worksheet.Cells[row, 1].Value = empWeekday.EmployeeCode; // Set the valid empcode

                    // For each day, set the value as 0
                    n = 2; // Start from the 2nd column for day data
                    foreach (string weekDay in weekdayMapping.Keys)
                    {
                        worksheet.Cells[row, n].Value = weekdayMapping[weekDay](empWeekday).ToString().Replace("day", ""); // All days are Full by default
                        n++;
                    }

                    row++; // Move to the next row
                }

                // Set the content type for Excel
                var fileContent = package.GetAsByteArray();

                // Return the file content as a stream (for download)
                return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "dynamic_week_days_excel_file.xlsx");
            }
        }

        // Method to get the history of Attendance Procedure Calls
        [HttpGet]
        public async Task<ActionResult<PaginatedList<QueryProcessHistoryDto>>> GetAttendanceProcessHistory(CancellationToken token, int page = 1, int size = 0)
        {
            try
            {
                // Get the company ID
                string? companyId = User.GetCompanyId();
                if (companyId == null)
                {
                    return BadRequest("User is not associated with any company.");
                }
                // Prepare the query type
                string queryType = "Attendance Procedure Call";
                // Get the history of attendance procedure calls
                PaginatedList<QueryProcessHistoryDto> historyOfAttendanceProcess = await _unitOfWork.queryProcessHistoryRepository.GetQueryProcessHistoriesAsync(companyId, queryType, page, size, token);
                return Ok(historyOfAttendanceProcess);
            }
            catch (Exception)
            {
                throw;
            }
        }

        //Done bY fida 
        [HttpGet]
        public async Task<IActionResult> GetDailyAttendanceByFida(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                var date = DateTime.UtcNow.Date;

                var result = await _unitOfWork.employeeRepository.GetDailyAttendanceListByFida(companyId, date, token);

                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDailyAttendanceReportByFida(CancellationToken token, string id, RenderType type)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var date = DateTime.UtcNow.Date;

                // Split the 'id' parameter to get the selected employee IDs and convert them to a list of strings
                var empIds = id.Split(',')
                               .Where(x => !string.IsNullOrEmpty(x)) // Ensure we are not adding empty strings
                               .ToList();  // Emp Ids will be strings

                var resultList = await _unitOfWork.employeeRepository.GetDailyAttendanceListByFida(companyId, date, token);

                // Filter resultList to include only the selected employee IDs (empIds is now a list of strings)
                var filteredResultList = resultList.Where(x => empIds.Contains(x.Emp_Id)).ToList();

                if (filteredResultList.Any()) // Ensure there's data
                {
                    var reportFolder = Path.Combine(_webhost.ContentRootPath, "ReportRDLC", "rptAttendanceList.rdlc");
                    var report = await _reportService.GenerateReportAsync(reportFolder, type, "DataSet1", filteredResultList);
                    return File(report.Report, report.ContentType);
                }
                else
                {
                    throw new CustomException("Job details not found.", 404);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while generating the report.", ex);
            }
        }

        // View method for Weekdays Upload page
        public ActionResult WeekdaysUpload()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // Method to get the count of employee weekdays from an uploaded Excel file
        [HttpPost]
        public async Task<IActionResult> GetWeekdaysUploadCount([FromBody] List<WeekdaysUploadDto> weekdaysRecords, CancellationToken token)
        {
            if (weekdaysRecords == null || !weekdaysRecords.Any())
            {
                return BadRequest("The weekdays list is empty. Please check the Excel data again.");
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                // Get the employee Ids for the provided employee codes as a dictionary
                var employeeIdsForCodes = await _unitOfWork.shiftAdjustRepository.GetEmployeeIdsByCodesAndCompany(weekdaysRecords.Select(x => x.EmployeeCode).ToList(), companyId, token);

                var processedRecords = new List<Empweekdays>();

                List<string> outlierEmployeeCodes = new List<string>();

                foreach (var request in weekdaysRecords)
                {
                    // Validate Employee Code
                    if (string.IsNullOrEmpty(request.EmployeeCode))
                    {
                        return BadRequest($"Employee Code is required for all employee weekdays requests.");
                    }

                    // Check if the employee ID dictionary contains the employee code
                    if (!employeeIdsForCodes.ContainsKey(request.EmployeeCode))
                    {
                        outlierEmployeeCodes.Add(request.EmployeeCode);
                        continue; // Skip this request if the employee code is not found
                    }

                    if (string.IsNullOrEmpty(employeeIdsForCodes[request.EmployeeCode]))
                    {
                        // Log detailed information about the failed employee lookup
                        return BadRequest($"Employee with code {request.EmployeeCode} not found in the company.");
                    }

                    var adjustmentRequest = new Empweekdays
                    {
                        Id = Guid.NewGuid().ToString(),
                        EmpId = employeeIdsForCodes[request.EmployeeCode],
                        CompanyId = companyId,
                    };

                    processedRecords.Add(adjustmentRequest);
                }
                // Make the outlier employee codes distinct
                outlierEmployeeCodes = outlierEmployeeCodes.Distinct().ToList();

                return Ok(new
                {
                    Message = "Employee weekdays records counted successfully.\n\n" + (outlierEmployeeCodes.Count > 0 ?
                        (outlierEmployeeCodes.Count > 1 ?
                            $"Employees with codes {string.Join(", ", outlierEmployeeCodes)} not found in the company.\n\n" : $"Employee with code {outlierEmployeeCodes[0]} not found in the company.\n\n") : "\n"),
                    ProcessedCount = processedRecords.Count
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveWeekdaysUpload([FromBody] List<WeekdaysUploadDto> weekdaysRecords, CancellationToken token)
        {
            if (weekdaysRecords == null || !weekdaysRecords.Any())
            {
                return BadRequest("The employee wekdays list is empty. Please check the Excel data again.");
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                // Get the employee Ids for the provided employee codes as a dictionary
                var employeeIdsForCodes = await _unitOfWork.shiftAdjustRepository.GetEmployeeIdsByCodesAndCompany(weekdaysRecords.Select(x => x.EmployeeCode).ToList(), companyId, token);

                var processedRequests = new List<Empweekdays>();

                foreach (var request in weekdaysRecords)
                {
                    // Validate Employee Code
                    if (string.IsNullOrEmpty(request.EmployeeCode))
                    {
                        return BadRequest($"Employee Code is required for all employee weekdays requests.");
                    }

                    // Check if the employee ID dictionary contains the employee code
                    if (!employeeIdsForCodes.ContainsKey(request.EmployeeCode))
                    {
                        continue; // Skip this request if the employee code is not found
                    }
                    if (string.IsNullOrEmpty(employeeIdsForCodes[request.EmployeeCode]))
                    {
                        // Log detailed information about the failed employee lookup
                        return BadRequest($"Employee with code {request.EmployeeCode} not found in the company.");
                    }

                    var adjustmentRequest = new Empweekdays
                    {
                        EmpId = employeeIdsForCodes[request.EmployeeCode],
                        Sat = request.Sat,
                        Sun = request.Sun,
                        Mon = request.Mon,
                        Tue = request.Tue,
                        Wed = request.Wed,
                        Thu = request.Thu,
                        Fri = request.Fri,
                        CompanyId = companyId
                    };

                    processedRequests.Add(adjustmentRequest);

                    // Find existing entries for the employee under the same CompanyId
                    var existingEntries = await _unitOfWork.empweekdaysRepository.GetByConditionAsync(
                        e => e.CompanyId == companyId && e.EmpId == adjustmentRequest.EmpId,
                        token
                    );

                    // Remove existing entries
                    if (existingEntries != null && existingEntries.Any())
                    {
                        await _unitOfWork.empweekdaysRepository.RemoveRangeAsync(existingEntries);
                    }

                    await _unitOfWork.empweekdaysRepository.AddAsync(adjustmentRequest);
                    await _unitOfWork.SaveAsync(token);
                }

                return Ok(new
                {
                    Message = "Weekdays list saved successfully.",
                    ProcessedCount = processedRequests.Count
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // View method for Holidays Upload page
        public ActionResult HolidaysUpload()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        // Method to get the count of holidays records from an uploaded Excel file
        [HttpPost]
        public async Task<IActionResult> GetHolidaysUploadCount([FromBody] List<HolidaysDTO> holidaysRecords, CancellationToken token)
        {
            if (holidaysRecords == null || !holidaysRecords.Any())
            {
                return BadRequest("The holidays list is empty. Please check the Excel data again.");
            }

            try
            {
                var processedRecords = new List<Holidays>();

                foreach (var request in holidaysRecords)
                {
                    // Optional: Validate minimal required fields
                    if (string.IsNullOrEmpty(request.HolidaysName))
                    {
                        return BadRequest("Holidays Name is required.");
                    }

                    // Create Holidays object (no DB insert here, just counting/validating)
                    var holiday = new Holidays
                    {
                        HolidaysName = request.HolidaysName,
                        FromDate = request.FromDate,
                        ToDate = request.ToDate,
                        HolidayType = request.HolidayType,
                        Remarks = request.Remarks
                    };

                    processedRecords.Add(holiday);
                }

                return Ok(new
                {
                    Message = "Holiday records counted successfully.",
                    ProcessedCount = processedRecords.Count
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Method to save the holidays records from the uploaded Excel file
        [HttpPost]
        public async Task<IActionResult> SaveHolidaysUpload([FromBody] List<HolidaysDTO> holidaysRecords, CancellationToken token)
        {
            if (holidaysRecords == null || !holidaysRecords.Any())
            {
                return BadRequest("The holidays list is empty. Please check the Excel data again.");
            }

            try
            {
                // Get the current company ID
                string? companyId = User.GetCompanyId();
                // Prepare an empty list of holidays
                var processedRequests = new List<Holidays>();

                // Iterate over each holiday record
                foreach (var request in holidaysRecords)
                {
                    if (string.IsNullOrEmpty(request.HolidaysName))
                    {
                        return BadRequest("Holidays Name is required.");
                    }

                    var holiday = new Holidays
                    {
                        HolidaysName = request.HolidaysName,
                        FromDate = request.FromDate,
                        ToDate = request.ToDate,
                        HolidayType = request.HolidayType,
                        Remarks = request.Remarks,
                        CompanyId = companyId
                    };

                    await _unitOfWork.holidayRepository.AddAsync(holiday);
                    processedRequests.Add(holiday);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    Message = "Holiday list saved successfully.",
                    ProcessedCount = processedRequests.Count
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveLeaveDev([FromBody] LeavesDev model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Leave data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = true, message = "Invalid user or company context" });
                }

                // ✅ Validate duplicates
                var allLeaves = await _unitOfWork.leavesDevRepository.GetAllAsync(token);
                var existingLeaves = allLeaves.Where(l =>
                    l.CompanyId == companyId &&
                    (l.LeaveName.ToLower() == model.LeaveName.ToLower() ||
                     l.DisplayName.ToLower() == model.DisplayName.ToLower()) &&
                    l.Id != model.Id
                ).ToList();

                if (existingLeaves.Any())
                {
                    var conflicts = new List<string>();
                    foreach (var existingLeave in existingLeaves)
                    {
                        var modelEmpTypes = (model.EmployeeType ?? "").Split(',').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).ToList();
                        var existingEmpTypes = (existingLeave.EmployeeType ?? "").Split(',').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).ToList();

                        var modelEmpStatuses = (model.EmployeeStatus ?? "").Split(',').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).ToList();
                        var existingEmpStatuses = (existingLeave.EmployeeStatus ?? "").Split(',').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).ToList();

                        var commonTypes = modelEmpTypes.Intersect(existingEmpTypes, StringComparer.OrdinalIgnoreCase).ToList();
                        var commonStatuses = modelEmpStatuses.Intersect(existingEmpStatuses, StringComparer.OrdinalIgnoreCase).ToList();

                        if (commonTypes.Any() || commonStatuses.Any())
                        {
                            var details = new List<string>();
                            if (commonTypes.Any())
                                details.Add($"Employee Types: {string.Join(", ", commonTypes)}");
                            if (commonStatuses.Any())
                                details.Add($"Employee Statuses: {string.Join(", ", commonStatuses)}");

                            conflicts.Add($"Leave '{existingLeave.LeaveName}' already has rules for {string.Join(" and ", details)}");
                        }
                    }

                    if (conflicts.Any())
                    {
                        return BadRequest(new
                        {
                            error = true,
                            message = "The request is not valid due to existing rules:",
                            conflicts
                        });
                    }
                }

                // Always set Company + User
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                // ✅ Upsert logic
                if (string.IsNullOrEmpty(model.Id))
                {
                    // New record
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.leavesDevRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);

                    return Ok(new { error = false, message = "Leave created successfully" });
                }
                else
                {
                    // Try to find existing record
                    var existingLeave = await _unitOfWork.leavesDevRepository.GetByIdAsync(model.Id, token);

                    if (existingLeave == null)
                    {
                        // If not found, insert new
                        await _unitOfWork.leavesDevRepository.AddAsync(model);
                        await _unitOfWork.SaveAsync(token);
                        return Ok(new { error = false, message = "Leave created successfully" });
                    }

                    // ✅ Mapster: copy values from model → existing entity
                    model.Adapt(existingLeave);
                    existingLeave.CompanyId = companyId; // keep company & user consistent
                    existingLeave.CreatedByUserId = userId;

                    await _unitOfWork.leavesDevRepository.EditAsync(existingLeave);
                    await _unitOfWork.SaveAsync(token);

                    return Ok(new { error = false, message = "Leave updated successfully" });
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IActionResult> CalculateLeaveBalance(CancellationToken token)
        {
            try
            {
                // Get company ID from claims
                var companyId = User.GetCompanyId();

                var userId = User.GetUserId();
                var effectiveDate = DateOnly.FromDateTime(DateTime.UtcNow).ToString("dd-MMM-yyyy");

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("Invalid company ID");
                }

                //// Prepare parameters for the stored procedure
                //var parameters = new DynamicParameters();
                //parameters.Add("@comid", companyId, DbType.String);
                //parameters.Add("@employeeid", userId, DbType.String);
                //parameters.Add("@effectivedate", effectiveDate, DbType.Date);

                //// Execute stored procedure using Dapper
                //await _rawQueryHelper.ExecuteAsync(
                //    "sp_calculate_earnleave",
                //    parameters
                //);
                // Execute stored procedure using Dapper

                await _rawQueryHelper.ExecuteAsync(
                           $"CALL public.prc_leavebalancaupdate_v2('{companyId}', '{effectiveDate}')"
                        );

                return Ok(new { Message = "Earned leave balance calculated successfully" });

            }
            catch (Exception)
            {
                throw;
            }
        }     

        [HttpGet]
        public async Task<IActionResult> GetOverlappingEmployeeIds([FromQuery] DateTime fromDate,[FromQuery] DateTime toDate)
        {
            var companyId = User.GetCompanyId();
            if (fromDate > toDate)
                return BadRequest("FromDate cannot be later than ToDate.");

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID is required.");

            var overlappingEmployeeIds = await _unitOfWork.empLeaveableRepository
                .GetOverlappingEmployeeIdsAsync(fromDate, toDate, companyId);

            if (overlappingEmployeeIds.Count == 0)
                return NotFound("No overlapping leaves found.");

            return Ok(overlappingEmployeeIds);
        }
    
    }
}