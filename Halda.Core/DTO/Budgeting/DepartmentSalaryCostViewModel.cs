namespace Halda.Core.DTO.Budgeting
{
    public class DepartmentSalaryCostViewModel
    {
        public string CompanyName { get; set; }
        public string DeptName { get; set; }
        public int ManpowerCurrent { get; set; }
        public decimal CurrentSalary { get; set; }
        public decimal MaximumSalary { get; set; }
        public decimal MinimumSalary { get; set; }
    }
}