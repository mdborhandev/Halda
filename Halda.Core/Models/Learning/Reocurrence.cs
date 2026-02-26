using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Learning
{
    public class Reocurrence: BaseModel
    {
   

        public int EveryValue { get; set; }

        public string EveryUnit { get; set; }

        // "Wed,Thu,Fri" 
        public string? RepeatOn { get; set; }
        public string? RepeatDate { get; set; }
        public string? RepeatDay { get; set; }
        public int? Repeatvalue { get; set; }

        public DateTime StartFrom { get; set; }


        // End type: "never", "on", "after"
        public string EndType { get; set; }

        public DateTime OnDate { get; set; }

        public string AfterTimes { get; set; }

        public string Typefor { get; set; }
        public string RefId { get; set; }


    }
}