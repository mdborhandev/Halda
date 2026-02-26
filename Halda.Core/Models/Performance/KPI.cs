using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{
    public class KPIMaster : BaseModel
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        public string? Description { get; set; }

        public bool? IsActive { get; set; } = true;

    }

    public class KPITemplate : BaseModel
    {
        [Required]
        public string? KPIId { get; set; }      

        [ForeignKey("KPIId")]
        public KPIMaster? KPI { get; set; }


        public string? KRAId { get; set; }    
        
        [ForeignKey("KRAId")]
        public KRAMaster? KRA { get; set; }
        public string? DesignationId { get; set; }
        [MaxLength(50)]
        public string? Unit { get; set; } // %, Number, Hours, etc.


        [ForeignKey("DesignationId")]
        public Designation? Designation { get; set; }

        public decimal? Weightage { get; set; } = 0;

        public decimal? DefaultTarget { get; set; } = 0;

        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public string? AdminDocument { get; set; }
        public string? AdminComments { get; set; }

        public bool? IsActive { get; set; } = true; // For active/deactive status
        public string? FilePath { get; set; } // For file upload path
        public DateTime? ActivationDate { get; set; } // For template activation date
        public DateTime? DeactivationDate { get; set; } // For template deactivation date
        public string? TempDesc { get; set; } // Brief description of the template
        public string? StatusReason { get; set; } // Reason for activation/deactivation

    }

  
    public class KPIViewModel
    {
        public string? Id { get; set; }
        public string? KPIId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Unit { get; set; }
        public decimal? Weightage { get; set; }
        public decimal? DefaultTarget { get; set; }
        public string? DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public string? KRAId { get; set; }
        public string? KRAName { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleName { get; set; }
    }

    public class KPIListDTO
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
    }

    public class EmpKPIDto
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public List<KPIDto> KPIs { get; set; } = new List<KPIDto>();
    }

    public class KPIDto
    {
        public string? Id { get; set; }
        public string? KpiId { get; set; }
        public string? KpiName { get; set; }
        public string? KraId { get; set; }
        public string? KraName { get; set; }
        public string? Unit { get; set; }
        public decimal? Weightage { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? ActualValue { get; set; }
        public string? EmployeeComments { get; set; }
        public string? UserDocument { get; set; }
        public IFormFile? UserDocumentFile { get; set; }
        public string? AdminDocument { get; set; }
        public string? AdminComments { get; set; }
        public decimal? AchievementPercentage { get; set; } // (Actual / Target) * 100
        public IFormFile? AdminDocumentFile { get; set; }
        public AppraisalStatus? CompletionStatus { get; set; }
        public decimal? Empscore { get; set; }

    }


    public class KPITemplateRequest
    {
        public string? Id { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? KPIName { get; set; }
        public string? KRAName { get; set; }
        public string? Unit { get; set; }
        public decimal? Weightage { get; set; }
        public decimal? DefaultTarget { get; set; }
    }
}
