using Halda.Core.Enums;
using System.Text.Json.Serialization;

namespace Halda.Core.DTO.PreOnboarding
{
    public class OfferLetterApplicantsDTO
    {
        public string? JobPostId { get; set; }
        public string? ApplicantId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Reason { get; set; }
        public DateOnly? Date { get; set; }
        public string? InvMilestoneId { get; set; }
        public List<DocumentModel>? Documents { get; set; }
        public string? ApplyingPosition { get; set; }
        public string? OffLetterMilestoneId { get; set; }
        public string? ComId { get; set; }
        public Status? Status { get; set; }
        public string? PhotoPath { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        [JsonPropertyName("hasApprovalData")]
        public bool HasApprovalData { get; set; }
        public Status ApprovalStatus { get; set; }
    }
}
