using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class UpdateLoanStatusRequestDto
    {
        public string LoanId { get; set; }
        public int Status { get; set; }
        public string Remarks { get; set; }
    }
}
