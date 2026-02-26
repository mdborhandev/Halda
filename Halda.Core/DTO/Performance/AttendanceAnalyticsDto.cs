using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class AttendanceAnalyticsDto
    {
        public Guid Id { get; set; }

        public string EmployeeId { get; set; } = string.Empty;

        public string CompanyId { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public string CardNo { get; set; } = string.Empty;

        public string? DeviceNo { get; set; }

        public DateTime PunchDate { get; set; }

        public TimeSpan? InPunchTime { get; set; }

        public TimeSpan? OutPunchTime { get; set; }

        public TimeSpan? InPunchTime2 { get; set; }

        public TimeSpan? OutPunchTime2 { get; set; }

        public TimeSpan? LateDuration { get; set; }

        public TimeSpan? WorkedTime { get; set; }

        public TimeSpan? Overtime { get; set; }

        public TimeSpan? Overtime1 { get; set; }

        public TimeSpan? Overtime2 { get; set; }

        public double? PayableOvertimeInHours { get; set; }

        public string DefaultStatus { get; set; } = string.Empty;

        public string? Status { get; set; }

        public string? Status2 { get; set; }

        public string? Remarks { get; set; }

        public string? DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public string? DesignationId { get; set; }

        public string? DesignationName { get; set; }

        public string? SectionId { get; set; }

        public string? SectionName { get; set; }

        public string? LineId { get; set; }

        public string? LineName { get; set; }

        public string? FloorId { get; set; }

        public string? FloorName { get; set; }
    }

}
