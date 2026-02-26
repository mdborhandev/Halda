using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Process
{
    public class HolidayAllowanceSetup : BaseModel
    {
        public bool WithSalary { get; set; }
        public HolidayAllowancePeriod? HolidayAllowancePeriod { get; set; }
        public HolidayAllowanceType HolidayAllowanceType { get; set; }
        public string EmployeeTypeId { get; set; } // Single employee type per record
        public HolidayAllowanceDay HolidayAllowanceDay { get; set; }
        public SalaryType? SalaryType { get; set; }
        public decimal? Rate { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? Stamp { get; set; }
    }
    public class EmployeeHolidayAllowance : BaseModel
    {
        public string? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public string? HolidaySetupId { get; set; }
        public HolidayAllowanceSetup? HolidaySetup { get; set; }
        public decimal? HolidayAllowanceAmount { get; set; }
        public string? TotalHours { get; set; }
        public string? TotalDays { get; set; }
        public string? Month { get; set; }
        public string? Year { get; set; }
    }
}


namespace Halda.Core.Enums
{
    public enum HolidayAllowancePeriod
    {
        Monthly = 0,
        Quartarly = 1,
        Yearly = 2,
        
    }
    public enum HolidayAllowanceDay
    {
        Holiday = 0,
        Weekend = 1,
        Holiday_Weekend = 2, 
        
    }
    public enum HolidayAllowanceType
    {
        Daily = 0,
        Hourly = 1,
        Balance = 2,

    }

}


namespace Halda.Core.DTO
{
    public class HolidayAllowanceConfigDto
    {
        public bool WithSalary { get; set; }
        public string Period { get; set; }
        public bool WithStamp { get; set; }
        public decimal? StampAmount { get; set; }
        public List<HolidayTypeConfigDto> Configurations { get; set; }
    }

    public class HolidayTypeConfigDto
    {
        public string HolidayType { get; set; }
        public string EmployeeTypeId { get; set; }
        public string DayType { get; set; }
        public decimal Rate { get; set; }
        public int? SalaryType { get; set; }
        public List<SalaryRangeDto> SalaryRanges { get; set; }

    }

    public class SalaryRangeDto
    {
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public decimal Percentage { get; set; }
    }

    public class HolidayAllowanceConfigResponseDto
    {
        public bool WithSalary { get; set; }
        public string Period { get; set; }
        public List<HolidayTypeConfigResponseDto> Configurations { get; set; }
    }

    public class HolidayTypeConfigResponseDto
    {
        public string HolidayType { get; set; }
        public List<string> EmployeeTypeIds { get; set; }
        public string DayType { get; set; }
        public decimal? Rate { get; set; }
        public int? SalaryType { get; set; }
        public List<SalaryRangeDto> SalaryRanges { get; set; }
    }
    public class HolidayAllowanceProcessDto
    {
        public List<string> EmployeeIds { get; set; }
        public bool WithSalary { get; set; }
        public string Period { get; set; }
        public List<HolidayTypeConfigDto> Configurations { get; set; }
    }
    public class ProcessHolidayAllowanceDto
    {
        public List<string> EmployeeIds { get; set; }
        public bool WithSalary { get; set; }
        public string Period { get; set; }
        public List<HolidayTypeConfigDto> Configurations { get; set; }
    }
    public class EmployeeHolidayAllowanceDto
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeType { get; set; }
        public decimal HolidayAllowanceAmount { get; set; }
        public string TotalDays { get; set; }
        public string TotalHours { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string HolidayType { get; set; }
        public string DayType { get; set; }
    }

    public class HolidayAllowanceFilterDto
    {
        public string FilterType { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public string Quarter { get; set; }
    }
    public class ProcessHolidayAllowanceRequest
    {
        public List<string> EmployeeIds { get; set; }
        public bool WithSalary { get; set; }
        public string Period { get; set; }
        public bool WithStamp { get; set; }
        public decimal? StampAmount { get; set; }
        public List<HolidayTypeConfigDto> Configurations { get; set; }
    }
    public class DeleteHolidayAllowanceRequest
    {
        public string Id { get; set; }
    }
}