using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;

namespace Halda.Core.Models.Offboarding
{
    public class UserHandoverTemplate : BaseModel
    {
        public string? DesigId { get; set; }
        public Designation? Desig { get; set; }
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }

        public virtual ICollection<UserHandoverDepartments>? HandoverDepartments { get; set; }
    }
}
