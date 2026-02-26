using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Attendance
{
    public class OvertimeDTO
    {
    }
    public class AssignMultipleOvertimeRequest
    {
        public string EmployeeIds { get; set; }
        public string OvertimeData { get; set; }

    }

}
