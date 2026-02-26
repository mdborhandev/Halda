using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Setting_Configuration
{
    public class AttendanceAndLeaveSetup : BaseModel
    {
        public bool IsELAllowed { get; set; }
        public bool CountActiveDays { get; set; }
        public string? Eligibility { get; set; } ///FiscalYear, CalendarYear, CustomDays,Immediately;
        public int? CustomElDate { get; set; } 
        public string? ELEmployeeType { get; set; }////after confirmation, probation, fulltime, parttime, contract, etc;
        public int? ElTimeFrame { get; set; }
        public bool IsMLAllowed { get; set; }  
        public int? MlTimeFrame { get; set; }
        public bool? IsPaid { get; set; }
        public bool? IsFestiveBonusAllowed { get; set; }  // if true then festival bonuses will be provided during leave
        public bool IsHolidaysExcluded { get; set; } // if true then holidays will be excluded from continuous leave
        public bool IsOffdaysExcluded { get; set; } //if true then weekends will be excluded from continuous leave
        public bool AbsentBeforeAfter { get; set; } // if true then will be marked as absent if employee misses out the office on day before or after office
        public int ContinuousLateDays { get; set; }
        public int ContinuousAbsentDays { get; set; }
        public bool IsProcessed { get; set; } // if true then don't let the attendance statuses table be edited

    }

}
  