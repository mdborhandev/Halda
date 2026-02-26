namespace Halda.Core.Models.Setting_Configuration
{
    public class AllowanceVariable : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public AllowanceType? AType { get; set; }
        public BasedOn? BasedOn { get; set; }
        public string? ColumnName { get; set; }
        public TimeOnly? InTime {  get; set; }
        public TimeOnly? OutTime { get; set; }
        public bool? IsExcludeHoliday { get; set; } = false;
        public bool? IsExcludeWeeklyOff { get; set; } = false;
        public bool? IsRequiredOutPunch { get; set; } = true;
        public bool? IsExcludeLeave { get; set; } = false;

    }

    public enum AllowanceType
    {

        additions = 0,
        deductions = 1

    }
    public enum BasedOn
    {

        Salary = 0,
        Attendance = 1

    }
}
