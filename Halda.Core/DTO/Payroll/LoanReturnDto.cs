using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanReturnDto
    {
        public string EmployeeId { get; set; }
        public string LoanRequestId { get; set; }
        public DateTime ReturnDate { get; set; }
        public double ReturnAmount { get; set; }
    }
}
