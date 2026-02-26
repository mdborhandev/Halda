using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Variable;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Process
{
    public class MaternityLeave : BaseModel
    {
        [ForeignKey("Employee")]
        public string EmployeeId { get; set; }

        public string LeaveId { get; set; }

        [ForeignKey("Designation")]
        public string? DesignationId { get; set; }
        public virtual Designation? Designation { get; set; }

        [ForeignKey("Section")]
        public string? SectionId { get; set; }
        public virtual Section? Section { get; set; }

        public DateTime InputDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string LeaveType { get; set; }
        public bool IsApproved { get; set; } = false;
        public bool FirstPaymentStatus { get; set; } = false;
        public bool FinalPaymentStatus { get; set; } = false;
        public bool NoPay { get; set; } = false;
        public decimal NetPayable { get; set; } = 0;
        public decimal OtherBonus { get; set; } = 0;
        public decimal OtherDeduction { get; set; } = 0;
        public decimal FirstPayment { get; set; } = 0;
        public decimal FinalPayment { get; set; } = 0;
        public decimal TotalAmount { get; set; } = 0;
        public int SalaryPeriodMonths { get; set; }
        public SalaryType SalaryType { get; set; } = SalaryType.Gross; // Replaced SalaryBase with SalaryType
        public decimal SalaryPeriod1Amount { get; set; } = 0;
        public int SalaryPeriod1Days { get; set; } = 0;
        public decimal SalaryPeriod2Amount { get; set; } = 0;
        public int SalaryPeriod2Days { get; set; } = 0;
        public decimal SalaryPeriod3Amount { get; set; } = 0;
        public int SalaryPeriod3Days { get; set; } = 0;
        public string? Remarks { get; set; }
        public string PaymentType { get; set; } = "Bank"; // Added to store payment type
        public string DateRange { get; set; } // Added to store date range
        public int AllowedLeaveDays { get; set; }
        public MaternityProcessType MaternityProcessType { get; set; } = MaternityProcessType.SingleProcess;
        public DateTime? EddDate { get; set; }
    }
}