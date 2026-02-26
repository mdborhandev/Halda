using Halda.Core.Models.Variable;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class CareerPath : BaseModel
    {
        [Required]
        public string? DesignationId { get; set; }

        [Required]
        [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string? EstimatedTime { get; set; }

        public virtual Designation? Designation { get; set; }

        public virtual ICollection<Paths>? Modules { get; set; } = new List<Paths>();

    }
}
