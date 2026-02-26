using GTR.Halda.Models.Dto;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO;
using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Services.MobileService;
using Halda.Utilities.DateTimeHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Halda.Application.APIControllers
{

    //[ChitraAuthorization]
    public class MDashboardController_New : MApiBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDashBoardService dashBoardService;


        

        public MDashboardController_New(IUnitOfWork unitOfWork,       IDashBoardService dashBoardService
            )
        {
            _unitOfWork = unitOfWork;
            this.dashBoardService = dashBoardService;


            
        }

        [HttpGet]
        [Route("GetDashBoard")]
        public async Task<IActionResult> GetDashBoard([FromQuery] DateTime date)
        {
            try
            {
                var dhakaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Dhaka");
                var utcDate = date.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(date, DateTimeKind.Utc)
                    : date.ToUniversalTime();
                var utc_date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                // Adjust the date to match Dhaka's perspective
                utcDate = utcDate.AddHours(-6);

                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();
                var response = new DashboardResponse();

                // 1. Get employees with birthday on the given date (matching day and month)
                var birthdayEmployees = await _unitOfWork.employeeRepository.GetBirthdayEmployeesAsync(utcDate, companyId);

                response.BirthdayEmployees = birthdayEmployees.Select(e => new EmployeeDashboardDto
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    FatherName = e.FatherName,
                    MotherName = e.MotherName,
                    DOB = e.DOB,
                    JoiningDate = e.JoiningDate,
                    Gender = e.Gender,
                    Name = $"{e.FirstName} {e.LastName}",
                    Department = e.Department?.DeptName,
                    DepartmentId = e.DepartmentId,
                    Designation = e.Designation?.DesigName,
                    DesignationId = e.DesignationId,
                    Shift = e.Shift?.ShiftName,
                    ShiftId = e.ShiftId,
                    Religion = e.Religion,
                    MeritalStatus = e.MeritalStatus,
                    Nationality = e.Nationality,
                    NID = e.NID,
                    PassportNumber = e.PassportNumber,
                    PassportIssueDate = e.PassportIssueDate,
                    PrimaryMNo = e.PrimaryMNo,
                    SecMNo = e.SecMNo,
                    IsActive = e.IsActive,
                    EmergencyContact = e.EmergencyContact,
                    PhotoPath = e.PhotoPath,
                    EmpPhoto = e.EmpPhoto,
                    PrimaryEmail = e.PrimaryEmail,
                    BloodGroup = e.BloodGroup,
                    CompanyId = e.CompanyId
                }).ToList();

                // Get joining anniversary employees
                var joiningEmployees = await _unitOfWork.employeeRepository.GetJoiningAnniversaryEmployeesAsync(utcDate, companyId);

                response.JoiningAnniversaryEmployees = joiningEmployees.Select(e => new EmployeeDashboardDto
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    FatherName = e.FatherName,
                    MotherName = e.MotherName,
                    DOB = e.DOB,
                    JoiningDate = e.JoiningDate,
                    Gender = e.Gender,
                    Name = $"{e.FirstName} {e.LastName}",
                    Department = e.Department?.DeptName,
                    DepartmentId = e.DepartmentId,
                    Designation = e.Designation?.DesigName,
                    DesignationId = e.DesignationId,
                    Shift = e.Shift?.ShiftName,
                    ShiftId = e.ShiftId,
                    Religion = e.Religion,
                    MeritalStatus = e.MeritalStatus,
                    Nationality = e.Nationality,
                    NID = e.NID,
                    PassportNumber = e.PassportNumber,
                    PassportIssueDate = e.PassportIssueDate,
                    PrimaryMNo = e.PrimaryMNo,
                    SecMNo = e.SecMNo,
                    IsActive = e.IsActive,
                    EmergencyContact = e.EmergencyContact,
                    PhotoPath = e.PhotoPath,
                    EmpPhoto = e.EmpPhoto,
                    PrimaryEmail = e.PrimaryEmail,
                    BloodGroup = e.BloodGroup,
                    CompanyId = e.CompanyId
                }).ToList();

                // Get attendance data using raw data repository through unit of work
                var attendanceData = await _unitOfWork.RawDataUploadRepository
                    .GetAttendanceDataAsync(utc_date, companyId);

                // Convert machine attendance data
                if (attendanceData.TryGetValue("MachineAttendance", out var machineData) && machineData != null)
                {
                    var typedMachineData = machineData as IEnumerable<MachineAttendanceData>;
                    if (typedMachineData != null && typedMachineData.Any())
                    {
                        response.MachineAttendance = typedMachineData
                            .Select(r => new AttendanceDashboardDto
                            {
                                EmployeeId = r.EmployeeId,
                                EmployeeCode = r.EmployeeCode,
                                Cardno = r.CardNo,
                                EmployeeName = r.EmployeeName,
                                PunchDate = r.PunchDate,
                                PunchTime = r.PunchTime,
                                DeviceNo = r.DeviceNo,
                                DeviceType = r.DeviceType,
                                Source = r.Source,
                                CompanyId = companyId // Assuming comId is available in the scope
                            })
                            .ToList();
                    }
                }

                // Convert app attendance data
                if (attendanceData.TryGetValue("AppAttendance", out var appData) && appData != null)
                {
                    var typedAppData = appData as IEnumerable<AppAttendanceData>;
                    if (typedAppData != null && typedAppData.Any())
                    {
                        response.AppAttendance = typedAppData
                            .Select(r => new AttendanceDashboardDto
                            {
                                EmployeeId = r.EmployeeId,
                                EmployeeCode = r.EmployeeCode,
                                EmployeeName = r.EmployeeName,
                                PunchDate = r.PunchDate,
                                PunchTime = r.PunchTime,
                                LocationName = r.LocationName,
                                Latitude = r.Latitude.ToString(),
                                Longitude = r.Longitude.ToString(),
                                IsCheckIn = r.IsCheckIn,
                                Source = r.Source,
                                CompanyId = companyId // Assuming comId is available in the scope
                            })
                            .ToList();
                    }
                }

                return Ok(new APIResponseDTO
                {
                    Success = true,
                    Data = response,
                    Message = "Dashboard data retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new APIResponseDTO
                {
                    Success = false,
                    Message = "Error retrieving dashboard data",
                    Errors = new List<string> { ex.Message }
                });
            }
        }



        [HttpGet]
        [Route("GetDashBoardV2")]
        public async Task<IActionResult> GetDashBoard(CancellationToken token)
        {
            try
            {
                int dhakaOffsetHours = 6;
                var currentDate = DateTime.UtcNow;

                // Calculate the date range (last 7 days)
                var startDate = currentDate.AddDays(-7);

                // Adjust the date to match Dhaka's perspective
                currentDate = currentDate.AddHours(dhakaOffsetHours);
                startDate = startDate.AddHours(dhakaOffsetHours);
                var currentDateforbd = currentDate.AddDays(-1);
                //startDate = startDate.AddDays(-1);

                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();
                var response = new DashboardResponse();

                //! get emp shift info 
                         var employeeid = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);


                 var employeedata = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(employeeid, token);
                 if (employeedata != null)
                 {
                     var shiftid = employeedata.ShiftId;

                     if (!string.IsNullOrEmpty(shiftid))
                     {
                         var shiftinfo = await _unitOfWork.shiftRepository.GetByIdAsync(shiftid,token);

                         response.ShiftInfo = new List<string> { shiftinfo.ShiftName, shiftinfo.ShiftIn?.ToString() ?? "", shiftinfo.ShiftOut?.ToString() ?? "" };

                     }
                     else
                     {
                         response.ShiftInfo = new List<string>
                         {
                          
                         };

                     }
                 }
                 else
                 {
                     response.ShiftInfo = new List<string>
                     {
                      
                     };

                 }
         
         

        



                //! 1. Get employees with birthday on the current date (matching day and month)
                var birthdayEmployees = await _unitOfWork.employeeRepository.GetBirthdayEmployeesAsync(currentDateforbd, companyId);

                response.BirthdayEmployees = birthdayEmployees.Select(e => new EmployeeDashboardDto
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    FatherName = e.FatherName,
                    MotherName = e.MotherName,
                    DOB = e.DOB,
                    JoiningDate = e.JoiningDate,
                    Gender = e.Gender,
                    Name = $"{e.FirstName} {e.LastName}",
                    Department = e.Department?.DeptName,
                    DepartmentId = e.DepartmentId,
                    Designation = e.Designation?.DesigName,
                    DesignationId = e.DesignationId,
                    Shift = e.Shift?.ShiftName,
                    ShiftId = e.ShiftId,
                    Religion = e.Religion,
                    MeritalStatus = e.MeritalStatus,
                    Nationality = e.Nationality,
                    NID = e.NID,
                    PassportNumber = e.PassportNumber,
                    PassportIssueDate = e.PassportIssueDate,
                    PrimaryMNo = e.PrimaryMNo,
                    SecMNo = e.SecMNo,
                    IsActive = e.IsActive,
                    EmergencyContact = e.EmergencyContact,
                    PhotoPath = e.PhotoPath,
                    EmpPhoto = e.EmpPhoto,
                    PrimaryEmail = e.PrimaryEmail,
                    BloodGroup = e.BloodGroup,
                    CompanyId = e.CompanyId
                }).ToList();

                //! Get joining anniversary employees
                var joiningEmployees = await _unitOfWork.employeeRepository.GetJoiningAnniversaryEmployeesAsync(currentDateforbd, companyId);

                response.JoiningAnniversaryEmployees = joiningEmployees.Select(e => new EmployeeDashboardDto
                {
                    // ... (same properties as above)
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    FatherName = e.FatherName,
                    MotherName = e.MotherName,
                    DOB = e.DOB,
                    JoiningDate = e.JoiningDate,
                    Gender = e.Gender,
                    Name = $"{e.FirstName} {e.LastName}",
                    Department = e.Department?.DeptName,
                    DepartmentId = e.DepartmentId,
                    Designation = e.Designation?.DesigName,
                    DesignationId = e.DesignationId,
                    Shift = e.Shift?.ShiftName,
                    ShiftId = e.ShiftId,
                    Religion = e.Religion,
                    MeritalStatus = e.MeritalStatus,
                    Nationality = e.Nationality,
                    NID = e.NID,
                    PassportNumber = e.PassportNumber,
                    PassportIssueDate = e.PassportIssueDate,
                    PrimaryMNo = e.PrimaryMNo,
                    SecMNo = e.SecMNo,
                    IsActive = e.IsActive,
                    EmergencyContact = e.EmergencyContact,
                    PhotoPath = e.PhotoPath,
                    EmpPhoto = e.EmpPhoto,
                    PrimaryEmail = e.PrimaryEmail,
                    BloodGroup = e.BloodGroup,
                    CompanyId = e.CompanyId
                }).ToList();

                //! Get attendance data for the last 7 days
                var attendanceData = await _unitOfWork.RawDataUploadRepository
                    .GetLast7DaysAttendanceData(startDate, currentDate, companyId, employeeid);

                //! Convert machine attendance data
                if (attendanceData.TryGetValue("MachineAttendance", out var machineData) && machineData != null)
                {
                    var typedMachineData = machineData as IEnumerable<MachineAttendanceData>;
                    if (typedMachineData != null && typedMachineData.Any())
                    {
                        response.MachineAttendance = typedMachineData
                            .Select(r => new AttendanceDashboardDto
                            {
                                EmployeeId = r.EmployeeId,
                                EmployeeCode = r.EmployeeCode,
                                Cardno = r.CardNo,
                                EmployeeName = r.EmployeeName,
                                PunchDate = r.PunchDate,
                                PunchTime = r.PunchTime,
                                DeviceNo = r.DeviceNo,
                                DeviceType = r.DeviceType,
                                Source = r.Source,
                                CompanyId = companyId
                            })
                            .ToList();
                    }
                }

                //! Convert app attendance data
                if (attendanceData.TryGetValue("AppAttendance", out var appData) && appData != null)
                {
                    var typedAppData = appData as IEnumerable<AppAttendanceData>;
                    if (typedAppData != null && typedAppData.Any())
                    {
                        response.AppAttendance = typedAppData
                            .Select(r => new AttendanceDashboardDto
                            {
                                EmployeeId = r.EmployeeId,
                                EmployeeCode = r.EmployeeCode,
                                EmployeeName = r.EmployeeName,
                                PunchDate = r.PunchDate,
                                PunchTime = r.PunchTime,
                                LocationName = r.LocationName,
                                Latitude = r.Latitude.ToString(),
                                Longitude = r.Longitude.ToString(),
                                IsCheckIn = r.IsCheckIn,
                                Source = r.Source,
                                CompanyId = companyId
                            })
                            .ToList();
                    }
                }

                //! Monthly Attendance Summary
                var emp = await _unitOfWork.employeeRepository.Single(e => e.EmpUserId == userId && e.CompanyId == companyId);
                if (emp == null)
                {
                    return BadRequest(new APIResponseDTO
                    {
                        Success = false,
                        Message = "Employee not found"
                    });
                }
                var DashboardList = dashBoardService.GetDashboardData(companyId, emp.Id).MonthlyAttendanceSummary;





                response.MonthlySummary = DashboardList;
    

    




                return Ok(new APIResponseDTO
                {
                    Success = true,
                    Data = response,
                    Message = "Dashboard data retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new APIResponseDTO
                {
                    Success = false,
                    Message = "Error retrieving dashboard data",
                    Errors = new List<string> { ex.Message }
                });
            }
        }



    }

}