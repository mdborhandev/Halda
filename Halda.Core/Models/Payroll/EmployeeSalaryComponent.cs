using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Payroll
{
    public class EmployeeSalaryComponent : BaseModel
    {
        public string EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }
        public string SalaryComponentId { get; set; }
        [ForeignKey("SalaryComponentId")]
        public SalaryComponent SalaryComponent { get; set; }
        public double Amount { get; set; }
        public DateTime InputDate { get; set; }
        public string? Remarks { get; set; }
    }
}
