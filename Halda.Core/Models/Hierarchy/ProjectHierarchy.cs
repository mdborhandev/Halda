using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Hierarchy
{
    public class ProjectHierarchy:BaseModel
    {
        public string projectname {get; set;}
        public string projectid { get; set; }
        public string? Modulename { get; set; }
        public string moduleid { get; set; }
        public string? employeeid { get; set; }
        public string? parentid { get; set;}
        public float estimation_duration {get; set;}
        public string estimation_duration_unit {get; set;}
        
    }
}
