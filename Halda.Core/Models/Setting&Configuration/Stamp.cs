using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Variable
{
    public class Stamp : BaseModel
    {
        public string StampName { get; set; } = string.Empty;
        public decimal? SalaryRangeFrom { get; set; } // Salary range start value
        public decimal? SalaryRangeTo { get; set; } // Salary range end value
        public bool? IsStampActive { get; set; } // Indicates if the stamp is active or not

        public PaymodeType? PaymodeType { get; set; }
    }

    public enum PaymodeType
    {
        Cash = 0,
        Bank = 1,
        MobileBanking = 2,
        BankCash = 3,
        CreditCard = 4
    }

}
