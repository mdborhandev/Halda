namespace Halda.Core.DTO.Attendance
{
    // Represents a Data Transfer Object for temporarily adjusting shifts of employees
    public class ShiftAdjustDto
    {
        public List<string> EmpIds { get; set; } = new List<string>(); // List of employee IDs
        public string ShiftId { get; set; } = string.Empty;// ID of the shift to be assigned temporarily
        public DateTime FromDate { get; set; }// Start date for the shift adjustment
        public DateTime ToDate { get; set; }// End date for the shift adjustment
    }
}