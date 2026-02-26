using Halda.Core.Models.Variable;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{
    public class SkillTemplate : BaseModel
    {
        public string? DesignationID { get; set; }
        [ForeignKey("DesignationID")]
        public Designation? Designation { get; set; }

        public string? SkillId { get; set; }
        [ForeignKey("SkillId")]
        public SkillMaster? Skill { get; set; }

        public string? DocumentFilePath { get; set; }

        public string? Applicable { get; set; }
        public decimal? Weightage { get; set; }

        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }

        public string? AdminExpectation { get; set; }    // What admin expects (goal/target for the skill)
        public string? AdminComments { get; set; }       // Admin’s guidance or remarks

        public bool? IsActive { get; set; } = true; // For active/deactive status
        public string? FilePath { get; set; } // For file upload path
        public DateTime? ActivationDate { get; set; } // For template activation date
        public DateTime? DeactivationDate { get; set; } // For template deactivation date
        public string? TempDesc { get; set; } // Brief description of the template
        public string? StatusReason { get; set; } // Reason for activation/deactivation
    }


    public class SkillViewModel
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Applicable { get; set; }
        public decimal? Weightage { get; set; }
        public string? DocumentFilePath { get; set; }
        public string? DesignationId { get; set; }
        public string? DesignationName { get; set; }
    }
    public class SkillTemplateViewModel
    {
        public string Id { get; set; }
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public Designation? Designation { get; set; }
        public string? SkillId { get; set; }
        public SkillMaster? Skill { get; set; }
        public string? Name { get; set; }
        public string? DocumentFilePath { get; set; }
        public string? AdminExpectation { get; set; }    // What admin expects (goal/target for the skill)
        public string? AdminExpectationText { get; set; }

        public string? AdminComments { get; set; }       // Admin’s guidance or remarks
        public string? Applicable { get; set; }
        public string ApplicableText { get; set; }
        public decimal? Weightage { get; set; }
        public string? Type { get; set; }
        public string? Color { get; set; }
        public string? Description { get; set; }
    }

    public class SkillTemplateDto
    {
        public string? Id { get; set; }
        public string? SkillId { get; set; } // Only the ID is sent from the client
        public string? Name { get; set; }
        public string? Applicable { get; set; }
        public decimal? Weightage { get; set; }
        public IFormFile? File { get; set; }  // For file upload
        public string? DocumentFilePath { get; set; }  // To store the file path after uploading
        public string? DesignationId { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AdminExpectation { get; set; }    // What admin expects (goal/target for the skill)
        public string? AdminComments { get; set; }       // Admin’s guidance or remarks
    }

    public class DesignationSKILLTemplateViewModel
    {
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public List<SkillTemplateViewModel> SkillTemplate { get; set; }
    }
    public class SKILLListDTO
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
    }
    public class SaveSkillTemplatesModel
    {
        public List<SkillTemplateDto> skillTemplates { get; set; }
        public string mode { get; set; }
    }

    public class SkillTemplateRequest
    {
        public string? Id { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? SkillName { get; set; }
        public string? Applicable { get; set; }
        public decimal? Weightage { get; set; }
    }
}
