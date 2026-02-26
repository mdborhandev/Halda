using Halda.Core.Models.Payroll;

namespace Halda.Core.DTO.Payroll
{
    public class GetComponentDto
    {
        public string Id { get; set; }
        public string SalaryComponentName { get; set; }
        public string SalaryComponentShortName { get; set; }
        public string ComponentCondition { get; set; }
        public bool IsFixed { get; set; }
        public ComponentType CType { get; set; }
        public bool IsActive { get; set; }
        public string ColumnName { get; set; }
        public string LegalReference { get; set; }
    }
}
