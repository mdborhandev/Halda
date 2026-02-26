using Halda.Core.Enums;
using Halda.Core.Models.Variable;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Onboarding
{
    public class EmployeeBank : BaseModel
    {
        public AccountType? AccType { get; set; }
        public string? AccHolderName { get; set; }
        public string? AccNumber { get; set; }
     

        public string? ServiceProvider { get; set; }

        public DateOnly? ExpiryDate { get; set; }
        public string? CVV { get; set; }
        public string? BankId { get; set; }
        public Bank? Bank { get; set; }

        public string? BankbranchId { get; set; }
        public Bankbranch? Bankbranch { get; set; }

        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
    public class BankDetailsDTO
    {
        public AccountType? AccType { get; set; }
        public string AccHolderName { get; set; }
        public string AccNumber { get; set; }
        public string ServiceProvider { get; set; }
        public DateOnly? ExpiryDate { get; set; }
        public string CVV { get; set; }
        public string BankId { get; set; }
        public string BranchId { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string BankbranchId { get; set; }
        public string RountingNumber { get; set; }
        public string FullName { get; set; }
        public string CompanyId { get; set; }   // Added CompanyId
        public string UserId { get; set; }       // Added CreatedByUserId
    }

}
