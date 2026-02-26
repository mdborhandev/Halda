using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;

namespace Halda.Core.Models.Offboarding
{
    public class HandoverDepartments : BaseModel
    {
        public string? DeptId { get; set; }
        public Department? Dept { get; set; }
        public string? HandoverTemplateId { get; set; }
        public HandoverTemplate? HandoverTemplate { get; set; }
        public string? HandoverToId { get; set; }
        public Employee? HandoverTo { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime HandoverDate { get; set; }
        public virtual ICollection<HandoverStage>? HandoverStages { get; set; } // Added stages
    }
}
