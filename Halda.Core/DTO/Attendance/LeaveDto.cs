namespace Halda.Core.DTO.Attendance
{
    public class LeaveDto
    {
        public string Id { get; set; }
        public string LeaveName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty; // New property
        public int MaximumDays { get; set; } // New property
        public bool EligibleAfterConfirmation { get; set; } 
        public int? DaysForEligibility { get; set; } // New property
        public string Gender { get; set; } = string.Empty; // New property
        public bool IsFullDay { get; set; }
        public bool IsHalfDay { get; set; }
        public bool IsHourly { get; set; }
        public bool IsParentalType { get; set; }
        public bool IsLieuType { get; set; } 
        public int WithinDays { get; set; } // New property
    }

    public class ExcelRowError
    {
        public int Row { get; set; }
        public string Message { get; set; }
    }
    public class UpdateLeaveStatusDto
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public double ReqDays { get; set; }
        public string Remarks { get; set; }
    }
}
