using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Offboarding
{
    public class ExitInterviewTemplateDetails : BaseModel
    {
        public ExitInterviewTemplate? ExitInterviewTemplate { get; set; }
        public string DesignationId { get; set; }
        public Designation? Designation { get; set; }
        public string? Purpose { get; set; }
        public DateTime? EffectiveDate { get; set; } 
        public bool IsActive { get; set; }
        public string? Remarks { get; set; }
        public string? Attachments { get; set; }
    }
}
