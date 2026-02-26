using Halda.Core.Enums;
using Halda.Core.Models.Offboarding;

namespace Halda.Core.DTO.Offboarding
{
    public class ExitInterviewTemplateDTO
    {
        public string Id { get; set; }
        public string Question { get; set; }
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
        public string DesignationName { get; set; }
        public string DesignationId { get; set; }
        public ExitInterviewQuestionType QuestionType { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public bool IsCopy { get; set; }
        public bool IsDelete { get; set; }
        public DateTime? DateAdded { get; set; }

    }

    public class ExitInterviewTemplateRequest
    {
        public string Id { get; set; }
        public string Question { get; set; }
        public string DesignationId { get; set; }
        public int QuestionType { get; set; }
        public List<string> Options { get; set; } = new List<string>();
    }

    public class TemplateRequest
    {
        public List<ExitInterviewTemplateRequest> templates { get; set; }
    }

    public class ExitInterviewAnswerDTO
    {
        public string EmployeeId { get; set; }
        public string ExitInterviewTemplateId { get; set; }
        public string Question { get; set; }
        public string? TextAnswer { get; set; }
        public List<string>? SelectedOptions { get; set; }
        public ExitInterviewQuestionType QuestionType { get; set; }
    }

    public class EmpReleaseDto
    {
        public string EmployeeId { get; set; }
        public string Id { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string DesignationName { get; set; }
        public string Department { get; set; }
        public string Position { get; set; }
        public string PhotoPath { get; set; }
        public DateTime ReleaseDate { get; set; }
        public DateTime LastPresentDate { get; set; }
        public DateTime SubmitDate { get; set; }
        public string Remarks { get; set; }
        public string ReleaseType { get; set; }
        public string ResignLetter { get; set; }
        public string SupportingDocuments { get; set; }
        public string CompanyName { get; set; }
        public string PrimaryAddress { get; set; }
    }

    public class EmpReleaseUploadDto
    {
        public string EmployeeCode { get; set; }
        public DateTime ReleaseDate { get; set; }
        public DateTime SubmitDate { get; set; }
        public DateTime LastPresentDate { get; set; }
        public string ReleaseType { get; set; }
        public string Remarks { get; set; }
    }

    public class ExitInterviewTemplateDetailsDTO
    {
        public string? Id { get; set; }
        public string ExitInterviewTemplateId { get; set; }
        public string? Purpose { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public bool IsActive { get; set; }
        public string? Remarks { get; set; }
        public string? Attachments { get; set; }
    }

}
