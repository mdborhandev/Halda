using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class UpdateLoanHaltStatusRequestDto
    {
        public string LoanHaltId { get; set; } // Changed to string
        public int NewStatus { get; set; } // Status value (e.g., 3 for Rejected, 4 for Approved, 5 for Pending)
    }
}
