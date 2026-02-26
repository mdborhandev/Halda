using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Payroll
{
    public class Promotion : BaseModel
    {
        public string EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public DateOnly PromotionDate { get; set; }
        public PromotionType PromotionType { get; set; }

        public string? IncrementId { get; set; }
        [ForeignKey("IncrementId")]
        public Increment? Increment { get; set; }

        // Old Designation
        public string? OldDesignationId { get; set; }
        [ForeignKey("OldDesignationId")]
        public Designation? OldDesignation { get; set; }

        // New Designation
        public string NewDesignationId { get; set; }
        [ForeignKey("NewDesignationId")]
        public Designation? NewDesignation { get; set; }

        // Old Section
        public string? OldSectionId { get; set; }
        [ForeignKey("OldSectionId")]
        public Section? OldSection { get; set; }

        // New Section
        public string? NewSectionId { get; set; }
        [ForeignKey("NewSectionId")]
        public Section? NewSection { get; set; }
    }

    public enum PromotionType
    {
        Promotion = 1,
        IncrementAndPromotion = 2
    }
}
