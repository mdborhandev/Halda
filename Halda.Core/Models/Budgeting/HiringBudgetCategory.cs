namespace Halda.Core.Models.Budgeting
{
    // Represents a category of hiring budget, which can be internal, external, or event-related.
    public class HiringBudgetCategory : BaseModel
    {
        public string HiringStageId { get; set; }// Identifier for the hiring stage this category belongs to
        public string CategoryType { get; set; } // "Internal", "External", "Event"
        public decimal TotalAmount { get; set; }// Total budget amount for this category
        public decimal TotalDurationHours { get; set; } // Duration in hours
        public virtual ICollection<HiringBudgetItem> Items { get; set; }// Collection of budget items associated with this category
    }
}