using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Learning
{
    public class SupervisorReview : BaseModel
    {
     

        public string Guid { get; set; }

        public int L_id { get; set; }

        public int Short_id { get; set; }

        public string Supervisor_employee_id { get; set; }

        public string Learner_employee_id { get; set; }

        public string Course_id { get; set; }

        public string Review { get; set; }

        public string Decision { get; set; }
    }
}
