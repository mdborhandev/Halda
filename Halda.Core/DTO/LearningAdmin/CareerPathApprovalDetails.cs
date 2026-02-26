using Halda.Core.Models.Learning;
using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.LearningAdmin
{
    public class CareerPathApprovalDetails
    {
        public CareerProgress CareerProgress { get; set; }
        public Paths Path { get; set; }
        public Employee Employee { get; set; }
        public string Designation { get; set; }
    }

}
