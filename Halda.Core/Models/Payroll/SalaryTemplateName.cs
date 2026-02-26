using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Payroll
{
    public class SalaryTemplateName : BaseModel
    {
        [Required]
        public string TemplateName { get; set; }

        public List<SalaryTemplate> SalaryTemplates { get; set; } = new();


    }

}
