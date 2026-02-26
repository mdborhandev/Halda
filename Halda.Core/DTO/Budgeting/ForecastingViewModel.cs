using Halda.Core.Enums;

namespace Halda.Core.DTO.Budgeting
{
    public class ForecastingViewModel
    {
        public string Id { get; set; }
        public string BatchId { get; set; }
        public string DeptId { get; set; }
        public string DesgId { get; set; }
        public string CompanyId { get; set; }
        public int Growth { get; set; }
        public string FiscalYear { get; set; }
        public string frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string dept_type { get; set; }
        public string chart_type { get; set; }
        public int ForecastedManPower { get; set; }
        public double ForecastedSalary { get; set; }
        public bool IsNew { get; set; }
        // Add these properties for better data display
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public string CompanyName { get; set; }
        public int CurrentManpower { get; set; }
        public double CurrentSalary { get; set; }
    }

    public class ForecastingDTO
    {
        public string Id { get; set; }
        public string FiscalYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CreateDate { get; set; }
        public Status Status { get; set; }
        public string BatchId { get; set; }
        public string BatchName { get; set; }
        public string ApprovedBy { get; set; }
        public string DesignationName { get; set; }
        public int Growth { get; set; }
    }

    public class ForecastingDetailsDto
    {
        public string Id { get; set; }
        public string BatchId { get; set; }
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string DeptId { get; set; }
        public string DepartmentName { get; set; }
        public string DesgId { get; set; }
        public string DesignationName { get; set; }
        public int Growth { get; set; }
        public string FiscalYear { get; set; }
        public string Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string DeptType { get; set; }
        public string ChartType { get; set; }
        public int ForecastedManPower { get; set; }
        public double ForecastedSalary { get; set; }
        public int CurrentManPower { get; set; }
        public double CurrentSalary { get; set; }
        public double? MaxSalary { get; set; }
        public double? MinSalary { get; set; }
        public Status Status { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
    }


}
