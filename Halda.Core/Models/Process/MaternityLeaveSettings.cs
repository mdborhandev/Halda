using Halda.Core.Enums;
using System;

namespace Halda.Core.Models.Process
{
    public class MaternityLeaveSettings : BaseModel
    {
        public int SalaryPeriodMonths { get; set; } = 1;
        public SalaryType SalaryType { get; set; } = SalaryType.Gross;
        public int AllowedLeaveDays { get; set; } = 112;
        public MaternityProcessType MaternityProcessType { get; set; } = MaternityProcessType.SingleProcess;
    }

    public enum MaternityProcessType
    {
        SingleProcess = 1,
        TwoMonthsProcess = 2  // This replaces both FirstTwoMonths and LastTwoMonths
    }
}