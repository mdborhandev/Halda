using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Attendance
{
    // Represents a Data Transfer Object (DTO) for holidays in the attendance system.
    public class HolidaysDTO
    {
        public string HolidaysName { get; set; } = string.Empty;// Name of the holiday
        public DateOnly FromDate { get; set; }// Start date of the holiday
        public DateOnly ToDate { get; set; }// End date of the holiday
        public string HolidayType { get; set; } = string.Empty;// Type of the holiday (e.g., public, private, etc.)
        public string Remarks { get; set; } = string.Empty;// Additional remarks or notes about the holiday
    }
}