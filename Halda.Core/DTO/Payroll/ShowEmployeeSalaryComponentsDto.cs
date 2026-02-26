namespace Halda.Core.DTO.Payroll
{
    public class ShowEmployeeSalaryComponentsDto
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string ComponentType { get; set; }
        public double Amount { get; set; }
        public DateTime InputDate { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string DesignationName { get; set; }
        public string ComponentId { get; set; }
        public string ComponentName { get; set; }
        public string Remarks { get; set; }
    }

}
