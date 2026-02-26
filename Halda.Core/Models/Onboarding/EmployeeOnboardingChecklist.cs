using Halda.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Onboarding
{
    public class EmployeeChecklist : BaseModel
    {
        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
        public string? Title { get; set; }
        public string? Task { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
        public int? InDays { get; set; }
        public Status? Status { get; set; }
        public DateTime? StartDate { get; set; } // Added Start Date
        public DateTime? EndDate { get; set; }

    }

    //public class TaskDto
    //{
    //    public string? Title { get; set; }
    //    public List<TaskItemDto> Tasks { get; set; } = new List<TaskItemDto>();
    //    public string DepartmentId { get; set; }
    //    public string CompanyId { get; set; }
    //    public string CreatedByUserId { get; set; }
    //}

    //public class TaskItemDto
    //{
    //    public string? Id { get; set; }
    //    public string? Task { get; set; }
    //    public bool? IsDone { get; set; }
    //    public bool IsActive { get; set; } = true;
    //    public string? DepartmentId { get; set; }
    //}


    public class EmployeeChecklistUpdateModel
    {
        public string EmployeeId { get; set; }
        public string DesignationId { get; set; }
        public List<ChecklistItem> Checklists { get; set; }
    }

    public class ChecklistItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public int? InDays { get; set; }
        public string Tasks { get; set; }
        public string Notes { get; set; }
        public string PointofContact { get; set; }
        public string PocEmail { get; set; }
        public Status? Status { get; set; }
    }



}
