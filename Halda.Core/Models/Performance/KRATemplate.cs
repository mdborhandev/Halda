using Halda.Core.Models.Variable;

using Microsoft.AspNetCore.Http;

using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{
    public class KRATemplate : BaseModel
    {
        public string? DesignationId { get; set; }
        [ForeignKey("DesignationId")]
        public Designation? Designation { get; set; }

        public string? KRAId { get; set; }
        [ForeignKey("KRAId")]
        public KRAMaster? KRA { get; set; }
        public decimal? Weightage { get; set; }

        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public string? AdminDocument { get; set; }
        public string? AdminExpectation { get; set; } // What admin defined as the goal for this KRA
        public bool? IsActive { get; set; } = true; // For active/deactive status
        public string? FilePath { get; set; } // For file upload path
        public DateTime? ActivationDate { get; set; } // For template activation date
        public DateTime? DeactivationDate { get; set; } // For template deactivation date
        public string? TempDesc { get; set; } // Brief description of the template
        public string? StatusReason { get; set; } // Reason for activation/deactivation
    }
    public class KRAViewModel
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public decimal? Weightage { get; set; }
        public string? DesignationId { get; set; }
        public string? DesignationName { get; set; }
    }



    public class KRAListDTO
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
    }

    public class KRATemplateRequest
    {
        public string Id { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public string KRAName { get; set; }
        public decimal Weightage { get; set; }
        public string DepartmentId { get; set; }
        public string DesignationId { get; set; }
        public string KRAId { get; set; }
        public string CompanyId { get; set; }
        public string UserId { get; set; }
    }

}


