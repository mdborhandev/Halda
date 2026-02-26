namespace Halda.Core.DTO.Learning
{
    public class CourseModuleUpdateDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ModuleName { get; set; } = string.Empty;

        public int Duration { get; set; }

        public int SerialNo { get; set; }
        public bool IsChecked { get; set; }
    }
}
