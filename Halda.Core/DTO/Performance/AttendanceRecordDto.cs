using Microsoft.AspNetCore.Http;

using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO.Performance
{
    public class AttendanceRecordPMSDto
    {
        public string EmpID { get; set; } = string.Empty;
        public string AppraisalCycleId { get; set; } = string.Empty;
        public int? TotalWorkingDays { get; set; }
        public int? PresentDays { get; set; }
        public int? AbsentDays { get; set; }
        public int? Weekends { get; set; }
        public int? Holidays { get; set; }
        public int? LateDays { get; set; }
        public int? LeaveDays { get; set; }
        public int? TotalLateDuration { get; set; }
        public int? TotalOvertimeDuration { get; set; }
        public string? UserRemarks { get; set; }
        public IFormFile? UserDocumentFile { get; set; }
        public string? UserDocument { get; set; }
    }
}
