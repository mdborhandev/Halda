namespace Halda.Core.DTO.Budgeting
{
    // This class represents the view model for updating a hiring budget template.
    public class UpdateHiringBudgetTemplateViewModel
    {
        public string Id { get; set; }// Unique identifier for the budget template
        public string TemplateName { get; set; }// Name of the budget template
        public string DesignationId { get; set; }// ID of the designation for which the budget is being created
        public string Designation { get; set; }// Name of the designation
        public decimal TotalBudget { get; set; }// Total budget amount for the hiring
        public decimal TotalDurationHours { get; set; }// Total duration in hours for the hiring process
        public List<StageViewModel> Stages { get; set; }// List of stages involved in the hiring process

        // This class represents a stage in the hiring budget template.
        public class StageViewModel
        {
            public string StageType { get; set; }// Type of the stage (e.g., Requisition, Interview, etc.)
            public decimal TotalAmount { get; set; }// Total amount allocated for this stage
            public decimal TotalDurationHours { get; set; }// Total duration in hours for this stage
            public List<CategoryViewModel> Categories { get; set; }// List of categories within the stage
        }
        // This class represents a category within a stage of the hiring budget template.
        public class CategoryViewModel
        {
            public string CategoryType { get; set; }// Type of the category (e.g., Internal, External, etc.)
            public decimal TotalAmount { get; set; }// Total amount allocated for this category
            public decimal TotalDurationHours { get; set; }// Total duration in hours for this category
            public List<ItemViewModel> Items { get; set; }// List of items within the category
        }

        // This class represents an item within a category of the hiring budget template.
        public class ItemViewModel
        {
            public string Name { get; set; }// Name of the item
            public decimal Amount { get; set; }// Amount allocated for this item
            public decimal DurationHours { get; set; }// Duration in hours for this item
        }
    }
}