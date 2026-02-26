using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class Training : BaseModel
    {

        [Required]
        [MaxLength(200, ErrorMessage = "Training title cannot exceed 100 characters.")]
        public string? TrainingTitle { get; set; } = string.Empty;


        [Required]
        [MaxLength(200, ErrorMessage = "Purpose cannot exceed 200 characters.")]
        public string? Purpose { get; set; } = string.Empty;


        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be a positive integer.")]
        public int? Duration { get; set; }


        [Required]
        public DateTime? Date { get; set; }


        [Required]
        [MaxLength(300, ErrorMessage = "Instructor name cannot exceed 100 characters.")]
        public string? Instructor { get; set; } = string.Empty;


        [MaxLength(200, ErrorMessage = "Designation cannot exceed 100 characters.")]
        public string? Designation { get; set; } // Nullable



        [MaxLength(800, ErrorMessage = "Message cannot exceed 500 characters.")]
        public string? Message { get; set; } = string.Empty;


        [Required]
        [MaxLength(50, ErrorMessage = "Type cannot exceed 50 characters.")]
        public string? Type { get; set; } = string.Empty;

        [MaxLength(250, ErrorMessage = "Image path cannot exceed 250 characters.")]
        public string? ImgPath { get; set; } = string.Empty;

        public virtual ICollection<TrainingModule>? Modules { get; set; } = new List<TrainingModule>();
    }
}
