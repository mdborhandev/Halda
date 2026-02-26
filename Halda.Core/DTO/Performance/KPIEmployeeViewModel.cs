using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class KPIEmployeeViewModel
    {
        public string? Id { get; set; }
        public string? EmployeeId { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? KPIId { get; set; }
        public string? KPIName { get; set; }
        public string? KRAId { get; set; }
        public string? KRAName { get; set; }
        public string? Unit { get; set; } // %, Number, Hours, etc.
        public decimal? Weightage { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? ActualValue { get; set; }
        public string? EmployeeComments { get; set; }
        public decimal? AchievementPercentage { get; set; }
        public string? AdminComments { get; set; }
        public string? UserDocument { get; set; }
        public string? AdminDocument { get; set; }
        public AppraisalStatus? CompletionStatus { get; set; }
        public decimal? Empscore { get; set; }

    }
}
