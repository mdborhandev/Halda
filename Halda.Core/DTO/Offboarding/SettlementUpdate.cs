using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Offboarding
{
    public class SettlementUpdate
    {
        public string SettlementId { get; set; } // Should be string or Guid
        public Dictionary<string, decimal> UpdatedComponents { get; set; }
        public Dictionary<string, decimal> UpdatedDays { get; set; }
    }
}
