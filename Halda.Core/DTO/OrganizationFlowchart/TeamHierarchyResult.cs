using Halda.Core.Models.Hierarchy;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.OrganizationFlowchart
{
    public class TeamHierarchyResult
    {
        public TeamHierarchy teamHierarchy{ get; set; }
        public EmployeeHierarchyResult employeeData{ get; set; }

    }

}
