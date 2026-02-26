using Halda.Core.Models.Payroll;

namespace Halda.Core.DTO.Payroll
{
    public class GetTemplateDto
    {
        public string TemplateId { get; set; }
        public string TemplateNameId { get; set; }
        public string? TemplateName { get; set; }
        public string ComponentId { get; set; }
        public string ComponentName { get; set; }
        public ComponentType ComponentType { get; set; }
        public string ComponentTypeString { get; set; }
        public double? FixedAmount { get; set; }
        public string? Formula { get; set; }
        public string? ColumnFormula { get; set; }
        public string? Condition { get; set; }
        public string? Remarks { get; set; }
        public string? Column { get; set; }
        public bool? IsFixedAmt { get; set; }
        public bool? IsBase { get; set; }
        public string? Reference { get; set; }
        public int? CashPercentage { get; set; }
        public int? BankPercentage { get; set; }
        public bool? IsActive { get; set; }
    }

    public class TemplateInfo
    {
        public string Formula { get; set; }
        public string? ColumnFormula { get; set; }
        public double? FixedAmount { get; set; }
        public string Condition { get; set; }
        public string Remarks { get; set; }
    }
}
