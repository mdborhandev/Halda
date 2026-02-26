using Halda.Core.Enums;

namespace Halda.Core.Models.Attendance
{
    public class QueryProcessHistory : BaseModel
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateOnly RequestDate { get; set; }
        public required string EmployeeId { get; set; } // ID of the employee who initiated the query/process
        public required string Query { get; set; } // The actual query or process description
        public required string QueryType { get; set; } // Type of processing (e.g., Attendance, Salary etc.)
        public DateTime QueryStartTime { get; set; } // When the processing started
        public DateTime QueryEndTime { get; set; } // When the processing ended
        public Status Status { get; set; } // Status of the processing (e.g., Pending, Completed, Failed)
        public string? Remarks { get; set; } // Any additional remarks or comments
    }
}