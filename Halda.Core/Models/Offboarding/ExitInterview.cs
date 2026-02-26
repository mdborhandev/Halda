using Halda.Core.Models.Onboarding;

namespace Halda.Core.Models.Offboarding
{
    public class ExitInterview : BaseModel
    {
        public string EmployeeId { get; set; }

        public Employee? Employee { get; set; }

        public string Question { get; set; }

        // Answer for text-based questions
        public string? TextAnswer { get; set; }

        // List of selected options for multiple-choice questions
        public List<string>? SelectedOptions { get; set; } = new List<string>();

        public string ExaminerId { get; set; }

        public Employee? Examiner { get; set; }
        public string ExitInterviewTemplateId { get; set; }

        public ExitInterviewTemplate? ExitInterviewTemplate { get; set; }

    }
}

