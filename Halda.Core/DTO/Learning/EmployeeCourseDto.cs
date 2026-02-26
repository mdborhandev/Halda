namespace Halda.Core.DTO.Learning
{
    public class EmployeeCourseDto
    {
        public string CourseId { get; set; }
        public string EmployeeId { get; set; }
        public string RequestStatus { get; set; }
        public string Status { get; set; }
        public string? Certificate { get; set; } = String.Empty;

        public CourseTableDto Course { get; set; }
        public EmployeeCourseTableDto Employee { get; set; }
    }
}

