using Halda.Core.Enums;

namespace Halda.Core.DTO.PreOnboarding
{
    public class AssignmentApplicantsDTO
    {
        public string? ApplicantId { get; set; }
        public string? JobPostId { get; set; }
        public string? Name { get; set; }
        public Status? Status { get; set; }
        public string? Email { get; set; }
        public string? PhotoPath { get; set; }
        public int? Serial { get; set; }
        public string? Position { get; set; }
        public string? Mark { get; set; }
        public string? Comments { get; set; }
        public List<AssignmentStatusDTO>? GroupAssignments { get; set; }
        public DateTime? DateApplied { get; set; }
        public List<DocumentModel>? Documents { get; set; }
        //  public bool? isSelected { get; set; }
    }

    public class AssignmentStatusDTO
    {
        public string? JobPostId { get; set; }
        public string? ApplicantId { get; set; }
        public bool? IsSubmitted { get; set; }
        public bool? IsStarted { get; set; }
        public bool? IsApproved { get; set; }
        public int? Serial { get; set; }
        public int? Obtained { get; set; }
        public int? Total { get; set; }
        public List<Assignment1DTO>? Assignments { get; set; }
    }

    public class Assignment1DTO
    {
        public string? AssignmentId { get; set; }
        public bool IsSubmitted { get; set; }
        public bool IsApproved { get; set; }
        public string SubmissionDate { get; set; }
        public int? Serial { get; set; }
        // Add other relevant properties from ApplicantsAssignments as needed
    }
}
