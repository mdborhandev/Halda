using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Payroll
{
    public class Emp_Sal_Component : BaseModel
    {
        [Required]
        [Column("EmployeeId")]
        public string EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }

        [Required]
        [Column("SalaryComponentId")]
        public string SalaryComponentId { get; set; }

        [ForeignKey("SalaryComponentId")]
        public SalaryComponent SalaryComponent { get; set; }

        public string? TemplateId { get; set; }
        [ForeignKey("TemplateId")]
        public SalaryTemplate? Template { get; set; }

        [Required]
        [Column("Amount")]
        public double Amount { get; set; }

        [Required]
        [Column("EffectiveDate")]
        public DateOnly EffectiveDate { get; set; }

        [Required]
        [Column("IsActive")]
        public bool IsActive { get; set; } = true;
    }

}
