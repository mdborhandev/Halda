using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO.Offboarding
{
    // Updated DTO
    public class ResignRequestDTO
    {
        public string Id { get; set; } = string.Empty;
        public string EmployeeId { get; set; }
        public string? EmployeeCode { get; set; } = string.Empty;
        public string EmpId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string PrimaryMNo { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string DesignationId { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string PhotoPath { get; set; } = string.Empty;
        [Required]
        public DateTime ResignDate { get; set; }
        [Required]
        public DateTime LastWorkDay { get; set; }
        [Required]
        [StringLength(50)]
        public string ResignationReason { get; set; }
        public string Email { get; set; } = string.Empty;
        public string ResignLetter { get; set; } = string.Empty; // Will store concatenated file paths
        public string DocumentPath { get; set; } = string.Empty; // Will store concatenated file paths
        public string Status { get; set; } = string.Empty;

        // Updated to support multiple files
        public List<IFormFile>? ResignLetterFiles { get; set; } = new List<IFormFile>();
        public List<IFormFile>? SupportingDocumentFiles { get; set; } = new List<IFormFile>();

        // Add these properties to handle existing file paths
        public string ExistingResignLetter { get; set; }
        public string ExistingDocumentPath { get; set; }

        public string RemovedResignLetterFiles { get; set; }
        public string RemovedSupportingDocuments { get; set; }
    }

    public class OffboardingDocumentUploadDTO
    {
        public string EmployeeId { get; set; }
        public string DocumentType { get; set; }
        public DateTime PayDate { get; set; }
        public string FilePath { get; set; }
    }

    public class OffboardingEmployeeDocumentDTO
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string DocumentType { get; set; }
        public string FilePath { get; set; }
        public DateTime PayDate { get; set; }
        public DateTime UploadDate { get; set; }
    }

    public class SaveDocumentsRequest
    {
        public string EmployeeId { get; set; }
        public List<DocumentInfo> Documents { get; set; }
    }

    public class DocumentInfo
    {
        public string DocumentType { get; set; }
        public string FilePath { get; set; }
        public DateTime PayDate { get; set; }
    }

    public class ResignRequestDetailsDTO
    {
        public string Id { get; set; } = string.Empty;
        public string? EmployeeCode { get; set; } = string.Empty;
        public string EmpId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string PrimaryMNo { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string DesignationId { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string UnitId { get; set; } = string.Empty;
        public string Line { get; set; } = string.Empty;
        public string LineId { get; set; } = string.Empty;
        public string Floor { get; set; } = string.Empty;
        public string FloorId { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string PhotoPath { get; set; } = string.Empty;
        public DateTime ResignDate { get; set; }
        public DateTime LastWorkDay { get; set; }
        public string? FormattedResignDate { get; set; }
        public string? FormattedLastWorkDay { get; set; }
        public string ResignationReason { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Add these properties for concatenated file paths
        public string ResignLetter { get; set; } = string.Empty; // Concatenated file paths
        public string DocumentPath { get; set; } = string.Empty; // Concatenated file paths

        // Lists of file paths
        public List<string> ResignLetters { get; set; } = new List<string>();
        public List<string> SupportingDocuments { get; set; } = new List<string>();
        public DateTime SubmitDate { get; set; }
        public string? FormattedSubmitDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public string Remarks { get; set; }
        public List<int> PendingLevels { get; set; } = new List<int>();
    }

    public class ResignRequestUploadDto
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? ResignDate { get; set; }
        public DateTime? SubmitDate { get; set; }
        public DateTime? LastWorkDay { get; set; }
        public string ResignationReason { get; set; }
        public string Email { get; set; }
    }

    // DTO class for the request
    public class UpdateNoticePeriodDto
    {
        public int NoticePeriod { get; set; }
    }
}