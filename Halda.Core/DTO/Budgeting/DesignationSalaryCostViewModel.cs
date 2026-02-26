namespace Halda.Core.DTO.Budgeting
{
    public class DesignationSalaryCostViewModel
    {
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string DesigName { get; set; }
        public int ManpowerCurrent { get; set; }
        public decimal CurrentSalary { get; set; }
        public decimal MaximumSalary { get; set; }
        public decimal MinimumSalary { get; set; }
    }
}