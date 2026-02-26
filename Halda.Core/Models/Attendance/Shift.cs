namespace Halda.Core.Models.Attendance
{
    public class Shift : BaseModel
    {
        public string ShiftName { get; set; } = string.Empty;
        public string ShiftType { get; set; } = string.Empty;
        public TimeOnly? ShiftIn { get; set; }// Shift start time
        public TimeOnly? ShiftOut { get; set; }// Shift end time
        public TimeOnly? EarlyEntryMarginTime { get; set; }// Margin time for early entry
        public TimeOnly? ShiftLate { get; set; }// Shift late time
        public TimeOnly? LateEntryMarginTime { get; set; }// Margin time for late entry
        public TimeOnly? BreakDuration { get; set; }// Duration of the first break
        public TimeOnly? BreakIn { get; set; }// Start time of the first break
        public TimeOnly? BreakOut { get; set; }// End time of the first break
        public TimeOnly? SecondBreakDuration { get; set; }// Duration of the lunch break
        public TimeOnly? SecondBreakIn { get; set; }// Start time of the lunch break
        public TimeOnly? SecondBreakOut { get; set; }// End time of the lunch break
        public TimeOnly? ThirdBreakDuration { get; set; }// Duration of the third break
        public TimeOnly? ThirdBreakIn { get; set; }// Start time of the third break
        public TimeOnly? ThirdBreakOut { get; set; }// End time of the third break
        public TimeOnly? DinnerBreakDuration { get; set; }// Duration of the dinner break
        public TimeOnly? DinnerBreakIn { get; set; }// Start time of the dinner break
        public TimeOnly? DinnerBreakOut { get; set; }// End time of the dinner break
        public TimeOnly? EarlyExitMarginTime { get; set; }// Margin time for early exit
        public TimeOnly? LateExitMarginTime { get; set; }// Margin time for late exit
        public TimeOnly? NightCross { get; set; } = new TimeOnly(0, 0, 0);// Night allowance time (time crossing which an employee can have night allowance)
        public TimeOnly? WeekendAllowTime { get; set; }// Weekend allowance time (time crossing which an employee can have weekend allowance)
        public TimeOnly? TotalHour { get; set; }// Total hours of the shift
        public string? Location { get; set; }// Location of the shift
        public bool isActive { get; set; } = true;// Indicates if the shift is active
    }
}