namespace Halda.Core.DTO.Learning
{
    public class TrainingWithInstructorDto
    {
        public string TrainingTitle { get; set; }
        public string Purpose { get; set; }
        public int Duration { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string Message { get; set; }
        public string ImgPath { get; set; }

        // Instructor Details
        public string InstructorFirstName { get; set; }
        public string InstructorLastName { get; set; }
        public string InstructorPhotoPath { get; set; }
        public string InstructorDesignation { get; set; }
    }

}
