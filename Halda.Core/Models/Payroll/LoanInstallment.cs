using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class LoanInstallment : BaseModel
    {
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }
        public string? LoanMainId { get; set; }
        public LoanMain? LoanMain { get; set; }
        public int InstallmentNumber { get; set; } // Serial number of the installment (e.g., 1, 2, 3, ...)
        public double? Interest { get; set; }
        public double? Principle { get; set; }
        public DateTime InstallmentStartDate { get; set; }
        public DateTime InstallmentEndDate { get; set; }
        public double InstallmentAmount { get; set; } // Amount to be paid for this installment
        public double InstAmountPerMonth { get; set; }
        public double? BeginningBalance { get; set; }
        public double? EndingBalance { get; set; }
        public DateTime LoanProcessDate { get; set; }     
        public bool IsPaid { get; set; } = false; // Status of the installment (false = unpaid, true = paid)
        public DateTime? PaidOn { get; set; } // Date when the installment was paid (nullable)
        public string? DocPath { get; set; }
        public string? InsPayMethod { get; set; }
        public bool IsPenaltyApplied { get; set; } = false;
        public double? ReturnAmountDistributed { get; set; }
    }
}
