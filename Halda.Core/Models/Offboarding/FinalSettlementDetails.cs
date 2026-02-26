using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Offboarding
{
    public class FinalSettlementDetails : BaseModel
    {
        public FinalSettlement? FinalSettlement { get; set; }
        public string? TemplateName { get; set; }
        public string? Purpose { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public bool IsActive { get; set; }
        public string? Remarks { get; set; }
        public string? Attachments { get; set; }
    }
}
