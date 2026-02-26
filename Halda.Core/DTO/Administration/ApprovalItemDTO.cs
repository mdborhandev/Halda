namespace Halda.Core.DTO.Administration
{
    public class ApprovalItemDTO
    {
        public string Type { get; set; } = string.Empty;
        public object Data { get; set; } = null!;
    }

    public class CelebrationDto
    {
        public string? FullName { get; set; }
        public string? MessageTitle { get; set; }
        public string? MessageBody { get; set; }
        public string? Email { get; set; }
        public string? Wish { get; set; }
    }

    public class CelebrationMessageDto
    {
        public MessageDto Birthday { get; set; }
        public MessageDto Anniversary { get; set; }
    }

    public class MessageDto
    {
        public string Heading { get; set; }
        public string Body { get; set; }
    }


}
