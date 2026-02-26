using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class LoanRequest : BaseModel
    {
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }
        public string? LoanSetupId { get; set; }
        public LoanSetup? LoanSetup { get; set; }
        public int Installment { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public double? PrincipleAmount { get; set; }
        public double? TotalLoan { get; set; }
        public double? InterestRate { get; set; }
        public double? TotalInterest { get; set; }
        public double? MonthlyInterest { get; set; }
        public double? MonthlyPayment { get; set; }
        public string? DocPath { get; set; }
        public string? Remarks { get; set; }
        public Payback Payback { get; set; } = Payback.EveryMonth;
        public Status Status { get; set; } = Status.Pending;
        public InsPaymentMethod InsPaymentMethod { get; set; } 
    }
}
