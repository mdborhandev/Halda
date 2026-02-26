using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{



    public class KRAEmployeeViewModel
    {
        public string? Id { get; set; }
        public string? EmployeeId { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? KraId { get; set; } // Added
        public string? KraName { get; set; } // Renamed from TaskName
        public decimal? Weightage { get; set; }
        public string? AdminDocument { get; set; }
        public string? UserDocument { get; set; }
        public string? EmployeeRemarks { get; set; } // Added
        public string? EmployeeOutcome { get; set; } // Added
        public string? EmployeeOutcomeText { get; set; } // Added
        public string? AdminExpectation { get; set; } // Added
        public string? AdminExpectationText { get; set; } // Added
        public AppraisalStatus? CompletionStatus { get; set; } // Added
        public decimal? Empscore { get; set; }
    }

    public class EmpKRADto
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public List<KRADto> KRAs { get; set; } = new List<KRADto>();
    }

    public class KRADto
    {
        public string? Id { get; set; }
        public string? KraId { get; set; }
        public string? KraName { get; set; }
        public decimal? Weightage { get; set; }
        public AppraisalStatus? CompletionStatus { get; set; }
        public string? AdminDocument { get; set; }
        public IFormFile AdminDocumentFile { get; set; }
        public string? AdminExpectation { get; set; }
        public string? EmployeeOutcome { get; set; }
        public string? EmployeeRemarks { get; set; }
        public string? UserDocument { get; set; }
        public IFormFile UserDocumentFile { get; set; }
        public decimal? Empscore { get; set; }

    }
}
