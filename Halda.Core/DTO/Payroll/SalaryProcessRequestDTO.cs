using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class SalaryProcessRequestDTO
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? ProcessDate { get; set; }
        public List<ChecklistCategory> ChecklistStatuses { get; set; } = new List<ChecklistCategory>();
    }

    public class ChecklistCategory
    {
        public string? CategoryName { get; set; }
        public List<Milestone> Milestones { get; set; } = new List<Milestone>();
    }

    public class Milestone
    {
        public string? MilestoneName { get; set; }
        public string? MilestoneId { get; set; }
        public Status Status { get; set; }
    }


}
