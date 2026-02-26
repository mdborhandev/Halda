using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Offboarding
{
    public class fixedcomponent
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string? ComponentName { get; set; }

        public string? ComponentType { get; set; }
        public string? settlementProcessType { get; set; }
    }
}
