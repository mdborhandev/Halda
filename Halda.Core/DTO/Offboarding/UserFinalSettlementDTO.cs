using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Offboarding
{
    public class UserFinalSettlementDTO
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string Amount { get; set; }
        public string FinalSettlementId { get; set; }
        public string ComponentName { get; set; } // SalaryComponentName
        public string TemplateName { get; set; }
        public SettlementTemplateType Type { get; set; }
        public bool IsDelete { get; set; }
        public string Formula { get; set; } // Formula from FinalSettlement
        public string ColumnName { get; set; } // New property for ColumnName
    }
}