using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanHistoryDto
    {
        public string LoanId { get; set; }
        public string EmpCode { get; set; }
        public string EmployeeName { get; set; }
        public string ImagePath { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string LoanName { get; set; }
        public double LoanAmount { get; set; }
        public int Installments { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public string Status { get; set; }
        public int StatusCode { get; set; }
    }
}
