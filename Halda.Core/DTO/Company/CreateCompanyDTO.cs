namespace Halda.Core.DTO
{
    public class CreateCompanyDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string? Email { get; set; }
        public bool? isActive { get; set; }
        public string? UserId { get; set; }

    }
}
