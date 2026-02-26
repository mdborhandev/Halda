using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Halda.Core.Models.System
{
    public class HelpLinkInfo : BaseModel
    {
        //public int Id { get; set; }
        public string? PageName { get; set; }
        public string? PageLink { get; set; }
        public string? PageInfo { get; set; }
        public string? PageKey { get; set; }
        public string? Description { get; set; }
        public string? PageUrl { get; set; }
        public string? VideoUrl { get; set; }
        
    }
}

