using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class SubmittedAppraisalDto
    {
        public string? AppraisalCycleId { get; set; }
        public string? CycleName { get; set; }
        public string? CycleCode { get; set; }
        public string? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public AppraisalStatus? Status { get; set; }
        public DateTime? SubmissionDate { get; set; }
        public string? SubmissionDateFormatted { get; set; }
        public string? PhotoPath { get; set; }
    }

    public class EmployeeAppraisalSummaryDto
    {
        public string AppraisalCycleId { get; set; } = string.Empty;
        public string CycleName { get; set; } = string.Empty;

        // Employee Details
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;

        // Employee Final Score & Status
        public double? OverallAverageScore { get; set; }
        public AppraisalStatus? EmployeeStatus { get; set; }  // e.g., Finalized, Under Review, Not Started

        // List of Reviewers
        public List<ReviewerSummaryDto> Reviewers { get; set; } = new();
    }

    public class ReviewerSummaryDto
    {
        public string ReviewerId { get; set; } = string.Empty;
        public string ReviewerName { get; set; } = string.Empty;
        public string ReviewerEmployeeCode { get; set; } = string.Empty;

        public AppraisalStatus? Status { get; set; }  // Reviewer status for this employee
        public double? OverallAverageScore { get; set; }  // Only if submitted/finalized
    }


}
