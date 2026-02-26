namespace Halda.Core.Models.Variable
{
    public class Bank : BaseModel
    {
        public string BankName { get; set; } = string.Empty;
        public string? BankCode { get; set; } = string.Empty;
        public string? BankAddress { get; set; } = string.Empty;
    }
}
