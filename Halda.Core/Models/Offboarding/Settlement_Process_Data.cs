using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Offboarding
{
    public class Settlement_Process_Data : BaseModel
    {
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }
        public string? EmpReleaseId { get; set; }
        public EmpRelease? EmpRelease { get; set; }
        public string? SalaryProcessedDataId { get; set; }
        public SalaryProcessedData? SalaryProcessedData { get; set; }
        public string? FinalSettlementId { get; set; }
        public FinalSettlement? FinalSettlement { get; set; }
        public string? Month { get; set; }
        public string? Year { get; set; }
        public double? add1 { get; set; }
        public double? add2 { get; set; }
        public double? add3 { get; set; }
        public double? add4 { get; set; }
        public double? add5 { get; set; }
        public double? add6 { get; set; }
        public double? add7 { get; set; }
        public double? add8 { get; set; }
        public double? add9 { get; set; }
        public double? add10 { get; set; }
        public double? add11 { get; set; }
        public double? add12 { get; set; }
        public double? add13 { get; set; }
        public double? add14 { get; set; }
        public double? add15 { get; set; }
        public double? add16 { get; set; }
        public double? add17 { get; set; }
        public double? add18 { get; set; }
        public double? add19 { get; set; }
        public double? add20 { get; set; }
        public double? add21 { get; set; }
        public double? add22 { get; set; }
        public double? add23 { get; set; }
        public double? add24 { get; set; }
        public double? add25 { get; set; }
        public string? TotalAddition { get; set; }


        // Deductions properties
        public double? ded1 { get; set; }
        public double? ded2 { get; set; }
        public double? ded3 { get; set; }
        public double? ded4 { get; set; }
        public double? ded5 { get; set; }
        public double? ded6 { get; set; }
        public double? ded7 { get; set; }
        public double? ded8 { get; set; }
        public double? ded9 { get; set; }
        public double? ded10 { get; set; }
        public double? ded11 { get; set; }
        public double? ded12 { get; set; }
        public double? ded13 { get; set; }
        public double? ded14 { get; set; }
        public double? ded15 { get; set; }
        public double? ded16 { get; set; }
        public double? ded17 { get; set; }
        public double? ded18 { get; set; }
        public double? ded19 { get; set; }
        public double? ded20 { get; set; }
        public double? ded21 { get; set; }
        public double? ded22 { get; set; }
        public double? ded23 { get; set; }
        public double? ded24 { get; set; }
        public double? ded25 { get; set; }
        // New JSONB field to store component mappings
        public string? ComponentMappings { get; set; } // JSON string for mappings
        public string? ComponentDays { get; set; }

        //allowance
        // New allowance addition columns (allowadd1-10)
        public double? AllowAdd1 { get; set; }
        public double? AllowAdd2 { get; set; }
        public double? AllowAdd3 { get; set; }
        public double? AllowAdd4 { get; set; }
        public double? AllowAdd5 { get; set; }
        public double? AllowAdd6 { get; set; }
        public double? AllowAdd7 { get; set; }
        public double? AllowAdd8 { get; set; }
        public double? AllowAdd9 { get; set; }
        public double? AllowAdd10 { get; set; }

        // New allowance deduction columns (allowded1-10)
        public double? AllowDed1 { get; set; }
        public double? AllowDed2 { get; set; }
        public double? AllowDed3 { get; set; }
        public double? AllowDed4 { get; set; }
        public double? AllowDed5 { get; set; }
        public double? AllowDed6 { get; set; }
        public double? AllowDed7 { get; set; }
        public double? AllowDed8 { get; set; }
        public double? AllowDed9 { get; set; }
        public double? AllowDed10 { get; set; }
        public string? AttnAllowDetails { get; set; } // JSON string

        public string? TotalDeduction { get; set; }
        public string? NetAmount { get; set; }
        public string? Installment { get; set; } // JSON string

        public DateTime PaymentDate { get; set; }
        public bool? isPaid { get; set; }
        public bool? isEdited { get; set; }
    }
}
