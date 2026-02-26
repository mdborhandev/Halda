namespace Halda.Core.Models.Variable
{
    public class Bankbranch : BaseModel
    {
        public string BranchName { get; set; } = string.Empty;
        public string? BranchCode { get; set; } = string.Empty;
        public string? SwiftCode { get; set; } = string.Empty;
        public string? RoutingNumber { get; set; } = string.Empty;
        public string? BranchAddress { get; set; } = string.Empty;
        public string? City { get; set; } = string.Empty;
        public string? Region { get; set; } = string.Empty;
        public string? PostalCode { get; set; } = string.Empty;
        public string? Country { get; set; } = string.Empty;
        public string BankId { get; set; }
        public Bank Bank { get; set; }
    }
}
