namespace Halda.Core.DTO.Attendance
{
    // This DTO is used for uploading fixed attendance records.
    public class FixedAttendanceUploadDto
    {
        public string? EmployeeCode { get; set; }// Employee code to identify the employee
        public string? ShiftName { get; set; }// Name of the shift the employee is assigned to
        public DateTime? PunchDate { get; set; }// Date of the attendance punch
        public TimeOnly? TimeIn { get; set; }// Time when the employee entered
        public TimeOnly? TimeOut { get; set; }// Time when the employee left
        public TimeSpan? Overtime { get; set; }// Overtime duration for the employee
        public string? Status { get; set; }// Status of the attendance record (e.g., Present, Absent, Leave)
        public string? Remark { get; set; }// Additional remarks or comments regarding the attendance record
    }
}