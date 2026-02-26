namespace Halda.Core.Models.Payroll
{
    public class SalaryColumn : SelfModel
    {
        public string ColName { get; set; } = string.Empty;
        public ComponentType? ComponentType { get; set; }
        public bool IsUsed { get; set; } = true;
        public bool? IsAllowance { get; set; } = false;
    }

}
