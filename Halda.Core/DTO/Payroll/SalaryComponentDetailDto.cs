using Halda.Core.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class SalaryComponentDetailDto
    {
        public string? ComponentId { get; set; }
        public string? ComponentName { get; set; }
        public string? ColumnName { get; set; }
        public ComponentType ComponentType { get; set; }
        public double Value { get; set; }
        public string? Formula { get; set; }
        public string? ColumnFormula { get; set; }
        public bool? IsFixed { get; set; }
        public bool IsBase { get; set; }
        public string? TemplateId { get; set; }
    }

    public class SalaryComponentUpdateRequest
    {
        public string EmployeeId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public List<ComponentUpdate> Components { get; set; }
    }

    public class ComponentUpdate
    {
        public string SalaryComponentId { get; set; }
        public double Amount { get; set; }
    }
}
