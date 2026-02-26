namespace Halda.Core.DTO.Requisitions
{
    // Represents a question template used in requisitions
    public class QuestionTemplateDTO
    {
        public string Id { get; set; }// Unique identifier for the template
        public string TemplateName { get; set; }// Name of the question template
        public string Description { get; set; }// Description of the template
        public bool IsActive { get; set; }// Indicates if the template is active
        public List<TemplateQuestionDTO> Questions { get; set; } = new List<TemplateQuestionDTO>();// List of questions associated with the template
    }

    // Represents a question within a question template
    public class TemplateQuestionDTO
    {
        public string Id { get; set; }// Unique identifier for the question
        public string Question { get; set; }// The question text
        public string Answer { get; set; }// The answer to the question
        public bool DefaultType { get; set; }// Indicates if the question is of a default type
        public int SerialNo { get; set; }// Serial number of the question in the template
    }

    // Represents a request to delete a question template
    public class DeleteTemplateDTO
    {
        public string Id { get; set; }// Unique identifier for the template to be deleted
    }
}