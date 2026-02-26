using Halda.Core.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO;

public class AUserDTO
{
    public string Id { get; set; }
    //public string CreatedByUserId { get; set; } // based on care panel
    public string UserName { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string? Phone { get; set; }
    public Role Role { get; set; }
    public string? Image { get; set; }

    public string? DeptId { get; set; }
    //public Department Department { get; set; }
    public string? ComId { get; set; }
    //public Company Company { get; set; }
}
public class UserUDto
{
    public string Id { get; set; } = string.Empty;
    public string Fullname { get; set; } = string.Empty;
    public string? ProfileImage { get; set; }

    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

}
public class UserCreateDto
{
    public string Id { get; set; } = string.Empty;
    public string? UserId { get; set; } 
    public string Fullname { get; set; } = string.Empty;
    public IFormFile? ProfileImage { get; set; } // For the uploaded image
    public string ProfileImagePath { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool EmailExists { get; set; } = false;
}