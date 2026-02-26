using Halda.Core.Enums;

namespace GTR.Halda.Models.Dto
{
    public class LeaveModelDTO
    {
        public string? Id { get; set; }
        public DateTime? InputDate { get; set; }
        public double TotalDays { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string? Remarks { get; set; } = string.Empty;
        public string? Option { get; set; } = string.Empty;
        public Status? LeaveStatus { get; set; }

        public string? AttachDocument { get; set; } // Path or URL to retrieve the document
   //   public IFormFile? Attach { get; set; } // For uploading the document as IFormFile
        public string? DeskLookByEmployeeId { get; set; }

        public string? EmployeeId { get; set; } = string.Empty;
        public string? LeaveTypeId { get; set; } = string.Empty;
        public string? LeaveName { get; set; }
        public string? DesignationName { get; set; }
        public string? UpdateByUserId { get; set; }
        public string? CompanyId { get; set; }
        public string? ApprovedBy { get; set; }
        public string? UserId { get; set; }
        public bool? isDelete = false;
    }


}
