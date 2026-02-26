using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;

namespace Halda.Core.Models.Attendance
{
    public class Empweekdays : BaseModel
    {
        public DayStatus Sat { get; set; } // Saturday
        public DayStatus Sun { get; set; } // Sunday
        public DayStatus Mon { get; set; } // Monday
        public DayStatus Tue { get; set; } // Tuesday
        public DayStatus Wed { get; set; } // Wednesday
        public DayStatus Thu { get; set; } // Thursday
        public DayStatus Fri { get; set; } // Friday
        public string EmpId { get; set; } = string.Empty; // Employee ID
        public Employee? Emp { get; set; } // Navigation property for Employee
    }

    public class Comweekdays : BaseModel
    {
        public DayStatus Sat { get; set; } // Saturday
        public DayStatus Sun { get; set; } // Sunday
        public DayStatus Mon { get; set; } // Monday
        public DayStatus Tue { get; set; } // Tuesday
        public DayStatus Wed { get; set; } // Wednesday
        public DayStatus Thu { get; set; } // Thursday
        public DayStatus Fri { get; set; } // Friday
    }

    // DTO for Company Weekdays
    public class CompanyWeekdaysDto
    {
        public DayStatus Sat { get; set; }
        public DayStatus Sun { get; set; }
        public DayStatus Mon { get; set; }
        public DayStatus Tue { get; set; }
        public DayStatus Wed { get; set; }
        public DayStatus Thu { get; set; }
        public DayStatus Fri { get; set; }
    }
}