namespace Halda.Core.Models
{
    public class SelfModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public bool? IsDelete { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
    }
}
