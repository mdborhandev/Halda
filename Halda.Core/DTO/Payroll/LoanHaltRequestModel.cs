using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanHaltRequestModel
    {
        public string LoanMainId { get; set; }
        public string LoanInstallmentId { get; set; }
        public string DocPath { get; set; } // DocPath is optional
    }
}
