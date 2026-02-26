using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Enums
{
    public enum SettlementProcessType
    {
        Base = 0,
        GrossSalary = 1
    }

    public enum SettlementTypeByCompany
    {
        ProcessWithSalary = 0,
        ProcessWithoutSalary = 1
    }

    public enum PerDayRatePolicy
    {
        ReleaseMonthWise = 0,
        Fixed30Days = 1
    }

    public enum SalaryType
    {
        Gross = 0,
        Basic = 1,
        Net = 2
    }
}