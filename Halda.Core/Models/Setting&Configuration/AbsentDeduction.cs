using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Setting_Configuration
{
    public class AbsentDeduction:BaseModel
    {
        public string? EmpStatus { get; set; }
        public string? DeductionBasedon { get; set; }
        public string? DeductionBasedonColumn { get; set; }

    }

    public class LateDeduction : BaseModel
    {  
        public bool? IsLateDeduct { get; set; }
        public int? LateCountAsAbsent { get; set; }

    }


    
}
