namespace Halda.Core.DTO
{
    public class JobDescriptionViewModel
    {
        public string? Id { get; set; }
        public string? DesignationId { get; set; }
        public string? DepartmentId { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? Description { get; set; }
        public List<string>? Responsibilities { get; set; }
        public List<string>? Qualifications { get; set; }
        public List<string>? Benefits { get; set; }
        public List<string>? OtherInformation { get; set; }
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
        public string? UpdateByUserId { get; set; }
        public bool? IsDelete { get; set; }
        public List<MilestoneViewModel>? Milestones { get; set; }
        public List<JobListDTO>? JobLists { get; set; }
        public List<DocumentDto>? DocumentArray { get; set; }
        public List<DocumentDto>? OptionalDocumentArray { get; set; }
        public string? Documents { get; set; }
        public string? optionalDocs { get; set; }
        public string[]? JobType { get; set; }
        public string[]? JobTags { get; set; }
        public string? Location { get; set; }
        public string? SalaryMin { get; set; }
        public string? SalaryMax { get; set; }
        public string? Email { get; set; }
    }

    public class DocumentDto
    {
        public string? Id { get; set; }
        public string? Text { get; set; }
    }
}
