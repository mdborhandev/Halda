using Halda.Core.DTO.Offboarding;
using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanSetupDto
    {
        public string Id { get; set; }
        public string DocPath { get; set; }
        public List<LoanSetupDocumentDto> Documents { get; set; }
    }

    public class DocumentInfos
    {
        public string Path { get; set; }
        public string FileName { get; set; }
        public string Extension { get; set; }
    }

    public class LoanDetailsDTO
    {
        public string Id { get; set; }
        public string? LoanType { get; set; }
        public double? Amount { get; set; }
        public string? Formula { get; set; }
        public string? Installment { get; set; }
        public int? JobDuration { get; set; }
        public double? InterestRate { get; set; }
        public InterestInputType? InterestCalculationType { get; set; }
        public PermissionEditOptions? PermissionEditOptions { get; set; }
        public InterestType? InterestType { get; set; }
        public double? PayPerInstallment { get; set; }
        public double? PenaltyCost { get; set; }
        public string MinSalary { get; set; } 
        public string MaxSalary { get; set; }
        public int? ProcessingTime { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public Compound Compound { get; set; }
        public LoanTypes? LoanTypes { get; set; }
        public bool? PermissionForEdit { get; set; }
        public LoanPeriod LoanPeriod { get; set; }
        public bool? NewLoanPermission { get; set; }
        public bool? MultipleTimeApproval { get; set; }
        public bool? EnableOverduePenalty { get; set; }
        public string? LoanSecurity { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
        public CalculationType CalculationType { get; set; }
        public List<DocumentInfos> Documents { get; set; }
        public InsPaymentMethod InsPaymentMethod { get; set; }
        public bool? IsInterestEnabled { get; set; }
        public LoanPolicy? LoanPolicy { get; set; }
        public double? MinAmount { get; set; }
        public double? MaxAmount { get; set; }
        public int? MinInstallment { get; set; }
        public int? MaxInstallment { get; set; }
    }
}
