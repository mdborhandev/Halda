using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class OpenLoanDto
    {
        public string Id { get; set; }
        public string LoanType { get; set; }
        public double? LoanAmount { get; set; }
        public double? PaidAmount { get; set; }
        public double? DueAmount { get; set; }
        public DateTime? LoanStartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
