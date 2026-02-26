namespace Halda.Core.Models.Budgeting
{
    // Represents an approver in the requisition process (currently not used)
    public class Approver : BaseModel
    {
        public string RequisitionId { get; set; }// Foreign key to the Requisition
        public string ApproverName { get; set; }// Name of the approver

        // Navigation property
        public Requisition Requisition { get; set; }
    }
}