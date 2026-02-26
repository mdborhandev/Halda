using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Offboarding
{
    public class OffboardDoc : BaseModel
    {
        // Foreign key linking to Employee table
        [Required]
        [ForeignKey("Emp")]
        public string EmpId { get; set; } = string.Empty;

        // Navigation property to retrieve Employee details
        public Employee? Emp { get; set; }

        public String DocType { get; set; } = String.Empty;

        public string DocPath { get; set; } = string.Empty;

        public DateTime PayDate { get; set; }

    }
}
