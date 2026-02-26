using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.Payroll
{
    public class SalaryTemplateDto
    {
        public string? TemplateId { get; set; }
        public string TemplateName { get; set; }
        public List<SalaryTemplateItemDto> Additions { get; set; }
        public List<SalaryTemplateItemDto> Deductions { get; set; }
        public int CashPercentage { get; set; } = 50;
        public int BankPercentage { get; set; } = 50;
        public string? References { get; set; } // For storing file path
        public IFormFile? ReferenceFile { get; set; }
    }

    public class SalaryTemplateItemDto
    {
        public string ComponentId { get; set; }
        public double? FixedAmount { get; set; }
        public string? Formula { get; set; }
        public string? ColumnFormula { get; set; }
        public string? Condition { get; set; }
        public string? Remarks { get; set; }
        public bool? IsBase { get; set; }
        public bool? IsFixedAmt { get; set; }
    }

    

}
