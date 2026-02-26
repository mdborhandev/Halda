using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Learning
{
    public class ExpertReview : BaseModel
    {
        public string employee_id { get; set; }
        public float rating { get; set; }
        public string course_id { get; set; }
        public string reviewText { get; set; }
    }
}