
using Halda.Core.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

public class EmpExpense : BaseModel
{
    public string? EmployeeId { get; set; }

    public string? Title { get; set; }
    public DateTime? Date { get; set; }
    public string? Amount { get; set; }
    public string? ImagePath { get; set; }
    [NotMapped]
    public IFormFile? Image { get; set; }

    public bool? IsApproval { get; set; }
}