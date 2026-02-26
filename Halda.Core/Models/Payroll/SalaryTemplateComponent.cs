using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class SalaryTemplateComponent:BaseModel
    {
        public string TemplateId { get; set; }
        [ForeignKey("TemplateId")]
        public SalaryTemplate Template { get; set; }

        public string ComponentId { get; set; }
        [ForeignKey("ComponentId")]
        public SalaryComponent Component { get; set; }

        public bool IsBase { get; set; } // Ensures only one base component per template
        public bool? IsFixedAmt { get; set; } = true;
        public double? FixedAmount { get; set; }
        public string? Formula { get; set; }
        public string? ColumnFormula { get; set; }
        public string? Remarks { get; set; }
        public string? Reference { get; set; }
    }
}
