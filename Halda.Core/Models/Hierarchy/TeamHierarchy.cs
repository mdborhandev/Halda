using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Hierarchy
{
    public class TeamHierarchy:BaseModel
    {
        public string team_name {  get; set; }
        public string employeeid { get; set; }
        public string role { get; set; }
        public string parentid { get; set; }
        public string project_name { get; set; }
    }
}
