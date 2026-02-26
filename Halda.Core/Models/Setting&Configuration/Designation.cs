using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Variable
{
    public class Designation : BaseModel
    {
        [StringLength(100)]
        public string DesigName { get; set; } = string.Empty;

        [Display(Name = "Designation Code")]
        public string? DesigCode { get; set; }

        [StringLength(100)]
        public string? LocalName { get; set; }

        public int Order { get; set; } = 0;

        public string? DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        public string? GradeId { get; set; }
        [ForeignKey("GradeId")]
        public Grade? Grade { get; set; }

        public string? ParentDesignationId { get; set; }

        public string? MaxEmployee { get; set; }
        public bool? IsRoot { get; set; }
    }

    public class DesignationListDTO
    {
        public string Id { get; set; }
        public string DesigName { get; set; }
        public string? DesigCode { get; set; }
        public string? LocalName { get; set; }
        public int Order { get; set; }
        public string? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? GradeId { get; set; }
        public string? GradeName { get; set; }
        public string? ParentDesignationId { get; set; }
        public string? ParentDesignationName { get; set; }
        public bool? IsRoot { get; set; }
    }

}
