namespace Halda.Core.DTO.Attendance
{
    public class LeaveBalanceSaveDTO
    {
        public int Year { get; set; }
        public List<LeaveBalanceUpdate>? LeaveBalanceUpdates { get; set; }
    }

    public class LeaveBalanceUpdate
    {
        public string? EmpId { get; set; }
        public string? EmployeeCode { get; set; }
        public Dictionary<string, LeaveBalanceDetail>? LeaveBalances { get; set; }
    }

    public class LeaveBalanceDetail
    {
        public string? DisplayName { get; set; }
        public decimal Value { get; set; }
    }
}
