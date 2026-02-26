using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Offboarding
{
    public class settlement_setup_TEST
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? CompanyId { get; set; }
        public Company? Company { get; set; }
        public SettlementTypeByCompany? processtype { get; set; }
    }
}
