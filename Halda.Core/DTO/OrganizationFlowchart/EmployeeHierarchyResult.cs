using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.OrganizationFlowchart
{
    public class EmployeeHierarchyResult
    {
        public string Id { get; set; }
        public string ParentEmployeeId { get; set; }
        public string Fullname { get; set; }
        public string? Gender { get; set; }
        public DateTime? JoinDate { get; set; }
        public string? EmployeeCode { get; set; }
        public string? JobTitle { get; set; }
        public string? PhotoPath { get; set; }

    }

}
