namespace Halda.Core.DTO.Attendance
{
    // DTO for the time range for uploading raw data
    public class RawDataRangeDto
    {
        public string RawDataRangeType { get; set; }// Type of the raw data range (e.g., "Day", "Week", "Month")
        public string RawDataRangeValue { get; set; }// Number of days, weeks, or months for the range
    }
}
