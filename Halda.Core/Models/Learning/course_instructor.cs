using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Learning
{
    public class CourseInstructor : BaseModel
    {
 

        public string Guid { get; set; }

        public int L_id { get; set; }

        public int Short_id { get; set; }

        public string Course_id { get; set; }

        public string Instructor_id { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public string Type { get; set; }
        public string ProfileLink { get; set; }
    }
}
