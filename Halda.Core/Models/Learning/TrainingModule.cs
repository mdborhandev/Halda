using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class TrainingModule : BaseModel
    {
        [Required]
        public string TrainingId { get; set; } = string.Empty;

        [Required]
        [MaxLength(200, ErrorMessage = "Module name cannot exceed 200 characters.")]
        public string ModuleName { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be a positive integer.")]
        public int Duration { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Serial number must be a positive integer.")]
        public int SerialNo { get; set; }

        public virtual Training? Training { get; set; }
    }
}
