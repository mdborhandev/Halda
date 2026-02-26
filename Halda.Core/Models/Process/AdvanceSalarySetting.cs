using System;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Process
{
    public class AdvanceSalarySetting : BaseModel
    {
        // Advance Type: Eid, Emergency, General, Other
        [Required]
        public string AdvanceType { get; set; }

        // Advance Basis: gross, basic, gross_half, basic_half, fixed
        [Required]
        public string AdvanceBasis { get; set; }

        // Percentage: e.g., 50 means 50% of the basis
        public double? Percentage { get; set; }

        // Fixed Amount: if basis is "fixed"
        public double? FixedAmount { get; set; }

        // Maximum number of installments for repayment
        [Required]
        [Range(1, 24)]
        public int MaxInstallments { get; set; } = 1;
    }
}