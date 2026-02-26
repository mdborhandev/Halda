using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Process
{
    public class SalaryComponentDTO
    {
        public string Name { get; set; }        // e.g., "Gross Salary"
        public string ShortName { get; set; }    // e.g., "GS"
        public string ColumnName { get; set; }  // e.g., "earn1"
        public decimal? Value { get; set; }      // The actual value
        public string Type { get; set; }         // "Earning", "Addition", or "Deduction"
    }

    // CasualSalaryViewDTO.cs
    public class CasualSalaryViewDTO
    {
        // Basic employee and salary info
        public string Id { get; set; }
        public string EmpId { get; set; }
        public string EmployeeName { get; set; }
        public string EmpCode { get; set; }
        public string EmpType { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Base { get; set; }
        public int WorkingDays { get; set; }
        public decimal PayrollValue { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
        public int Late { get; set; }
        public decimal MaxEarning { get; set; }
        public decimal TotalAddition { get; set; }
        public decimal TotalDeduction { get; set; }
        public decimal NetPayable { get; set; }
        public string PayMode { get; set; }
        public DateTime ProcessDate { get; set; }
        public string SalaryType { get; set; }

        // Component lists
        public List<SalaryComponentDTO> Earnings { get; set; }
        public List<SalaryComponentDTO> Additions { get; set; }
        public List<SalaryComponentDTO> Deductions { get; set; }
    }

}
