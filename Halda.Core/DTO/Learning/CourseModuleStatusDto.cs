namespace Halda.Core.DTO.Learning
{
    public class CourseModuleStatusDto
    {
        public string CourseModuleId { get; set; } = string.Empty;

        public string EmployeeId { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public CourseModuleDto? CourseModule { get; set; }
    }
}
