using Halda.Core.Models.Onboarding;

namespace Halda.Core.Models.Attendance
{
    public class EmpOvertime: BaseModel
    {
        public string EmployeeId { get; set; } = string.Empty;
        public Employee? Employee { get; set; }
        public bool? IsFixed { get; set; }
        public double? OtAmount { get; set; }
        public string? OtFormula { get; set; }
        public string? OtColumnFormula { get; set; }
        public bool IsOtActive { get; set; } = true;
        public DateOnly? EffectiveActiveDate { get; set; }
        public DateOnly? EffectiveInactiveDate { get; set; }
    }
}
