using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.AttendanceTemp;

public partial class LeavesDev : BaseModel
{
    public string LeaveName { get; set; } = null!;

    public string? PlSalaryFormula { get; set; }

    public int LeavePerPeriod { get; set; }

    public bool EmployeePreApply { get; set; } = false;

    public int MaximumDay { get; set; }

    public bool FutureAdjustable { get; set; } = false;

    public float PercentageLeaveCarriedForward { get; set; }

    public bool AdminAssignToEmployee { get; set; } = false;

    public string? LeaveOptions { get; set; }

    public bool PaidTimeOff { get; set; } = false;

    public int WithinDays { get; set; }

    public int? MaximumHours { get; set; }

    public string? AllowedFor { get; set; }

    public string Color { get; set; } = null!;

    public string Definition { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public bool? Proportionately { get; set; } = false;

    public bool IsParentalType { get; set; } = false;

    public string EmployeeType { get; set; } = null!;

    public bool IsFullDay { get; set; } = false;

    public bool IsHalfDay { get; set; } = false;

    public bool IsHourly { get; set; } = false;

    public int? DaysForEligibility { get; set; }

    public bool EligibleAfterConfirmation { get; set; } = false;

    public int? ActiveDays { get; set; }

    public bool AutoAssignBalance { get; set; } = false;

    public bool CountActiveDays { get; set; } = false;

    public double? ElBalance { get; set; }

    public string? ElEmployeeType { get; set; }

    public double? ElFixedAmount { get; set; }

    public string? AttendanceStatuses { get; set; }

    public int? EligibilityTimeFrame { get; set; }

    public string? ElSalaryColumnFormula { get; set; }

    public string? ElSalaryFormula { get; set; }

    public string Gender { get; set; } = null!;

    public bool HasSeparatePayment { get; set; } = false;

    public bool IsAfterConfirmation { get; set; } = false;

    public bool IsElType { get; set; } = false;

    public bool IsFestiveBonusAllowed { get; set; } = false;

    public bool IsLieuType { get; set; } = false;

    public double? PlFixedAmount { get; set; }

    public string? PlSalaryColumnFormula { get; set; }

    public int? PlTimeFrame { get; set; }

    public string? EmployeeStatus { get; set; }

    public bool IsPaid { get; set; } = false;

    public int? ApplicableYearForEL { get; set; }

    public int? Balance1 { get; set; }

    public int? Balance2 { get; set; }

    public int? Balance3 { get; set; }

    public int? Balance4 { get; set; }

    public int? Balance5 { get; set; }

    public int? Balance6 { get; set; }

    public int? FromMonth1 { get; set; }

    public int? FromMonth2 { get; set; }

    public int? FromMonth3 { get; set; }

    public int? FromMonth4 { get; set; }

    public int? FromMonth5 { get; set; }

    public int? FromMonth6 { get; set; }

    public bool HasFixedFiscalYearCalculation { get; set; } = false;

    public bool IsFixedELPayment { get; set; } = false;

    public bool ProportionateELBalance { get; set; } = false;

    public int? ToMonth1 { get; set; }

    public int? ToMonth2 { get; set; }

    public int? ToMonth3 { get; set; }

    public int? ToMonth4 { get; set; }

    public int? ToMonth5 { get; set; }

    public int? ToMonth6 { get; set; }

    public bool IsFixedPLPayment { get; set; } = false;

    public bool AutoProbationBalance { get; set; } = false;

    public double? BalanceToAssign { get; set; }

    public bool CountMonthOnly { get; set; } = false;

    public bool HasProbationSetup { get; set; } = false;

    public int? LeavePerPeriod2 { get; set; }

    public int? ProbationDaysForEligibility { get; set; }

    public double? ProbationDaysPerBalance { get; set; }

    public bool Proportionately2 { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public bool? Prorated1 { get; set; } = false;

    public bool? Prorated2 { get; set; } = false;

    public bool? AdjustAfterConfirmation { get; set; } = false;

    public bool? ProratedAnnually1 { get; set; } = false;

    public bool? ProratedAnnually2 { get; set; } = false;

    public int? ActiveDays2 { get; set; }

    public double? ELBalance2 { get; set; }

    public double? PercentageLeaveCarriedForward2 { get; set; }

    public bool? CarryForward { get; set; } = false;

    public decimal? Ppb2 { get; set; }

    public decimal? Ppb1 { get; set; }

    public bool? CountMonthOnly2 { get; set; } = false;

    public int? DaysForEligibility2 { get; set; }

    public string? EligibleFrom { get; set; }

    public string? CalculateFromJoiningYear { get; set; }

    public string? CalculateBasedonProrated { get; set; }

    public decimal? ServiceDays { get; set; }

    public bool? CarryForward2 { get; set; } = false;
    public int? EligibilityTimeFrame2 { get; set; }
    public bool AppliesSickLeaveFormula { get; set; }
    public bool EncashmentAllowed { get; set; } = false;

    [Column(TypeName = "numeric(5,2)")]
    public decimal? MaxEncashableDays { get; set; } = 0;

}
