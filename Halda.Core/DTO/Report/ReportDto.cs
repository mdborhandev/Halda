using Halda.Core.Models.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Report
{
    public class ReportDto
    {
        public string Id { get; set; }
        public string ReportName { get; set; }
        public string ReportLink { get; set; }
        public string GroupId { get; set; }
        public string ReportGroupName { get; set; }
        public bool InActive { get; set; }
        public bool IsNew { get; set; }
        public bool IsManagement { get; set; }
        public ReportCategory Category { get; set; }
        public string CustomValue { get; set; }
        public string ReportQuery { get; set; }
        public string Type { get; set; }
        public int? ParentId { get; set; }
        public bool IsArchive { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
