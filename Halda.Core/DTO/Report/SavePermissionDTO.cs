using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Report
{
    public class SavePermissionDTO
    {
        public string ReportId { get; set; }
        public string GroupId { get; set; }
        public List<string> EmployeeIds { get; set; }
    }
}
