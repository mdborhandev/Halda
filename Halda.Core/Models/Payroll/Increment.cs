using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class Increment : BaseModel
    {
        public string EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public DateOnly EffectiveDate { get; set; } 
        public IncrementType Type { get; set; } 

        // Salary/Increment related fields
        public bool IsAmount { get; set; }
        public bool IsPercentage { get; set; }
        public bool? IsBulk { get; set; }
        public double Amount { get; set; }
        public double? Percentage { get; set; }
        public double? OldBase { get; set; }
        public double? NewBase { get; set; }
        public double? FinalSalary { get; set; }

        // Promotion related fields (nullable for increment-only records)
        public string? OldDesignationId { get; set; }
        [ForeignKey("OldDesignationId")]
        public Designation? OldDesignation { get; set; }

        public string? NewDesignationId { get; set; }
        [ForeignKey("NewDesignationId")]
        public Designation? NewDesignation { get; set; }

        public string? OldSectionId { get; set; }
        [ForeignKey("OldSectionId")]
        public Section? OldSection { get; set; }

        public string? NewSectionId { get; set; }
        [ForeignKey("NewSectionId")]
        public Section? NewSection { get; set; }

        public string? OldEmployeeType { get; set; }
        public string? NewEmployeeType { get; set; }
    }

    public enum IncrementType
    {
        Increment = 1,
        Promotion = 2,
        IncrementAndPromotion = 3,
        Confirmation = 4,
        IncrementAndConfirmation = 5
    }
}
