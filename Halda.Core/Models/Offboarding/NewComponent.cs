using Halda.Core.Enums;
using Halda.Core.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Offboarding
{
    public class NewComponent : BaseModel
    {
        public string? ComponentName { get; set; }
        public string? ColumnName { get; set; }
        public SettlementTemplateType FinalSettlementTemplateType { get; set; }
        public SalaryComponent? SalaryComponent { get; set; }

    }
}