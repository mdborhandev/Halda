using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Setting_Configuration
{
    public class AttendanceBonusSetting:BaseModel
    {
        public string Condition1 { get; set; }
        public string? Condition2 { get; set; }
        public string? Condition3 { get; set; }
        public string? Condition4 { get; set; }
        public string? Condition5 { get; set; }
        public string? ConditionColumn { get; set; }
        public double BonusAmount { get; set; }
    }

   public class AttendanceBonusDeleteDTO
    {
        public string Id { get; set; }

    }
}
