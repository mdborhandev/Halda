using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Learning
{
    public class EmployeeCourseModule : BaseModel
    {


        public string Employee_id { get; set; }

        public string Course_module_id { get; set; }

        public decimal Progress { get; set; }

        public string Certificate_file { get; set; }

        public float Final_assessment_result { get; set; }

        public decimal Rating { get; set; }

        public string Review { get; set; }

        public string Profile_link { get; set; }
    }
}
