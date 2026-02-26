using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class UpdateLoanHaltStatusRequest
    {
        public string LoanHaltId { get; set; }
        public int NewStatus { get; set; }
        public string Remarks { get; set; }
    }
}
