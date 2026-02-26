namespace Halda.Core.DTO.Budgeting
{
    public class EmpSalaryViewModel
    {
        public string? CompanyName { get; set; }
        public string CompanyId { get; set; }
        public string? EmployeeName { get; set; }
        public string? DeptId { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesgId { get; set; }
        public string? DesignationName { get; set; }
        public double BaseSalary { get; set; }
        public double MaxSalary { get; set; }
        public double MinSalary { get; set; }
    }
}
