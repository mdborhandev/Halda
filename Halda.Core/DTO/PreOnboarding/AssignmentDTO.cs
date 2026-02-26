using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.PreOnboarding
{
    public class AssignmentDTO
    {
        public string? AssignmentName { get; set; }
        public string? AssignmentId { get; set; }
        public string? AssignBy { get; set; }
        public DateOnly? Deadline { get; set; }
        public IFormFile? Files { get; set; }
        public string? CompanyId { get; set; }
        public string? DesignationId { get; set; }
        public string? UserId { get; set; }
        public string? JobPostId { get; set; }
        public int? Serial { get; set; }
        public List<string>? ApplicantIds { get; set; }
        public List<string>? UploadLinks { get; set; }
        public string? UploadType { get; set; }
        public bool IsFile { get; set; }

        // ✅ Add this to capture existing files
        public List<FilesInfos>? ExistingFiles { get; set; }
    }

    public class FilesInfos
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
    public class AssignmentStatusUpdateModel
    {
        public string? Id { get; set; }
        public string? ApplicantId { get; set; }
        public bool IsStarted { get; set; }
    }
}
