using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Attendance
{
    public class OvertimeSettings: BaseModel
    {
        public bool IsMinute { get; set; }
        public int? GraceFrom { get; set; }
        public int? GraceTo { get; set; }
        public bool? IsManual { get; set; }
        public int? FromTime1 { get; set; }
        public int? ToTime1 { get; set; }
        public float? OtTime1 { get; set; }
        public int? FromTime2 { get; set; }
        public int? ToTime2 { get; set; }
        public float? OtTime2 { get; set; }
        public int? FromTime3 { get; set; }
        public int? ToTime3 { get; set; }
        public float? OtTime3 { get; set; }
        public int? FromTime4 { get; set; }
        public int? ToTime4 { get; set; }
        public float? OtTime4 { get; set; }
        public int? FromTime5 { get; set; }
        public int? ToTime5 { get; set; }
        public float? OtTime5 { get; set; }
        public bool? IsFixed { get; set; }
        public double ? OtAmount { get; set; }
        public string? OtFormula { get; set; }    
        public string? OtColumnFormula { get; set; } 
        public int? OtStart { get; set; }

    }
}
