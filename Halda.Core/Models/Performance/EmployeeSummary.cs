using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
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
    public class EmployeeSummary : BaseModel
    {
        [Required]
        public string EmpID { get; set; }

        [Required]
        public string AppraisalCycleID { get; set; }

        [Required]
        public string ReviewerID { get; set; }

        [Required]
        public string QuestionText { get; set; }

        public string? ResponseText { get; set; }

        public bool? IsVisibleToEmp { get; set; } = false;

        public bool? IsEmpSummary { get; set; } = false;

        [ForeignKey("EmpID")]
        public Employee? Employee { get; set; }

        [ForeignKey("ReviewerID")]
        public Employee? Reviewer { get; set; }

        [ForeignKey("AppraisalCycleID")]
        public AppraisalCycle? AppraisalCycle { get; set; }
    }

    public class Feedback : BaseModel
    {
        [Required]
        public string EmpID { get; set; }

        [Required]
        public string GivenByEmpID { get; set; }

        [Required]
        public string AppraisalCycleID { get; set; }

        public string? Comments { get; set; }

        public bool IsEmpFeedback { get; set; } = false;

        public bool IsReviewerFeedback { get; set; } = false;

        public bool IsPublicFeedback { get; set; } = false;

        public bool IsAnonymousFeedback { get; set; } = false;

        public FeedbackType? FeedbackType { get; set; }

        public DateTime? DateGiven { get; set; } = DateTime.UtcNow;

        [Range(1, 5)]
        public int? Rating { get; set; }

        [ForeignKey("EmpID")]
        public Employee? Employee { get; set; }

        [ForeignKey("GivenByEmpID")]
        public Employee? GivenBy { get; set; }

        [ForeignKey("AppraisalCycleID")]
        public AppraisalCycle? AppraisalCycle { get; set; }
    }

    public enum FeedbackType
    {
        Employee,
        Reviewer,
        Public,
        Anonymous
    }

    public class SummaryQuestionnaire : BaseModel
    {
        [Required]
        public string QuestionText { get; set; }

        public bool IsActive { get; set; } = true;

        public string? CreatedBy { get; set; }

    }

    public class SummaryQuestionnaireTemplate : BaseModel
    {
        public string? AppraisalCycleID { get; set; }

        [ForeignKey("AppraisalCycleID")]
        public AppraisalCycle? AppraisalCycle { get; set; }

        // This links the template to the questionnaire (question)
        [Required]
        public string? QuestionID { get; set; }

        [ForeignKey("QuestionID")]
        public SummaryQuestionnaire? Questionnaire { get; set; }

        // Optional: Order/sequence of the question
        public int? DisplayOrder { get; set; } = 0;

        // Optional: Whether this question is mandatory
        public bool? IsMandatory { get; set; } = false;
        public bool? IsEmployee { get; set; } = false;
        public bool? IsViewer { get; set; } = false;
        public bool? IsFeedback { get; set; } = false;

        public string? DesignationId { get; set; }
        [ForeignKey("DesignationId")]
        public Designation? Designation { get; set; }

    }

    //by fida 
    public class SummaryViewModel
    {
        public string? Id { get; set; }
        public string? QuestionID { get; set; }
        public string? QuestionText { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsMandatory { get; set; }
        public bool? IsFeedback { get; set; }
        public bool? IsViewer { get; set; }
        public bool? IsEmployee { get; set; }
        public string? DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleName { get; set; }
    }

    public class SummaryTemplateViewModel
    {
        public Designation? Designation { get; set; }
        public string? QuestionID { get; set; }
        public SummaryQuestionnaire? Questionnaire { get; set; }
        public string? QuestionText { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsMandatory { get; set; }
        public bool? IsEmployee { get; set; }
        public bool? IsViewer { get; set; }
        public bool? IsFeedback { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
    }

    public class SummaryTemplateDto
    {
        public string? Id { get; set; }
        public string? QuestionID { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsMandatory { get; set; }
        public bool? IsEmployee { get; set; }
        public bool? IsViewer { get; set; }
        public bool? IsFeedback { get; set; }
        public string? AppraisalCycleID { get; set; }
        public string? DesignationId { get; set; }
    }

    public class AppraisalCycleSummaryTemplateViewModel
    {
        public string AppraisalCycleId { get; set; }
        public string AppraisalCycleName { get; set; }
        public List<SummaryTemplateViewModel> SummaryTemplates { get; set; }
    }

    public class SummaryListDTO
    {
        public string? Id { get; set; }
        public string? QuestionText { get; set; }
    }

    public class SaveSummaryTemplatesModel
    {
        public List<SummaryQuestionnaireTemplate> summaryQuestionnaireTemplate { get; set; }
        public string mode { get; set; }
    }

    public class EmpSummaryDto
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public List<SummaryDto> Summaries { get; set; } = new List<SummaryDto>();
    }

    public class SummaryDto
    {
        public string? Id { get; set; }
        public string? QuestionId { get; set; }
        public string? QuestionText { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsMandatory { get; set; }
        public bool? IsEmployee { get; set; }
        public bool? IsViewer { get; set; }
        public bool? IsFeedback { get; set; }
        public string? ResponseText { get; set; }
        public bool? IsVisibleToEmp { get; set; }
        public string? ReviewerId { get; set; }
        public AppraisalStatus? CompletionStatus { get; set; }
    }


    public class AppraisalSubmissionDto
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public List<QuestionResponseDto>? Responses { get; set; }
        public FeedbackDto? Feedback { get; set; }
    }

    public class QuestionResponseDto
    {
        public string? QuestionId { get; set; }
        public string? QuestionText { get; set; }
        public string? ResponseText { get; set; }
        public bool? IsVisibleToEmp { get; set; }
    }

    public class FeedbackDto
    {
        public string Comments { get; set; }
        public int Rating { get; set; }
        public bool IsEmpFeedback { get; set; }
        public bool IsReviewerFeedback { get; set; }
        public bool IsPublicFeedback { get; set; }
        public bool IsAnonymousFeedback { get; set; }
    }

    public class TemplateQuestionDto
    {
        public string QuestionId { get; set; } = string.Empty;
        public string QuestionText { get; set; } = string.Empty;
        public bool IsMandatory { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsEmployee { get; set; }
    }

    public class EmployeeSummaryDto
    {
        public string QuestionText { get; set; } = string.Empty;
        public string ResponseText { get; set; } = string.Empty;
    }

    public class EmployeeOverallFeedbackDto
    {
        public string Comments { get; set; } = string.Empty;
        public int? Rating { get; set; }
    }
}
