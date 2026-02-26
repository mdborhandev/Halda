using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models
{
    public class JobApplication : SelfModel
    {

        [ForeignKey("JobPost")]
        public string? JobPostId { get; set; }
        public virtual JobPost? JobPost { get; set; }

        [ForeignKey("Applicant")]
        public string? ApplicantId { get; set; }
        public virtual Applicant? Applicant { get; set; }

        [ForeignKey("Company")]
        public string? CompanyId { get; set; }
        public virtual Company? Company { get; set; }

        //public Status? ApplyingStatus { get; set; }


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
        public string? HSCCertificateUrl { get; set; }
        public string? MScCertificateUrl { get; set; }
        public string? BScCertificateUrl { get; set; }
        public string? OfferLetterUrl { get; set; }
        public string? ReasonForRejecting { get; set; }
        public DateTime? DateApplied { get; set; }
        public DateTime? ResponseDate { get; set; }

        public string? TheInterviewProcessWas { get; set; }
        public string? DidYourInterviewStartOnTime { get; set; }
        public string? TheInterviewersWere { get; set; }
        public string? AnySuggestion { get; set; }
        public int? Rating { get; set; }
        public bool InterviewSurvey { get; set; } = false;
        public string? OfferLetter { get; set; }
        public string? PrefixId { get; set; }
        public string? Prefix { get; set; }
        public string? PhotoPath { get; set; }
        public string Documents { get; set; } = string.Empty;
        public string? OptionalDocs { get; set; }
        public DateOnly? OfferLetterValidity { get; set; }
        public DateOnly? InterviewDate { get; set; }


        //  public virtual List<Applicant>? Applicants { get; set; } = new List<Applicant>();    
    }
}
