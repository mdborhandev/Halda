using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Setting_Configuration;

namespace Halda.Core.Models.Offboarding
{
    public class FinalSettlement : BaseModel
    {
        public string? TemplateName { get; set; }
        public string? Amount { get; set; }
        public string? Formula { get; set; }
        public SettlementTemplateType FinalSettlementTemplateType { get; set; }
        public string? SalaryComponentId { get; set; }
        public SalaryComponent? SalaryComponent { get; set; }
        public string? NewComponentId { get; set; }
        public NewComponent? NewComponent { get; set; }
        public SettlementProcessType SettlementProcessType { get; set; }
        public string? Condition { get; set; }
        public string? Attachments { get; set; }
        public string? FixedComponentId { get; set; }
        public fixedcomponent? ComponentName {  get; set; }
        public string? LeaveID { get; set; }
        public Leave? LeaveName { get; set; }
        public bool IsCopy { get; set; } = false;
        public string? Installment { get; set; }
        public PerDayRatePolicy PerDayRatePolicy { get; set; }
        public string? AllowanceComponentId { get; set; }
        public AllowanceVariable? AllowanceComponent { get; set; }
    }
}