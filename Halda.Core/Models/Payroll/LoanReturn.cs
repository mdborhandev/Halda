using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class LoanReturn : BaseModel
    {
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }
        public string? LoanMainId { get; set; }
        public LoanMain? LoanMain { get; set; }
        public DateTime? ReturnDate { get; set; }
        public double? ReturnAmount { get; set; }
    }
}
