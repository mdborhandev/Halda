using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Report
{
    public class ReportArchive : BaseModel
    {
        [Required]
        public string? ReportId { get; set; }
        [Required]
        public string? ReportName { get; set; }

        [ForeignKey("ReportGroup")]
        public string? GroupId { get; set; }
        public virtual ReportGroupModel? ReportGroup { get; set; }
        public string? CustomValueArchive { get; set; }

       // public string? ReportLink { get; set; }
        public bool IsActive { get; set; }
    }
}
