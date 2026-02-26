namespace Halda.Core.Models.Budgeting
{
    // Represents a hiring budget template for a specific designation within a department.
    public class HiringBudgetTemplate : BaseModel
    {
        public string TemplateName { get; set; }// Name of the hiring budget template
        public string DesignationId { get; set; }// ID of the designation for which the budget is applicable
        public string Designation { get; set; }// Name of the designation for which the budget is applicable
        public string? DepartmentId { get; set; }// ID of the department for which the budget is applicable
        public decimal TotalBudget { get; set; }// Total budget allocated for hiring
        public decimal TotalDurationHours { get; set; } // Total duration in hours
        public DateTime CreatedAt { get; set; }// Date and time when the template was created
        public DateTime? UpdatedAt { get; set; }// Date and time when the template was last updated
        public virtual ICollection<HiringBudgetStage> Stages { get; set; }// Collection of stages associated with the hiring budget template
    }
}