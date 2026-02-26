using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Onboarding
{
    public class EmployeeDocument : BaseModel
    {
        public string? Type { get; set; }
        public string? DocPath { get; set; }
        public string? Declaration { get; set; }
   
        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public string? SharedById { get; set; } 

        [ForeignKey("SharedById")]
        public Employee? SharedBy { get; set; }

        public List<string>? SharedWith { get; set; } 

        public string? OriginalDocumentId { get; set; }
    }

}
