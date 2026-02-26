using Halda.Core.Models.Variable;

namespace Halda.Core.DTO.Learning
{
    public class DepartmentWithDesignations
    {
        public Department Department { get; set; }
        public List<Designation> Designations { get; set; }
    }
}
