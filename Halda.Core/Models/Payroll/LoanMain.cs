using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class LoanMain : BaseModel
    {
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }
        public string? LoanRequestId { get; set; }
        public LoanRequest? LoanRequest { get; set; }
        public string? LoanInstallmentId { get; set; }
        public List<LoanInstallment>? LoanInstallment { get; set; }
        public string? EmpSalComponentId { get; set; }
        public List<EmployeeSalaryComponent>? EmpSalComponent { get; set; }
        public string? SalarySetupId { get; set; }
        public List<SalarySetup>? SalarySetup { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ClosedOn { get; set; }
        public double? RemainingAmount { get; set; }
        public double? RepaidAmount { get; set; }
        public double? TotalLoan { get; set; }
        public int? InsNumber { get; set; }
    }
}
