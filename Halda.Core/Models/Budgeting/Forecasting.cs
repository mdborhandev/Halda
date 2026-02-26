using Halda.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Budgeting
{
    public class Forecasting : BaseModel
    {
        [Required]
        public string? BatchId { get; set; }
        public string? BatchName { get; set; }
        [Required]
        [ForeignKey("Department")]
        public string DeptId { get; set; }

        [Required]
        [ForeignKey("Designation")]
        public string DesgId { get; set; }
        public int Growth { get; set; }
        public string FiscalYear { get; set; }
        public string frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string dept_type { get; set; }
        public string chart_type { get; set; }
        public int CurrentManPower { get; set; }
        public double CurrentSalary { get; set; }
        public int ForecastedManPower { get; set; }
        public double ForecastedSalary { get; set; }
        public double? MinimumSalary { get; set; }
        public double? MaximumSalary { get; set; }
        public Status? status { get; set; }
        public string? approved_by { get; set; }
    }



    public class ForecastingApprovalDto
    {
        public string? BatchId { get; set; }
        public string FiscalYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? FormattedStartDate { get; set; }
        public string? FormattedEndDate { get; set; }
        public string? DateAdded { get; set; }
    }

}
