using Halda.Core.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class EmpSkillPerformanceViewModel
    {
        public string? Id { get; set; }
        public string? EmployeeId { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleName { get; set; }
        public string? SkillId { get; set; }
        public string? SkillName { get; set; }
        public string? AdminDocument { get; set; }
        public string? UserDocument { get; set; }
        public string? Applicable { get; set; }
        public string ApplicableText { get; set; }
        public decimal? Weightage { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string? AdminExpectation { get; set; }
        public string? AdminExpectationText { get; set; }
        public string? AdminComments { get; set; }
        public string? EmployeeOutcome { get; set; }
        public string? EmployeeOutcomeText { get; set; }
        public string? EmployeeComments { get; set; }
        public decimal? Empscore { get; set; }
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
        public bool? IsDelete { get; set; }
    }

    public class EmpSkillDto
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public List<SkillDto> Skills { get; set; } = new List<SkillDto>();
    }

    public class SkillDto
    {
        public string? Id { get; set; }
        public string? SkillId { get; set; }
        public string? SkillName { get; set; }
        public decimal? Weightage { get; set; }
        public string? AdminDocument { get; set; }
        public IFormFile? AdminDocumentFile { get; set; }
        public string? UserDocument { get; set; }
        public IFormFile? UserDocumentFile { get; set; }
        public string? Applicable { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string? AdminExpectation { get; set; }
        public string? AdminComments { get; set; }
        public string? EmployeeOutcome { get; set; }
        public string? EmployeeComments { get; set; }
        public decimal? Empscore { get; set; }

    }
}
