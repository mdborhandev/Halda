using Halda.Core.Enums;

namespace Halda.Core.DTO.Requisitions
{
    // RequisitionDetailsViewModel represents the details of a job requisition
    public class RequisitionDetailsViewModel
    {
        public string Id { get; set; }// Unique identifier for the requisition
        public string ForecastId { get; set; }// Identifier for the associated forecast
        public string? HiringBudgetTemplateId { get; set; }// Identifier for the hiring budget template
        public string RequisitionCode { get; set; }// Unique code for the requisition
        public string JobTitle { get; set; }// Title of the job position
        public string JobDescription { get; set; }// Description of the job responsibilities and requirements
        public string ProposedRole { get; set; }// Proposed role for the job position
        public string ContractType { get; set; }// Type of contract for the job position (e.g., full-time, part-time, contract)
        public string PositionId { get; set; }// Unique identifier for the designation
        public string Position { get; set; }// Name of the designation for the job position
        public string DepartmentId { get; set; }// Unique identifier for the department
        public string Department { get; set; }// Name of the department where the job position is located
        public int Vacancy { get; set; }// Number of vacancies for the job position
        public string HiringProcess { get; set; }// Description of the hiring process for the job position
        public decimal MinimumSalary { get; set; }// Minimum salary for the job position
        public decimal MaximumSalary { get; set; }// Maximum salary for the job position
        public decimal? SalaryEstimate { get; set; }// Estimated salary for the job position, can be null if not provided
        public decimal? BudgetEstimate { get; set; }// Estimated budget for the job position, can be null if not provided
        public decimal? CostPerHire { get; set; }// Estimated cost per hire for the job position, can be null if not provided
        public string FiscalYear { get; set; }// Fiscal year for the job requisition, e.g., "2023-2024"
        public DateTime? DateAdded { get; set; }// Date when the requisition was added
        public DateTime? EstimatedEndDate { get; set; }// Estimated end date for the job requisition, can be null if not provided
        public string Duration { get; set; }// Duration of the job position in years
        public decimal? AverageTimeToHire { get; set; }// Average time to hire for the job position, can be null if not provided

        // Channel and Status
        public List<string> Channel { get; set; }// List of channels through which the job position will be advertised
        public string Status { get; set; }// Current status of the job requisition (e.g., Approved, Rejected, Pending Approval)

        // HiringBudget properties
        public decimal InternalBudget { get; set; }// Internal budget allocated for the job requisition
        public decimal ExternalBudget { get; set; }// External budget allocated for the job requisition
        public decimal EventBudget { get; set; }// Budget allocated for events related to the job requisition
        // Requisition Questions
        public Dictionary<string, string> QuestionAnswers { get; set; }
    }
}