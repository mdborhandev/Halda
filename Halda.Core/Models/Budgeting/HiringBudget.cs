namespace Halda.Core.Models.Budgeting
{
    // Represents the hiring budget for a requisition
    public class HiringBudget : BaseModel
    {
        public string RequisitionId { get; set; }// Foreign key to the Requisition
        public decimal InternalBudget { get; set; }// Internal budget allocated for the hiring
        public decimal ExternalBudget { get; set; }// External budget allocated for the hiring
        public decimal EventBudget { get; set; }// Budget allocated for events related to hiring

        // Navigation property
        public Requisition Requisition { get; set; }
    }
}