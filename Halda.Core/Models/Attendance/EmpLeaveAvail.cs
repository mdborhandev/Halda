using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Microsoft.AspNetCore.Http;

namespace Halda.Core.Models.Attendance
{
    public class EmpLeaveAvail : BaseModel
    {
        public DateTime InputDate { get; set; }
        public Double TotalDays { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string Option { get; set; } = string.Empty;
        public Status LeaveStatus { get; set; }
        public string? AttachDocument { get; set; }
        public string? DeskLookByEmployeeId { get; set; } = string.Empty;
        public Employee? DeskLookByEmployee { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public Employee? Employee { get; set; }
        public string LeaveTypeId { get; set; } = string.Empty;
        public Leave? LeaveType { get; set; }
        public DateOnly? ReplaceDate { get; set; }
    }

    public class EmpLeaveAvailDto
    {
        public string? Id { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime InputDate { get; set; }
        public double TotalDays { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string? FormattedFromDate { get; set; }
        public string? FormattedToDate { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string Option { get; set; } = string.Empty;
        public string OptionId { get; set; } = string.Empty;
        public Status LeaveStatus { get; set; }
        public string? AttachDocument { get; set; }
        public IFormFile? Attach { get; set; }
        public string? DeskLookByEmployeeId { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string LeaveTypeId { get; set; } = string.Empty;
        public string? LeaveName { get; set; }
        public string? DisplayName { get; set; }
        public string? PhotoPath { get; set; }

        public string Color { get; set; } = string.Empty;
        public DateOnly? ReplaceDate { get; set; }

        public string? DesignationName { get; set; }
        public string? DesignationId { get; set; }

        public string? DepartmentName { get; set; }
        public string? DepartmentId { get; set; }

        public string? UnitId { get; set; }
        public string? UnitName { get; set; }

        public string? FloorId { get; set; }
        public string? FloorName { get; set; }

        public string? LineId { get; set; }
        public string? LineName { get; set; }


        public string? ApplicationId { get; set; }
        public string? UpdateByUserId { get; set; }
        public string? CompanyId { get; set; }
        public string? ApprovedBy { get; set; }
        public string? UserId { get; set; }
        public bool? isDelete = false;
    }

}
