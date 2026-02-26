using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class Paths : BaseModel
    {
        [Required]
        public string CareerPathId { get; set; } = string.Empty;

        [Required]
        [MaxLength(200, ErrorMessage = "Path name cannot exceed 200 characters.")]
        public string PathName { get; set; } = string.Empty;

        public virtual CareerPath? CareerPath { get; set; }
    }
}
