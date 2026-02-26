using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Offboarding
{
    public class Arrear : BaseModel
    {
        public Employee? Employee { get; set; }
        public string? Amount { get; set; }
        public string? Year { get; set; }
        public string? Month { get; set; }

    }
}
