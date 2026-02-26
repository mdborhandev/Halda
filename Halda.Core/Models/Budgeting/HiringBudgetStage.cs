namespace Halda.Core.Models.Budgeting
{
    // Represents a stage in the hiring budget process
    public class HiringBudgetStage : BaseModel
    {
        public string HiringBudgetTemplateId { get; set; }// Foreign key to the hiring budget template
        public string StageType { get; set; } // 'Requisition', 'Approval', 'Job Publish', 'Interview'
        public decimal TotalAmount { get; set; }// Total budgeted amount for this stage
        public decimal TotalDurationHours { get; set; } // Duration in hours
        public virtual ICollection<HiringBudgetCategory> Categories { get; set; }// Categories associated with this stage
    }
}