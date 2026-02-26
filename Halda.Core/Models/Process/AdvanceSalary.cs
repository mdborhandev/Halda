using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Halda.Core.Models;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Variable;

namespace Halda.Core.Models.Process
{
    public class AdvanceSalary : BaseModel
    {
        public int? WorkingDays { get; set; }
        public int? PayDays { get; set; }
        public string? EmpType { get; set; }
        public string? EmployeeCode { get; set; }
        public string? CompanyName { get; set; }

        [ForeignKey("Employee")]
        public string EmpId { get; set; }

        public string? DepartmentId { get; set; }
        [ForeignKey("DepartmentId")] public Department? Department { get; set; }

        public string? DesignationId { get; set; }
        [ForeignKey("DesignationId")] public Designation? Designation { get; set; }

        public string? SectionId { get; set; }
        [ForeignKey("SectionId")] public Section? Section { get; set; }

        public string? LineId { get; set; }
        [ForeignKey("LineId")] public Line? Line { get; set; }

        public string? FloorId { get; set; }
        [ForeignKey("FloorId")] public Floor? Floor { get; set; }

        public string? ShiftId { get; set; }
        [ForeignKey("ShiftId")] public Shift? Shift { get; set; }

        public string? SubSectionId { get; set; }
        [ForeignKey("SubSectionId")] public SubSection? SubSection { get; set; }

        public double Base { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public string? PaySource { get; set; } // Active / Released

        // Earnings (Earn1-Earn25)
        public double? Earn1 { get; set; }
        public double? Earn2 { get; set; }
        public double? Earn3 { get; set; }
        public double? Earn4 { get; set; }
        public double? Earn5 { get; set; }
        public double? Earn6 { get; set; }
        public double? Earn7 { get; set; }
        public double? Earn8 { get; set; }
        public double? Earn9 { get; set; }
        public double? Earn10 { get; set; }
        public double? Earn11 { get; set; }
        public double? Earn12 { get; set; }
        public double? Earn13 { get; set; }
        public double? Earn14 { get; set; }
        public double? Earn15 { get; set; }
        public double? Earn16 { get; set; }
        public double? Earn17 { get; set; }
        public double? Earn18 { get; set; }
        public double? Earn19 { get; set; }
        public double? Earn20 { get; set; }
        public double? Earn21 { get; set; }
        public double? Earn22 { get; set; }
        public double? Earn23 { get; set; }
        public double? Earn24 { get; set; }
        public double? Earn25 { get; set; }
        public double? MaxEarning { get; set; }

        // Additions (Add1-Add25)
        public double? Add1 { get; set; }
        public double? Add2 { get; set; }
        public double? Add3 { get; set; }
        public double? Add4 { get; set; }
        public double? Add5 { get; set; }
        public double? Add6 { get; set; }
        public double? Add7 { get; set; }
        public double? Add8 { get; set; }
        public double? Add9 { get; set; }
        public double? Add10 { get; set; }
        public double? Add11 { get; set; }
        public double? Add12 { get; set; }
        public double? Add13 { get; set; }
        public double? Add14 { get; set; }
        public double? Add15 { get; set; }
        public double? Add16 { get; set; }
        public double? Add17 { get; set; }
        public double? Add18 { get; set; }
        public double? Add19 { get; set; }
        public double? Add20 { get; set; }
        public double? Add21 { get; set; }
        public double? Add22 { get; set; }
        public double? Add23 { get; set; }
        public double? Add24 { get; set; }
        public double? Add25 { get; set; }

        // Deductions (Ded1-Ded25)
        public double? Ded1 { get; set; }
        public double? Ded2 { get; set; }
        public double? Ded3 { get; set; }
        public double? Ded4 { get; set; }
        public double? Ded5 { get; set; }
        public double? Ded6 { get; set; }
        public double? Ded7 { get; set; }
        public double? Ded8 { get; set; }
        public double? Ded9 { get; set; }
        public double? Ded10 { get; set; }
        public double? Ded11 { get; set; }
        public double? Ded12 { get; set; }
        public double? Ded13 { get; set; }
        public double? Ded14 { get; set; }
        public double? Ded15 { get; set; }
        public double? Ded16 { get; set; }
        public double? Ded17 { get; set; }
        public double? Ded18 { get; set; }
        public double? Ded19 { get; set; }
        public double? Ded20 { get; set; }
        public double? Ded21 { get; set; }
        public double? Ded22 { get; set; }
        public double? Ded23 { get; set; }
        public double? Ded24 { get; set; }
        public double? Ded25 { get; set; }

        // Allowance Additions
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

        // Allowance Deductions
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

        // Attendance Counts
        public int? Attn1 { get; set; }
        public int? Attn2 { get; set; }
        public int? Attn3 { get; set; }
        public int? Attn4 { get; set; }
        public int? Attn5 { get; set; }
        public int? Attn6 { get; set; }
        public int? Attn7 { get; set; }
        public int? Attn8 { get; set; }
        public int? Attn9 { get; set; }
        public int? Attn10 { get; set; }
        public int? Attn11 { get; set; }
        public int? Attn12 { get; set; }
        public int? Attn13 { get; set; }
        public int? Attn14 { get; set; }
        public int? Attn15 { get; set; }

        // Attendance Allowance Counts
        public double? AttnCount1 { get; set; }
        public double? AttnCount2 { get; set; }
        public double? AttnCount3 { get; set; }
        public double? AttnCount4 { get; set; }
        public double? AttnCount5 { get; set; }
        public double? AttnCount6 { get; set; }
        public double? AttnCount7 { get; set; }
        public double? AttnCount8 { get; set; }
        public double? AttnCount9 { get; set; }
        public double? AttnCount10 { get; set; }
        public double? AttnCount11 { get; set; }
        public double? AttnCount12 { get; set; }
        public double? AttnCount13 { get; set; }
        public double? AttnCount14 { get; set; }
        public double? AttnCount15 { get; set; }
        public double? AttnCount16 { get; set; }
        public double? AttnCount17 { get; set; }
        public double? AttnCount18 { get; set; }
        public double? AttnCount19 { get; set; }
        public double? AttnCount20 { get; set; }

        // Allowance Rates
        public double? AttnAllow1 { get; set; }
        public double? AttnAllow2 { get; set; }
        public double? AttnAllow3 { get; set; }
        public double? AttnAllow4 { get; set; }
        public double? AttnAllow5 { get; set; }
        public double? AttnAllow6 { get; set; }
        public double? AttnAllow7 { get; set; }
        public double? AttnAllow8 { get; set; }
        public double? AttnAllow9 { get; set; }
        public double? AttnAllow10 { get; set; }
        public double? AttnAllow11 { get; set; }
        public double? AttnAllow12 { get; set; }
        public double? AttnAllow13 { get; set; }
        public double? AttnAllow14 { get; set; }
        public double? AttnAllow15 { get; set; }
        public double? AttnAllow16 { get; set; }
        public double? AttnAllow17 { get; set; }
        public double? AttnAllow18 { get; set; }
        public double? AttnAllow19 { get; set; }
        public double? AttnAllow20 { get; set; }

        // Allowance Totals
        public double? AttnAllowAdd1 { get; set; }
        public double? AttnAllowAdd2 { get; set; }
        public double? AttnAllowAdd3 { get; set; }
        public double? AttnAllowAdd4 { get; set; }
        public double? AttnAllowAdd5 { get; set; }
        public double? AttnAllowAdd6 { get; set; }
        public double? AttnAllowAdd7 { get; set; }
        public double? AttnAllowAdd8 { get; set; }
        public double? AttnAllowAdd9 { get; set; }
        public double? AttnAllowAdd10 { get; set; }
        public double? AttnAllowDed1 { get; set; }
        public double? AttnAllowDed2 { get; set; }
        public double? AttnAllowDed3 { get; set; }
        public double? AttnAllowDed4 { get; set; }
        public double? AttnAllowDed5 { get; set; }
        public double? AttnAllowDed6 { get; set; }
        public double? AttnAllowDed7 { get; set; }
        public double? AttnAllowDed8 { get; set; }
        public double? AttnAllowDed9 { get; set; }
        public double? AttnAllowDed10 { get; set; }

        // Final Calculations
        public double? PayrollValue { get; set; }
        public double? TotalOTHours { get; set; }
        public double? OTRate { get; set; }
        public double? TotalOTAmount { get; set; }
        public double? AttendanceBonus { get; set; }
        public double? Loan { get; set; }
        public double? AbsentDeduction { get; set; }
        public double? LateDeduction { get; set; }
        public double? TotalAddition { get; set; }
        public double? TotalDeduction { get; set; }
        public double? NetPayable { get; set; }
        public int? Present { get; set; }
        public int? Absent { get; set; }
        public int? Late { get; set; }
        public double? Bankprc { get; set; }
        public double? Cashprc { get; set; }
        public double? Bankpay { get; set; }
        public double? Cashpay { get; set; }
        public string? PayMode { get; set; }
        public double? Dday { get; set; }
        public string? EmpStatus { get; set; }
        public string? DeductionBasedOn { get; set; }
        public bool? IsVisible { get; set; } = true;

        // Advance-specific fields
        public string? AdvanceType { get; set; } // e.g., "Eid", "Ramadan", "Emergency"
        public string? AdvanceBasis { get; set; } // "gross", "basic", "gross_half", "basic_half", "fixed"
        public double? AdvancePercentage { get; set; } // e.g., 50 for 50%
        public double? AdvanceFixedAmount { get; set; } // if basis = fixed
        public double? AdvanceAmount { get; set; } // Final calculated advance amount
        public DateTime? ProcessedOn { get; set; } = DateTime.UtcNow;
        public DateTime? PaymentDate { get; set; } // When the advance will be paid
        public string? Description { get; set; } // Additional description
    }
}