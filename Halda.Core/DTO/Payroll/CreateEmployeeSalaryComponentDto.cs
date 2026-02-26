namespace Halda.Core.DTO.Payroll
{
    public class EmployeeSalaryComponentDto
    {
        public string? Id { get; set; }
        public string EmployeeId { get; set; }
        public string SalaryComponentId { get; set; }
        public double Amount { get; set; }
        public DateTime InputDate { get; set; }
        public string? Remarks { get; set; }
    }
}
