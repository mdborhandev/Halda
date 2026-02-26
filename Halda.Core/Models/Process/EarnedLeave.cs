using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Process
{
    public class EarnedLeave : BaseModel
    {
        [ForeignKey("Employee")]
        public string? EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public string? EmpCode { get; set; }
        public string? EmpType { get; set; }
        public DateTime? DtJoin { get; set; }

        [ForeignKey("Designation")]
        public string? DesignationId { get; set; }
        public Designation? Designation { get; set; }

        [ForeignKey("Section")]
        public string? SectionId { get; set; }
        public Section? Section { get; set; }

        public DateTime DtInput { get; set; }
        public string ProssType { get; set; }
        public string PaySource { get; set; }
        public string PayMode { get; set; }
        public decimal GS { get; set; } // Gross Salary
        public decimal BS { get; set; } // Basic Salary
        public int ELYear { get; set; }
        public DateTime DtEffective { get; set; }
        public int ServiceAge { get; set; }
        public bool IsReleased { get; set; }
        public DateTime? DtReleased { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
        public int CL { get; set; } // Casual Leave
        public int EL { get; set; } // Earned Leave
        public int SL { get; set; } // Sick Leave
        public int ML { get; set; } // Maternity Leave
        public int SPL { get; set; } // Special Leave
        public int HDay { get; set; } // Holiday
        public int WDay { get; set; } // Weekly Off
        public int ELAdjust { get; set; }
        public int TotalWorkDay { get; set; }
        public int ActWorkDay { get; set; }
        public int TtlActWorkDay { get; set; }
        public decimal ELBal { get; set; } // EL Balance
        public decimal PrevELBl { get; set; } // Previous EL Balance
        public decimal TtlELBal { get; set; } // Total EL Balance
        public decimal ELAvail { get; set; } // EL Available
        public decimal TtlELAvail { get; set; } // Total EL Available
        public decimal TotalEL { get; set; }
        public decimal TotalELHalf { get; set; }
        public decimal NetELBalCurr { get; set; }
        public decimal ELAmount { get; set; }
        public decimal NetPayable { get; set; }
        public decimal Amount { get; set; }
        public int TK1000 { get; set; }
        public int TK500 { get; set; }
        public int TK100 { get; set; }
        public int TK50 { get; set; }
        public int TK20 { get; set; }
        public int TK10 { get; set; }
        public int TK5 { get; set; }
        public int TK2 { get; set; }
        public int TK1 { get; set; }
        public string? Remarks { get; set; }

    }
}