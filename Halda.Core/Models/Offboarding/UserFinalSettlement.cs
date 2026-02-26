using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Offboarding
{
    public class UserFinalSettlement : BaseModel
    {
        public string EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public string? Amount { get; set; }
        public string? FinalSettlementId { get; set; }
        public FinalSettlement? FinalSettlement { get; set; }
        public SettlementTemplateType UserFinalSettlementType { get; set; }

    }
}
