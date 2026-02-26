using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Payroll
{
    public class Emp_Sal : BaseModel
    {
        public string EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public string? TemplateId { get; set; }
        [ForeignKey("TemplateId")]
        public SalaryTemplate? Template { get; set; }

        public double Base { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public double? Final { get; set; }
        // Earnings properties
        public double earn1 { get; set; }
        public double earn2 { get; set; }
        public double earn3 { get; set; }
        public double earn4 { get; set; }
        public double earn5 { get; set; }
        public double earn6 { get; set; }
        public double earn7 { get; set; }
        public double earn8 { get; set; }
        public double earn9 { get; set; }
        public double earn10 { get; set; }
        public double earn11 { get; set; }
        public double earn12 { get; set; }
        public double earn13 { get; set; }
        public double earn14 { get; set; }
        public double earn15 { get; set; }
        public double earn16 { get; set; }
        public double earn17 { get; set; }
        public double earn18 { get; set; }
        public double earn19 { get; set; }
        public double earn20 { get; set; }
        public double earn21 { get; set; }
        public double earn22 { get; set; }
        public double earn23 { get; set; }
        public double earn24 { get; set; }
        public double earn25 { get; set; }

        // Additions properties
        public double add1 { get; set; }
        public double add2 { get; set; }
        public double add3 { get; set; }
        public double add4 { get; set; }
        public double add5 { get; set; }
        public double add6 { get; set; }
        public double add7 { get; set; }
        public double add8 { get; set; }
        public double add9 { get; set; }
        public double add10 { get; set; }
        public double add11 { get; set; }
        public double add12 { get; set; }
        public double add13 { get; set; }
        public double add14 { get; set; }
        public double add15 { get; set; }
        public double add16 { get; set; }
        public double add17 { get; set; }
        public double add18 { get; set; }
        public double add19 { get; set; }
        public double add20 { get; set; }
        public double add21 { get; set; }
        public double add22 { get; set; }
        public double add23 { get; set; }
        public double add24 { get; set; }
        public double add25 { get; set; }

        // Deductions properties
        public double ded1 { get; set; }
        public double ded2 { get; set; }
        public double ded3 { get; set; }
        public double ded4 { get; set; }
        public double ded5 { get; set; }
        public double ded6 { get; set; }
        public double ded7 { get; set; }
        public double ded8 { get; set; }
        public double ded9 { get; set; }
        public double ded10 { get; set; }
        public double ded11 { get; set; }
        public double ded12 { get; set; }
        public double ded13 { get; set; }
        public double ded14 { get; set; }
        public double ded15 { get; set; }
        public double ded16 { get; set; }
        public double ded17 { get; set; }
        public double ded18 { get; set; }
        public double ded19 { get; set; }
        public double ded20 { get; set; }
        public double ded21 { get; set; }
        public double ded22 { get; set; }
        public double ded23 { get; set; }
        public double ded24 { get; set; }
        public double ded25 { get; set; }

       
    }


    public class Emp_Sal_Calculation : BaseModel
    {
        public string? EmployeeId { get; set; }
        //[ForeignKey("EmployeeId")]
        //public Employee? Employee { get; set; }
        public double Base { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? EffectiveDate { get; set; }
        // Earnings properties
        public double? earn1 { get; set; }
        public double? earn2 { get; set; }
        public double? earn3 { get; set; }
        public double? earn4 { get; set; }
        public double? earn5 { get; set; }
        public double? earn6 { get; set; }
        public double? earn7 { get; set; }
        public double? earn8 { get; set; }
        public double? earn9 { get; set; }
        public double? earn10 { get; set; }
        public double? earn11 { get; set; }
        public double? earn12 { get; set; }
        public double? earn13 { get; set; }
        public double? earn14 { get; set; }
        public double? earn15 { get; set; }
        public double? earn16 { get; set; }
        public double? earn17 { get; set; }
        public double? earn18 { get; set; }
        public double? earn19 { get; set; }
        public double? earn20 { get; set; }
        public double? earn21 { get; set; }
        public double? earn22 { get; set; }
        public double? earn23 { get; set; }
        public double? earn24 { get; set; }
        public double? earn25 { get; set; }

        // Additions properties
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
    }

}
