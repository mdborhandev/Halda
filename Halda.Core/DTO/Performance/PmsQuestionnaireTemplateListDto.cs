using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class PmsQuestionnaireTemplateListDto
    {
        public string TemplateId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsDefault { get; set; }
        public int QuestionCount { get; set; }
        public int AssignmentCount { get; set; }
        // New: List of questions included in the template (for display in cards)
        public List<PmsQuestionnaireTemplateQuestionDto> Questions { get; set; } = new List<PmsQuestionnaireTemplateQuestionDto>();
    }
    public class PmsQuestionnaireTemplateDetailDto
    {
        public string TemplateId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsDefault { get; set; }
        public List<PmsQuestionnaireTemplateQuestionDto> Questions { get; set; } = new();
    }
    public class PmsQuestionnaireTemplateQuestionDto
    {
        public string Id { get; set; } = string.Empty;
        public string QuestionId { get; set; } = string.Empty;
        public string QuestionText { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsMandatory { get; set; }
        public bool IsEmployee { get; set; }
        public bool IsViewer { get; set; }
        public bool IsFeedback { get; set; }
    }
    public class SavePmsQuestionnaireTemplateDto
    {
        public string? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsDefault { get; set; }
        public List<PmsQuestionnaireTemplateQuestionDto> Questions { get; set; } = new();
    }
    public class PmsQuestionnaireTemplateAssignmentListDto
    {
        public string AssignmentId { get; set; } = string.Empty;
        public string TemplateId { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public string TemplateCode { get; set; } = string.Empty;
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleName { get; set; }
    }
    public class SavePmsQuestionnaireTemplateAssignmentDto
    {
        public string TemplateId { get; set; } = string.Empty;
        public string AppraisalCycleId { get; set; } = string.Empty;
    }
}
