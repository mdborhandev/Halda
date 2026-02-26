using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO.Learning
{
    public class UpdateTrainingDTO
    {
        public string Id { get; set; } // Training ID
        public string TrainingTitle { get; set; }
        public string Purpose { get; set; }
        public int Duration { get; set; }
        [Required]
        public string DurationUnit { get; set; } = "hour";

        public DateTime Date { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
        public string Instructor { get; set; }
        public string Status { get; set; }
        public List<string> AssignedEmployeeIds { get; set; } // Add this
        public string ExternalInstructorName { get; set; }
        public string ExternalInstructorEmail { get; set; }
        public string ExternalInstructorLinkedIn { get; set; }
        public IFormFile ExternalInstructorPhoto { get; set; }
        [MaxLength(4000)]
        public string? RecurrenceDataJson { get; set; }
    }





}
