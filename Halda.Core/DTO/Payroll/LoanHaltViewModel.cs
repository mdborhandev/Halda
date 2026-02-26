using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanHaltViewModel
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string LoanName { get; set; }
        public decimal LoanAmount { get; set; }
        public string DateRange { get; set; }
        public string Status { get; set; }
    }

}
