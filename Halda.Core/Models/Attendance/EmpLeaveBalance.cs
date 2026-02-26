using Halda.Core.Models.Onboarding;

namespace Halda.Core.Models.Attendance
{
    public class EmpLeaveBalance : BaseModel
    {
        public string EmpId { get; set; } = string.Empty;
        public Employee? Emp { get; set; }
        public string LeaveTypeId { get; set; } = string.Empty;
        public Leave? LeaveType { get; set; }
        public double Available { get; set; }
        public double Used { get; set; }
        public double Balance { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public bool IsManualEntry { get; set; } = false;
    }
}
