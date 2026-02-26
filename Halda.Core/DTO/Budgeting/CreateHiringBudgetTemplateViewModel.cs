namespace Halda.Core.DTO.Budgeting
{
    // Represents the view model for creating a hiring budget template
    public class CreateHiringBudgetTemplateViewModel
    {
        public string TemplateName { get; set; }// Name of the hiring budget template
        public string DesignationId { get; set; }// ID of the designation for which the budget is being created
        public string Designation { get; set; }// Name of the designation
        public string DepartmentId { get; set; }// ID of the department for which the budget is being created
        public decimal TotalBudget { get; set; }// Total budget allocated for the hiring
        public decimal TotalDurationHours { get; set; }// Total duration in hours for which the budget is applicable
        public List<StageViewModel> Stages { get; set; }// List of stages involved in the hiring process
        // Represents the view model for each stage in the hiring budget template
        public class StageViewModel
        {
            public string StageType { get; set; }// Type of the stage (e.g. Requisition, Approval, Job Publish, Interview, etc.)
            public decimal TotalAmount { get; set; }// Total amount allocated for the stage
            public decimal TotalDurationHours { get; set; }// Total duration in hours for the stage
            public List<CategoryViewModel> Categories { get; set; }// List of categories within the stage
        }
        // Represents the view model for each category within a stage in the hiring budget template
        public class CategoryViewModel
        {
            public string CategoryType { get; set; }// Type of the category (e.g. Internal, External, etc.)
            public decimal TotalAmount { get; set; }// Total amount allocated for the category
            public decimal TotalDurationHours { get; set; }// Total duration in hours for the category
            public List<ItemViewModel> Items { get; set; }// List of items within the category
        }
        // Represents the view model for each item within a category in the hiring budget template
        public class ItemViewModel
        {
            public string Name { get; set; }// Name of the item
            public decimal Amount { get; set; }// Amount allocated for the item
            public decimal DurationHours { get; set; }// Duration in hours for the item
        }
    }
}