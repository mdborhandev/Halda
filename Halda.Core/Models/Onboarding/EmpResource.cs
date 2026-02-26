using Halda.Core.Models.Variable;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Onboarding
{
    public class EmpResource : BaseModel
    {
        public string? ResourceName { get; set; }
        public string? Description { get; set; }
        public string? OnboardingTask { get; set; }
        public string? DocumentFilePath { get; set; }
        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }


    public class EmpResourceDto
    {
        public string? Id { get; set; }
        public string? ResourceName { get; set; }
        public string? Description { get; set; }
        public string? OnboardingTask { get; set; }
        public IFormFile? File { get; set; } // for file upload
        public string? DocumentFilePath { get; set; }
        public string? EmployeeId { get; set; }
    }


    public class EmployeeResourceViewModel
    {
        public string Id { get; set; }
        public string? EmployeeId { get; set; }
        public string? ResourceName { get; set; }
        public string? Description { get; set; }
        public string? OnboardingTask { get; set; }
        public string? DocumentFilePath { get; set; }
    }

}
