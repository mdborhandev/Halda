namespace Halda.Core.DTO.Payroll
{
    public class SalaryComponentDto
    {
        public string? Id { get; set; }
        public string ComponentName { get; set; }
        public string ComponentShortName { get; set; }
        public string ColumnName { get; set; }
        public string ComponentType { get; set; }
        public string ComponentCondition { get; set; }
        public string ComponentLegalReference { get; set; }
        public string FinanceAccountCode { get; set; }
        public string CostCenterCode { get; set; }
        public bool IsActive { get; set; }
       // public bool IsFixed { get; set; }
        public bool IsPF { get; set; }
    }
}
