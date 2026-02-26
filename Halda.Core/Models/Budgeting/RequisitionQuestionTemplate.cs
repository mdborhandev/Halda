namespace Halda.Core.Models.Budgeting
{
    // Represents a template for requisition questions
    public class RequisitionQuestionTemplate : BaseModel
    {
        // Name or title of the template
        public string TemplateName { get; set; }

        // Optional description of the template
        public string Description { get; set; }

        // Flag to know if a template is active
        public bool IsActive { get; set; }

        // Navigation property: a template can have multiple questions
        public ICollection<RequisitionTemplateQuestion> Questions { get; set; }
    }
}