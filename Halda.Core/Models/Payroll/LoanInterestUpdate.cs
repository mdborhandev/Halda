using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class LoanInterestUpdate : BaseModel
    {
        public string LoanSetupId { get; set; }

        public LoanSetup LoanSetup { get; set; }

        public double NewInterestRate { get; set; }

        public DateTime EffectiveDate { get; set; }
    }
}
