using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Enums
{
    public enum LoanPeriod
    {
        Monthly = 0,
        Weekly = 1,
        Quartarly = 2
    }
    public enum CalculationType
    {
        Amount = 0,
        Formula = 1
    }
    public enum LoanTypes
    {
        FixedType = 0,
        Variable = 1,
        Specialrate = 2
    }
    public enum Compound
    {
        Monthly = 0,
        Manually = 1
    }
    public enum Payback
    {
        EveryMonth = 0,
        EveryThreeMonths = 1,
        EverySixMonths = 2
    }
    public enum InsPaymentMethod
    {
        WithSalary = 0,
        WithoutSalary = 1
    }
    public enum InterestType
    {
        FixedAmount = 0,
        Previous = 1
    }
    public enum InterestInputType
    {
        Rate = 0,    // Percentage (%) - displays as "Interest Rate"
        Amount = 1   // Fixed Amount - displays as "Interest Amount"
    }
    public enum PermissionEditOptions
    {
        LoanAmount = 0,
        Installment = 1,
        Both = 2
    }

    public enum LoanPolicy
    {
        Logically = 0,
        Manually = 1
    }
}
