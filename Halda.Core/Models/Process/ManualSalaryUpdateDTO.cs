using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Process
{
    public class ManualSalaryUpdateDTO
    {
        public string EmployeeId { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }

        public Dictionary<string, double> Earnings { get; set; } = new();
        public Dictionary<string, double> Additions { get; set; } = new();
        public Dictionary<string, double> Deductions { get; set; } = new();
        public Dictionary<string, int> Attendance { get; set; } = new();

        public double TotalOtAmount { get; set; }
        public double Loan { get; set; }
        public double NetPayable { get; set; }
    }
    public class ProcessSalaryRequest
    {
        public int Month { get; set; }
        public int Year { get; set; }
    }
}