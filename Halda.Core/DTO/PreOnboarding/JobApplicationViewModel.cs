using Halda.Core.Enums;
using Halda.Core.Models;

namespace Halda.Core.DTO
{
    public class JobApplicationViewModel
    {

        public string? Id { get; set; }

        public string? JobPostId { get; set; }
        public virtual JobPost JobPost { get; set; }

        public string? ApplicantId { get; set; }

        public List<ApplicantApplicationStatus>? ApplicantApplicationStatuses { get; set; }
        public string? CompanyId { get; set; }

        public Status? ApplyingStatus { get; set; }


        public string? Name { get; set; }
        public string? University { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Skills { get; set; }
        public string? Email { get; set; }
        public string? CurrentLocation { get; set; }
        public string? ApplyingPosition { get; set; }
        public string? Experience { get; set; }
        public string? LinkedinProfileLink { get; set; }
        public string? PreviousJobCompanyName { get; set; }
        public string? CurrentSalary { get; set; }
        public string? ExpectedSalary { get; set; }
        public string? CoverLetter { get; set; }
        public string? HowDidYouKnow { get; set; }
        public string? ResumeUrl { get; set; }
        public string? GovtIdUrl { get; set; }
        public string? CertificateUrl { get; set; }
        public string? TranscriptUrl { get; set; }
        public string? SSCCertificateUrl { get; set; }
        public string? MScCertificateUrl { get; set; }
        public string? BScCertificateUrl { get; set; }
        public DateTime? DateApplied { get; set; }

        public string? TheInterviewProcessWas { get; set; }
        public string? DidYourInterviewStartOnTime { get; set; }
        public string? TheInterviewersWere { get; set; }
        public string? AnySuggestion { get; set; }
        public int? Rating { get; set; }
        public bool InterviewSurvey { get; set; } = false;
        public double? JobId { get; set; }
        public Dictionary<string,int>? HowDidYouKnowGroup { get; set; }
    }
}
