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
    public class EmpAttendanceBonus:BaseModel
    {
        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public string? AttendanceBonusId { get; set; }
        [ForeignKey("AttendanceBonusId")]
        public AttendanceBonusSetting? AttendanceBonus { get; set; }

        public DateOnly? EffectiveDate { get; set; }
        public string? Reference { get; set; }
    }

    // Request model
    public class AssignMultipleBonusRequest
    {
        public List<string> BonusIds { get; set; }
        public List<string> EmployeeIds { get; set; }
        public DateOnly EffectiveDate { get; set; }
    }
}
