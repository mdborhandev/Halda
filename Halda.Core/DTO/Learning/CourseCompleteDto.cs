namespace Halda.Core.DTO.Learning
{
    public class CourseCompleteDto
    {
        public string CourseId { get; set; }
        public string EmployeeId { get; set; }
        public double? Progress { get; set; }
        public string? Status { get; set; }
        public string? ProfileLink { get; set; }
        public int? Rating { get; set; }
        public string? Summary { get; set; }
    }

}
