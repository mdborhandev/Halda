using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class AttendancePMSRecordDTO
    {
        public string emp_id { get; set; }
        public string employee_code { get; set; }
        public string employee_name { get; set; }
        public string department { get; set; }
        public string section { get; set; }
        public string designation { get; set; }
        public string employee_type { get; set; }
        public string join_date { get; set; }

        public int P { get; set; }
        public int W { get; set; }
        public int H { get; set; }
        public int A { get; set; }
        public int L { get; set; }
        public string lateduration { get; set; }        // "08:45"
        public int LV { get; set; }                      // Total leave days
        public string totalotduration { get; set; }      // "125:30"
        public int totalworkingdays { get; set; }        // P + L
        public string remarks { get; set; }
    }
}
