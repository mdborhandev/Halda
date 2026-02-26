using Dapper;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTO.Report;
using Halda.Core.Models.Report;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.Utilities.FileUpload;
using Halda.Utilities.Report;
using iText.StyledXmlParser.Jsoup.Parser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.Json;
using System.Threading;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class ReportController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IReportService reportService;
        private readonly IWebHostEnvironment webhost;
        private readonly IRawQueryHelper rawQueryHelper;

        public ReportController(IUnitOfWork unitOfWork,
            IFileService fileService,
            IRawQueryHelper rawQueryHelper,
            IWebHostEnvironment webhost,
            IReportService reportService, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            this.webhost = webhost;
            this.reportService = reportService;
            this.rawQueryHelper = rawQueryHelper;
        }
        public IActionResult Index()
        {
            ViewBag.CompanyId = User.GetCompanyId();
            ViewBag.UserId = User.GetUserId();
            return View();
        }

        public IActionResult CustomReport()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }

        public IActionResult ManagementReport()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }

        public IActionResult EmployeeList()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }

        public IActionResult JobCard()
        {
            //ViewBag.CompanyId = User.GetCompanyId(); ;
            //ViewBag.CreatedByUserId = User.GetUserId();
            var employeeId = Request.GetEmployeeId(); //.Cookies.ge ["EmployeeId"];

            ViewBag.EmployeeId = employeeId;
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }
        public IActionResult DailyPresent()
        {
            //var employeeId = Request.GetEmployeeId(); 

            //ViewBag.EmployeeId = employeeId;
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetDailyPresentReport(string companyId, string fromDate, string toDate, CancellationToken cancellationToken)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(companyId) ||
                string.IsNullOrWhiteSpace(fromDate) ||
                string.IsNullOrWhiteSpace(toDate))
            {
                return BadRequest("Required parameters are missing.");
            }

            // Parse dates with specific format
            if (!DateTime.TryParseExact(fromDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedFromDate) ||
                !DateTime.TryParseExact(toDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedToDate))
            {
                return BadRequest("Invalid date format for fromDate or toDate. Expected format: yyyy-MM-dd.");
            }

            parsedFromDate = parsedFromDate.Date;
            parsedToDate = parsedToDate.Date;

            var query = @"
                SELECT *
                FROM public.get_daily_present_report(
                    @companyId,
                    @fromDate,
                    @toDate
                );";

            var parameters = new
            {
                companyId,
                fromDate = parsedFromDate,
                toDate = parsedToDate
            };

            var presentReportData = await rawQueryHelper.QueryAsync<dynamic>(query, parameters, cancellationToken);

            if (presentReportData == null || !presentReportData.Any())
            {
                return NotFound("No attendance data found for the given date range.");
            }

            return Ok(new
            {
                fromDate = parsedFromDate.ToString("yyyy-MM-dd"),
                toDate = parsedToDate.ToString("yyyy-MM-dd"),
                data = presentReportData
            });
        }
        [HttpGet]
        public async Task<IActionResult> GetEmployeeReport(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "", string filterData = null, string empstatus = "")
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
                        pageCount = 0,
                        companyName = (string)null,
                        companyLogoPath = (string)null,
                        companyAddress = (string)null
                    });
                }

                // Fetch company details using the repository method
                var company = await _unitOfWork.companyRepository.GetCompanyShortDataByIdAsync(companyId, token);
                // Assuming _unitOfWork.companyRepository is set up and contains GetCompanyShortDataByIdAsync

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
                            message = "Invalid filter format: " + ex.Message,
                            companyName = (string)null,
                            companyLogoPath = (string)null,
                            companyAddress = (string)null
                        });
                    }
                }

                // Fetch filtered data for report
                var employeeReportData = await _unitOfWork.employeeRepository.GetEmployeeReportAsync(
                    searchquery,
                    companyId,
                    token,
                    page,
                    (int)size,
                    filters,
                    empstatus,
                    fromDate,
                    toDate);

                employeeReportData ??= new List<EmployeeReportDTO>();

                // Calculate total record count with filters applied
                var totalRecordCount = await _unitOfWork.employeeRepository.GetReportTotalRecordCountAsync(
                    searchquery,
                    companyId,
                    token,
                    filters,
                    empstatus,
                    fromDate,
                    toDate);

                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Ok(new
                {
                    success = true,
                    data = employeeReportData,
                    last_page = pageCount,
                    totalRecordCount,
                    pageCount,
                    companyName = company?.CompanyName ?? "N/A",
                    companyLogoPath = company?.LogoImagePath ?? "N/A",
                    companyAddress = company?.PrimaryAddress ?? "N/A"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error processing employee report: " + ex.Message);
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while generating employee report.",
                    last_page = 0,
                    totalRecordCount = 0,
                    pageCount = 0,
                    companyName = (string)null,
                    companyLogoPath = (string)null,
                    companyAddress = (string)null,
                    data = new List<object>(),
                });
            }
        }




        [HttpPost]
        public async Task<IActionResult> GetEmployeeDetailsReport([FromBody] List<string> employeeIds, CancellationToken token)
        {
            try
            {
                if (employeeIds == null || !employeeIds.Any())
                {
                    throw new CustomException("At least one Employee ID is required.", 400);
                }

                var employeeDetailsList = new List<EmployeeDetailsDTO>();
                foreach (var id in employeeIds)
                {
                    var details = await _unitOfWork.employeeRepository.GetEmployeeDetailsById(id, token);
                    if (details != null)
                    {
                        employeeDetailsList.Add(details); // Using 'details' like jobDetails in the example
                    }
                }

                if (employeeDetailsList != null && employeeDetailsList.Any())
                {
                    var reportfolder = Path.Combine(webhost.ContentRootPath, "ReportRDLC", "activeEmpList.rdlc");
                    var report = await reportService.GenerateReportAsync(reportfolder, RenderType.PDF, "DataSet1", employeeDetailsList);
                    return File(report.Report, report.ContentType);
                }
                else
                {
                    throw new CustomException("Employee details not found.", 404);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ColumnFilterCreation([FromBody] ColumnFilterRequest request, CancellationToken token)
        {
            try
            {
                var ComId = User.GetCompanyId(); // Custom extension method
                var UserId = User.GetUserId();   // Custom extension method

                var columnFilter = _unitOfWork.columnFilterRepository.GetAll()
                    .FirstOrDefault(x => x.CreatedByUserId == UserId && x.ListName == request.type && x.CompanyId == ComId);

                if (columnFilter == null)
                {
                    var model = new ColumnFilterModel
                    {
                        ListName = request.type,
                        KeyValue = request.keyValue,
                        CompanyId = ComId,
                        CreatedByUserId = UserId
                    };
                    await _unitOfWork.columnFilterRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                }
                else
                {
                    columnFilter.ListName = request.type;
                    columnFilter.KeyValue = request.keyValue;
                    columnFilter.CompanyId = ComId;
                    columnFilter.CreatedByUserId = UserId;
                    await _unitOfWork.columnFilterRepository.EditAsync(columnFilter);
                    await _unitOfWork.SaveAsync(token);
                }

                return Json(new { Success = 1, ex = "Data saved Successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { Success = 0, ex = ex.Message });
            }
        }

        [AllowAnonymous]
        public IActionResult GetFilteredColumn(string type)
        {
            var ComId = User.GetCompanyId();
            var UserId = User.GetUserId();

            var columnFilter = _unitOfWork.columnFilterRepository.GetAll()
                .FirstOrDefault(x => x.CreatedByUserId == UserId && x.ListName == type && x.CompanyId == ComId);

            if (columnFilter == null)
            {
                return Json(new { Success = 0 });
            }
            else
            {
                return Json(new { Success = 1, data = columnFilter });
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public JsonResult DeleteColumnFilter(string type, CancellationToken token)
        {
            try
            {
                var ComId = User.GetCompanyId();
                var UserId = User.GetUserId();

                var columnFilter = _unitOfWork.columnFilterRepository.GetAll()
                    .FirstOrDefault(x => x.CreatedByUserId == UserId && x.ListName == type && x.CompanyId == ComId);

                if (columnFilter != null)
                {
                    _unitOfWork.columnFilterRepository.Remove(columnFilter);
                    _unitOfWork.SaveAsync(token);
                    return Json(new { success = "1", msg = "Deleted Successfully" });
                }

                return Json(new { success = "0", msg = "No items found to delete." });
            }
            catch (Exception ex)
            {
                return Json(new { success = "0", msg = "Error occurred during deletion." });
            }
        }

        // Existing method (assumed)
        [AllowAnonymous]
        public IActionResult GetEmployeeReportRDLC(string empstatus, int page, int size)
        {
            // Your logic to fetch employee report data based on empstatus, page, and size
            // Return JSON with { data: [...], last_page: ... }
            return Json(new { data = new List<object>(), last_page = 1 }); // Placeholder
        }

        public class ColumnFilterRequest
        {
            public string keyValue { get; set; }
            public string type { get; set; }
        }


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GroupWiseReport(string group)
        {
            try
            {
                var userId = User.GetUserId();
                var comid = User.GetCompanyId();
                var employeeId = Request.GetEmployeeId();

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { success = false, message = "User not authenticated" });
                }

                if (string.IsNullOrEmpty(group))
                {
                    return BadRequest(new { success = false, message = "Group name is required" });
                }

                var reports = group != "Favourites"
                    ? await _unitOfWork.reportRepository
                        .GetByConditionWithGroupAsync(
                            x => x.ReportGroup!.ReportGroupName == group && (x.CompanyId == null || x.CompanyId == comid) && !x.InActive && !x.IsArchive,
                            CancellationToken.None)
                        .ConfigureAwait(false)
                    : await GetFavouriteReports(userId);

                // Map to DTO with camelCase properties
                var reportDtos = reports.Select(r => new
                {
                    id = r.Id,
                    groupid = r.GroupId,
                    groupname = r.ReportGroup.ReportGroupName,
                    reportName = r.ReportName,
                    reportLink = r.ReportLink,
                    isChecked = group != "Favourites"
                        ? _unitOfWork.reportUserTrackingRepository
                            .Exists(x => x.CreatedByUserId == userId && x.ReportId == r.Id)
                            .GetAwaiter().GetResult() // Synchronous for simplicity; consider async if needed
                        : true
                }).ToList();

                return Json(new { success = true, data = reportDtos, message = "Data loaded" });
            }
            catch (Exception ex)
            {
                // Log exception (implement logging as needed)
                Console.WriteLine($"Error in GroupWiseReport: {ex}");
                return Json(new { success = false, message = ex.InnerException?.InnerException?.Message ?? ex.Message });
            }
        }



        //[AllowAnonymous]
        //[HttpGet]
        //public async Task<IActionResult> GroupWiseReport(string group)
        //{
        //    try
        //    {
        //        var userId = User.GetUserId();
        //        var comid = User.GetCompanyId();

        //        if (string.IsNullOrEmpty(userId))
        //            return Unauthorized(new { success = false, message = "User not authenticated" });

        //        if (string.IsNullOrEmpty(group))
        //            return BadRequest(new { success = false, message = "Group name is required" });

        //        IEnumerable<ReportModel> reports;

        //        if (group != "Favourites" || group == "Favourites")
        //        {
        //            // প্রথমে permission অনুযায়ী filter করি
        //            var permittedReportIds = _unitOfWork.reportPermissionRepository
        //                .GetAll()
        //                .Where(p => p.EmployeeId == userId && p.CompanyId == comid)
        //                .Select(p => p.ReportId)
        //                .ToList();

        //            // এখন শুধুমাত্র ওই permission-যুক্ত report গুলা নিই
        //            reports = await _unitOfWork.reportRepository
        //                .GetByConditionWithGroupAsync(
        //                    x => x.ReportGroup!.ReportGroupName == group &&
        //                         (x.CompanyId == null || x.CompanyId == comid) &&
        //                         !x.InActive &&
        //                         permittedReportIds.Contains(x.Id),
        //                    CancellationToken.None)
        //                .ConfigureAwait(false);
        //        }
        //        else
        //        {
        //            reports = await GetFavouriteReports(userId);
        //        }

        //        // Map to DTO with camelCase properties
        //        var reportDtos = reports.Select(r => new
        //        {
        //            id = r.Id,
        //            groupid = r.GroupId,
        //            groupname = r.ReportGroup.ReportGroupName,
        //            reportName = r.ReportName,
        //            reportLink = r.ReportLink,
        //            isChecked = group != "Favourites"
        //                ? _unitOfWork.reportUserTrackingRepository
        //                    .Exists(x => x.CreatedByUserId == userId && x.ReportId == r.Id)
        //                    .GetAwaiter().GetResult()
        //                : true
        //        }).ToList();

        //        return Json(new { success = true, data = reportDtos, message = "Data loaded" });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error in GroupWiseReport: {ex}");
        //        return Json(new { success = false, message = ex.InnerException?.InnerException?.Message ?? ex.Message });
        //    }
        //}

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> AddBookmark(string id, CancellationToken token)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { success = false, message = "Report ID is required" });
            }

            try
            {
                var comid = User.GetCompanyId();
                var userId = User.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { success = false, message = "User not authenticated" });
                }

                bool bookmarkExists = await _unitOfWork.reportUserTrackingRepository
                    .AnyAsync(x => x.CreatedByUserId == userId && x.ReportId == id, token)
                    .ConfigureAwait(false);

                if (bookmarkExists)
                {
                    var bookmark = await _unitOfWork.reportUserTrackingRepository
                        .Single(x => x.CreatedByUserId == userId && x.ReportId == id)
                        .ConfigureAwait(false);

                    await _unitOfWork.reportUserTrackingRepository.RemoveAsync(bookmark)
                        .ConfigureAwait(false);
                    await _unitOfWork.reportUserTrackingRepository.SaveAsync()
                        .ConfigureAwait(false);

                    return Ok(new { success = true, data = "Removed", message = "Bookmark removed successfully" });
                }
                else
                {
                    var model = new ReportUserTrackingModel
                    {
                        ReportId = id,
                        CreatedByUserId = userId,
                        CompanyId = comid
                    };

                    await _unitOfWork.reportUserTrackingRepository.AddAsync(model)
                        .ConfigureAwait(false);
                    await _unitOfWork.reportUserTrackingRepository.SaveAsync()
                        .ConfigureAwait(false);

                    return Ok(new { success = true, data = "Inserted", message = "Bookmark added successfully" });
                }
            }
            catch (Exception ex)
            {
                // Log exception (implement logging as needed)
                Console.WriteLine($"Error in AddBookmark: {ex}");
                return StatusCode(500, new { success = false, message = "An error occurred while processing the request" });
            }
        }


        private async Task<List<ReportModel>> GetFavouriteReports(string userId)
        {
            var reportIdsQueryable = await _unitOfWork.reportUserTrackingRepository
                .Where(x => x.CreatedByUserId == userId)
                .ConfigureAwait(false);

            var reportIds = await reportIdsQueryable
                .Select(x => x.ReportId)
                .ToListAsync()
                .ConfigureAwait(false);

            return (await _unitOfWork.reportRepository
                .GetByConditionWithGroupAsync(
                    x => reportIds.Contains(x.Id),
                    CancellationToken.None)
                .ConfigureAwait(false))
                .ToList();
        }


        [HttpPost]
        public async Task<IActionResult> SaveCustomReport([FromBody] ReportModel model, CancellationToken token)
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



                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;


                if (model.StartDate.HasValue)
                {
                    model.StartDate = DateTime.SpecifyKind(model.StartDate.Value, DateTimeKind.Utc);
                    // অথবা আরও ভালো: 
                    // model.StartDate = model.StartDate.Value.ToUniversalTime();
                }

                if (model.EndDate.HasValue)
                {
                    model.EndDate = DateTime.SpecifyKind(model.EndDate.Value, DateTimeKind.Utc);
                    // অথবা: model.EndDate = model.EndDate.Value.ToUniversalTime();
                }

                if (!string.IsNullOrEmpty(model.Id) && model.IsNew == false)
                {
                    // Update existing entry
                    await _unitOfWork.reportRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    // model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.reportRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> ArchiveExpiredReport(string reportId, string groupId, CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            var createdBy = User.GetUserId();


            if (string.IsNullOrEmpty(reportId) || string.IsNullOrEmpty(groupId))
                return BadRequest(new { success = false, message = "Report ID or Group ID missing" });

            // reportId + groupId দিয়ে খুঁজে বের করা
            var report = await _unitOfWork.reportRepository.GetReportByIdAsync(reportId, token);

            if (report == null)
                return NotFound(new { success = false, message = "Report not found for this ID and Group" });

            report.IsArchive = true;

            // BaseRepository-এর EditAsync ব্যবহার করো (এটা async ও আছে)

            var newReport = new ReportModel
            {
                Category = report.Category,
                CustomValue = report.CustomValue,
                EndDate = report.EndDate,
                GroupId = report.GroupId,
                Id = report.Id,
                StartDate = report.StartDate,
                IsArchive = true,
                ReportName = report.ReportName,
                ReportLink = report.ReportLink,
                ReportQuery = report.ReportQuery,
                CompanyId = companyId,
                UpdateByUserId = createdBy,
                CreatedByUserId = userId


            };

            await _unitOfWork.reportRepository.EditAsync(newReport);

            

            // ReportArchive-এ সেভ
            var archive = new ReportArchive
            {
                ReportId = reportId,
                GroupId = groupId,
                ReportName = report.ReportName,
                CustomValueArchive = report.CustomValue,
                IsActive = true,
                CompanyId = companyId,
                CreatedByUserId = userId
            };

            await _unitOfWork.reportArchiveRepository.AddAsync(archive);

            // সব পরিবর্তন একসাথে সেভ করো
            await _unitOfWork.SaveAsync(token);

            return Ok(new { success = true, message = "Archived successfully" });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCustomReportDates(string reportId,string startDate,string endDate,CancellationToken token)
        {

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            var createdBy = User.GetUserId();

            if (string.IsNullOrEmpty(reportId))
                return BadRequest(new { success = false, message = "Report ID missing" });

            var report = await _unitOfWork.reportRepository.GetReportByIdAsync(reportId, token);
            if (report == null)
                return NotFound(new { success = false, message = "Report not found" });

            try
            {
                
                if (!string.IsNullOrEmpty(startDate))
                {
                    report.StartDate = DateTime.SpecifyKind(DateTime.Parse(startDate), DateTimeKind.Utc);
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    report.EndDate = DateTime.SpecifyKind(DateTime.Parse(endDate), DateTimeKind.Utc);
                }

                
                // await _unitOfWork.reportRepository.EditAsync(report);

                var newReport = new ReportModel
                {
                    Category = report.Category,
                    CustomValue = report.CustomValue,
                    EndDate = report.EndDate,
                    GroupId = report.GroupId,
                    Id = report.Id,
                    StartDate = report.StartDate,
                    IsArchive = false,
                    ReportName = report.ReportName,
                    ReportLink = report.ReportLink,
                    ReportQuery = report.ReportQuery,
                    CompanyId = companyId,
                    UpdateByUserId = createdBy,
                    CreatedByUserId = userId

                };

                await _unitOfWork.reportRepository.EditAsync(newReport);

                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Dates updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to update dates: " + ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> SearchReport(string searchTerm, string selectedValue, CancellationToken token)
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

                var reports = await _unitOfWork.reportRepository.GetAllReports(searchTerm, selectedValue, token);

                return Ok(reports);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        //[AllowAnonymous]
        //public async Task<JsonResult> GetCustomReportList(CancellationToken token, string searchQuery = "", int page = 1, decimal size = 5)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId(); ;


        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }

        //        var reportList = await _unitOfWork.reportRepository.GetCustomReportListAsync(searchQuery, companyId, token, page, (int)size);

        //        if (reportList == null || !reportList.Any())
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No custom reports found for the specified Company ID."
        //            });
        //        }

        //        var totalRecordCount = await _unitOfWork.reportRepository.GetCustomReportTotalRecordCountAsync(searchQuery, companyId, token);
        //        var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

        //        return Json(new
        //        {
        //            success = true,
        //            data = reportList.Select(r => new
        //            {
        //                Id = r.Id,
        //                ReportName = r.ReportName,
        //                ReportLink = r.ReportLink
        //            }),
        //            totalRecordCount = totalRecordCount,
        //            pageCount = pageCount
        //        });
        //    }
        //    catch (OperationCanceledException ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}


        [AllowAnonymous]
        public async Task<JsonResult> GetCustomReportList(CancellationToken token,string searchQuery = "",int page = 1,decimal size = 5)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();
                var employeeId = Request.GetEmployeeId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not authenticated."
                    });
                }

                //Step 1: Get permitted report IDs for this user and company
                var permittedReportIds = _unitOfWork.reportPermissionRepository
                    .GetAll()
                    .Where(p => p.EmployeeId == employeeId && p.CompanyId == companyId)
                    .Select(p => p.ReportId)
                    .ToList();

                if (permittedReportIds == null || !permittedReportIds.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No report permissions found for this user."
                    });
                }

                //Step 2: Fetch only permitted reports
                var reportList = await _unitOfWork.reportRepository
                    .GetCustomReportListAsync(searchQuery, companyId, token, page, (int)size, permittedReportIds);

                if (reportList == null || !reportList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No custom reports found for this user."
                    });
                }

                //Step 3: Get total count for pagination
                var totalRecordCount = await _unitOfWork.reportRepository
                    .GetCustomReportTotalRecordCountAsync(searchQuery, companyId, token, permittedReportIds);

                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = reportList.Select(r => new
                    {
                        Id = r.Id,
                        ReportName = r.ReportName,
                        ReportLink = r.ReportLink
                    }),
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



        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteCustomReport(string id, CancellationToken token)
        {
            try
            {
                await _unitOfWork.reportRepository.RemoveAsync(id);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });

            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> GetManagementReportList(CancellationToken token, string searchQuery = "", int page = 1, decimal size = 5)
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

                var reportList = await _unitOfWork.reportRepository.GetManagementReportListAsync(searchQuery, companyId, token, page, (int)size);

                if (reportList == null || !reportList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No management reports found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.reportRepository.GetManagementReportTotalRecordCountAsync(searchQuery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = reportList.Select(r => new
                    {
                        Id = r.Id,
                        ReportName = r.ReportName,
                        ReportLink = r.ReportLink
                    }),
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
        public async Task<IActionResult> DeleteManagementReport(string reportId, CancellationToken token)
        {
            try
            {
                await _unitOfWork.reportRepository.RemoveAsync(reportId);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetReportById(string id)
        {
            try
            {
                var reportData = await _unitOfWork.reportRepository.GetReportByIdAsync(id, CancellationToken.None);
                if (reportData == null)
                {
                    return NotFound(new { success = false, message = "Report not found." });
                }

                return Ok(reportData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error retrieving report: {ex.Message}" });
            }
        }





        [HttpGet]
        public IActionResult ReportIndex(ReportRequestDTO request)
        {
            return View(request);
        }

        [HttpGet]
        public async Task<IActionResult> GetAttendanceReport([FromQuery] AttendanceReportDTO dto, CancellationToken token, int? size = 100, int page = 1)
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
                    pageCount = 0,
                    companyName = (string)null,
                    companyLogoPath = (string)null,
                    companyAddress = (string)null
                });
            }

            // Fetch company details using the repository method
            var company = await _unitOfWork.companyRepository.GetCompanyShortDataByIdAsync(companyId, token);
            if (string.IsNullOrEmpty(companyId))
            return Unauthorized("Company ID missing from session.");

            DateTime? parsedFromDate = null;
            DateTime? parsedToDate = null;

            if (!string.IsNullOrEmpty(dto.fromDate))
            {
                if (!DateTime.TryParse(dto.fromDate, out var tempFromDate))
                    return BadRequest("Invalid date format for fromDate.");
                parsedFromDate = tempFromDate;
            }

            if (!string.IsNullOrEmpty(dto.toDate))
            {
                if (!DateTime.TryParse(dto.toDate, out var tempToDate))
                    return BadRequest("Invalid date format for toDate.");
                parsedToDate = tempToDate;
            }


            try
            {
                IEnumerable<object> fullResult;

                var query = "";

                if (dto.reportType == "leave_information")
                {
                    //query = $"SELECT * FROM public.rpt_leave_information({companyId}, {dto.reportType}, {dto.fromDate}::DATE, {dto.toDate}::DATE, {dto.department_id}, {dto.designation_id}, {dto.section_id}, {dto.employeeCode}, {dto.shift_id}, {dto.status})";
                    //fullResult = await rawQueryHelper.QueryAsync<object>(query);
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_leave_information(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.summaryType == "summary_reports" &&
                         (dto.reportType == "department_wise_summary" ||
                          dto.reportType == "section_wise_summary" ||
                          dto.reportType == "designation_wise_summary" ||
                          dto.reportType == "floor_wise_summary" ||
                          dto.reportType == "unit_wise_summary" ||
                          dto.reportType == "line_wise_summary"))
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_daily_attendance_summary(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status,
                            summaryType = dto.summaryType
                        });
                }
                else if (dto.summaryType == "appraisal_cycle_general_information" &&
                         (dto.reportType == "department_wise_summary" ||
                          dto.reportType == "designation_wise_summary" ||
                          dto.reportType == "section_wise_summary" ||
                          dto.reportType == "floor_wise_summary" ||
                          dto.reportType == "unit_wise_summary" ||
                          dto.reportType == "line_wise_summary"))
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_appraisal_cycle_general_information(" +
                        $"@companyId, @cycleId, @reportType, @department_id, @designation_id, " +
                        $"@section_id, @floor_id, @line_id, @unit_id, @employeeCode, @shift_id)",
                        new
                        {
                            companyId = companyId,                    // assuming you have this
                            cycleId = dto.appraisalcycleid,
                            reportType = dto.reportType,              // pass full name like "department_wise_summary"
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            floor_id = dto.floor_id,
                            line_id = dto.line_id,
                            unit_id = dto.unit_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id
                        });
                }
                else if (dto.reportType == "increment_information_report")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_increment_report(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "increment_information_report")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_increment_report(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "employee_module_scores")
                {

                    Console.WriteLine($"PMS Report Detected!");
                    Console.WriteLine($"Cycle ID: {dto.appraisalcycleid}");
                    Console.WriteLine($"ModuleNumber from DTO: {dto.moduleNumber}");
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        "SELECT * FROM public.rpt_employee_module_scores(@cycleId, @module)",
                        new
                        {
                            cycleId = dto.appraisalcycleid,   // এটা PMS রিপোর্টের জন্য আসে
                            module = dto.moduleNumber 
                        });
                }
                else if (dto.reportType == "attendance_bonus")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_attendance_bonus(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "increment_with_promotion")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_increment_with_promotion(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "promotion_information_report")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_promotion(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "increment_entitle_information_report")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_increment_entitle(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "advance_sheet")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_advance_sheet(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "bank_sheet")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_bank_sheet(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "advance_salary_sheet")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_advance_salary_sheet(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.summaryType == "advanced_salary_summary" &&
                        (dto.reportType == "department_wise_summary" ||
                        dto.reportType == "section_wise_summary" ||
                        dto.reportType == "designation_wise_summary" ||
                        dto.reportType == "floor_wise_summary" ||
                        dto.reportType == "unit_wise_summary" ||
                        dto.reportType == "line_wise_summary"))
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_advanced_salary_summary_reports(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status,
                            summaryType = dto.summaryType
                        });
                }
                else if (dto.reportType == "salary_denomination_sheet")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_salary_denomination_sheet(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "festival_bonus")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_festival_bonus(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "festival_bonus_summary")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_festival_bonus_summary(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "mobile_bank_payment_sheet")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_mobile_bank_sheet(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "monthly_absent_report")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_monthly_absent_json(@companyId, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }

                else if (dto.reportType == "monthly_late_report")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_monthly_late_json(@companyId, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }

                else if (dto.reportType == "monthly_overtime_report")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_monthly_ot_json(@companyId, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }

                else if (dto.reportType == "monthly_attendance_summary")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_monthly_attendance_summary(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "employee_details_report")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_employee_details_report(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "salary_sheet")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_salary_sheet(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "job_card")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_job_card(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "payslips")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_payslips(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "increment_letter" || dto.reportType == "confirmation_letter" || dto.reportType == "promotion_letter" || dto.reportType == "increment_with_promotion_letter" || dto.reportType == "increment_with_confirmation_letter")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_financial_letters(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }

                else if (dto.reportType == "agreement_letter")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_agreement_letter(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "appointment_letter")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_appointment_letter(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "nominee_form")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_nominee_form(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "salary_certificate")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_salary_certificate(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "warning_letter")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_warning_letter(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "envelop")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_envelop(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "interview_form")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_interview_form(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "job_application_letter")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_job_application_letter(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "letter_of_joining")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_letter_of_joining(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.reportType == "active_employees_report" || dto.reportType == "inactive_employees_report" || dto.reportType == "released_employees_report" || dto.reportType == "new_joined_employees_report")
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_employee_list(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }
                else if (dto.summaryType == "salary_payment_summary" &&
                        (dto.reportType == "department_wise_summary" ||
                        dto.reportType == "section_wise_summary" ||
                        dto.reportType == "designation_wise_summary" ||
                        dto.reportType == "floor_wise_summary" ||
                        dto.reportType == "unit_wise_summary" ||
                        dto.reportType == "line_wise_summary"))
                {
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rpt_salary_summary(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status,
                            summaryType = dto.summaryType
                        });
                }


                else
                {
                    //query = $"SELECT * FROM public.rptattendance_master('{companyId}', '{dto.reportType}', '{dto.fromDate}'::DATE, '{dto.toDate}'::DATE, '{dto.department_id}', '{dto.designation_id}', '{dto.section_id}', '{dto.employeeCode}', '{dto.shift_id}', '{dto.status}')";
                    //fullResult = await rawQueryHelper.QueryAsync<object>(query);
                    fullResult = await rawQueryHelper.QueryAsync<object>(
                        $"SELECT * FROM public.rptattendance_master(@companyId, @reportType, @fromDate::DATE, @toDate::DATE, @department_id, @designation_id, @section_id, @employeeCode, @shift_id, @status)",
                        new
                        {
                            companyId,
                            reportType = dto.reportType,
                            fromDate = parsedFromDate,
                            toDate = parsedToDate,
                            department_id = dto.department_id,
                            designation_id = dto.designation_id,
                            section_id = dto.section_id,
                            employeeCode = dto.employeeCode,
                            shift_id = dto.shift_id,
                            status = dto.status
                        });
                }

                var dataList = fullResult.ToList();
                var totalRecords = dataList.Count;

                int effectiveSize = size ?? 100;
                if (effectiveSize <= 0 && effectiveSize != -1) effectiveSize = 100;

                List<object> pagedData;
                int lastPage;

                if (effectiveSize == -1)
                {
                    pagedData = dataList;
                    lastPage = 1;
                }
                else
                {
                    int skip = (Math.Max(1, page) - 1) * effectiveSize;
                    pagedData = dataList.Skip(skip).Take(effectiveSize).ToList();
                    lastPage = (int)Math.Ceiling(totalRecords / (double)effectiveSize);
                }

                //var pagedData = fullResult.Skip((page - 1) * size).Take(size).ToList();
                //var lastPage = (int)Math.Ceiling(totalRecords / (double)size);

                return Ok(new
                {
                    data = pagedData,
                    last_page = lastPage,
                    total = totalRecords,
                    companyName = company?.CompanyName ?? null,
                    companyLogoPath = company?.LogoImagePath ?? null,
                    companyAddress = company?.PrimaryAddress ?? null
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing query: {ex.Message}");
                return StatusCode(500, $"Error executing report: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult LetterConfiguration(string moduleType)
        {
            return View(model: moduleType);
        }

        [HttpGet]
        public async Task<IActionResult> GetReportTemplate(string reportType)
        {
            var comid = User.GetCompanyId();
            reportType = reportType.Trim();
            var query = await _unitOfWork.reportTemplateRepository.Where(x => (x.CompanyId == null || x.CompanyId==comid) && x.ReportType == reportType);
            var result = await query.Select(x => new {
                x.TemplateName,
                x.TemplateCode,
                x.Id,
                x.PageSetting,
                IsSystem=x.CompanyId==null,
                IsActive = x.IsActive

            }).ToListAsync();
            return Ok(result);
        }



        [HttpGet]
        public async Task<IActionResult> GetActiveTemplate(string reportType)
        {
            var comid = User.GetCompanyId();
            reportType = reportType?.Trim();

            // Query filter for active template with CompanyId not null
            var query = await _unitOfWork.reportTemplateRepository
                .Where(x => x.CompanyId == comid  // Only match user's company
                            && x.ReportType == reportType
                            && x.IsActive);

            var template = await query
                .Select(x => new
                {
                    x.Id,
                    x.TemplateName,
                    x.TemplateCode,
                    x.PageSetting,
                    IsSystem = x.CompanyId == null  // Still derive IsSystem for consistency
                })
                .FirstOrDefaultAsync();

            if (template == null)
            {
                var systemQuery = await _unitOfWork.reportTemplateRepository
                    .Where(x => x.CompanyId == null && x.ReportType == reportType && x.IsActive);
                template = await systemQuery
                    .Select(x => new { x.Id, x.TemplateName, x.TemplateCode, x.PageSetting, IsSystem = x.CompanyId == null })
                    .FirstOrDefaultAsync();
                if (template == null)
                    return NotFound(new { message = "No active template found for the company or system" });
            }

            return Ok(template);
        }

        [HttpPost]
        public async Task<IActionResult> SaveReportTemplate([FromBody]ReportSaveRequestDto model, CancellationToken token)
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();
            try
            {
                var reportModel = new ReportTemplate()
                {
                   
                    CompanyId=comid,
                    IsActive=true,
                    PageSetting=model.PageSetting,
                    ReportType=model.ReportType,
                    TemplateCode=model.TemplateCode,
                    TemplateName=model.TemplateName,
                    UpdateByUserId=userid,
                };
                if (string.IsNullOrEmpty(model.Id))
                {
                  
                    await _unitOfWork.reportTemplateRepository.AddAsync(reportModel);
                    await _unitOfWork.SaveAsync(token);
                }
                else
                {
                    reportModel.Id = model.Id;
                   await _unitOfWork.reportTemplateRepository.EditAsync(reportModel);
                   await _unitOfWork.SaveAsync(token);
                }

                return Ok();
            }
            catch (Exception)
            {

                throw;
            }
           
        }

        [HttpPost]
        public async Task<IActionResult> SetActiveTemplate([FromBody] string templateId, CancellationToken token)
        {
            var comid = User.GetCompanyId();

            // All templates inactive for this company
            var allTemplatesQuery = await _unitOfWork.reportTemplateRepository.Where(x => x.CompanyId == comid);
            var allTemplates = await allTemplatesQuery.ToListAsync(token);

            foreach (var t in allTemplates)
            {
                t.IsActive = false;
            }

            // Selected template active
            var template = allTemplates.FirstOrDefault(x => x.Id == templateId);
            if (template != null)
            {
                template.IsActive = true;
            }

            await _unitOfWork.SaveAsync(token);

            return Ok(new { success = true });
        }


        [HttpGet]
        public async Task<IActionResult> GetFunctionColumns(string functionName)
        {
            try
            {
                // Ensure functionName is safe to prevent SQL injection
                if (string.IsNullOrWhiteSpace(functionName))
                {
                    return BadRequest(new { message = "Function name is required" });
                }

                // The PostgreSQL query you provided
                var query = @"
                SELECT json_agg(trim(split_part(col, ' ', 1))) AS return_columns
                FROM (
                    SELECT unnest(
                        regexp_split_to_array(
                            regexp_replace(
                                trim(both from pg_get_function_result(p.oid)),
                                '^TABLE\((.*)\)$',
                                '\1'
                            ),
                            '\s*,\s*'
                        )
                    ) AS col
                    FROM pg_proc p
                    WHERE proname = @FunctionName
                ) t;";

                var result = await rawQueryHelper.QueryAsync<string>(
                    query,
                    new { FunctionName = functionName.Trim().ToLower() } // Parameterized to prevent SQL injection
                );

                if (result == null)
                {
                    return NotFound(new { message = $"No columns found for function {functionName}" });
                }

                // The result is a JSON string, e.g., ["employee_id", "bonus_amount"]
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching columns", error = ex.Message });
            }
        }


        //[HttpGet]
        //public async Task<IActionResult> GetEmployeeListForPermissions([FromQuery] string search, CancellationToken token)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        var userid = User.GetUserId();
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Ok(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user.",
        //                data = new List<object>()
        //            });
        //        }

        //        // Fetch employee list
        //        var employeeList = await _unitOfWork.employeeRepository.GetEmployeeListAsync(
        //            search,
        //            companyId,
        //            token,
        //            page: 1,
        //            size: 0,
        //            filters: null // Not using FilterDTO
        //         // isActive: "" // No active filter for permissions              
        //        );

        //        employeeList ??= new List<EmpListResponseDTO>(); // Ensure non-null

        //        // Transform to Tabulator-compatible format
        //        var formattedEmployees = employeeList.Select(e => new
        //        {
        //            id = e.Id,
        //            firstName = e.FirstName ?? "",
        //            lastName = e.LastName ?? "",
        //            desigName = e.DesigName ?? "",
        //            deptName = e.DeptName ?? "",
        //            photoPath = e.PhotoPath ?? ""

        //            //isSelected = false
        //        }).ToList();

        //        Console.WriteLine($"Returning {formattedEmployees.Count} employees"); // Debug log
        //        return Ok(new
        //        {
        //            success = true,
        //            data = formattedEmployees
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error in GetEmployeeListForPermissions: {ex.Message}");
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "An error occurred while fetching employee data.",
        //            data = new List<object>()
        //        });
        //    }
        //}


        //[HttpGet]
        //public async Task<IActionResult> GetEmployeeListForPermissions([FromQuery] string search, CancellationToken token)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        var userId = User.GetUserId();
        //        var reportId = Request.Query["reportId"].ToString();

        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Ok(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user.",
        //                data = new List<object>()
        //            });
        //        }

        //        if (string.IsNullOrEmpty(reportId))
        //        {
        //            return Ok(new { success = true, data = new List<object>() });
        //        }

        //        // Step 1: Get all employee IDs that already have permission for this report
        //        var permittedEmployeeIds = _unitOfWork.reportPermissionRepository
        //            .GetAll()
        //            .Where(p => p.CompanyId == companyId && p.ReportId == reportId)
        //            .Select(p => p.EmployeeId)
        //            .ToList();

        //        var permittedIdsSet = permittedEmployeeIds.ToHashSet();

        //        // Step 2: Fetch employee list
        //        var employeeList = await _unitOfWork.employeeRepository.GetEmployeeListAsync(
        //            search,
        //            companyId,
        //            token,
        //            page: 1,
        //            size: 0,
        //            filters: null
        //        );

        //        employeeList ??= new List<EmpListResponseDTO>();

        //        // Step 3: Transform with isSelected flag
        //        var formattedEmployees = employeeList.Select(e => new
        //        {
        //            id = e.Id,
        //            firstName = e.FirstName ?? "",
        //            lastName = e.LastName ?? "",
        //            empCode = e.EmployeeCode??"",
        //            desigName = e.DesigName ?? "",
        //            deptName = e.DeptName ?? "",
        //            photoPath = e.PhotoPath ?? "",
        //            isSelected = permittedIdsSet.Contains(e.Id)
        //        }).ToList();

        //        return Ok(new
        //        {
        //            success = true,
        //            data = formattedEmployees
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error in GetEmployeeListForPermissions: {ex.Message}");
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "An error occurred while fetching employee data.",
        //            data = new List<object>()
        //        });
        //    }
        //}


        [HttpGet]
        public async Task<IActionResult> GetEmployeeListForPermissions(
            [FromQuery] string search = null,
            [FromQuery] int page = 1,
            [FromQuery] int size = 20,
            CancellationToken token = default)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var reportId = Request.Query["reportId"].ToString();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Ok(new { success = false, message = "No Company ID found", data = new List<object>(), last_page = 1 });
                }

                if (string.IsNullOrEmpty(reportId))
                {
                    return Ok(new { success = true, data = new List<object>(), last_page = 1 });
                }

                // Permitted employees (এটা সব সময় দরকার — full list থেকে চেক করতে হবে)
                var permittedEmployeeIds = _unitOfWork.reportPermissionRepository
                    .GetAll()
                    .Where(p => p.CompanyId == companyId && p.ReportId == reportId)
                    .Select(p => p.EmployeeId)
                    .ToHashSet();

                // Paging + search সাপোর্ট করে এমন মেথড কল করো
                // ধরে নিচ্ছি GetEmployeeListAsync এখন page, size, search সাপোর্ট করে এবং পেজড রেজাল্ট রিটার্ন করে
                var pagedResult = await _unitOfWork.employeeRepository.GetEmployeeListAsync(
                    search,
                    companyId,
                    token,
                    page: page,
                    size: size,
                    filters: null
                );

                // মনে রাখো: pagedResult-এ Items এবং TotalCount দুটোই থাকতে হবে
                var employees = new List<EmpListResponseDTO>();
                var totalCount = pagedResult.Count;  // ← এটা খুব জরুরি!

                var formattedEmployees = pagedResult.Select(e => new
                {
                    id = e.Id,
                    firstName = e.FirstName ?? "",
                    lastName = e.LastName ?? "",
                    empCode = e.EmployeeCode ?? "",
                    desigName = e.DesigName ?? "",
                    deptName = e.DeptName ?? "",
                    photoPath = e.PhotoPath ?? "",
                    isSelected = permittedEmployeeIds.Contains(e.Id)
                }).ToList();

                int lastPage = size > 0 ? (int)Math.Ceiling((double)totalCount / size) : 1;
                if (lastPage < 1) lastPage = 1;

                return Ok(new
                {
                    success = true,
                    data = formattedEmployees,
                    last_page = lastPage,
                    total = totalCount   // optional, কিন্তু counter-এ সাহায্য করে
                });
            }
            catch (Exception ex)
            {
                // লগ করো
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching employee list",
                    data = new List<object>(),
                    last_page = 1
                });
            }
        }



        [HttpPost]
        public async Task<IActionResult> SaveReportPermissions([FromBody] SavePermissionDTO request, CancellationToken token = default)
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();
            var reportId = Request.Query["reportId"].ToString();

            // Validation checks
            if (request == null)
                return Json(new { success = false, message = "Invalid request." });

            if (string.IsNullOrEmpty(request.ReportId) || string.IsNullOrEmpty(request.GroupId))
                return Json(new { success = false, message = "Report ID or Group ID is missing." });

            if (request.EmployeeIds == null || !request.EmployeeIds.Any())
                return Json(new { success = false, message = "No employees selected." });

            try
            {
                //Step 1: Get existing permissions for this ReportId + CompanyId
                var existingPermissions = _unitOfWork.reportPermissionRepository
                    .GetAll()
                    .Where(p => p.CompanyId == companyId && p.ReportId == request.ReportId)
                    .ToList();

                //Step 2: Remove existing permissions (if any)
                if (existingPermissions.Any())
                {
                    _unitOfWork.reportPermissionRepository.RemoveRange(existingPermissions);
                    await _unitOfWork.SaveAsync(token);
                }

                //Step 3: Add new permissions
                var permissions = request.EmployeeIds.Select(empId => new ReportPermission
                {
                    ReportId = request.ReportId,
                    GroupId = request.GroupId,
                    EmployeeId = empId,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    IsActive = true
                }).ToList();

                await _unitOfWork.reportPermissionRepository.AddRangeAsync(permissions);
                await _unitOfWork.SaveAsync(token);

                return Json(new
                {
                    success = true,
                    message = $"{request.EmployeeIds.Count} permission(s) saved successfully!"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SaveReportPermissions: {ex.Message}");
                return Json(new
                {
                    success = false,
                    message = "Failed to save permissions. Please try again."
                });
            }
        }


        //[HttpPost("SavePrintSettings")]
        //public async Task<IActionResult> SavePrintSettings([FromBody] SavePrintSettingsRequest request, CancellationToken token)
        //{
        //    // reportId দিয়ে রেকর্ড খোঁজো
        //    if (request.ReportId != null)
        //    {
        //        var reportData = await _unitOfWork.reportRepository.GetReportByIdAsync(request.ReportId, token);
        //    }
        //    else
        //    {
        //        var reportData = await _unitOfWork.reportRepository.GroupWiseReport(request.GroupId);
        //    }

        //    if (reportData == null)
        //    {
        //        return NotFound(new { success = false, message = "Report not found." });
        //    }

        //    var settingsJson = JsonSerializer.Serialize(request.Settings);

        //    var model = new ReportModel
        //    {
        //        PrintSettings = settingsJson
        //    };

        //    //reportData.PrintSettings = settingsJson;

        //    await _unitOfWork.reportRepository.EditAsync(model);
        //    await _unitOfWork.SaveAsync(token);

        //    return Ok(new { success = true, message = "Print settings saved successfully." });
        //}



        //public IActionResult PmsGeneralinfo()
        //{
        //    ViewBag.CompanyId = User.GetCompanyId(); ;
        //    ViewBag.UserId = User.GetUserId();
        //    return View();
        //}

        [HttpGet]
        public async Task<IActionResult> GetEmployeeGeneralInfoReport(
        string appraisalCycleId,
        string reportType,
        string department_id = null,
        string designation_id = null,
        string section_id = null,
        string floor_id = null,
        string line_id = null,
        string unit_id = null,
        string employeeCode = null,
        string shift_id = null,
        CancellationToken cancellationToken = default)
        {
            // Input validation - appraisalCycleId
            if (string.IsNullOrWhiteSpace(appraisalCycleId))
                return BadRequest(new { success = false, message = "Appraisal Cycle ID is required." });

            // Input validation - reportType
            if (string.IsNullOrWhiteSpace(reportType))
                return BadRequest(new { success = false, message = "ReportType is required." });

            var normalizedReportType = reportType.Trim().ToLower();
            var validReportTypes = new HashSet<string> { "department", "designation", "section", "floor", "line", "unit" };
            if (!validReportTypes.Contains(normalizedReportType))
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid reportType. Allowed values: department, designation, section, floor, line, unit."
                });
            var companyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";

            //var companyId = User.GetCompanyId();
            if (string.IsNullOrWhiteSpace(companyId))
                return Unauthorized(new { success = false, message = "Company information not found." });

            try
            {
                // Validate cycle belongs to company
                var cycle = await _unitOfWork.appraisalCycleRepository.GetByConditionAsync(
                    ac => ac.Id == appraisalCycleId && ac.CompanyId == companyId && !ac.IsDelete,
                    cancellationToken);

                var appraisalCycle = cycle.FirstOrDefault();
                if (appraisalCycle == null)
                    return NotFound(new { success = false, message = "Appraisal cycle not found or access denied." });

                // Call the updated function with all filters
                var sql = @"
            SELECT * FROM public.fn_report_employee_general_info(
                @cycleId, @reportType, 
                @department_id, @designation_id, @section_id, 
                @floor_id, @line_id, @unit_id, 
                @employeeCode, @shift_id
            );";

                var parameters = new
                {
                    cycleId = appraisalCycleId,
                    reportType = normalizedReportType,
                    department_id,
                    designation_id,
                    section_id,
                    floor_id,
                    line_id,
                    unit_id,
                    employeeCode,
                    shift_id
                };

                var reportData = await rawQueryHelper.QueryAsync<dynamic>(sql, parameters, cancellationToken);
                var resultList = reportData.ToList();

                return Ok(new
                {
                    success = true,
                    message = "Employee general info report fetched successfully.",
                    appraisalCycleId,
                    cycleName = appraisalCycle.CycleName,
                    cycleCode = appraisalCycle.CycleCode,
                    reportType = normalizedReportType,
                    data = resultList,
                    totalGroups = resultList.Count,
                    totalEmployeesInCycle = resultList.FirstOrDefault()?.total_employees_in_cycle ?? 0
                });
            }
            catch (Exception ex)
            {
                // Log exception if needed
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while fetching the report.",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public IActionResult ArchivedReportIndex(ReportRequestDTO request)
        {
            return View(request);
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetArchivedReportList(CancellationToken token, string searchQuery = "", int page = 1, decimal size = 5)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();
                var employeeId = Request.GetEmployeeId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not authenticated."
                    });
                }

                //Step 2: Fetch only permitted reports
                var reportList = await _unitOfWork.reportArchiveRepository
                    .GetArchiveReportListAsync(searchQuery, companyId, token, page, (int)size);

                if (reportList == null || !reportList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No custom reports found for this user."
                    });
                }

                //Step 3: Get total count for pagination
                var totalRecordCount = await _unitOfWork.reportArchiveRepository
                    .GetArchiveReportTotalRecordCountAsync(searchQuery, companyId, token);

                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = reportList.Select(r => new
                    {
                        Id = r.Id,
                        ReportName = r.ReportName,
                        ReportLink = r.ReportLink,
                        StartDate = r.StartDate,
                        EndDate = r.EndDate
                    }),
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



        //[HttpPost]
        //[AllowAnonymous]
        //public async Task<IActionResult> DeleteArchivedReport(string reportId, CancellationToken token)
        //{
        //    try
        //    {
        //        await _unitOfWork.reportArchiveRepository.RemoveAsync(reportId);
        //        await _unitOfWork.SaveAsync(token);
        //        return Ok(new { success = "1", msg = "Deleted Successfully" });

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> DeleteArchivedReport(string reportId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(reportId))
                    return BadRequest(new { success = "0", msg = "Report ID required" });

                await _unitOfWork.reportArchiveRepository.DeleteByIdAsync(reportId, token);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = "0", msg = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> UnarchiveAndUpdateDates(string reportId, string startDate, string endDate, CancellationToken token)
        {

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();
            var CreatedByUserId = userId;

            try
            {
                if (string.IsNullOrEmpty(reportId))
                    return BadRequest(new { success = false, message = "Report ID missing" });

                // ReportArchive থেকে খুঁজে বের করো
                var archive = await _unitOfWork.reportArchiveRepository.GetArchivedReportByIdAsync(reportId, token);
                if (archive == null)
                    return NotFound(new { success = false, message = "Archived report not found" });


                // Reports টেবিলে আনআর্কাইভ করো (যদি IsArchive ফিল্ড থাকে)
                var report = await _unitOfWork.reportRepository.GetReportByIdAsync(archive.ReportId, token);

                if (!string.IsNullOrEmpty(startDate))
                {
                    report.StartDate = DateTime.SpecifyKind(DateTime.Parse(startDate), DateTimeKind.Utc);
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    report.EndDate = DateTime.SpecifyKind(DateTime.Parse(endDate), DateTimeKind.Utc);
                }



                if (report != null)
                {
                    var reportModel = new ReportModel
                    {
                        Id = report.Id,
                        ReportName = report.ReportName,
                        ReportLink = report.ReportLink,
                        GroupId = report.GroupId,
                        ReportGroup = null,
                        InActive = report.InActive,
                        IsNew = report.IsNew,
                        IsManagement = report.IsManagement,
                        Category = report.Category,
                        CustomValue = report.CustomValue,
                        StartDate = report.StartDate,
                        EndDate = report.EndDate,
                        IsArchive = false,
                        ReportQuery = report.ReportQuery,
                        Type = report.Type,
                        ParentId = report.ParentId,
                        CompanyId = companyId,
                        CreatedByUserId = CreatedByUserId,
                        UpdateByUserId = CreatedByUserId,
                    };
                    await _unitOfWork.reportRepository.EditAsync(reportModel);
                   
                }


                // With this mapping and call:
                var archiveModel = new ReportArchive
                {
                    Id = archive.Id,
                    ReportId = archive.ReportId,
                    ReportName = archive.ReportName,
                    GroupId = archive.GroupId,
                    CustomValueArchive = archive.CustomValueArchive,
                    IsActive = false,
                    CompanyId = companyId
                };
                await _unitOfWork.reportArchiveRepository.EditAsync(archiveModel);

                // ReportArchive থেকে ডিলিট করো (আনআর্কাইভ মানে আর্কাইভ রেকর্ড মুছে ফেলা)
                //await _unitOfWork.reportArchiveRepository.RemoveAsync(archive);

                await _unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Unarchived and dates updated" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

    }

}



