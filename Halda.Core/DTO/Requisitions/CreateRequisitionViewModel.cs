namespace Halda.Core.DTO.Requisitions
{
    // This class represents the view model for creating a requisition.
    public class CreateRequisitionViewModel
    {
        public string? ForecastId { get; set; }// Unique identifier for a forecast, if applicable
        public string? HiringBudgetTemplateId { get; set; }// Unique identifier for a hiring budget template
        public string RequisitionCode { get; set; }// Unique code for the requisition
        public string JobTitle { get; set; }// Title of the job for which the requisition is being created
        public string JobDescription { get; set; }// Description of the job role
        public string ProposedRole { get; set; }// Proposed role for the requisition
        public string ContractType { get; set; }// Type of contract for the job (e.g., Full-time, Part-time, Contractual)
        public string PositionId { get; set; }// Unique identifier for the position
        public string Position { get; set; }// Name of the position for which the requisition is being created
        public string DepartmentId { get; set; }// Unique identifier for the department
        public string Department { get; set; }// Name of the department where the position is located
        public int Vacancy { get; set; }// Number of vacancies for the position
        public string HiringProcess { get; set; }// Description of the hiring process for the requisition
        public decimal MinimumSalary { get; set; }// Minimum salary for the position
        public decimal MaximumSalary { get; set; }// Maximum salary for the position
        public decimal? SalaryEstimate { get; set; }// Estimated salary for the position, if applicable
        public decimal? BudgetEstimate { get; set; }// Estimated budget for the requisition, if applicable
        public decimal? CostPerHire { get; set; }// Estimated cost per hire for the requisition
        public string FiscalYear { get; set; }// Fiscal year for which the requisition is being created
        public DateTime? EstimatedEndDate { get; set; }// Estimated end date for the hiring process, if applicable
        public string Duration { get; set; }// Duration of the hiring process
        public decimal? AverageTimeToHire { get; set; }// Average time taken to hire for the position, if applicable
        public List<string> Channel { get; set; }// List of channels through which the job will be advertised

        // HiringBudget properties
        public decimal InternalBudget { get; set; }// Internal budget allocated for the requisition
        public decimal ExternalBudget { get; set; }// External budget allocated for the requisition
        public decimal EventBudget { get; set; }// External budget allocated for events related to the requisition

        // Requisition Questions
        public Dictionary<string, string> QuestionAnswers { get; set; }
    }
}