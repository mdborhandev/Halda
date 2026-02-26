namespace Halda.Core.DTO.Learning
{
    public class EmployeeCourseUserDto
    {
        public string CourseId { get; set; } = null;
        public string EmployeeId { get; set; } = null;
        public double? Progress { get; set; }
        public string? Status { get; set; } = null;
        public string? Summary { get; set; }
        public int? Rating { get; set; }
        public string? Certificate { get; set; }
        public DateTime? CompletionTime { get; set; }
        public string? ProfileLink { get; set; }
        public string? RequestStatus { get; set; }
        public CourseDto Course { get; set; }
    }
}

