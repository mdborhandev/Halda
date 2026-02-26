using Halda.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Budgeting
{
    // Requisition model for managing hiring requests
    public class Requisition : BaseModel
    {
        [ForeignKey("Forecasting")]// Assuming Forecasting is another model that this Requisition relates to
        public string? ForecastId { get; set; }// Foreign key to link to a forecasting model
        [ForeignKey("HiringBudgetTemplate")]// Assuming HiringBudgetTemplate is another model that this Requisition relates to
        public string? HiringBudgetTemplateId { get; set; }// Foreign key to link to a hiring budget template
        [Required]// Required field for the requisition number
        public string RequisitionCode { get; set; }// Unique code for the job requisition
        [Required]// Required field for the requisition title
        public string JobTitle { get; set; }// Title of the job requisition
        public string JobDescription { get; set; }// Description of the job requisition
        [Required]// Required field for the requisition number
        [ForeignKey("Designation")]// Assuming Designation is another model that this Requisition relates to
        public string PositionId { get; set; }// Foreign key to link to a position or designation
        public string Position { get; set; }// Name of the position or designation
        [Required]// Required field for the requisition number
        [ForeignKey("Department")]// Assuming Department is another model that this Requisition relates to
        public string DepartmentId { get; set; }// Foreign key to link to a department
        public string Department { get; set; }// Name of the department
        public int Vacancy { get; set; }// Number of vacancies for the job requisition
        public string ContractType { get; set; }// Type of contract for the job requisition (e.g., full-time, part-time, contract)
        public string HiringProcess { get; set; }// Description of the hiring process for the job requisition
        public string ProposedRole { get; set; }// Proposed role for the job requisition
        public decimal MinimumSalary { get; set; }// Minimum salary for the job requisition
        public decimal MaximumSalary { get; set; }// Maximum salary for the job requisition
        public decimal? SalaryEstimate { get; set; }// Estimated salary for the job requisition
        public decimal? BudgetEstimate { get; set; }// Estimated budget for the job requisition
        public decimal? CostPerHire { get; set; }// Estimated cost per hire for the job requisition
        public string FiscalYear { get; set; }// Fiscal year for the job requisition
        public DateTime? EstimatedEndDate { get; set; }// Estimated end date for the job requisition
        public string Duration { get; set; }// Duration of the job requisition (e.g., 6 months, 1 year)
        public decimal? AverageTimeToHire { get; set; }// Average time to hire for the job requisition
        public List<string> Channel { get; set; } // PostgreSQL array
        public Status? Status { get; set; }// Status of the job requisition (e.g., open, closed, in review)
        public List<HiringBudget> HiringBudget { get; set; }// List of hiring budgets associated with the requisition
        public List<RequisitionQuestion> Questions { get; set; }// List of questions associated with the requisition
    }
}