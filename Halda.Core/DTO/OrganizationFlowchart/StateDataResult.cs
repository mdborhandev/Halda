using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.OrganizationFlowchart
{
    public class StateBarDataResult
    {
        public string Category { get; set; }
        public int count { get; set; }
        public List<EmployeeStateData> Employess { get; set; } = new List<EmployeeStateData>();

    }
    public class EmployeeStateData
    {
        public string Id { get; set; }
        public string ParentEmployeeId { get; set; }
        public string Fullname { get; set; }
        public string Gender { get; set; }
        public string? StringData { get; set; } = null;
        public decimal? IntData { get; set; } = 0;
        public bool? BoolData { get; set; } = false;

    }
}
