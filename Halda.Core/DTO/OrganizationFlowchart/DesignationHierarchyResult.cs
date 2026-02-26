using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.OrganizationFlowchart
{
    public class DesignationHierarchyResult
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string RecognizingId { get; set; }
        public string ParentId { get; set; }
        public string CompanyId { get; set; }
        public Designation Designation { get; set; }
    }

}
