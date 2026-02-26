using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class EmployeeModuleScoreReportDto
    {
        public long SlNo { get; set; }
        public string EmpId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public DateTime? DateOfJoining { get; set; }
        public string ModuleType { get; set; } = string.Empty; // e.g., KRA, KPI
        public string ModuleName { get; set; } = string.Empty; // e.g., Key Result Area
        public decimal? AverageScore { get; set; }
        public decimal? TotalWeightage { get; set; }
        public decimal? WeightedScore { get; set; }
    }
}
