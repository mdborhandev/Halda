using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class UpdateInstallmentStatusRequestDto
    {
        public string LoanInstallmentId { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidOn { get; set; }
        public double Amount { get; set; }
        public double? BeginningBalance { get; set; } // Add this
        public double? EndingBalance { get; set; }
    }
}
