using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Halda.Core.Enums;

namespace Halda.Core.DTO.Attendance
{
    // Represents the status of a day in the attendance system
    public class WeekdaysApplyDto
    {
        public string[]? EmpIds { get; set; }
        public DayStatus Sat { get; set; } // Saturdays
        public DayStatus Sun { get; set; } // Sunday
        public DayStatus Mon { get; set; } // Monday
        public DayStatus Tue { get; set; } // Tuesday
        public DayStatus Wed { get; set; } // Wednesday
        public DayStatus Thu { get; set; } // Thursday
        public DayStatus Fri { get; set; } // Friday
    }
}
