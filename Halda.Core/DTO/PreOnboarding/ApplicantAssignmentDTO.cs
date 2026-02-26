namespace Halda.Core.DTO.PreOnboarding
{
    public class ApplicantAssignmentDTO
    {
        public List<string>? ApplicantId { get; set; }

        public List<string>? AssignmentId { get; set; }
        public string? ApplicantId1 { get; set; }
        public string? CompanyId { get; set; }
        public string? JobPostId { get; set; }
        public string? UploadedFilePath { get; set; }
        public bool IsSubmitted { get; set; } = false;
        public bool IsStarted { get; set; } = false;
        public int? Serial { get; set; }
        public string? Type { get; set; }
        public string? Message { get; set; }
    }

    public class SubmissionDTO
    {
        public string? ApplicantId { get; set; }
        public string? AssignmentId { get; set; }
        public string? JobPostId { get; set; }
        public string? Name { get; set; }
        public string? UploadedFilePath { get; set; }
        public string? Email { get; set; }
        public int? Serial { get; set; }
        public string? SubmissionDate { get; set; }
    }

    public class AssignmentDto
    {
        public string Id { get; set; }
        public string Title { get; set; }

        public string? Notice { get; set; }
        public string? Description { get; set; }
        public string CompanyId { get; set; }
        public string JobPostId { get; set; }
        public string? DueDate { get; set; } // Formatted as "dd-MMM-yyyy"
        public string? AssignBy { get; set; }
        public string? Files { get; set; }

    }
}
