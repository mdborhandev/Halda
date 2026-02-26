using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Variable
{
    public class Department : BaseModel
    {

        [StringLength(100)]
        public string DeptName { get; set; } = string.Empty;

        [Display(Name = "Department Code")]
        public string? DeptCode { get; set; }

        [StringLength(100)]
        public string? LocalName { get; set; }
        public int Order { get; set; } = 0;
        public string? Description { get; set; }
        public string? Email { get; set; }

        public string? DeptHodId { get; set; }
        public string? ParentDepartmentId { get; set; }
        public bool? IsRoot { get; set; }
    }

    public class DepartmentListDTO
    {
        public string Id { get; set; }
        public string DeptName { get; set; }
        public string? DeptCode { get; set; }
        public string? LocalName { get; set; }
        public int Order { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? DeptHodId { get; set; }
        public string? ParentDepartmentId { get; set; }

        public string? DeptHodName { get; set; }
        public string? ParentDepartmentName { get; set; }
        public bool? IsRoot { get; set; }
    }


}
