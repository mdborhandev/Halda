using Halda.Application.AuthorizationAttribute;
using Halda.Application.Email;
using Halda.Application.Handler;
using Halda.Core.DTO.Administration;
using Halda.Core.DTO.Auth.UserMenusDTO;
using Halda.Core.DTO.Common;
using Halda.Core.DTO.DashBoard;
using Halda.Core.DTO.SmartDashBoard;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.AttendanceTemp;
using Halda.Core.Models.Learning;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.Utilities.FileUpload;
using Halda.Utilities.Report;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data;
namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class HomeController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IRawQueryHelper rawQueryHelper;
        private readonly IReportService reportService;
        private readonly IWebHostEnvironment webHost;
        private readonly IDataProtectionProvider _dataProtectionProvider;
        private readonly IEmailComService _emailComService;
        private readonly HttpClient _httpClient;
        private readonly AuditLogDbContext _auditContext;


        public HomeController(IUnitOfWork unitOfWork, IFileService fileService, IRawQueryHelper rawQueryHelper, IReportService reportService, IWebHostEnvironment webHost, IHttpClientFactory httpClientFactory, IDataProtectionProvider dataProtectionProvider,
                              IEmailComService emailComService, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            this.rawQueryHelper = rawQueryHelper;
            this.reportService = reportService;
            this.webHost = webHost;
            _dataProtectionProvider = dataProtectionProvider;
            _emailComService = emailComService;
            _httpClient = httpClientFactory.CreateClient();
            _auditContext = auditContext;
        }
        // GET: HomeController
        
        public ActionResult Index()
        {
            return RedirectToAction(nameof(Quickdashboard));
        }

        //this is non confrim view start

        public ActionResult personal_information()
        {
            return View();
        }

        public ActionResult EmployeeList()
        {
            return View();
        }

        public ActionResult Component()
        {
            return View();
        }
        public ActionResult Components()
        {
            return View();
        }

        public ActionResult Add_information()
        {
            return View();
        }

        public ActionResult Maintenance()
        {
            return View();
        }

        public ActionResult DailySummaryList()
        {
            return View();
        }
        public ActionResult wordFile()
        {
            return View();
        }

        public async Task<IActionResult> LeaveSetup(CancellationToken token)
        {
            string Comid = User.GetCompanyId();

            ViewBag.EmployeeTypes = (await _unitOfWork.variableRepository
                .GetByConditionAsync(x => x.CompanyId == Comid && x.Type == "Employee Type", CancellationToken.None))
                .Select(x => x.Value)
                .ToList();

            ViewBag.Gender = (await _unitOfWork.variableRepository
                .GetByConditionAsync(x => x.CompanyId == Comid && x.Type == "Gender", CancellationToken.None))
                .Select(x => x.Value)
                .ToList();

            ViewBag.EmployeeStatus = (await _unitOfWork.variableRepository.GetByConditionAsync(x => x.Type == "Employee Status", CancellationToken.None))
                .Select(x => x.Value)
                .ToList();
            ViewBag.AttendanceStatuses = (await _unitOfWork.variableRepository.GetByConditionAsync(x => x.CompanyId == Comid && x.Type == "Attendance Status", CancellationToken.None))
                .Select(x => x.Value)
                .ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SaveLeave([FromBody] LeavesDev model, CancellationToken token)
        {

            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Leave data" });
            }
            try
            {
                // Get CompanyId and CreatedByUserId from claims
                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();
                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = true, message = "Invalid user or company context" });
                }

                // Get all existing leaves with the same LeaveName or DisplayName under the same CompanyId
                var allLeaves = await _unitOfWork.leavesDevRepository.GetAllAsync(token);
                var existingLeaves = allLeaves.Where(l =>
                    l.CompanyId == companyId &&
                    (l.LeaveName.ToLower() == model.LeaveName.ToLower() ||
                     l.DisplayName.ToLower() == model.DisplayName.ToLower()) &&
                    l.Id != model.Id // Exclude current record when updating
                ).ToList();

                if (existingLeaves != null && existingLeaves.Any())
                {
                    // Check for conflicts with employee types and statuses
                    var conflictingLeaves = new List<string>();

                    foreach (var existingLeave in existingLeaves)
                    {
                        // Parse comma-separated employee types
                        var modelEmployeeTypes = !string.IsNullOrEmpty(model.EmployeeType)
                            ? model.EmployeeType.Split(',').Select(x => x.Trim()).ToList()
                            : new List<string>();

                        var existingEmployeeTypes = !string.IsNullOrEmpty(existingLeave.EmployeeType)
                            ? existingLeave.EmployeeType.Split(',').Select(x => x.Trim()).ToList()
                            : new List<string>();

                        // Parse comma-separated employee statuses
                        var modelEmployeeStatuses = !string.IsNullOrEmpty(model.EmployeeStatus)
                            ? model.EmployeeStatus.Split(',').Select(x => x.Trim()).ToList()
                            : new List<string>();

                        var existingEmployeeStatuses = !string.IsNullOrEmpty(existingLeave.EmployeeStatus)
                            ? existingLeave.EmployeeStatus.Split(',').Select(x => x.Trim()).ToList()
                            : new List<string>();

                        // Check if there's any overlap in employee types
                        var commonEmployeeTypes = modelEmployeeTypes.Intersect(existingEmployeeTypes, StringComparer.OrdinalIgnoreCase);

                        // Check if there's any overlap in employee statuses
                        var commonEmployeeStatuses = modelEmployeeStatuses.Intersect(existingEmployeeStatuses, StringComparer.OrdinalIgnoreCase);

                        // If there are common employee types or statuses, it's a conflict
                        if (commonEmployeeTypes.Any() || commonEmployeeStatuses.Any())
                        {
                            var conflictDetails = new List<string>();

                            if (commonEmployeeTypes.Any())
                            {
                                conflictDetails.Add($"Employee Types: {string.Join(", ", commonEmployeeTypes)}");
                            }

                            if (commonEmployeeStatuses.Any())
                            {
                                conflictDetails.Add($"Employee Statuses: {string.Join(", ", commonEmployeeStatuses)}");
                            }

                            conflictingLeaves.Add($"Leave '{existingLeave.LeaveName}' already has rules for {string.Join(" and ", conflictDetails)}");
                        }
                    }

                    if (conflictingLeaves.Any())
                    {
                        return BadRequest(new
                        {
                            error = true,
                            message = $"The request is not valid as there are existing rules for this type of leave:",
                            conflicts = conflictingLeaves
                        });
                    }
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry - using repository pattern
                    var existingLeave = await _unitOfWork.leavesDevRepository.GetByIdAsync(model.Id, token);
                    if (existingLeave == null)
                    {
                        return NotFound(new { error = true, message = "Leave not found" });
                    }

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
                    existingLeave.IsFullDay = model.IsFullDay;
                    existingLeave.IsHalfDay = model.IsHalfDay;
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
                    existingLeave.AutoAssignBalance = model.AutoAssignBalance;
                    existingLeave.CountActiveDays = model.CountActiveDays;
                    existingLeave.AttendanceStatuses = model.AttendanceStatuses;
                    existingLeave.ActiveDays = model.ActiveDays;
                    existingLeave.ElBalance = model.ElBalance;
                    existingLeave.IsAfterConfirmation = model.IsAfterConfirmation;
                    existingLeave.ElFixedAmount = model.ElFixedAmount;
                    existingLeave.ElFixedAmount = model.ElFixedAmount;
                    existingLeave.ElSalaryFormula = model.ElSalaryFormula;
                    existingLeave.ElSalaryColumnFormula = model.ElSalaryColumnFormula;
                    existingLeave.IsFestiveBonusAllowed = model.IsFestiveBonusAllowed;
                    existingLeave.IsFixedPLPayment = model.IsFixedPLPayment;
                    existingLeave.PlFixedAmount = model.PlFixedAmount;
                    existingLeave.PlSalaryFormula = model.PlSalaryFormula;
                    existingLeave.PlSalaryColumnFormula = model.PlSalaryColumnFormula;
                    existingLeave.CalculateFromJoiningYear = model.CalculateFromJoiningYear;
                    existingLeave.ApplicableYearForEL = model.ApplicableYearForEL;
                    //existingLeave.EligibilityTimeFrame = model.EligibilityTimeFrame;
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
                    existingLeave.EligibilityTimeFrame = model.EligibilityTimeFrame;
                    existingLeave.EligibilityTimeFrame2 = model.EligibilityTimeFrame2;
                    existingLeave.AppliesSickLeaveFormula = model.AppliesSickLeaveFormula;
                    existingLeave.EncashmentAllowed = model.EncashmentAllowed;
                    existingLeave.MaxEncashableDays = model.MaxEncashableDays;

                    await _unitOfWork.leavesDevRepository.EditAsync(existingLeave);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.leavesDevRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }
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

                // Execute stored procedure using Dapper
                await rawQueryHelper.ExecuteAsync(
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
        public ActionResult ShiftSetup()
        {
            return View();
        }

        public ActionResult HolidaySetup()
        {
            return View();
        }

        public ActionResult ViewTimeCard()
        {
            return View();
        }
        public ActionResult Leaves()
        {
            return View();
        }
        public ActionResult Attendance()
        {
            return View();
        }

        public ActionResult Quickdashboard()
        {
            ViewBag.employeeId = Request.GetEmployeeId();
            ViewBag.companyId = User.GetCompanyId();
            return View();
        }

        public IActionResult DownloadFile(string photoPath)
        {
            try
            {
                if (string.IsNullOrEmpty(photoPath) || !System.IO.File.Exists(photoPath))
                    return NotFound();

                var fileStream = _fileService.PrepareFileDownload(photoPath);

                string fileExtension = Path.GetExtension(photoPath).ToLower();
                string contentType = fileExtension switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    ".gif" => "image/gif",
                    ".bmp" => "image/bmp",
                    ".webp" => "image/webp",
                    ".pdf" => "application/pdf",
                    _ => "application/octet-stream",
                };

                string fileName = Path.GetFileName(photoPath);

                // This tells browser: "download this file"
                return File(fileStream, contentType, fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }


        public IActionResult GetPhoto(string photoPath)
        {
            try
            {
                if (string.IsNullOrEmpty(photoPath))
                {
                    return NotFound();
                }

                // Verify the path exists
                if (!System.IO.File.Exists(photoPath))
                {
                    return NotFound();
                }

                // Open a FileStream for the photo
                FileStream fileStream = _fileService.PrepareFileDownload(photoPath);

                // Determine the content type based on file extension
                string fileExtension = Path.GetExtension(photoPath).ToLower();
                string contentType = fileExtension switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    ".gif" => "image/gif",
                    ".bmp" => "image/bmp",
                    ".webp" => "image/webp",
                    ".pdf" => "application/pdf",
                    _ => "application/octet-stream",
                };

                // Return the file as a stream
                return File(fileStream, contentType);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public IActionResult PreviewPhoto(string photoPath)
        {
            try
            {
                if (string.IsNullOrEmpty(photoPath))
                {
                    return NotFound();
                }

                // Verify the path exists
                if (!System.IO.File.Exists(photoPath))
                {
                    return NotFound();
                }

                // Open a FileStream for the photo
                FileStream fileStream = _fileService.PrepareFileDownload(photoPath);

                // Determine the content type based on file extension
                string fileExtension = Path.GetExtension(photoPath).ToLower();
                string contentType = fileExtension switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    ".gif" => "image/gif",
                    ".bmp" => "image/bmp",
                    ".webp" => "image/webp",
                    ".pdf" => "application/pdf",
                    _ => "application/octet-stream",
                };

                // Return the file as a stream for preview
                return File(fileStream, contentType);
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                Console.WriteLine($"Error previewing file: {ex.Message}");
                return StatusCode(500, "Error previewing file");
            }
        }

        [HttpPost]
        public IActionResult UploadFileViaBase64([FromBody] FileUploadDto model)
        {
            string photopath = "";
            if (!string.IsNullOrEmpty(model.Base64))
            {
                photopath = _fileService.FileUploadProcessing(model.Base64, "", "Media/Photos");
            }

            return Ok(photopath);
        }



        public IActionResult GetFile(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return NotFound();
                }

                // Verify the path exists
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound();
                }

                // Open a FileStream for the file
                FileStream fileStream = _fileService.PrepareFileDownload(filePath);

                // Determine the content type based on file extension
                string fileExtension = Path.GetExtension(filePath).ToLower();
                string contentType = fileExtension switch
                {
                    // Images
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    ".gif" => "image/gif",
                    ".bmp" => "image/bmp",
                    ".webp" => "image/webp",

                    // Documents
                    ".pdf" => "application/pdf",
                    ".doc" => "application/msword",
                    ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    ".xls" => "application/vnd.ms-excel",
                    ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    ".ppt" => "application/vnd.ms-powerpoint",
                    ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",

                    // Text
                    ".txt" => "text/plain",
                    ".csv" => "text/csv",

                    // Archives
                    ".zip" => "application/zip",
                    ".rar" => "application/x-rar-compressed",

                    // Default
                    _ => "application/octet-stream",
                };

                // Return the file as a stream
                return File(fileStream, contentType);
            }
            catch (Exception)
            {
                throw;
            }
        }



        #region Dashboard


        public async Task<ActionResult> SmartDashboard(string Type)
        {
            try
            {
                
                List<DyVariableModel> Reports = await _unitOfWork.dyDashVariableRepository.GetAll().Where(x => x.VariableFor == "ChartComponent").OrderBy(x=>x.Order).ToListAsync();
                return View(Reports);

            }
            catch (Exception)
            {
                return View();
            }
        }


        [HttpGet]

        public async Task<IActionResult> GetChartConfigurations(CancellationToken token)
        {

            string comid = User.GetCompanyId();
            string userid = User.GetUserId();
            DasboardViewDto result = await _unitOfWork.dyDashBoardRepository.GetDashBoardConfig(comid, userid);
            return Ok(result);
        }




        [HttpGet]

        public IActionResult GetColumnSelector(string variablefor)
        {
            try
            {

                var colums = _unitOfWork.dyDashVariableRepository.GetAll().Where(x => x.VariableFor == variablefor)
                    .Select(x => new
                    {
                        x.Id,
                        x.VariableName,
                        x.VariableFor,
                        x.VariableValue
                    }).ToList();
                return Ok(colums);
            }
            catch (Exception e)
            {

                return StatusCode(500, e.Message);
            }
        }
        [HttpGet]

        public async Task<IActionResult> GetfilterColumnFilter(string variablefor, string searchby, string type, CancellationToken token)
        {
            try
            {
                string comid = User.GetCompanyId();
                if (variablefor == "timeperiod")
                {
                    var colums = _unitOfWork.dyDashVariableRepository.GetAll().Where(x => x.VariableFor == variablefor)
                    .Select(x => new
                    {
                        x.Id,
                        x.VariableName,
                        x.VariableFor,
                        x.VariableValue
                    }).ToList();
                    return Ok(colums);
                }
                if (variablefor?.Trim() == "Department")
                {
                    IQueryable<Department> query = await _unitOfWork.departmentRepository.Where(x => x.CompanyId == comid);

                    var result = await query.Select(x => new
                    {
                        VariableValue = x.Id,
                        VariableName = x.DeptName
                    }).ToListAsync();

                    return Ok(result);
                }
                if (variablefor?.Trim() == "Designation")
                {
                    IQueryable<Designation> query = await _unitOfWork.designationRepository.Where(x => x.CompanyId == comid);

                    var result = await query.Select(x => new
                    {
                        VariableValue = x.Id,
                        VariableName = x.DesigName
                    }).ToListAsync();

                    return Ok(result);
                }
                if (variablefor == "Section")
                {
                    IQueryable<Section> query = await _unitOfWork.sectionRepository.Where(x => x.CompanyId == comid);
                    if (!string.IsNullOrEmpty(searchby))
                    {
                        _ = query.Where(x => x.SecName.Contains(searchby));
                    }
                    var result = await query.Select(x => new
                    {
                        VariableValue = x.Id,
                        VariableName = x.SecName
                    })

                        .ToListAsync();
                    return Ok(result);
                }
                if (variablefor == "Line")
                {
                    IQueryable<Line> query = await _unitOfWork.lineRepository.Where(x => x.CompanyId == comid);
                    if (!string.IsNullOrEmpty(searchby))
                    {
                        _ = query.Where(x => x.LineName.Contains(searchby));
                    }
                    var result = await query.Select(x => new
                    {
                        VariableValue = x.Id,
                        VariableName = x.LineName
                    })

                        .ToListAsync();
                    return Ok(result);
                }
                if (variablefor == "Status")
                {
                    IQueryable<Core.Models.VariableData> query = await _unitOfWork.variableRepository.Where(x => x.CompanyId == comid && x.Type == "Attendance Status");
                    if (!string.IsNullOrEmpty(searchby))
                    {
                        _ = query.Where(x => x.Value.Contains(searchby));
                    }
                    var result = await query.Select(x => new
                    {
                        VariableValue = x.LocalName,
                        VariableName = x.LocalName
                    })

                        .ToListAsync();
                    return Ok(result);
                }
                if (variablefor == "Course")
                {
                    IQueryable<Course> query = await _unitOfWork.courseRepository.Where(x => x.CompanyId == comid);
                    if (!string.IsNullOrEmpty(searchby))
                    {
                        _ = query.Where(x => x.Title.Contains(searchby));
                    }
                    var result = await query.Select(x => new
                    {
                        VariableValue = x.Id,
                        VariableName = x.Title
                    }).OrderBy(x=>x.VariableName)

                        .ToListAsync();
                    return Ok(result);
                }
                if (variablefor == "Training")
                {
                    IQueryable<Training> query = await _unitOfWork.trainingRepository.Where(x => x.CompanyId == comid);
                    if (!string.IsNullOrEmpty(searchby))
                    {
                        _ = query.Where(x => x.TrainingTitle.Contains(searchby));
                    }
                    var result = await query.Select(x => new
                    {
                        VariableValue = x.Id,
                        VariableName = x.TrainingTitle
                    }).OrderBy(x=>x.VariableName)

                        .ToListAsync();
                    return Ok(result);
                }
                return Ok();
            }
            catch (Exception e)
            {

                return StatusCode(500, e.Message);
            }
        }


        [HttpGet]
        public async Task<ActionResult> GetpreviewData(ChartDataRequest model)

        {
            try
            {
                string comid = User.GetCompanyId();
                //var comid = "e9f5604f-9829-4399-9b0d-fec74950b328";
                string userid = User.GetUserId();
                List<ChartDataSet> DataSet = new();
                string query = BuildChartQuery(model, comid, userid);
                IEnumerable<ChartData> result = await rawQueryHelper.QueryAsync<ChartData>(query);
                if (result.Count() > 0)
                {
                    List<string?> setskey = result.GroupBy(x => x.sets).Select(x => x.Key).ToList();
                    // loop over result and make a data set via each sets key
                    foreach (string? set in setskey)
                    {
                        ChartDataSet mdata = new()
                        {
                            Data = result.Where(x => x.sets == set).Select(x => x.Data).ToArray(),
                            Label = result.Where(x => x.sets == set).Select(x => x.sets).FirstOrDefault()
                        };
                        DataSet.Add(mdata);
                    }
                    //if (!string.IsNullOrEmpty(result.FirstOrDefault().sets))
                    //{
                    //    List<string?> setskey = result.GroupBy(x => x.sets).Select(x => x.Key).ToList();
                    //    // loop over result and make a data set via each sets key
                    //    foreach (string? set in setskey)
                    //    {
                    //        ChartDataSet mdata = new()
                    //        {
                    //            Data = result.Where(x => x.sets == set).Select(x => x.Data).ToArray(),
                    //            Label = result.Where(x => x.sets == set).Select(x => x.sets).FirstOrDefault()
                    //        };
                    //        DataSet.Add(mdata);
                    //    }
                    //}
                    //else
                    //{
                    //    ChartDataSet data = new()
                    //    {
                    //        Data = result.Select(x => x.Data).ToArray(),
                    //        Label = result.Select(x => x.Labels).FirstOrDefault()
                    //    };
                    //    DataSet.Add(data);
                    //}

                }
                ChartDataSets finalData = new()
                {
                    Label = result.GroupBy(x => x.Labels).Select(x => x.Key).ToArray(),
                    Sets = DataSet
                };
                await Task.CompletedTask;
                return Ok(finalData);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        private string BuildChartQuery(ChartDataRequest model, string comid, string userid)
        {

            string query = $"Select";
            string groupFilter = "";
            string groupBy = "";
            string addFilter = "";

            if (model.Type?.Trim() == "Core-Hr")
            {
                query += $" {model.SelectColums} AS Labels , COUNT(*) AS data FROM public.employees as e";
                if (model.Groupby?.Trim() == "Department")
                {
                    query += " right  join departments d on d.id = e.departmentid";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and e.departmentid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    groupBy = $",d.id";
                }
                if (model.Groupby?.Trim() == "Designation")
                {
                    query += " right  join designations d on d.id = e.designationid";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and e.designationid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    groupBy = $",d.id";
                }
                if (model.Groupby?.Trim() == "Section")
                {
                    query += " right  join sections d on d.id = e.sectionid";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and e.sectionid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    groupBy = $",d.id";
                }
                if (model.Groupby?.Trim() == "Line")
                {
                    query += " right  join lines d on d.id = e.lineid";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and e.lineid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    groupBy = $",d.id";
                }
                // adittional filter
                if (model.Additionalfilter?.Trim() == "Department")
                {
                    query += " inner join departments de on de.id = e.departmentid ";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Additionalfilterdata)))
                    {
                        addFilter += $" and e.departmentid in ('{RemoveBracketsAndQuotes(model.Additionalfilterdata)}')";
                    }
                }



                if (model.Additionalfilter?.Trim() == "Designation")
                {
                    query += " inner join designations de on de.id = e.designationid ";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Additionalfilterdata)))
                    {
                        addFilter += $" and e.designationid in ('{RemoveBracketsAndQuotes(model.Additionalfilterdata)}')";
                    }
                }
                if (model.Additionalfilter?.Trim() == "Section")
                {
                    query += " inner join sections d on d.id = e.sectionid";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Additionalfilterdata)))
                    {
                        addFilter += $" and e.sectionid in ('{RemoveBracketsAndQuotes(model.Additionalfilterdata)}')";
                    }

                }

                if (model.Additionalfilter?.Trim() == "Line")
                {
                    query += " inner join lines d on d.id = e.lineid ";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Additionalfilterdata)))
                    {
                        addFilter += $" and e.lineid in ('{RemoveBracketsAndQuotes(model.Additionalfilterdata)}')";
                    }
                }

                //Default comid where condition
                query += $" where e.companyid='{comid}'";
                query += groupFilter + addFilter;
                query += $" GROUP BY {model.SelectColums}{groupBy}";
            }

            if (model.Type?.Trim() == "Attendance")
            {
                query = "select  coalesce(v.localname, a.status)   as sets, ";
                query += $" {model.SelectColums} AS Labels , COUNT(*) AS data from attendanceprocesseddata a     left join variabledata v  on v.value = a.status  and v.\"type\" like '%Attendance Status%' and v.companyid = a.companyid";

                if (model.Groupby?.Trim() == "Department")
                {
                    query += " inner join departments d on d.id =a.departmentid";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and a.departmentid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    groupBy = $",a.departmentid";
                }
                if (model.Groupby?.Trim() == "Designation")
                {
                    query += " inner join designations d on d.id =a.designationid";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and a.designationid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    groupBy = $",a.designationid";
                }
                if (model.Groupby?.Trim() == "Section")
                {
                    query += " inner  join sections d on d.id = a.sectionid";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and a.sectionid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    groupBy = $",a.sectionid";
                }
                if (model.Groupby?.Trim() == "Line")
                {
                    query += " inner  join lines d on d.id = a.lineid";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and a.lineid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    groupBy = $",a.lineid";
                }
                //Default comid where condition
                query += $" where a.companyid='{comid}'";
                if (model.Additionalfilter?.Trim() == "Status")
                {
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Additionalfilterdata)))
                    {
                        addFilter += $" and  coalesce(v.localname, a.status) in('{RemoveBracketsAndQuotes(model.Additionalfilterdata)}')";
                    }
                }
                query += groupFilter + addFilter;
                query += $" GROUP BY  coalesce(v.localname, a.status),{model.SelectColums}{groupBy} order by labels;";
            }
            if (model.Type?.Trim() == "Leave")
            {
                query = "select c.title as sets,e.status as Labels,count(*) as Data from course c inner join employeecourse e on c.id =e.course_id group by c.id,e.status order by c.title";
                //query += $" {model.SelectColums} AS Labels , COUNT(*) AS data from attendanceprocesseddata a     left join variabledata v  on v.value = a.status  and v.\"type\" like '%Attendance Status%' and v.companyid = a.companyid";

                //if (model.Groupby?.Trim() == "Department")
                //{
                //    query += " inner join departments d on d.id =a.departmentid";
                //    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                //    {
                //        groupFilter += $" and a.departmentid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                //    }
                //    groupBy = $",a.departmentid";
                //}
                //if (model.Groupby?.Trim() == "Designation")
                //{
                //    query += " inner join designations d on d.id =a.designationid";
                //    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                //    {
                //        groupFilter += $" and a.designationid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                //    }
                //    groupBy = $",a.designationid";
                //}
                //if (model.Groupby?.Trim() == "Section")
                //{
                //    query += " inner  join sections d on d.id = a.sectionid";
                //    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                //    {
                //        groupFilter += $" and a.sectionid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                //    }
                //    groupBy = $",a.sectionid";
                //}
                //if (model.Groupby?.Trim() == "Line")
                //{
                //    query += " inner  join lines d on d.id = a.lineid";
                //    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                //    {
                //        groupFilter += $" and a.lineid in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                //    }
                //    groupBy = $",a.lineid";
                //}
                ////Default comid where condition
                //query += $" where a.companyid='{comid}'";
                //if (model.Additionalfilter?.Trim() == "Status")
                //{
                //    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Additionalfilterdata)))
                //    {
                //        addFilter += $" and  coalesce(v.localname, a.status) in('{RemoveBracketsAndQuotes(model.Additionalfilterdata)}')";
                //    }
                //}
                //query += groupFilter + addFilter;
                //query += $" GROUP BY  coalesce(v.localname, a.status),{model.SelectColums}{groupBy} order by labels;";
            }
            if (model.Type?.Trim() == "Learning")
            {
                
                if (model.Groupby?.Trim() == "Course")
                {
                    query = $"select c.title  as Labels ,s.status as sets,COALESCE(e.cnt, 0)  as Data from course  c CROSS JOIN (   SELECT unnest(ARRAY['Ongoing', 'Completed', 'None']) AS status ) s  left JOIN ( SELECT course_id ,  status, COUNT(*) AS cnt  FROM employeecourse where companyid='{comid}' GROUP BY course_id, status)  AS e ON e.course_id = c.id AND e.status = s.status  where c.companyid='{comid}' ";                    
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and c.id in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    query += groupFilter + addFilter;
                    query += $" order by labels,sets;";
                }
                if (model.Groupby?.Trim() == "Training")
                {    //select c.trainingtitle as sets ,COALESCE(e.status,'None') as Labels,COALESCE(e.cnt, 0)  as Data from training c CROSS JOIN (    SELECT unnest(ARRAY['Ongoing', 'Completed', 'None']) AS status) s left JOIN (  SELECT trainingid, COALESCE(status, 'None') as status, COUNT(*) AS cnt  FROM employeetraining  where companyid = 'd5ba21d9-e99c-46a5-8ab0-191039dc4e06'    GROUP BY trainingid, status) AS e ON e.trainingid = c.id
                    query = $"select c.trainingtitle as Labels ,s.status as sets,COALESCE(e.cnt, 0)  as Data from training c CROSS JOIN (   SELECT unnest(ARRAY['Ongoing', 'Completed', 'None']) AS status ) s left JOIN ( SELECT trainingid,  status, COUNT(*) AS cnt  FROM employeetraining   where companyid='{comid}' GROUP BY trainingid, status) AS e ON e.trainingid = c.id AND e.status = s.status where c.companyid='{comid}'";
                    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Groupfilterid)))
                    {
                        groupFilter += $" and c.id in ('{RemoveBracketsAndQuotes(model.Groupfilterid)}')";
                    }
                    query += groupFilter + addFilter;
                    query += $" order by labels, sets;";
                }
                //query += $" where a.companyid='{comid}'";
                //if (model.Additionalfilter?.Trim() == "Status")
                //{
                //    if (!string.IsNullOrEmpty(RemoveBracketsAndQuotes(model.Additionalfilterdata)))
                //    {
                //        addFilter += $" and  coalesce(v.localname, a.status) in('{RemoveBracketsAndQuotes(model.Additionalfilterdata)}')";
                //    }
                //}

            }
            return query;
        }


        private string RemoveBracketsAndQuotes(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            input = input.Trim().Replace("[", "").Replace("]", "").Replace("\"", "");
            return input.Replace(",", "','");
        }

        [HttpPost]
        public async Task<ActionResult> SaveDashBoardData(DyDashBoardModel model, CancellationToken token)
        {
            try
            {

                string comid = User.GetCompanyId();

                model.CompanyId = comid;
                if (string.IsNullOrEmpty(model.Id))
                {
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.dyDashBoardRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                }
                else
                {

                    await _unitOfWork.dyDashBoardRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                }


                return Ok("Save Successfully");

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> DeleteDashBoard(string Id, CancellationToken token)
        {
            try
            {
                DyDashBoardModel? result = await _unitOfWork.dyDashBoardRepository.Single(x => x.Id == Id);
                if (result is null)
                {
                    return BadRequest();
                }
                await _unitOfWork.dyDashBoardRepository.RemoveAsync(result);
                await _unitOfWork.SaveAsync(token);
                return Ok("Delete Succesfully");
            }
            catch (Exception e)
            {

                return StatusCode(500, e.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetDyDataById(string Id)
        {
            try
            {
                DyDashBoardModel result = await _unitOfWork.dyDashBoardRepository.Single(x => x.Id == Id);

                return Ok(result);
            }
            catch (Exception e)
            {

                return StatusCode(500, e.Message);
            }
        }
        
        [HttpGet]

        public IActionResult GetChartType()
        {
            try
            {
                var colums = _unitOfWork.dyDashVariableRepository.GetAll().Where(x => x.VariableFor == "ChartType")
                    .Select(x => new
                    {
                        x.Id,
                        x.VariableName,
                        x.VariableFor,
                        x.VariableValue
                    }).OrderBy(x => x.VariableName).ToList();
                return Ok(colums);
            }
            catch (Exception e)
            {

                return StatusCode(500, e.Message);
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveCustomiseLayout(string model, CancellationToken token)
        {
            try
            {
                string comid = User.GetCompanyId();
                string userid = User.GetUserId();
                List<DashBoardLayoutOrder>? dashOrder = JsonConvert.DeserializeObject<List<DashBoardLayoutOrder>>(model);

                if (dashOrder?.Count() > 0)
                {
                    IQueryable<DashBoardLayoutOrder> old = await _unitOfWork.dashBoardLayoutOrderRepository.Where(x => x.CompanyId == comid && x.CreatedByUserId == userid);
                    List<DashBoardLayoutOrder> olddata = await old.ToListAsync();
                    if (olddata.Count > 0)
                    {
                        _unitOfWork.dashBoardLayoutOrderRepository.RemoveRange(olddata);
                    }

                    dashOrder = dashOrder.Select(x => new DashBoardLayoutOrder
                    {
                        CompanyId = comid,
                        DashId = x.DashId,
                        Order = x.Order,
                        CreatedByUserId = userid,
                    }).ToList();
                    _unitOfWork.dashBoardLayoutOrderRepository.AddRange(dashOrder);
                    await _unitOfWork.SaveAsync(token);
                }
                return Ok(dashOrder);

            }
            catch (Exception e)
            {

                return StatusCode(500, e.Message);
            }
        }

        #endregion


        public async Task<JsonResult> GetApprovalLevelsForLeaveRequest(CancellationToken token)
        {
            try
            {
                string companyId = User.GetCompanyId();
                string approverId = Request.GetEmployeeId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(approverId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Company ID or Approver ID is missing."
                    });
                }

                // Fetch ApprovalLevel records for Leave Request using GetByConditionAsync
                IList<ApprovalLevel> approvalLevels = await _unitOfWork.approvalLevelRepository
                    .GetByConditionAsync(al => al.ApproverId == approverId
                                              && al.CompanyId == companyId
                                              && al.ApprovalType == "Leave Request", token);

                var approvalLevelData = approvalLevels.Select(al => new
                {
                    al.AssociatedType,
                    al.AssociatedId,
                    al.AssociatedName
                }).Distinct().ToList();

                if (!approvalLevelData.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No approval levels found for Leave Request."
                    });
                }

                return Json(new
                {
                    success = true,
                    data = approvalLevelData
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
        public async Task<IActionResult> GetWeather([FromQuery] double lat, [FromQuery] double lon)
        {
            try
            {
                string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,weather_code";

                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, "Error getting weather");
                }

                string content = await response.Content.ReadAsStringAsync();
                return Content(content, "application/json");
            }
            catch (Exception)
            {
                throw;
            }

        }

        public IActionResult GetUserPermissions()
        {
            string? userMenus = HttpContext.Session.GetString("ProtectedMenus");
            if (string.IsNullOrEmpty(userMenus))
            {
                return Unauthorized();
            }

            try
            {
                IDataProtector protector = _dataProtectionProvider.CreateProtector("UserMenuPermissionProtector");
                string decrypted = protector.Unprotect(userMenus);
                List<UserMenusDTO>? permissions = JsonConvert.DeserializeObject<List<UserMenusDTO>>(decrypted);

                List<UserMenusDTO> allowedPermissions = permissions
                    .Where(p => HasPermission(p, p.Tag)) // ✅ call method directly
                    .ToList();

                return Ok(allowedPermissions);
            }
            catch
            {
                return Forbid();
            }
        }

        private bool HasPermission(UserMenusDTO permission, string tag)
        {
            if (permission == null || string.IsNullOrWhiteSpace(tag))
            {
                return false;
            }

            tag = tag.ToLower();

            return tag switch
            {
                "view" => permission.View,
                "create" => permission.Create,
                "edit" => permission.Edit,
                "delete" => permission.Delete,
                "view or create" => permission.View && permission.Create,
                "view or delete" => permission.View && permission.Delete,
                "create or edit" => permission.Create && permission.Edit,
                "delete or edit" => permission.Delete && permission.Edit,
                "create, edit and delete" => permission.Create && permission.Edit && permission.Delete,
                _ => false
            };
        }

        public async Task<List<CelebrationDto>> GetTodayCelebrations(CancellationToken token)
        {
            string companyId = User.GetCompanyId();
            DateTime today = DateTime.UtcNow;
            int todayMonth = today.Month;
            int todayDay = today.Day;
            List<CelebrationDto> celebrations = new();

            // Birthday
            string birthdayJson = await _unitOfWork.variableRepository.SingleOrDefaultAsync(
                selector: u => u.Value,
                token,
                predicate: u => u.Type == "BdayMessage" && u.CompanyId == companyId);


            if (birthdayJson == null || birthdayJson == "{\"\":\"\"}")
            {
                birthdayJson = await _unitOfWork.variableRepository.SingleOrDefaultAsync(
                     selector: u => u.Value,
                     token,
                     predicate: u => u.Type == "BdayMessage" && u.CompanyId == null);
            }


            var birthdayDict = !string.IsNullOrEmpty(birthdayJson)
                ? JsonConvert.DeserializeObject<Dictionary<string, string>>(birthdayJson)
                : new Dictionary<string, string>();

            string birthdayHeading = birthdayDict.Keys.FirstOrDefault() ?? "🎉 Happy Birthday! 🎉";
            string birthdayBodyTemplate = birthdayDict.Values.FirstOrDefault() ?? "Wishing you a fantastic year ahead, @@EmpName@@ !";

            // Anniversary
            string anniversaryJson = await _unitOfWork.variableRepository.SingleOrDefaultAsync(
                selector: u => u.Value,
                token,
                predicate: u => u.Type == "AnnivMessage" && u.CompanyId == companyId);


            if (anniversaryJson == null || anniversaryJson == "{\"\":\"\"}")
            {
                anniversaryJson = await _unitOfWork.variableRepository.SingleOrDefaultAsync(
                     selector: u => u.Value,
                     token,
                     predicate: u => u.Type == "AnnivMessage" && u.CompanyId == null);
            }


            var anniversaryDict = !string.IsNullOrEmpty(anniversaryJson)
                ? JsonConvert.DeserializeObject<Dictionary<string, string>>(anniversaryJson)
                : new Dictionary<string, string>();

            string anniversaryHeading = anniversaryDict.Keys.FirstOrDefault() ?? "👏 Happy Work Anniversary! 👏";
            string anniversaryBodyTemplate = anniversaryDict.Values.FirstOrDefault() ?? "Congrats @@EmpName@@ on @@Years@@ years!";

            // Employees
            IEnumerable<Core.Models.Onboarding.Employee> employees = await _unitOfWork.employeeRepository
                .GetEmployeesWithBirthdayOrAnniversary(companyId, todayMonth, todayDay, token);

            foreach (var emp in employees)
            {
                string fullName = $"{emp.FirstName} {emp.LastName}";

                // Birthday
                if (emp.DOB.HasValue && emp.DOB.Value.Month == todayMonth && emp.DOB.Value.Day == todayDay)
                {
                    celebrations.Add(new CelebrationDto
                    {
                        FullName = fullName,
                        Wish = "Wish,",
                        MessageTitle = birthdayHeading,
                        MessageBody = birthdayBodyTemplate.Replace("@@EmpName@@", fullName),
                        Email = emp.PrimaryEmail
                    });
                }

                // Anniversary
                if (emp.JoiningDate.HasValue && emp.JoiningDate.Value.Month == todayMonth && emp.JoiningDate.Value.Day == todayDay)
                {
                    int years = today.Year - emp.JoiningDate.Value.Year;
                    if (years > 0)
                    {
                        celebrations.Add(new CelebrationDto
                        {
                            FullName = fullName,
                            Wish = "Congratulate,",
                            MessageTitle = anniversaryHeading,
                            MessageBody = anniversaryBodyTemplate
                                .Replace("@@EmpName@@", fullName)
                                .Replace("@@Years@@", years.ToString()),
                            Email = emp.PrimaryEmail
                        });
                    }
                }
            }

            return celebrations;
        }


        [HttpPost]
        public async Task<IActionResult> SendEmail([FromBody] EmailComRequestDto emailComRequestDto)
        {
            try
            {
                await _emailComService.SendEmailFromCompanyAsync(User.GetCompanyId(), emailComRequestDto.Email, emailComRequestDto.Subject, emailComRequestDto.HtmlMessage);
                return Ok(new { success = true, message = "Email sent successfully." });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCelebrationMessages(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                var birthday = await _unitOfWork.variableRepository
                    .SingleOrDefaultAsync(u => new { u.Value },
                        token,
                        u => u.Type == "BdayMessage" && u.CompanyId == companyId);

                var anniversary = await _unitOfWork.variableRepository
                    .SingleOrDefaultAsync(u => new { u.Value },
                        token,
                        u => u.Type == "AnnivMessage" && u.CompanyId == companyId);

                if (birthday == null || birthday.Value == "{\"\":\"\"}")
                {
                    birthday = await _unitOfWork.variableRepository
                        .SingleOrDefaultAsync(u => new { u.Value },
                            token,
                            u => u.Type == "BdayMessage" && u.CompanyId == null);
                }
                if (anniversary == null || anniversary.Value == "{\"\":\"\"}")
                {
                    anniversary = await _unitOfWork.variableRepository
                    .SingleOrDefaultAsync(u => new { u.Value },
                        token,
                        u => u.Type == "AnnivMessage" && u.CompanyId == null);
                }

                // Deserialize JSON string into Dictionary<string,string>
                var birthdayDict = birthday != null
                ? JsonConvert.DeserializeObject<Dictionary<string, string>>(birthday.Value)
                : new Dictionary<string, string>();

                var anniversaryDict = anniversary != null
                    ? JsonConvert.DeserializeObject<Dictionary<string, string>>(anniversary.Value)
                    : new Dictionary<string, string>();

                // Get first key/value
                return Ok(new
                {
                    Birthday = new
                    {
                        Heading = birthdayDict.Keys.FirstOrDefault() ?? "",
                        Body = birthdayDict.Values.FirstOrDefault() ?? ""
                    },
                    Anniversary = new
                    {
                        Heading = anniversaryDict.Keys.FirstOrDefault() ?? "",
                        Body = anniversaryDict.Values.FirstOrDefault() ?? ""
                    }
                });
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> SaveCelebrationMessages([FromBody] CelebrationMessageDto dto, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                // Validate input
                if (dto == null || dto.Birthday == null || dto.Anniversary == null)
                {
                    return BadRequest("Invalid celebration message data.");
                }

                // Build dictionaries { heading: body }
                var birthdayDict = new Dictionary<string, string>
        {
            { dto.Birthday.Heading, dto.Birthday.Body }
        };
                var anniversaryDict = new Dictionary<string, string>
        {
            { dto.Anniversary.Heading, dto.Anniversary.Body }
        };

                // Serialize dictionaries to JSON
                string birthdayJson = JsonConvert.SerializeObject(birthdayDict);
                string anniversaryJson = JsonConvert.SerializeObject(anniversaryDict);

                // Handle birthday message
                var birthday = await _unitOfWork.variableRepository
                    .SingleOrDefaultAsync(
                        selector: u => u,
                        token,
                        predicate: u => u.Type == "BdayMessage" && u.CompanyId == companyId);

                if (birthday != null)
                {
                    birthday.Value = birthdayJson;

                }
                else
                {
                    birthday = new Core.Models.VariableData
                    {
                        Type = "BdayMessage",
                        Value = birthdayJson,
                        CompanyId = companyId,
                        Order = 1
                    };
                    await _unitOfWork.variableRepository.AddAsync(birthday);
                }

                // Handle anniversary message
                var anniversary = await _unitOfWork.variableRepository
                    .SingleOrDefaultAsync(
                        selector: u => u,
                        token,
                        predicate: u => u.Type == "AnnivMessage" && u.CompanyId == companyId);

                if (anniversary != null)
                {
                    anniversary.Value = anniversaryJson;
                }
                else
                {
                    anniversary = new Core.Models.VariableData
                    {
                        Type = "AnnivMessage",
                        Value = anniversaryJson,
                        CompanyId = companyId,
                        Order = 1
                    };
                    await _unitOfWork.variableRepository.AddAsync(anniversary);
                }

                // Save changes to the database
                await _unitOfWork.SaveAsync(token);

                return Ok("Messages saved successfully.");
            }
            catch (Exception)
            {
                throw;
            }
        }
        [AllowAnonymous]  
        public IActionResult AuditLog()
        {
            return View("AuditLog");  
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAuditLogList(string? tableName = null)
        {
            var companyId = User.GetCompanyId();   

            var query = _auditContext.AuditLogs.AsQueryable();

            if (!string.IsNullOrEmpty(tableName))
            {
                query = query.Where(l => l.TableName == tableName);
            }

            var data = await query
                .OrderByDescending(l => l.ChangedAt)
                .Select(l => new
                {
                    id            = l.Id,
                    tableName     = l.TableName,
                    action        = l.Action,
                    changedAt     = l.ChangedAt.HasValue 
                                        ? l.ChangedAt.Value.ToString("yyyy-MM-dd HH:mm:ss") 
                                        : null,     
                    changedColumns = l.ChangedColumns,
                    userId        = l.UserId,
                    username      = l.Username
                })
                .ToListAsync();

            return Json(new { data });   
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAuditLogDetails(string id)
        {
            var log = await _auditContext.AuditLogs.FindAsync(id);
            if (log == null) return Json(new { success = "0", msg = "Not found" });

            return Json(new { success = "1", oldValues = log.OldValues, newValues = log.NewValues });
        }



    }
}