using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;

namespace Halda.Core.Models.Offboarding
{
    public class UserHandoverDepartments : BaseModel
    {
        public string? DeptId { get; set; }
        public Department? Dept { get; set; }
        public string? HandoverTemplateId { get; set; }
        public UserHandoverTemplate? HandoverTemplate { get; set; }
        public string? HandoverToId { get; set; }
        public Employee? HandoverTo { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime HandoverDate { get; set; }
        public virtual ICollection<UserHandoverStage>? HandoverStages { get; set; }
    }
}
