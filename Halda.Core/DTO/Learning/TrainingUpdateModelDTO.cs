namespace Halda.Core.DTO.Learning
{
    public class TrainingUpdateModelDTO
    {
        public string TrainingTitle { get; set; }
        public string Purpose { get; set; }
        public int Duration { get; set; }
        public DateTime Date { get; set; }
        public string Instructor { get; set; }
        public string Type { get; set; } // Online/Offline
        public string Message { get; set; }
        public string Status { get; set; } // Ongoing/Completed/etc.
        public string ImgPath { get; set; } // Add this property
    }


}
