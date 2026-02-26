using Halda.Core.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class AppraisalDocumentViewModel
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string AppraisalCycleId { get; set; }
        public string AppraisalCycleName { get; set; }
        public string DocumentName { get; set; }
        public string UserDocument { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string EmployeeComments { get; set; }
        public string CompanyId { get; set; }
        public string UserId { get; set; }
        public decimal? Empscore { get; set; }

        public DateTime DateAdded { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsDelete { get; set; }
    }

    public class AppraisalDocumentDto
    {
        public string AppraisalCycleId { get; set; }
        public string EmpId { get; set; }
        public List<DocumentDto> Documents { get; set; } = new List<DocumentDto>();
    }

    public class DocumentDto
    {
        public string Id { get; set; }
        public string DocumentName { get; set; }
        public string UserDocument { get; set; }
        public IFormFile UserDocumentFile { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string EmployeeComments { get; set; }
        public decimal? Empscore { get; set; }

    }
}
