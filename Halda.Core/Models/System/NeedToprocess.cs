using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.System
{
    public class NeedToProcess:BaseModel
    {
        
        public DateTime DtDate { get; set; }
        public string EmpId { get; set; }=string.Empty;
        public Employee? Emp { get; set; }
        [StringLength(40)]
        public string Flag { get; set; } = string.Empty;
        public int FlagId { get; set; }
        public bool IsProcessed { get; set; }
    }
}
