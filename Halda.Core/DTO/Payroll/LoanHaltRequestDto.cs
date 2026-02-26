using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{

    public class LoanHaltRequestDto
    {
        public string EmployeeId { get; set; }
        public string LoanMainId { get; set; }
        public DateTime LoanHaltStartDate { get; set; }
        public DateTime LoanHaltEndDate { get; set; }
        public string DocPath { get; set; }
    }

    //public class LoanHaltRequestDto
    //{
    //    public string LoanMainId { get; set; }
    //    public DateTime? StartDate { get; set; }
    //    public DateTime? EndDate { get; set; }
    //    public string FilePaths { get; set; }
    //}

    public class ApproveLoanRequest
    {
        public string LoanRequestId { get; set; }
        public string Remarks { get; set; }
    }

    public class DeleteLoanRequest
    {
        public string LoanId { get; set; } // Property name matches JSON key
    }

}
