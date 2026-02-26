using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Variable
{
    public class EmployeeChecklistAdmin : BaseModel
    {
        public string? Title { get; set; }
        public int? InDays { get; set; }
        public string? Task { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
        public string? DesignationId { get; set; }

        [ForeignKey("DesignationId")]
        public Designation? Designation { get; set; }
        public string? Purpose { get; set; }
        public string? Remarks { get; set; }
        public string? Attachment { get; set; }
        public DateOnly? ActivationDate { get; set; }
        public DateOnly? EffectiveDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool ActiveToBe { get; set; } = true;
    }

    public class EmployeeChecklistRequest
    {
        public string DesignationId { get; set; }
        public List<ChecklistDto> Checklists { get; set; }
        public string CompanyId { get; set; }  // Add CompanyId
        public string UserId { get; set; }
    }

    public class ChecklistDto
    {
        public string Title { get; set; }
        public int? InDays { get; set; }
        public List<string> Tasks { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
    }

    public class UpdateEmployeeChecklistRequest
    {
        public string DesignationId { get; set; }
        public List<UpdateChecklistDto> Checklists { get; set; }
        public string CompanyId { get; set; }
        public string UserId { get; set; }
    }

    public class UpdateChecklistDto
    {
        public string Id { get; set; } // Specify record to update
        public string Title { get; set; }
        public int? InDays { get; set; }
        public string Tasks { get; set; }  // String tasks
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
    }

    public class DesignationChecklistViewModel
    {
        public string? Id { get; set; }
        public string DesignationId { get; set; } // Changed to string for conversion
        public string DesignationName { get; set; }
        public List<TitleChecklistViewModel> Titles { get; set; }
        public string? DateAdded { get; set; }
        public string? EffectiveDate { get; set; }
        public string? ActivationDate { get; set; }
        public string? Purpose { get; set; }
        public string? Remarks { get; set; }
        public string? Attachment { get; set; }
        public bool IsActive { get; set; } = true;
        public bool ActiveToBe { get; set; } = true;
    }

    public class TitleChecklistViewModel
    {
        public string Id { get; set; }
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public string Title { get; set; }
        public int? InDays { get; set; }
        public List<TaskChecklistViewModel> Tasks { get; set; }
    }

    public class TaskChecklistViewModel
    {
        public string Id { get; set; }
        public string Task { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
        public string EmployeeId { get; set; }
    }
}