using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Report
{
    public class ReportArchiveRequestDTO
    {
        public string Id { get; set; }
        public string? ReportId { get; set; }
        public string? ReportName { get; set; }
        public string? GroupId { get; set; }
        public string? CustomValueArchive { get; set; }
        public bool IsActive { get; set; }
    }
}
