using System.Text.Json.Serialization;

namespace Halda.Core.Models.Budgeting
{
    // Represents a question in a requisition template
    public class RequisitionTemplateQuestion : BaseModel
    {
        // Foreign key linking the question to a specific template
        public string TemplateId { get; set; }

        // The text of the question
        public string Question { get; set; }

        // The default answer (optional) to the question
        public string? Answer { get; set; }

        // Indicates if the question is a default type or custom
        public bool DefaultType { get; set; }

        // The order of the question in the template
        public int SerialNo { get; set; }

        // Navigation property: points to the template that this question belongs to
        [JsonIgnore]
        public RequisitionQuestionTemplate Template { get; set; }

        // Navigation property: a question can have multiple requisition-specific instances
        public ICollection<RequisitionQuestion> RequisitionQuestions { get; set; }
    }
}