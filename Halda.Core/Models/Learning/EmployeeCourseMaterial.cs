using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Learning
{
    public class EmployeeCourseMaterial : BaseModel
    {
       
        public string Guid { get; set; }

        public int L_id { get; set; }

        public int Short_id { get; set; }

        public string Employee_id { get; set; }

        public string Material_id { get; set; }

        public string Type { get; set; }

        public float Grade { get; set; }

        public bool Status { get; set; }

        public string Reviews { get; set; }
    }
}
