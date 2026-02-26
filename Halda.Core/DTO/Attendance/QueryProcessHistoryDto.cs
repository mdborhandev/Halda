namespace Halda.Core.DTO.Attendance
{
    public class QueryProcessHistoryDto
    {
        public string ProcessDate { get; set; } // Date of the process
        public string UserName { get; set; } // Name of the user who initiated the process
        public string RequestDate { get; set; } // Date when the process was requested
        public string QueryStartTime { get; set; } // Start time of the query/process
        public string QueryEndTime { get; set; } // End time of the qeury/process
        public string Status { get; set; } // Status of the process (e.g., Pending, Completed, Failed)
    }
}