using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class LoanHalt : BaseModel
    {
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }
        public string? LoanMainId { get; set; }
        public LoanMain? LoanMain { get; set; }
        public string? LoanInstallmentId { get; set; }
        public LoanInstallment? LoanInstallment { get; set; }
        public string? DocType { get; set; }
        public string? DocPath { get; set; }
        public string? Remarks { get; set; }
        public Status Status { get; set; } = Status.Pending;
    }
}
