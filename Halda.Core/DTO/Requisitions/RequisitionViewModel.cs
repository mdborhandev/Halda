namespace Halda.Core.DTO.Requisitions
{
    // RequisitionViewModel represents a simplified view of a job requisition
    public class RequisitionViewModel
    {
        public string RequisitionCode { get; set; }// Unique code for the job requisition
        public string JobTitle { get; set; }// Title of the job position
        public string ContractType { get; set; }// Type of contract for the job position (e.g., full-time, part-time, contract)
        public string PositionId { get; set; }// ID of the designation for the job position
        public string Position { get; set; }// Name of the designation for the job position
        public string DepartmentId { get; set; }// ID of the department where the job position is located
        public string Department { get; set; }// Name of the department where the job position is located
        public string HiringProcess { get; set; }// Description of the hiring process for the job position
        public string DateRange { get; set; }// Date range for the job requisition, e.g., "2023-01-01 to 2023-12-31"
        public string SalaryRange { get; set; }// Salary range for the job position, e.g., "50000 to 70000"
    }
}