using Microsoft.AspNetCore.Http;

namespace Halda.Core.Models.Variable
{
    public class EmailConfig : BaseModel
    {
        public string SenderAddress { get; set; }
        public string SenderDisplayName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public bool EnableSSL { get; set; }
        public bool UseDefaultCredentials { get; set; }
        public bool IsBodyHTML { get; set; }
    }

    public class EmailComRequestDto
    {
        public string CompanyId { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string HtmlMessage { get; set; }
        public IFormFile? Attachment { get; set; }
    }
}
