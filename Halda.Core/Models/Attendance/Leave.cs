namespace Halda.Core.Models.Attendance
{

    /// <summary>
    /// To understand the leave model, please read the comments provided with every variables:
    /// Also let me know if you have got some help from this here: abdullahabrar491@gmail.com. If you find this approach of comments helpful please do practice..
    /// </summary>
    public class Leave : BaseModel
    {
        /// General leave types
        public string LeaveName { get; set; } = string.Empty; /// the name of the leave, i.e. Sick Leave, Casual Leave, etc.
        public string EmployeeType { get; set; } = string.Empty; ///should be dynamic from company-wise employeetypes
        public string? EmployeeStatus { get; set; } = string.Empty; /// This is for Employee Statuses , will be handled like employee type
        public string DisplayName { get; set; } = string.Empty; /// this is the short name that will be displayed on other pages instead of the full name. i.e. Sick Leave will be shown as SL or as per user preferences.
        public string Definition { get; set; } = string.Empty; /// this is to define leave.
        public string Color { get; set; } = string.Empty; /// Color is to be used for UI purpose
        public int LeavePerPeriod { get; set; } /// maximum leave per period i.e yearly,half-yearly, quarterly, monthly
        public bool EmployeePreApply { get; set; } /// if true then employee can apply leave in advance
        public int MaximumDay { get; set; } /// maximum leave in a single application
        public bool FutureAdjustable { get; set; } /// if true then future leave can be adjusted with cash
        public float PercentageLeaveCarriedForward { get; set; } /// percentage of leave carried forward to the next year
        public bool IsActive { get; set; } /// if true then leave is active and can be used by employees
        public bool EligibleAfterConfirmation { get; set; } /// if true then leave will be eligible after confirmation
        public int? DaysForEligibility { get; set; } /// if confirmation is not needed then calculate eligibility after joining date
        public bool AdminAssignToEmployee { get; set; } /// if true then admin can assign leave to employee
        public string Gender { get; set; } = string.Empty;   /// filter leaves by gender
        public bool HasSeparatePayment { get; set; } /// if true then this leave will have separate rules for payment and calculation; Employee will get another payslip based on the rules excluded from salary payslip
        public string? LeaveOptions { get; set; } = string.Empty; /// leave options will be fullday,halfday, hourly
        public bool IsFullday { get; set; } /// if true then leave can be applied for full day
        public bool IsHalfday { get; set; } /// if true then leave can be applied for half day
        public bool IsHourly { get; set; } /// if true then leave can be applied for hourly
        public bool PaidTimeOff { get; set; } /// if true then leave will be paid
        public int WithinDays { get; set; } /// if leave is not used within this days then it will be expired
        public int? MaximumHours { get; set; } /// maximum hours for hourly leave
        public string? Allowedfor { get; set; } = string.Empty; ///Not in Use.... allowed for will be used for employee type
        public bool? Proportionately { get; set; } /// if true then leave will be calculated proportionately based on leave per period for a specific period
        public bool IsLieuType { get; set; } /// if true then this leave will be considered as Lieu Leave(replace leave) and will be counted as per the Lieu rules. In the leave entry form , the parameter within days will be considered as validity for this type of leave. This is used for replacing the leave taken by the employee with another leave.

        /// For Probation Employees       
        public bool HasProbationSetup { get; set; } /// if true then this leave will have separate rules for probation employees; otherwise it will be considered as general leave
        public bool Proportionately2 { get; set; } /// if true then probation leave will be calculated proportionately based on leave per period for a specific period
        public int? LeavePerPeriod2 { get; set; } /// this is the leave per period for probation employees
        public bool AutoProbationBalance { get; set; } /// if true then probation balance will be assigned automatically for eligible employees after a number of days; if false then balance will be assigned as per the general rules
        public double? ProbationDaysPerBalance { get; set; } /// this is the days per balance for probation employees
        public double? BalanceToAssign { get; set; }  /// this is the balance for probation employees
        public int? ProbationDaysForEligibility { get; set; } /// this is the days for eligibility for probation employees  
        

        /// Earned Leave (EL) related properties
        public bool IsElType { get; set; }/// if true then this leave will be considered as Earned Leave (EL) and will be counted as per the EL rules
        public bool IsAfterConfirmation { get; set; } /// if true then EL will be counted after confirmation //Not Needed
        public string? AttendanceStatuses { get; set; } ///For counting active days, this will be used to filter the attendance statuses that will be counted for leave calculation; i.e. Present, Halfday, etc.
        public int? EligibilityTimeFrame { get; set; } /// eligible year
        public float? ElBalance { get; set; } /// if IsElType is true then this will be the balance for EL to be counted after days per balance (i.e. 7days,10days,.)
        public bool AutoAssignBalace { get; set; } /// this is to add el balance automatically for eligible employees after a number of days; if false then balance will be assigned as per the general rules
        public bool CountActiveDays { get; set; }  /// if true then active days will be counted for leave calculation, otherwise all days will be counted
        public int? ActiveDays { get; set; } /// if CountActiveDays is true then this will be the number of active days to be counted for leave calculation ///Days per balance
        public bool CountMonthOnly { get; set; }/// if this is true then the active days should be counted from month to month. i.e employee has joined on 21st Feb. assign the balance on 21st Feb for each month
        public string? ElSalaryFormula { get; set; } /// This is the salary formula for EL calculation, if IsElType is true then this will be used to calculate the salary for EL
        public string? ElSalaryColumnFormula { get; set; } /// if IsElType is true then this will be the salary column formula for EL calculation; basically used to map the dynamic salary components 
        public bool IsFixedElPayment { get; set; } /// For fixed El payment per day
        public double? ElFixedAmount { get; set; } /// if IsFixedElPayment is true then this will be the fixed amount for EL calculation
        public string? ELEmployeeType { get; set; } ///after confirmation, probation, fulltime, parttime, contract, etc; //Not Needed
        public bool CalculateFromJoiningYear { get; set; } /// if true then el balane should be calculated from the joining year
        public int? ApplicableYearForEl { get; set; } /// for the year to calculate el balance (i.e 1st calendar year , 2nd calendar year
        public bool ProportionateElBalance { get; set; } /// this will declare the EL balance as proportionate to the leaveperperiod and will be assigned to the employee from the applicable year proportionately
        public bool HasFixedFiscalYearCalculation { get; set; } /// for date range calculation .. will be active if the ProportionateElBalance is false

        /// if HasFixedFiscalYearCalculation=true then these parameters to be considered 
        public int? FromMonth1 { get; set; }
        public int? ToMonth1 { get; set; }
        public int? Balance1 { get; set; }
        public int? FromMonth2 { get; set; }
        public int? ToMonth2 { get; set; }
        public int? Balance2 { get; set; }
        public int? FromMonth3 { get; set; }
        public int? ToMonth3 { get; set; }
        public int? Balance3 { get; set; }
        public int? FromMonth4 { get; set; }
        public int? ToMonth4 { get; set; }
        public int? Balance4 { get; set; }
        public int? FromMonth5 { get; set; }
        public int? ToMonth5 { get; set; }
        public int? Balance5 { get; set; }
        public int? FromMonth6 { get; set; }
        public int? ToMonth6 { get; set; }
        public int? Balance6 { get; set; }

        // Parental Leave (PL) related properties
        public bool IsParentalType { get; set; } /// if true then Maternity Leave (ML) will be allowed
        public int? PlTimeFrame { get; set; } ///Not Needed/// if IsMLAllowed is true then this will be the time frame for ML to be counted after number of days (i.e. 7days,10days,.)
        public bool IsFestiveBonusAllowed { get; set; }  /// if true then festival bonuses will be provided during Maternity leave
        public string? PlSalaryFormula { get; set; } /// This is the salary formula for EL calculation, if IsElType is true then this will be used to calculate the salary for EL
        public string? PlSalaryColumnFormula { get; set; } /// if IsElType is true then this will be the salary column formula for EL calculation; basically used to map the dynamic salary components 
        public bool IsFixedPLPayment { get; set; } /// For fixed El payment per day
        public double? PlFixedAmount { get; set; } /// if IsElType is true then this will be the fixed amount for EL calculation
        public bool IsPaid { get; set; } /// if true then leave will be paid (not in use)
       
    }
}
