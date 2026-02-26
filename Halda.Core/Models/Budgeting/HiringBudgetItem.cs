namespace Halda.Core.Models.Budgeting
{
    // Represents an item in the hiring budget
    public class HiringBudgetItem : BaseModel
    {
        public string BudgetCategoryId { get; set; }// Foreign key to the hiring budget category
        public string Name { get; set; }// Name of the budget item
        public decimal Amount { get; set; }// Amount allocated for the budget item
        public decimal DurationHours { get; set; } // Duration in hours
    }
}