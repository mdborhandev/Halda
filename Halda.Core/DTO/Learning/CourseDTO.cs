using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.Learning
{
    public class CourseDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? CourseTitle { get; set; }
        public string? CourseMode { get; set; }
        public string? CoursePurpose { get; set; }
        public string? CourseDescription { get; set; } = "N/A";

        public string? Resource { get; set; }
        public string? OrganizationName { get; set; }
        public decimal CourseFee { get; set; }
        public DateOnly Schedule { get; set; }
        public string? CourseDuration { get; set; }
        public string? Imgpath { get; set; } = "No Image.";
        public IFormFile? ImageUpload { get; set; }
        public List<CourseModuleDto>? Modules { get; set; }


    }
}
