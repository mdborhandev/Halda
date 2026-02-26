namespace Halda.Core.DTO.Administration
{
    public class ShiftDTO
    {
        public string? Id { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public string ShiftType { get; set; } = string.Empty;
        public TimeOnly? ShiftIn { get; set; }
        public TimeOnly? EarlyEntryMarginTime { get; set; }
        public TimeOnly? LateEntryMarginTime { get; set; }

        public TimeOnly? EarlyExitMarginTime { get; set; }
        public TimeOnly? LateExitMarginTime { get; set; }

        public TimeOnly? ShiftOut { get; set; }
        public TimeOnly? ShiftLate { get; set; }
        public TimeOnly? BreakIn { get; set; }
        public TimeOnly? BreakOut { get; set; }
        public TimeOnly? SecondBreakIn { get; set; }
        public TimeOnly? SecondBreakOut { get; set; }
        public TimeOnly? ThirdBreakIn { get; set; }
        public TimeOnly? ThirdBreakOut { get; set; }
        public TimeOnly? NightCross { get; set; }
        public TimeOnly? WeekendAllowTime { get; set; }
        public TimeOnly? TotalHour { get; set; }
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
    }
}