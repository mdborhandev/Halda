namespace Halda.Core.DTO.Attendance
{
    // Represents the data transfer object for processing attendance
    public class AttendanceProcessDTO
    {
        public string? PrcDate { get; set; }// Date of the attendance process
        public string? Criteria { get; set; }// Criteria for processing attendance
        public string? EmployeeId { get; set; }// Employee ID for whom attendance is being processed
        public string? DepartmnetId { get; set; }// Department ID for which attendance is being processed
        public string? SectionId { get; set; }// Section ID for which attendance is being processed
        public string? DayType { get; set; }// Type of day for attendance processing
        public string? CompanyId { get; set; }// Company ID for which attendance is being processed
        public string? UserId { get; set; }// User ID of the person processing attendance
    }
}