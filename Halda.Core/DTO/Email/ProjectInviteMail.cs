using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO
{
    public class ProjectInviteMail
    {
        public string? ComId { get; set; }
        public string? Pid { get; set; }
        public string[] ToEmail { get; set; }
        
        public string? Subject { get; set; }
        
        public string? Body { get; set; }
        
        public List<IFormFile>? Attachments { get; set; }
    }
}
