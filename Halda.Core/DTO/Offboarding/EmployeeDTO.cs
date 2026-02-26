using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Offboarding
{
    public class EmployeeDTO
    {
        public string EmpId { get; set; }
        public string EmpReleaseId { get; set; }
        public string FullName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string EmployeeCode { get; set; }
        public string PhotoPath { get; set; }
    }
}
