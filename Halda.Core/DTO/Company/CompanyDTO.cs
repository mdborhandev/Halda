
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO
{
    public class CompanyDTO
    {
        public string? Id { get; set; }
        public string? ComId { get; set; }
        public string? CompanyName { get; set; }

        [EmailAddress]
        public string? comEmail { get; set; }
        public string? comPhone { get; set; }
        public bool? IsInActive { get; set; }
        public String? comWeb { get; set; }
        public String? PrimaryAddress { get; set; }
        public UserDTO? User { get; set; }
        public IFormFile? CompanyLogoFile { get; set; }
        public string? CompanyLogoImagePath { get; set; }
        public byte[]? ComLogo { get; set; }
        public string? EmployeeSize { get; set; }
        public string? CompanyType { get; set; }
    }


    //     public class CompanyAppDTO
    // {
    //     public string? Id { get; set; }
    //     public string ?ComId { get; set; }
    //     public string? Name { get; set; }

    //     [EmailAddress]
    //     public string? Email { get; set; }
    //     public IFormFile? CompanyLogoFile { get; set; }
    //     public byte[] ?ComLogo { get; set; }
    // }
}
