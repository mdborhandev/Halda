using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Payroll
{
    public class SalaryTemplate : BaseModel
    {
        [Required]
        public string TemplateNameId { get; set; }

        [ForeignKey("TemplateNameId")]
        public SalaryTemplateName TemplateName { get; set; }

        // A template consists of multiple components
        public List<SalaryTemplateComponent> SalaryTemplateComponents { get; set; } = new();

        public int CashPercentage { get; set; } = 50;
        public int BankPercentage { get; set; } = 50;

        public string? Purpose { get; set; }
        public DateOnly? ActivationEffectiveDate { get; set; }
        public DateOnly? DeactivationEffectiveDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string? ActivationRemarks { get; set; }
        public string? DeactivationRemarks { get; set; }
        public string? ActivationReference { get; set; }
        public string? DeactivationReference { get; set; }
    }

}
