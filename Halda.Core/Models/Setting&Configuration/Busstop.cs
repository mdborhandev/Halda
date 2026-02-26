using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Variable
{
    public class Busstop : BaseModel
    {
        public string? BusStopName { get; set; } 
        public string? Rate { get; set; }    
        public string? Remarks { get; set; }   
        public bool? IsInactive { get; set; }  
    }
}
