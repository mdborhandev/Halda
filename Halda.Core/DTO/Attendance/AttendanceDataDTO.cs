using System.Globalization;

namespace Halda.Core.DTO.Attendance
{
    // Represents the data transfer object for attendance-related information. (0 references)
    public class AttendanceDataDTO
    {
        public string? EmployeeId { get; set; }
        public string? DepartmnetId { get; set; }
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? LocationName { get; set; }
        public string? PicBack { get; set; }
        public string? PicFront { get; set; }
    }

    // Represents the data transfer object for attendance information with additional properties. (multiple references)
    public class AttendanceDto
    {
        public string? Emp_Id { get; set; }
        public string? Employee_Name { get; set; }
        public string? EmployeeCode { get; set; }
        public string? Shift_Id { get; set; }
        public string? Shift_Name { get; set; }
        public DateTime? Punch_Date { get; set; }
        public string? PunchDate => Punch_Date?.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) ?? string.Empty;
        public TimeSpan? In_Time { get; set; }// Represents the time when the employee clocked in.
        public TimeSpan? Out_Time { get; set; }// Represents the time when the employee clocked out.
        public TimeSpan? OverTime { get; set; }// Represents the overtime duration for the employee.
        public string? Over_Time => OverTime.HasValue ? OverTime.Value.ToString(@"hh\:mm") : "00:00";// Formats the overtime duration as a string in "hh:mm" format.
        public string? Status { get; set; }
        public string? Remark { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? Section { get; set; }
        public string? Line { get; set; }
        public string? Floor { get; set; }
        public int? Total_Records { get; set; }// Represents the total number of records for pagination purposes.

    }
    // Represents the data transfer object for attendance information with additional properties for mobile applications.
    public class MAttendanceDto
    {
        public string? Emp_Id { get; set; }
        public string? Employee_Name { get; set; }
        public string? EmployeeCode { get; set; }
        public string? Shift_Id { get; set; }
        public string? Shift_Name { get; set; }
        public DateTime? Punch_Date { get; set; }
        public string? PunchDate => Punch_Date?.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) ?? string.Empty;
        public TimeSpan? In_Time { get; set; }
        public TimeSpan? Out_Time { get; set; }
        public TimeSpan? OverTime { get; set; }
        public string? Over_Time => OverTime.HasValue ? OverTime.Value.ToString(@"hh\:mm") : "00:00";
        public string? Status { get; set; }
        public string? Remark { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? Section { get; set; }
        public string? Line { get; set; }
        public string? Floor { get; set; }

    }
    // Represents a paginated result set for attendance data.
    public class PagedResultFx
    {
        public IEnumerable<AttendanceDto> Items { get; set; }// Represents a collection of attendance data items.
        public int TotalRecords { get; set; }// Represents the total number of records available for pagination.
        public int PageNumber { get; set; }// Represents the current page number in the paginated result set.
        public int PageSize { get; set; }// Represents the number of records per page in the paginated result set.
        public int TotalPages => (int)Math.Ceiling(TotalRecords / (double)PageSize);// Calculates the total number of pages based on the total records and page size.
    }

    // Represents a paginated result set for mobile attendance data.
    public class MPagedResultFx
    {
        public IEnumerable<MAttendanceDto> Items { get; set; }// Represents a collection of mobile attendance data items.
        public int TotalRecords { get; set; }// Represents the total number of records available for pagination.
        public int PageNumber { get; set; }// Represents the current page number in the paginated result set.
        public int PageSize { get; set; }// Represents the number of records per page in the paginated result set.
        public int TotalPages => (int)Math.Ceiling(TotalRecords / (double)PageSize);// Calculates the total number of pages based on the total records and page size.
    }

    // Represents a request for attendance data with pagination and filtering options.
    public class AttendanceDataRequest
    {
        public DateTime ProcessDateStart { get; set; }// Represents the start date for which attendance data is requested.
        public DateTime ProcessDateEnd { get; set; }// Represents the end date for which attendance data is requested.
        public string? Type { get; set; }// Represents the type of attendance data requested (e.g., daily, weekly).
        public string? Id { get; set; }// Represents an identifier for the attendance data request, such as employee ID or department ID.
        public string? secondarySearchTerm { get; set; }
        public string? CompanyId { get; set; }// Represents the ID of the company for which attendance data is requested.
        public string? UserId { get; set; }// Represents the ID of the user making the attendance data request.
        public int PageNumber { get; set; }// Represents the current page number in the paginated result set.
        public int PageSize { get; set; }// Represents the number of records per page in the paginated result set.
    }
    // Represents a request for mobile attendance data with pagination and filtering options.
    public class MAttendanceDataRequest
    {
        public DateTime ProcessDate { get; set; }// Represents the date for which mobile attendance data is requested.
        public string? Type { get; set; }// Represents the type of mobile attendance data requested (e.g., daily, weekly).
        public string? Id { get; set; }// Represents an identifier for the mobile attendance data request, such as employee ID or department ID.
        public string? CompanyId { get; set; }// Represents the ID of the company for which mobile attendance data is requested.
        public string? UserId { get; set; }// Represents the ID of the user making the mobile attendance data request.
        public int PageNumber { get; set; }// Represents the current page number in the paginated result set.
        public int PageSize { get; set; }// Represents the number of records per page in the paginated result set.
        public string? SearchTerm { get; set; }// Represents a search term for filtering mobile attendance data.
    }

    // Represents a data transfer object for fixing attendance records.
    public class FxAttendanceDTO
    {
        public string? Emp_Id { get; set; }// Represents the employee ID for the attendance record.
        public string? EmployeeCode { get; set; }// Represents the employee code for the attendance record.
        public string? Employee_Name { get; set; }// Represents the name of the employee for the attendance record.
        public string? Shift_Id { get; set; }// Represents the ID of the shift for the attendance record.
        public string? PunchDate { get; set; }// Represents the date of the punch for the attendance record.
        public DateTime Punch_Date { get; set; }// Represents the date of the punch for the attendance record.
        public string? Status { get; set; }// Represents the status of the attendance record (e.g., present, absent).
        public TimeSpan In_Time { get; set; }// Represents the time when the employee clocked in.
        public TimeSpan Out_Time { get; set; }// Represents the time when the employee clocked out.
        public string? Remark { get; set; }// Represents any remarks or comments associated with the attendance record.
        public string? OverTime { get; set; }// Represents the overtime duration for the attendance record, formatted as a string (e.g., "hh:mm").
        public string? ComId { get; set; }// Represents the company ID associated with the attendance record.
        public string? UserId { get; set; }// Represents the user ID of the person making the attendance record fix.
    }
}