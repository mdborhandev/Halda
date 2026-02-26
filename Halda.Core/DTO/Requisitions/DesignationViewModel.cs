namespace Halda.Core.DTO.Requisitions
{
    // Represents a view model for designations in the requisition system.
    public class DesignationViewModel
    {
        public string Id { get; set; }// Unique identifier for the designation
        public string DesigName { get; set; }// Name of the designation
        public string? DeptId { get; set; }// Identifier for the department associated with the designation
    }
}