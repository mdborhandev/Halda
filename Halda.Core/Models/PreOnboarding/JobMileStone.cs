using Halda.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models
{
    public class JobMileStone : BaseModel
    {
        public string Name { get; set; }

        [ForeignKey("JobPost")]
        public string? JobPostId { get; set; }
        public virtual JobPost JobPosts { get; set; }
        public string? RecruitmentVarId { get; set; }
        public string? Type { get; set; }
        public DefaultType? DefaultType { get; set; }
        public bool? IsAssignment { get; set; }
        public Status? Status { get; set; }
    }
}
