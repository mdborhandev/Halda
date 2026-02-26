namespace Halda.Core.Models.PreOnboarding
{
    public class PreonboardingQuiz : BaseModel
    {
        public string DesignationId { get; set; } = string.Empty;
        public string QuestionType { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public string Option_1 { get; set; } = string.Empty;
        public string Option_2 { get; set; } = string.Empty;
        public string Option_3 { get; set; } = string.Empty;
        public string Option_4 { get; set; } = string.Empty;
        public string CorrectAns { get; set; } = string.Empty;
        public string QuestionImage { get; set; } = string.Empty;
        public string AnswerImage1 { get; set; } = string.Empty;
        public string AnswerImage2 { get; set; } = string.Empty;
        public string AnswerImage3 { get; set; } = string.Empty;
        public string AnswerImage4 { get; set; } = string.Empty;
        public int Point { get; set; }
        public int PassMark { get; set; }
        public int Time { get; set; }
        public int QuestionSerial { get; set; }
    }
}
