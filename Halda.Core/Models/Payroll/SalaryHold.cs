using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Payroll
{
    public class SalaryHold : BaseModel
    {
        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string? Reason { get; set; }
        public string? Reference { get; set; }

    }

}
