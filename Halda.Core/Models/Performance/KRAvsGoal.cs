using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{
    public class KRAvsGoal : BaseModel
    {
        public string? EmpId { get; set; }
        [ForeignKey("EmpId")]
        public Employee? Emp { get; set; }

        public string? KRAID { get; set; }
        public KRAEmp? KRA { get; set; }
        public string? GoalID { get; set; }
        public GoalEmp Goal { get; set; }
        public double? Weightage { get; set; }
        public double Progress { get; set; }
        public string? Remarks { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
    }

}
