using Microsoft.AspNetCore.Http;

namespace GTR.Halda.Models.Dto
{
    public class DashboardResponse
    {
        public List<EmployeeDashboardDto> BirthdayEmployees { get; set; } = new();
        public List<EmployeeDashboardDto> JoiningAnniversaryEmployees { get; set; } = new();
        public List<AttendanceDashboardDto> MachineAttendance { get; set; } = new();
        public List<AttendanceDashboardDto> AppAttendance { get; set; } = new();
      //  Public List<MonthlyAttendanceSummary> AttendanceSummary { get; set; } = new();
        public List<MonthlyAttendanceSummary> MonthlySummary { get; set; } = new();
        public List<String> ? ShiftInfo { get; set; }
    }

    public class EmployeeDashboardDto
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string? Gender { get; set; }
        public string? Name { get; set; }
        public string? Department { get; set; }
        public string? DepartmentId { get; set; }
        public string? Designation { get; set; }
        public string? DesignationId { get; set; }
        public string? Shift { get; set; }
        public string? ShiftId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? Religion { get; set; }
        public string? MeritalStatus { get; set; }
        public string? Nationality { get; set; }
        public string? NID { get; set; } // National ID
        public string? PassportNumber { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string? PrimaryMNo { get; set; }
        public string? SecMNo { get; set; }
        public bool? IsActive { get; set; }
        public string? EmergencyContact { get; set; }
        public string? PhotoPath { get; set; }
        public byte[]? EmpPhoto { get; set; }
        public IFormFile? Photo { get; set; }
        public string? PrimaryEmail { get; set; }
        public string? BloodGroup { get; set; }
        public string? CompanyId { get; set; }
    }

    public class AttendanceDashboardDto
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? Cardno { get; set; }
        public DateTime? PunchDate { get; set; }
        public DateTime? PunchTime { get; set; }
        public string? DeviceNo { get; set; }
        public string? DeviceType { get; set; }
        public string? LocationName { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public bool? IsCheckIn { get; set; }
        public string? Source { get; set; }
        public string? CompanyId { get; set; }
    }

    public class MachineAttendanceData
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? CardNo { get; set; }
        public DateTime PunchDate { get; set; }
        public DateTime PunchTime { get; set; }
        public string DeviceNo { get; set; }
        public string DeviceType { get; set; }
        public string Source { get; set; }
    }

    public class AppAttendanceData
    {
        public string EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public DateTime PunchDate { get; set; }
        public DateTime PunchTime { get; set; }
        public string LocationName { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public bool? IsCheckIn { get; set; }
        public string Source { get; set; }
    }




}
