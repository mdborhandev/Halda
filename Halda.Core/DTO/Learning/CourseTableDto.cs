namespace Halda.Core.DTO.Learning
{
    public class CourseTableDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string? ImgPath { get; set; }
        public string Purpose { get; set; }
        public string Duration { get; set; }
        public string Resource { get; set; }
        public string Link { get; set; }
        public decimal Fee { get; set; }
        public string Type { get; set; }
    }
}
