using Halda.Core.Enums;
using Halda.Core.Models.Variable;

namespace Halda.Core.Models.Offboarding
{
    public class ExitInterviewTemplate : BaseModel
    {
        public string Question { get; set; }

        public string DesignationId { get; set; }

        public Designation? Designation { get; set; }
        // New field to specify the type of question
        public ExitInterviewQuestionType QuestionType { get; set; }

        // List of options for multiple-choice questions
        public List<string> Options { get; set; } = new List<string>();
        public bool IsCopy { get; set; }

    }
}
