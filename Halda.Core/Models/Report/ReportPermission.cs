using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Report
{
    public class ReportPermission : BaseModel
    {
        [Required]
        public string? ReportId { get; set; }
        [Required]
        public string? EmployeeId { get; set; }

        [ForeignKey("ReportGroup")]
        public string? GroupId { get; set; }
        public virtual ReportGroupModel? ReportGroup { get; set; }
        public bool IsActive { get; set; }
    }
}
