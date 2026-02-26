using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO.Learning
{
    public class AddTrainingDTO
    {
        [Required]
        [MaxLength(200)]
        public string TrainingTitle { get; set; }

        [Required]
        [MaxLength(200)]
        public string Purpose { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be at least 1.")]
        public int Duration { get; set; }

        [Required]
        public string DurationUnit { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [MaxLength(200)]
        public string Instructor { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public string Message { get; set; }

        [Required]
        [MaxLength(200)]
        public string Designation { get; set; }

        public IFormFile? Document { get; set; }

        [Required]
        public List<string> SelectedEmployeeIds { get; set; } = new List<string>();
        public IFormFile ExternalInstructorImage { get; set; }
        public string? RecurrenceDataJson { get; set; }
    }
}
