using Halda.Core.Enums;
using Halda.Core.Models.Variable;

namespace Halda.Core.Models
{
    public class JobDescriptionTemplate : BaseModel
    {
        public string? DesignationId { get; set; }
        public virtual Designation? Designation { get; set; }
        public string? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public string? Job_Title { get; set; }
        public string[]? Skills { get; set; }
        public string? Description { get; set; }
        public string[]? Responsibility { get; set; }
        public string[]? Qulifications { get; set; }
        public string[]? Benefits { get; set; }
        public string[]? OtherInfo { get; set; }
        public DefaultType? DefaultType { get; set; }
        public virtual ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
        public string? Documents { get; set; }
        public string? OptionalDocs { get; set; }
        public string[]? JobTypes { get; set; }
        public string[]? JobTags { get; set; }
        public string? SalaryMin { get; set; }
        public string? SalaryMax { get; set; }
        public string? Location { get; set; }
        public string? Email { get; set; }
        public string? Purpose { get; set; }
        public string? Remarks { get; set; }
        public string? Attachment { get; set; }
        public DateOnly? ActivationDate { get; set; }
        public DateOnly? EffectiveDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool ActiveToBe { get; set; } = true;
    }
}
