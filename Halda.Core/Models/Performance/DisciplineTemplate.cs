using Halda.Core.Enums;
using Halda.Core.Models.Variable;

using Microsoft.AspNetCore.Http;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{
    public class DisciplineTemplate : BaseModel
    {
        [Required]
        public string DesignationID { get; set; }
        [Required]
        public string DisciplineName { get; set; }

        [Range(0, 100)]
        public decimal? Weightage { get; set; }
        public string? AdminDocument { get; set; }

        public string? AppraisalCycleID { get; set; }

        [ForeignKey("AppraisalCycleID")]
        public AppraisalCycle? AppraisalCycle { get; set; }

        [ForeignKey("DesignationID")]
        public Designation? Designation { get; set; }

        public string? AdminExpectation { get; set; }  // What admin expects from the employee (discipline-wise)
        public bool? IsActive { get; set; } = true; // For active/deactive status
        public string? FilePath { get; set; } // For file upload path
        public DateTime? ActivationDate { get; set; } // For template activation date
        public DateTime? DeactivationDate { get; set; } // For template deactivation date
        public string? TempDesc { get; set; } // Brief description of the template
        public string? StatusReason { get; set; } // Reason for activation/deactivation

    }

   

    public class DisciplineEmployeeViewModel
    {
        public string? Id { get; set; }
        public string? EmployeeId { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleName { get; set; }
        public string? DisciplineName { get; set; }
        public decimal Weightage { get; set; } // Non-nullable to match frontend validation
        public string? AdminDocument { get; set; }
        public string? UserDocument { get; set; }
        public string? EmployeeComments { get; set; }
        public string? AdminExpectation { get; set; }
        public string? EmployeeResponse { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }

        public string AdminExpectationText { get; set; }
    }

    public class DisciplineEmployeeDto
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public List<DisciplineEmployeeItemDto> Disciplines { get; set; } = new List<DisciplineEmployeeItemDto>();
    }

    public class DisciplineEmployeeItemDto
    {
        public string? Id { get; set; }
        public string? DisciplineName { get; set; }
        public decimal Weightage { get; set; } // Non-nullable to match frontend validation
        public string? AdminDocument { get; set; }
        public IFormFile? AdminDocumentFile { get; set; }
        public string? UserDocument { get; set; }
        public IFormFile? UserDocumentFile { get; set; }
        public string? EmployeeComments { get; set; }
        public string? AdminExpectation { get; set; }
        public string? EmployeeResponse { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }

    }

    public class DisciplineTemplateRequest
    {
        public string? Id { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? DisciplineName { get; set; }
        public decimal? Weightage { get; set; }
    }
}
