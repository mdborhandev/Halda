using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{
    public class ProductionTemplate : BaseModel
    {
        [Required]
        public string DesignationID { get; set; }
        public string? ProductionItem { get; set; }
        public string? UnitType { get; set; }
        [Range(0, 100)]
        public decimal Weightage { get; set; }

        public int? TargetUnits { get; set; }
        public decimal? TargetEfficiency { get; set; }
        public int? UnitsProduced { get; set; }
        public decimal? EfficiencyRate { get; set; }

        public string? Remarks { get; set; }
        public string? AdminDocuments { get; set; }


        public string? AppraisalCycleID { get; set; }

        [ForeignKey("DesignationID")]
        public Designation? Designation { get; set; }

        [ForeignKey("AppraisalCycleID")]
        public AppraisalCycle? AppraisalCycle { get; set; }



        public bool? IsActive { get; set; } = true; // For active/deactive status
        public string? FilePath { get; set; } // For file upload path
        public DateTime? ActivationDate { get; set; } // For template activation date
        public DateTime? DeactivationDate { get; set; } // For template deactivation date
        public string? TempDesc { get; set; } // Brief description of the template
        public string? StatusReason { get; set; } // Reason for activation/deactivation

    }

    

    public class ProductionTemplateRequest
    {
        public string? Id { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? ProductionItem { get; set; }
        public string? UnitType { get; set; }
        public decimal? Weightage { get; set; }
        public int? TargetUnits { get; set; }
        public decimal? TargetEfficiency { get; set; }
        public int? UnitsProduced { get; set; }
        public decimal? EfficiencyRate { get; set; }
        public string? Remarks { get; set; }
    }

}
