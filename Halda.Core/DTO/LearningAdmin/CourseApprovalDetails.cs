using Halda.Core.Models.Learning;
using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.LearningAdmin
{
    public class CourseApprovalDetails
    {
        public EmployeeCourse EmployeeCourse { get; set; }
        public Employee Employee { get; set; }
        public Course Course { get; set; }
        public string Designation { get; set; }
    }
}
