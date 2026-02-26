using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;

namespace Halda.Core.Models.Offboarding
{
    public class HandoverTemplate : BaseModel
    {
        public string? DesigId { get; set; }
        public Designation? Desig { get; set; }
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }
        public virtual ICollection<HandoverDepartments>? HandoverDepartments { get; set; } // Added Departments
        public bool IsCopy { get; set; }
    }
}
