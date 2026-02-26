using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanTypeDto
    {
        public string LoanRequestId { get; set; }
        public string LoanType { get; set; }
        public DateTime? JoiningDate { get; set; }
        public double? RemainingAmount { get; set; }
    }
    public class LoanInterestUpdateDto
    {
        public string LoanSetupId { get; set; }
        public double? NewInterestRate { get; set; }
        public DateTime? EffectiveDate { get; set; }
    }
}
