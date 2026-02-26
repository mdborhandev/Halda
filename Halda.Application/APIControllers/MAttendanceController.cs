using Dapper;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Data;

namespace Halda.Application.APIControllers
{
    //[ChitraAuthorization]
    public class MAttendanceController : MApiBaseController
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IFileService _fileService;
        private readonly IRawQueryHelper _rawQueryHelper;

        public MAttendanceController(IUnitOfWork unitOfWork, IFileService fileService, IRawQueryHelper rawQueryHelper)
        {
            this.unitOfWork = unitOfWork;
            _fileService = fileService;
            _rawQueryHelper = rawQueryHelper;
        }

        //[HttpPost]
        //[Route("CreateAttendance")]
        //public async Task<IActionResult> SaveAttendance([FromBody] AttendanceDataDTO model, CancellationToken token)
        //{

        //    var companyId =  User.GetCompanyId();
        //    var userId = User.GetUserId();


        //    try
        //    {
        //        if (model == null)
        //        {
        //            return BadRequest(new ApiResponse(false, "Invalid attendance data"));
        //        }

        //        var empShiftInfo = await unitOfWork.employeeRepository.GetAsync(token,
        //            x => x.CreatedByUserId == userId && x.CompanyId == companyId);



        //        AttendanceDataDTO attendance = new AttendanceDataDTO
        //        {

        //            CompanyId = companyId,
        //            EmployeeId = empShiftInfo.FirstOrDefault()?.Id,
        //            Latitude = model.Latitude,
        //            Longitude = model.Longitude,
        //            LocationName = model.LocationName,
        //            PicBack = model.PicBack,
        //            PicFront = model.PicFront,



        //        };



        //        await unitOfWork.Save(token);
        //        return Ok(new ApiResponse(true, "Attendance saved successfully"));

        //    }
        //    catch (Exception ex)
        //    {

        //        return StatusCode(500, new ApiResponse(false, "Error saving attendance"));
        //    }
        //}

        [HttpPost]
        [Route("SetAttendance")]
        public async Task<IActionResult> SetAttendance([FromBody] RawDataUploadAppDto rawDataUploadAppDto, CancellationToken token)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = true, message = "Invalid model state", errors = ModelState });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();
                var empId = await unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
                var employee = await unitOfWork.employeeRepository.GetByIdAsync(empId, token);

                var frontPhotoPath = "";
                if (!string.IsNullOrEmpty(rawDataUploadAppDto.PicFront))
                {
                    frontPhotoPath = _fileService.FileUploadProcessing(rawDataUploadAppDto.PicFront, "", "Media/MobileAttendance");

                }
                var backPhotoPath = "";
                if (!string.IsNullOrEmpty(rawDataUploadAppDto.PicBack))
                {
                    backPhotoPath = _fileService.FileUploadProcessing(rawDataUploadAppDto.PicBack, "", "Media/MobileAttendance");

                }

                var rawData = new RawDataUploadApp
                {

                    EmployeeId = empId,
                    CompanyId = companyId,
                    PicFront = frontPhotoPath,
                    PicBack = backPhotoPath,
                    LocationName = rawDataUploadAppDto.LocationName,
                    Imei = rawDataUploadAppDto.Imei,
                    QRData = rawDataUploadAppDto.QRData,
                    CardNo = employee.FingerId,
                    PunchDate = rawDataUploadAppDto.PunchDate,
                    PunchTime = rawDataUploadAppDto.PunchTime,
                    Latitude = rawDataUploadAppDto.Latitude,
                    Longitude = rawDataUploadAppDto.Longitude,
                    IsAppCheckIn = rawDataUploadAppDto.IsAppCheckIn,
                    IsAppCheckOut = rawDataUploadAppDto.IsAppCheckOut,
                    IsCheckIn = rawDataUploadAppDto.IsCheckIn
                };
                await unitOfWork.fixedAttendanceRepository.SetAttendanceApp(rawData);
                await unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Saved successfully", rawData });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while setting attendance" });
            }
        }

        [HttpGet]
        [Route("GetAttendanceDataV2")]
        public async Task<IActionResult> GetAttendanceDataV2(string startDate, string endDate, CancellationToken token)
        {
            // Validate input parameters
            if (
                string.IsNullOrWhiteSpace(startDate) ||
                string.IsNullOrWhiteSpace(endDate))
            {
                return BadRequest("One or more required parameters are missing.");
            }

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();
            var employeeId = await unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);


            // Parse dates with validation
            if (!DateTime.TryParse(startDate, out var parsedStartDate) ||
                !DateTime.TryParse(endDate, out var parsedEndDate))
            {
                return BadRequest("Invalid date format for startDate or endDate.");
            }

            // Ensure the dates are in the correct range (start of the day to end of the day)
            parsedStartDate = parsedStartDate.Date;
            parsedEndDate = parsedEndDate.Date;

            // Prepare the SQL query
            var query = $@"
        SELECT * 
        FROM public.get_employee_jobcard(
            '{employeeId}', 
            '{companyId}', 
            '{parsedStartDate:yyyy-MM-ddTHH:mm:ssZ}', 
            '{parsedEndDate:yyyy-MM-ddTHH:mm:ssZ}'
        );";

            // Use your data access layer to execute the query
            var jobCardData = await _rawQueryHelper.QueryAsync<object>(query, token);

            // Return results or a "not found" response
            if (jobCardData == null || !jobCardData.Any())
            {
                return NotFound("No job card data found for the specified parameters.");
            }

            return Ok(jobCardData);
        }

        //[HttpGet]
        //[Route("GetAttendanceData")]
        //public async Task<JsonResult> GetJobCardData(string startDate, string endDate, CancellationToken token)
        //{
        //    // Validate input parameters
        //    if (string.IsNullOrWhiteSpace(startDate) || string.IsNullOrWhiteSpace(endDate))
        //    {
        //        return new JsonResult(new
        //        {
        //            success = false,
        //            message = "One or more required parameters are missing."
        //        });
        //    }

        //    var companyId = User.GetCompanyId();
        //    var userId = User.GetUserId();
        //    var employeeId = await unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);

        //    // Parse dates with validation
        //    if (!DateTime.TryParse(startDate, out var parsedStartDate) || !DateTime.TryParse(endDate, out var parsedEndDate))
        //    {

        //        return new JsonResult(new
        //        {
        //            success = false,
        //            message = "Invalid date format for startDate or endDate."
        //        });
        //    }

        //    // Ensure the dates are in the correct range (start of the day to end of the day)
        //    parsedStartDate = parsedStartDate.Date;
        //    parsedEndDate = parsedEndDate.Date;

        //    // Prepare the SQL query
        //    var query = $@"
        //SELECT * 
        //FROM public.get_employee_jobcard(
        //    '{employeeId}', 
        //    '{companyId}', 
        //    '{parsedStartDate:yyyy-MM-ddTHH:mm:ssZ}', 
        //    '{parsedEndDate:yyyy-MM-ddTHH:mm:ssZ}'
        //);";

        //    // Use your data access layer to execute the query
        //    var jobCardData = await _rawQueryHelper.QueryAsync<dynamic>(query, token);

        //    // Transform the data into the desired format
        //    var transformedData = jobCardData
        //        .GroupBy(x => x.punchdate)
        //        .Select(g => new
        //        {
        //            date = g.Key,
        //            checkList = g.Select(x => new
        //            {
        //                checkIn = x.inpunchtime,
        //                checkOut = x.outpunchtime,
        //                //attendanceStatus = x.status
        //            }).ToList()
        //        }).ToList();


        //    return new JsonResult(new
        //    {
        //        success = true,
        //        data = transformedData
        //    });
        //}

        [HttpGet]
        [Route("GetAttendanceData")]
        public async Task<JsonResult> GetAttendanceData(string month, CancellationToken token)
        {
            // Validate input parameter
            if (string.IsNullOrWhiteSpace(month))
            {
                return new JsonResult(new
                {
                    success = false,
                    message = "The month parameter is missing."
                });
            }

            // Parse the month parameter
            if (!DateTime.TryParse(month, out var parsedMonth))
            {
                return new JsonResult(new
                {
                    success = false,
                    message = "Invalid date format for mont h."
                });
            }

            // Calculate the start and end dates for the month
            var parsedStartDate = new DateTime(parsedMonth.Year, parsedMonth.Month, 1);
            var parsedEndDate = parsedStartDate.AddMonths(1).AddDays(-1);

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();
            var employeeId = await unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);

            // Prepare the SQL query
            var query = $@"
    SELECT * 
    FROM public.get_employee_jobcard(
        '{employeeId}', 
        '{companyId}', 
        '{parsedStartDate:yyyy-MM-ddTHH:mm:ssZ}', 
        '{parsedEndDate:yyyy-MM-ddTHH:mm:ssZ}'
    );";

            // Use your data access layer to execute the query
            var jobCardData = await _rawQueryHelper.QueryAsync<dynamic>(query, token);

            // Transform the data into the desired format
            var transformedData = jobCardData
                .GroupBy(x => x.punchdate)
                .Select(g => new
                {
                    date = g.Key,
                    checkList = g.Select(x => new
                    {
                        checkIn = x.inpunchtime,
                        checkOut = x.outpunchtime,
                        //attendanceStatus = x.status
                    }).ToList()
                }).ToList();

            return new JsonResult(new
            {
                success = true,
                data = transformedData
            });
        }

        [HttpPost]
        [Route("RequestFixedAttendance")]
        public async Task<IActionResult> RequestFixedAttendance([FromBody] FxAttendanceDTO request)
        {
            try
            {

                request.ComId = User.GetCompanyId();
                request.UserId = User.GetUserId();
                var employeeId = await unitOfWork.employeeRepository.GetEmployeeId(request.UserId, request.ComId, token:CancellationToken.None);
                var employee = await unitOfWork.employeeRepository.GetByIdAsync(employeeId, token: CancellationToken.None);
                request.Emp_Id = employeeId;
                request.EmployeeCode = employee.EmployeeCode;
                request.Employee_Name = employee.FirstName + " " + employee.LastName;
                request.Shift_Id = employee.ShiftId;

                await unitOfWork.fixedAttendanceRepository.UpdateFixedAttendance(request, token: CancellationToken.None);
                // Call SaveChanges at the UnitOfWork level after processing all items.
                await unitOfWork.SaveAsync(token: CancellationToken.None);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = true, message = ex.Message });
            }

            return Ok(new
            {
                success = true,
                message = "Requaest sent successfully"
            });
        }

        [HttpGet]
        [Route("GetFixedAttendanceData")]
        public async Task<IActionResult> GetFixedAttendanceData(CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId();
                var userId = User.GetUserId();

                var employeeId = await unitOfWork.employeeRepository.GetEmployeeId(userId, comId, token);
                //var employee = await unitOfWork.employeeRepository.SingleOrDefaultAsync(u => u, token, predicate: u => u.Id == employeeId, include: u => u.Include(e => e.Designation));
                var employee = await unitOfWork.employeeRepository.GetByIdAsync(employeeId, token);

                if (employeeId == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No employee id found"
                    });
                }

                var fixedAttendanceData = await unitOfWork.fixedAttendanceRepository.GetByConditionAsync(predicate: u => u.CompanyId == comId && u.EmpId == employeeId, token);

                var formattedData = fixedAttendanceData.Select(x => new
                {
                    punchDate = x.PunchDate,
                    timeIn = x.TimeIn,
                    timeOut = x.TimeOut,
                    state = x.State,
                    status = x.Status,
                    overTime = x.OverTime,
                    remark = x.Remark
                });

                return Ok(new
                {
                    success = true,
                    data = formattedData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving fixed attendance data",
                    details = ex.Message
                });
            }
        }


        [HttpGet]
        [Route("GetFixedAttendanceDataV2")]
        public async Task<IActionResult> GetFixedAttendanceData(string month, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(month))
            {
                return new JsonResult(new
                {
                    success = false,
                    message = "The month parameter is missing."
                });
            }

            if (!DateTime.TryParse(month, out var parsedMonth))
            {
                return new JsonResult(new
                {
                    success = false,
                    message = "Invalid date format for month."
                });
            }

            var parsedStartDate = new DateTime(parsedMonth.Year, parsedMonth.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var parsedEndDate = parsedStartDate.AddMonths(1).AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);

            try
            {
                var comId = User.GetCompanyId();
                var userId = User.GetUserId();
                var employeeId = await unitOfWork.employeeRepository.GetEmployeeId(userId, comId, token);
                var employee = await unitOfWork.employeeRepository.GetByIdAsync(employeeId, token);

                if (employeeId == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No employee id found"
                    });
                }

                var fixedAttendanceData = await unitOfWork.fixedAttendanceRepository.GetByConditionAsync(
                    predicate: u => u.CompanyId == comId && u.EmpId == employeeId && u.DateAdded >= parsedStartDate && u.DateAdded <= parsedEndDate,
                    token);

                var transformedData = fixedAttendanceData
                .GroupBy(x => x.PunchDate)
                .Select(g => new
                {
                    date = g.Key,
                    checkList = g.Select(x => new
                    {
                        checkIn = x.TimeIn,
                        checkOut = x.TimeOut,
                        state = x.State,
                        //attendanceStatus = x.status
                    }).ToList()
                }).ToList();

                //var formattedData = fixedAttendanceData.Select(x => new
                //{
                //    date = x.PunchDate,
                //    checkIn = x.TimeIn,
                //    checkOut = x.TimeOut,
                //    state = x.State,
                //    status = x.Status,
                //    overTime = x.OverTime,
                //    remark = x.Remark
                //});

                return Ok(new
                {
                    success = true,
                    data = transformedData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving fixed attendance data",
                    details = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("GetAttendanceSheet")]
        public async Task<IActionResult> GetAttendanceSheet(
            CancellationToken token,
            DateTime fromDate,
            DateTime toDate,
            string? dept = null,
            string? searchQuery = null,
            int pageNo = 1,
            int pageSize = 10)
        {
            try
            {
                var companyId = User.GetCompanyId();

                var result = await unitOfWork.employeeRepository.GetMDailyAttendanceList(
                    companyId,
                    fromDate,
                    toDate,
                    pageNo,
                    pageSize,
                    searchQuery,
                    dept,
                    token);

                if (result == null || result.Items == null || !result.Items.Any())
                {
                    var emptyResponse = new
                    {
                        pageInfo = new
                        {
                            pageNo,
                            pageSize,
                            pageCount = 0,
                            totalRecordCount = 0
                        },
                        data = new List<object>()
                    };
                    return Ok(emptyResponse);
                }

                var response = new
                {
                    pageInfo = new
                    {
                        pageNo,
                        pageSize,
                        pageCount = (int)Math.Ceiling((double)result.TotalRecords / pageSize),
                        totalRecordCount = result.TotalRecords
                    },
                    data = result.Items
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while fetching the attendance sheet.",
                    details = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("GetPublicHolidays")]
        public async Task<IActionResult> GetPublicHolidays(CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { error = true, message = "Company ID is required." });
            }

            try
            {
                var holidays = await unitOfWork.holidayRepository.GetPublicHolidaysByCompanyIdAsync(companyId, token);
                if (holidays == null || !holidays.Any())
                {
                    return NotFound(new { error = true, message = "No public holidays found for the given company ID." });
                }
                return Ok(new { success = true, data = holidays });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while retrieving public holidays.", details = ex.Message });
            }
        }

        [HttpPost]
        [Route("GetEditableFixedAttendanceData")]
        public async Task<IActionResult> GetEditableFixedAttendanceData([FromBody] MAttendanceDataRequest request, CancellationToken token)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest("Invalid request data");
                }

                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("Invalid company id");
                }

                var parameters = new DynamicParameters();
                parameters.Add("process_date", request.ProcessDate, DbType.Date);
                parameters.Add("filter_type", request.Type, DbType.String);
                parameters.Add("filter_id", request.Id, DbType.String);
                parameters.Add("page_number", request.PageNumber, DbType.Int16);
                parameters.Add("page_size", request.PageSize, DbType.Int16);
                parameters.Add("company_id", companyId, DbType.String);
                parameters.Add("search_term", request.SearchTerm, DbType.String);
                parameters.Add("total_records", dbType: DbType.Int32, direction: ParameterDirection.Output);

                const string sql = @"
        SELECT * FROM public.fn_get_fixedattendance_data_with_search(
            @process_date,
            @filter_type,
            @filter_id,
            @page_number,
            @page_size,
            @company_id,
            @search_term
        );";

                var items = await _rawQueryHelper.QueryAsync<MAttendanceDto>(sql, parameters);

                foreach (var item in items)
                {
                    var shiftName = await unitOfWork.shiftRepository.SingleOrDefaultAsync(
                        selector: u => u.ShiftName + " " + u.ShiftIn.ToString() + " - " + u.ShiftOut.ToString(),
                        token: token,
                        predicate: u => u.Id == item.Shift_Id
                    );

                    item.Shift_Name = shiftName;
                }

                var totalRecords = parameters.Get<int?>("total_records") ?? 0;

                var result = new MPagedResultFx
                {
                    Items = items.ToList(),
                    TotalRecords = totalRecords,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the exception details here
                return StatusCode(500, "An error occurred while processing your request");
            }
        }



        [HttpPost]
        [Route("UpdateFixedAttendance")]
        public async Task<IActionResult> UpdateFixedAttendance([FromBody] List<FxAttendanceDTO> request, CancellationToken token)
        {
            try
            {
                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();

                foreach (var item in request)
                {
                    item.ComId = companyId;
                    item.UserId = userId;

                    await unitOfWork.fixedAttendanceRepository.UpdateFixedAttendance(item, token);
                }

                // Call SaveChanges at the UnitOfWork level after processing all items.
                await unitOfWork.SaveAsync(token);

                if (request.Count > 0)
                {
                    string query = $@"CALL prc_attendanceprocess('{companyId}', '{request[0].Punch_Date.ToString("dd-MMM-yyyy")}');";

                    var result = await _rawQueryHelper.ExecuteAsync(query);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

            return Ok();
        }




    }
}