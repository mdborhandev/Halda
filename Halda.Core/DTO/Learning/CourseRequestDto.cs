namespace Halda.Core.DTO.Learning
{
    public class CourseRequestDto
    {
        public string Title { get; set; }
        public string Purpose { get; set; }
        public int Duration { get; set; }
        public string Resource { get; set; }
        public string OrgName { get; set; }
        public string Type { get; set; }
        public decimal Fee { get; set; }
    }
}
