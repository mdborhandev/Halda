using Halda.Core.Models.Performance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class PerformanceBoxSetupDto
    {
        public string Id { get; set; } = string.Empty;
        public BoxCountType BoxCount { get; set; }
        public List<PerformanceBoxConfigDto> Boxes { get; set; } = new List<PerformanceBoxConfigDto>();
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
    }

    public class PerformanceBoxConfigDto
    {
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
        public string Id { get; set; } = string.Empty;
        public string BoxName { get; set; } = string.Empty;
        public string BoxColorCode { get; set; } = string.Empty;
        public string? BoxDescription { get; set; } = string.Empty; // Added
        public double? StartValue { get; set; }
        public double? EndValue { get; set; }
    }

    public class BoxCountResultDto
    {
        public string BoxName { get; set; } = string.Empty;
        public string BoxColorCode { get; set; } = string.Empty;
        public double? StartValue { get; set; }
        public double? EndValue { get; set; }
        public int Count { get; set; }
        public List<EmployeeScoreDto> Employees { get; set; } = new List<EmployeeScoreDto>();
    }

    public class EmployeeScoreDto
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public double Score { get; set; }
    }
}
