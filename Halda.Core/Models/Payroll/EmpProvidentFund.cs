using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Setting_Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Payroll
{
    public class EmpProvidentFund : BaseModel
    {
        public string EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public double Amount { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }
    }

    
    
}
