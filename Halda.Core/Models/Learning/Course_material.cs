using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Learning
{
    public class CourseMaterial : BaseModel
    {
      

        public string Guid { get; set; }

        public int I_id { get; set; }

        public int Short_id { get; set; }

        public string Title { get; set; }

        public string Material_type { get; set; }

        public string Module_id { get; set; }

        public int Material_duration_in_minute { get; set; }

        public string Video_link { get; set; }

        public string File { get; set; }
    }
}
