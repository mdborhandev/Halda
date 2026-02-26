using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Payroll
{
    public class SalaryComponent : BaseModel
    {
        public string SalaryComponentName { get; set; } = string.Empty;
        public string SalaryComponentShortName { get; set; } = string.Empty;
        [Required]
        public string ColumnName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
        public ComponentType CType { get; set; }
        public bool? IsFixed { get; set; }
        public string? Condition { get; set; }
        public string? LegalReference { get; set; }

        
        public string? FinanceAccountCode { get; set; } // GL Account Code for financial tracking

        
        public string? CostCenterCode { get; set; } // Cost Center Code for expense allocation

        public bool? IsPF { get; set; } = false;

        public List<SalaryTemplateComponent> SalaryTemplateComponents { get; set; } = new();
    }
    public enum ComponentType
    {

        Addition = 0,
        Deduction = 1,
        Earning = 2
       
        
    }
}
