namespace Halda.Core.Models.Budgeting
{
    // Represents a question in a requisition, typically used in budgeting or procurement processes.
    public class RequisitionQuestion : BaseModel
    {
        // Foreign key linking to the template question
        public string QuestionId { get; set; }

        // The actual question text
        public string Question { get; set; }

        // Indicates if the question is a default type or custom
        public bool DefaultType { get; set; }

        // The answer provided for the question
        public string Answer { get; set; }

        // Foreign key linking the question to a specific requisition
        public string RequisitionId { get; set; }

        // The order of the question in the requisition
        public int SerialNo { get; set; }

        // Navigation property: points to the specific requisition this question is associated with
        public RequisitionTemplateQuestion TemplateQuestion { get; set; }
    }
}