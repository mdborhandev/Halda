using System.Globalization;

namespace Halda.Core.DTO.Payroll
{
    public class SalarySheetItemDTO
    {
        public string Id { get; set; }
        public string EmpType { get; set; }
        public string? CompanyName { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Designation { get; set; }
        public string Grade { get; set; }
        public string Department { get; set; }
        public string Section { get; set; }
        public string Line { get; set; }
        public string Floor { get; set; }
        public string Shift { get; set; }
        public string SubSection { get; set; }
        public DateTime JoiningDate { get; set; }
        public string AccountNo { get; set; }
        public double BasicSalary { get; set; }
        public int Month { get; set; }
        public string MonthName => CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(Month);
        public int Year { get; set; }
        public Dictionary<string, double> Additions { get; set; }
        public Dictionary<string, double> Deductions { get; set; }
        public Dictionary<string, double> Earnings { get; set; }
        // Allowances removed as requested
        public Dictionary<string, int> Attendance { get; set; }
        public Dictionary<string, int> Leaves { get; set; } // New property for leaves
        public Dictionary<string, double> Allowances { get; set; } = new Dictionary<string, double>();
        public double TotalAllowances { get; set; }
        public double TotalAdditions { get; set; }
        public double TotalDeductions { get; set; }
        public double TotalEarnings { get; set; }
        public double GrossSalary { get; set; }
        public double NetPayable { get; set; }
        public double TotalOtHours { get; set; }
        public double OTRate { get; set; }
        public double TotalOTAmount { get; set; }
        public double Payrollvalue { get; set; }

        public double AttendanceBonus { get; set; }
        public double Loan { get; set; }
        public int WorkingDays { get; set; }

        public double AbsentDeduction { get; set; }
        public double LateDeduction { get; set; }
    }

    public class SalarySheetResponse
    {
        public List<SalarySheetItemDTO> Data { get; set; }
        public SalarySummary Summary { get; set; }
        public List<ColumnDef> Columns { get; set; }
        public dynamic SalaryComponents { get; set; }
        public IEnumerable<string> AttendanceStatuses { get; set; }
        public IEnumerable<string> LeaveTypes { get; set; }
    }

    public class SalarySummary
    {
        public int TotalEmployees { get; set; }
        public double TotalBasicSalary { get; set; }
        public double TotalAdditions { get; set; }
        public double TotalDeductions { get; set; }
        public double TotalNetPayable { get; set; }
        public double TotalEarnings { get; set; }
        public double TotalAllowances { get; set; }
    }

    public class ColumnDef
    {
        public string Field { get; set; }
        public string Title { get; set; }
        public string Type { get; set; } // e.g., "text", "money", "number", "actions"
    }


    // Class to represent department-wise salary summary
    public class DepartmentSalarySum
    {
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int EmployeeCount { get; set; }
        public double TotalNetPayable { get; set; }
        public double TotalAdditions { get; set; }
        public double TotalDeductions { get; set; }
        public double TotalAllowances { get; set; }
        public double TotalOTHours { get; set; }
        public double TotalOTAmount { get; set; }
        public double AttBonus { get; set; }
        public Dictionary<string, double> AdditionBreakdown { get; set; }
        public Dictionary<string, double> DeductionBreakdown { get; set; }
        public Dictionary<string, double> EarningBreakdown { get; set; }
        public Dictionary<string, double> AllowanceBreakdown { get; set; }
        public Dictionary<string, int> EmployeeTypeCounts { get; set; }
        public Dictionary<string, int> DesignationCounts { get; set; }
    }

    // Class for company-wide summary
    public class CompanySalarySummary
    {
        public int TotalEmployees { get; set; }
        public double TotalAdditions { get; set; }
        public double TotalDeductions { get; set; }
        public double TotalAllowances { get; set; }
        public double TotalNetPayable { get; set; }
        public double TotalOTHours { get; set; }
        public double TotalOTAmount { get; set; }
        public double AttBonus { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public Dictionary<string, int> EmployeeTypeCounts { get; set; }
        public Dictionary<string, int> DesignationCounts { get; set; }
    }

    // Department-wise response class
    public class DepartmentWiseSalaryResponse
    {
        public List<DepartmentSalarySum> Departments { get; set; }
        public CompanySalarySummary CompanySummary { get; set; }
        public List<ColumnDef> Columns { get; set; }
        public object SalaryComponents { get; set; }
    }
}
