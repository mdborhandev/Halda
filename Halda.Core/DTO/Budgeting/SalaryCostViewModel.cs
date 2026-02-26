namespace Halda.Core.DTO.Budgeting
{
    public class SalaryCostViewModel
    {
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string DeptId { get; set; }
        public string DeptName { get; set; }
        public string DesigId { get; set; }
        public string DesigName { get; set; }
        public int ManpowerCurrent { get; set; }
        public double CurrentSalary { get; set; }
        public double MaximumSalary { get; set; }
        public double MinimumSalary { get; set; }
    }
}