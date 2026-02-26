using Halda.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models
{
    public class ApplicantApplicationStatus
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [ForeignKey(nameof(Applicant))]
        public string? ApplicantId { get; set; }
        public virtual Applicant? Applicant { get; set; }

        [ForeignKey(nameof(JobMileStone))]
        public string MilestoneId { get; set; } = string.Empty;

        public virtual JobMileStone? JobMileStone { get; set; }

        [ForeignKey(nameof(JobPost))]
        public string? JobPostId { get; set; }
        public virtual JobPost? JobPost { get; set; }
        public Status? Status { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string RecruitmentVarId { get; set; } = string.Empty;
        public int? Serial { get; set; }
        public string? Reason { get; set; }
    }
}
