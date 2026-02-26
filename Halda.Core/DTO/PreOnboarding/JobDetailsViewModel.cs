using Halda.Core.Enums;
using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.PreOnboarding
{
    public class JobDetailsViewModel
    {
        public string? JobId { get; set; }
        public byte[]? CompanyLogo { get; set; }
        public byte[]? CompanyHeader { get; set; }
        public string? SecoundaryAddress { get; set; }
        public string? CompanyLogoMimeType { get; set; }
        public byte[]? ComSign { get; set; }
        public string? ComSignMimeType { get; set; }
        public string? SignImagePath { get; set; }
        public string? SignFileExtension { get; set; }
        public string? JobName { get; set; }
        public string? CompanyName { get; set; }
        public string? OfferLetter { get; set; }
        public bool? OfferLetterURL { get; set; }
        public string? ValidTill { get; set; }
        public IFormFile? Signature { get; set; }
        public byte[]? Signatures { get; set; }
        public JobInfo? JobInfo { get; set; }
        public string? Date { get; set; }
        public string? InterviewDate { get; set; }
    }

    public class JobInfo
    {
        public List<GroupedAssignmentViewModel>? GroupedAssignments { get; set; }
        public List<MilestonesViewModel>? Milestones { get; set; }
    }

    public class GroupedAssignmentViewModel
    {
        public int? Serial { get; set; }
        public string? Type { get; set; } = "Milestone";
        public string? DateAdded { get; set; }
        public List<AssignmentViewModel>? Assignments { get; set; }
    }



    public class AssignmentViewModel
    {
        public string? Id { get; set; }
        public string? assignmentId { get; set; }

        public int? Serial { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Type { get; set; }
        public bool? isSubmitted { get; set; }
        public bool? isStarted { get; set; }
        public string? Notice { get; set; }
        public string? DueDate { get; set; }
        public string? AssignedDate { get; set; }
        public string? AssignBy { get; set; }
        public List<FilesInfo>? Files { get; set; }
    }

    public class MilestonesViewModel
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Status? Status { get; set; }
        public string? CompletionDate { get; set; }
    }

    public class FilesInfo
    {
        public byte[] FileContent { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string? Type { get; set; } = "Subtask";

    }

}