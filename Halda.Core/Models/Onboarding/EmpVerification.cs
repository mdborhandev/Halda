using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Onboarding
{
    public class EmpVerification : BaseModel
    {
        public string? Type { get; set; }
        public bool IsRequired { get; set; }
        public bool IsVerified { get; set; }
        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
