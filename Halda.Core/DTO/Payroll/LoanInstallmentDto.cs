using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanInstallmentDto
    {
        public int InstallmentNo { get; set; }
        public double PaidAmount { get; set; }
        public DateTime? PaidOn { get; set; }
        public string Status { get; set; }
    }
}
