using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Hierarchy
{
    public class OrganizationHierarchy : BaseModel
    {
        public string type { get; set; }
        public string recognizingid { get; set; }

        public string? parentid { get; set; } = "Root";

    }
}
