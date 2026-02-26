namespace Halda.Core.Models.Attendance
{
    public class Holidays : BaseModel
    {
        public string HolidaysName { get; set; } = string.Empty;// Name of the holiday
        public DateOnly FromDate { get; set; }// Start date of the holiday
        public DateOnly ToDate { get; set; }// End date of the holiday
        public int Day { get; set; }// Number of days for the holiday
        public string HolidayType { get; set; } = string.Empty;// Type of the holiday (e.g., public, company-specific)
        public string Remarks { get; set; } = string.Empty;// Additional remarks about the holiday
    }
}