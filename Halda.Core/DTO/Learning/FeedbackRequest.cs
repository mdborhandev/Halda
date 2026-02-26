namespace Halda.Core.DTO.Learning
{
    public class FeedbackRequest
    {
        public string TrainingId { get; set; }
        public string Summary { get; set; }
        public int Rating { get; set; }
    }
}
