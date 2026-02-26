using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Performance
{
    public class PmsQuestionnaireTemplate : BaseModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsDefault { get; set; } = false;

        // Navigation properties
        public virtual ICollection<PmsQuestionnaireTemplateQuestion> Questions { get; set; }
            = new List<PmsQuestionnaireTemplateQuestion>();

        public virtual ICollection<PmsQuestionnaireTemplateAssignment> Assignments { get; set; }
            = new List<PmsQuestionnaireTemplateAssignment>();
    }

    public class PmsQuestionnaireTemplateQuestion : BaseModel
    {
        [Required]
        public string TemplateId { get; set; } = string.Empty;

        [ForeignKey("TemplateId")]
        public PmsQuestionnaireTemplate? Template { get; set; }

        [Required]
        public string QuestionId { get; set; } = string.Empty;

        [ForeignKey("QuestionId")]
        public SummaryQuestionnaire? Question { get; set; }  // Adjust if your question entity has a different name

        public int DisplayOrder { get; set; } = 0;

        public bool IsMandatory { get; set; } = false;

        public bool IsEmployee { get; set; } = false;

        public bool IsViewer { get; set; } = false;

        public bool IsFeedback { get; set; } = false;
    }

    public class PmsQuestionnaireTemplateAssignment : BaseModel
    {
        [Required]
        public string TemplateId { get; set; } = string.Empty;

        [ForeignKey("TemplateId")]
        public PmsQuestionnaireTemplate? Template { get; set; }

        // Optional: Assign to a specific appraisal cycle
        public string? AppraisalCycleId { get; set; }

        [ForeignKey("AppraisalCycleId")]
        public AppraisalCycle? AppraisalCycle { get; set; }

        // Optional: Assign to a specific designation
        public string? DesignationId { get; set; }

        [ForeignKey("DesignationId")]
        public Designation? Designation { get; set; }

        // Optional: Assign to a specific department
        public string? DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
    }
}
