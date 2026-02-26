using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;

namespace Halda.Core.Models.Attendance
{
    public class FixedAttendance : BaseModel
    {
        public string EmpId { get; set; } = string.Empty;
        public Employee? Emp { get; set; }// Navigation property for Employee
        public string ShiftId { get; set; } = string.Empty;// Shift ID
        public Shift? Shift { get; set; }// Navigation property for Shift
        public DateTime PunchDate { get; set; }// Date of the attendance punch
        public TimeOnly TimeIn { get; set; }// Time of entry
        public TimeOnly TimeOut { get; set; }// Time of exit
        public string? Status { get; set; }// Status of the attendance (e.g., Present, Absent, Leave)
        public string? Remark { get; set; }// Remark or comment on the attendance record
        public TimeSpan? OverTime { get; set; }// Overtime duration if applicable
        public Status State { get; set; }// State of the attendance record (e.g., Pending, Approved, Rejected)
    }
}