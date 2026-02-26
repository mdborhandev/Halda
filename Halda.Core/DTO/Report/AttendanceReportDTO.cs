using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Report
{
    public class AttendanceReportDTO
    {
        public string? reportType { get; set; }
        public string? fromDate { get; set; }
        public string? toDate { get; set; }
        public string? employeeCode { get; set; }
        public string? designation_id { get; set; }
        public string? section_id { get; set; }
        public string? floor_id { get; set; }
        public string? line_id { get; set; }
        public string? unit_id { get; set; }
        public string? department_id { get; set; }
        public string? shift_id { get; set; }
        public string? status { get; set; }
        public string? summaryType { get; set; }
        public string? appraisalcycleid { get; set; }
        public int moduleNumber { get; set; } = 0;
    }
}
