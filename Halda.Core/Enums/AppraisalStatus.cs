using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Enums
{
    public enum AppraisalStatus
    {
        NotStarted = 0,    // For processes that haven't begun (e.g., AppraisalCycleEmployee SelfReviewStatus)
        Started = 1,       // For appraisal cycles that are in the planning phase
        Active = 2,        // For active appraisal cycles, documents, or attendance records
        Draft = 3,         // For employee submissions in progress (e.g., AppraisalCycleEmployee)
        Completed = 4,     // For employee submissions completed but not yet reviewed
        UnderReview = 5,   // For appraisal cycles or employee submissions under review
        Reviewed = 6,      // For employee submissions that have been reviewed
        Finalized = 7,     // For completed appraisal cycles or employee appraisals
        Archived = 8,      // For appraisal cycles or documents that are archived
        Pending = 9,       // For documents or records awaiting approval
        Approved = 10,     // For documents or records that are approved
        Rejected = 11,      // For documents or records that are rejected
        NeedsExtension = 12 // For appraisal cycles that have expired and need extension
    }
}
