using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Onboarding
{
    public class EmpDocument : BaseModel
    {
        public string? DocumentName { get; set; }
        public bool IsRequired { get; set; }
        public string? DocumentPath { get; set; }
        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }

    public class EmpDocumentDto
    {
        public string? Id { get; set; } // ID of the document
        public string DocumentName { get; set; } // Document name
        public bool IsRequired { get; set; } // Whether the document is required
        public IFormFile? File { get; set; } // The file to be uploaded
        public string? DocumentPath { get; set; } // File path after upload
        public string? EmployeeId { get; set; } // The employee's ID
    }


    public class EmpDocumentViewModel
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string DocumentName { get; set; }
        public bool IsRequired { get; set; }
        public string? DocumentPath { get; set; }
    }

}
