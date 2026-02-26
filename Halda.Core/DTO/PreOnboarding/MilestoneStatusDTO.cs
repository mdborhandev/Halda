using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.PreOnboarding
{
    public class MilestoneStatusDTO
    {
        public List<string>? ApplicantId { get; set; }
        public string? JobPostId { get; set; }
        public string? CompanyId { get; set; }
        public string? RecruitmentVariable { get; set; }
        public string? MilestoneId { get; set; }
        public string? Message { get; set; }
        public string? Reason { get; set; }
        public bool Decision { get; set; }
        public string? OfferLetterValidity { get; set; }
        public IFormFile? Signature { get; set; }
        public List<OfferLetterDTO>? Applicants { get; set; }
        public List<AppWithSerialDTO>? ApplicantsWithSerial { get; set; } = new List<AppWithSerialDTO>();
    }

    public class OfferLetterDTO
    {
        public string? ApplicantId { get; set; }
        public IFormFile? File { get; set; }        
        public string? FilePath { get; set; }
        public string? JobPostId { get; set; }
        public bool Decision { get; set; }
        public string? ComId { get; set; }
        public string? Reason { get; set; }
      
    }

    public class AppWithSerialDTO
    {
        public string? ApplicantId { get; set; }
        public int? Serial { get; set; }
    }
}
