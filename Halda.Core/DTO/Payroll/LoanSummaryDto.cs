using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanSummaryDto
    {
        public int UniqueLoanTypes { get; set; }
        public int TotalLoans { get; set; }
        public double TotalAmount { get; set; }
        public double TotalPaidAmount { get; set; }
        public double TotalDueAmount { get; set; }
        public int TotalEmployees { get; set; }
    }
}
