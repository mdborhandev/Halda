using Halda.Core.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Onboarding
{
    public class EmpContactInfo : BaseModel
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Occupation { get; set; } = string.Empty;
        public DateOnly DoB { get; set; }
        public string Relationship { get; set; } = string.Empty;
        public bool Alive { get; set; }
        public int Age { get; set; }
        public string? PhotoPath { get; set; }
        public string? AttachmentPath { get; set; }
        public string? PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public bool IsPrimaryNominee { get; set; } = false;
        public bool IsNominee { get; set; } = false;
        public bool IsEmergencyContact { get; set; } = false;
        public bool IsPrimaryEmergencyContact { get; set; } = false;
        public string EmployeeId { get; set; } = string.Empty; // Foreign key to Employee
        public Employee? Employee { get; set; }
    }


    public class EmpContactInfoDto
    {
        public string? Id { get; set; }
        public string CompanyId { get; set; } = string.Empty; // Foreign key to Company
        public string UserId { get; set; } = string.Empty; // Foreign key to User
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Occupation { get; set; } = string.Empty;
        public DateOnly DoB { get; set; }
        public string Relationship { get; set; } = string.Empty;
        public bool Alive { get; set; }
        public int Age { get; set; }
        public IFormFile? Photo { get; set; } // File for profile picture
        public IFormFile? Attachment { get; set; } 
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsPrimaryNominee { get; set; } = false;
        public bool IsNominee { get; set; } = false;
        public bool IsEmergencyContact { get; set; } = false;
        public bool IsPrimaryEmergencyContact { get; set; } = false;
        public string EmployeeId { get; set; } = string.Empty; // Foreign key to Employee
    }

}
