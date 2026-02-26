using Halda.Core.Models.Setting_Configuration;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Onboarding
{
    public class EmpAllowance : BaseModel
    {
        public string? TemplateName { get; set; }
        public string AllowanceId { get; set; } = string.Empty;
        [ForeignKey("AllowanceId")]
        public AllowanceVariable Allowance { get; set; }
        public bool IsFixed { get; set; }
        public double? Amount { get; set; }
        public string? Formula { get; set; }
        public string? ColumnFormula { get; set; }
        public bool HasAllowance { get; set; } 
        public string? EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
        public bool IsTemplateActive { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public DateOnly? DeactivateFrom { get; set; }
        public DateOnly? DeactivateTo { get; set; }
        public string? Description { get; set; }

        public string? Reference { get; set; }
    }

    public class AllowanceItemData
    {
        public string AllowanceId { get; set; }
        public string DeactivateFrom { get; set; }
        public string DeactivateTo { get; set; }
        public bool HasAllowance { get; set; }
    }

}
