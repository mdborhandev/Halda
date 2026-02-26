using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanDetailsDto
    {
        public string LoanMainId { get; set; }
        public double TotalLoan { get; set; }
        public string LoanType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double AmountRepaid { get; set; }
        public double RemainingAmount { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string Designation { get; set; }
        public double LoanSetupAmount { get; set; }
        public double InterestRate { get; set; }
        public double TotalInterest { get; set; }
        public DateTime InstallmentStartDate { get; set; }
        public bool HasActiveInstallment { get; set; }
    }
}
