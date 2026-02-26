using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.PreOnboarding
{
    public class EmailRequest
    {
        public List<string>? EmailRecipients { get; set; }
        public string? JobPostId { get; set; }
        public string? Subject { get; set; }
        public string? HtmlMessage { get; set; }
        public IFormFile? Signature { get; set; }
    }
}
