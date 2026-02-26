namespace Halda.Core.DTO.Payroll
{
    public class LoanRequestDetailsDTO
    {
        public string Id { get; set; }
        public string EmpId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string DesignationId { get; set; }
        public string DepartmentId { get; set; }
        public string UnitId { get; set; }
        public string LineId { get; set; }
        public string FloorId { get; set; }
        public string PhotoPath { get; set; }
        public decimal TotalLoan { get; set; }
        public int Installments { get; set; }
        public string LoanType { get; set; }
        public DateTime? StartDate { get; set; }
        public string Remarks { get; set; }
        public DateTime? EndDate { get; set; }
        public string? FormattedStartDate { get; set; }
        public string? FormattedEndDate { get; set; }
        public int Payback { get; set; }
        public string Status { get; set; }
        public int InsPaymentMethod { get; set; }
        public List<string> Documents { get; set; } = new List<string>();
    }
}
