using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO.Learning
{
    public class PathDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string CareerPathId { get; set; } = string.Empty;

        [Required]
        public string PathName { get; set; } = string.Empty;

        public DateTime? Time { get; set; }
    }
}
