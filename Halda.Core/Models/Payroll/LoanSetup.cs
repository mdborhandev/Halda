using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class LoanSetup : BaseModel
    {
        public double? Amount { get; set; }
        public string? LoanType { get; set; }
        public string? Installment { get; set; }
        public string? Formula { get; set; }
        public int? JobDuration { get; set; }
        public string? MinSalary { get; set; }
        //public string? MaxSalary { get; set; }
        public double? InterestRate { get; set; }
        public double? PayPerInstallment { get; set; }
        public bool? IsActive { get; set; }
        public bool? NewLoanPermission { get; set; }
        public bool? MultipleTimeApproval { get; set; }
        public bool? EnableOverduePenalty { get; set; }
        public bool? PermissionForEdit { get; set; }
        public double? PenaltyCost { get; set; }
        public string? DocPath { get; set; }
        public int? ProcessingTime { get; set; }
        public string? LoanSecurity { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string? Description { get; set; }
        public CalculationType CalculationType { get; set; }
        public LoanTypes? LoanTypes { get; set; } 
        public LoanPeriod LoanPeriod { get; set; } = LoanPeriod.Monthly;
        public InterestType? InterestType { get; set; }
        public InsPaymentMethod InsPaymentMethod { get; set; }
        public InterestInputType? InterestCalculationType { get; set; }
        public PermissionEditOptions? PermissionEditOptions { get; set; }
        public LoanPolicy? LoanPolicy { get; set; }
        public double? MinAmount { get; set; }
        public double? MaxAmount { get; set; }
        public int? MinInstallment { get; set; }
        public int? MaxInstallment { get; set; }
        public bool? IsInterestEnabled { get; set; } = false;
    }
}
