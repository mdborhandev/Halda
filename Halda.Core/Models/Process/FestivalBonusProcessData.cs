using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Process
{
    public class FestivalBonusProcessData : BaseModel
    {
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }
        public string? VariableDataId { get; set; }
        public VariableData? VariableData { get; set; }
        public string? ServiceLength { get; set; }
        public DateTime? BonusDate { get; set; }
        public SalaryType SalaryType { get; set; }
        public string? Percentage { get; set; }
        public string? FestivalBonusAmount { get; set; }
        public string? ServiceLengthRange { get; set; }
        public decimal? Stamp { get; set; }

    }
}

    public class FestivalBonusProcessDataDto
    {
        public string Id { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string BonusType { get; set; }
        public DateTime? BonusDate { get; set; }
        public string SalaryType { get; set; }
        public string Percentage { get; set; }
        public string FestivalBonusAmount { get; set; }
    public string ServiceLength { get; set; }
    public string ServiceLengthRange { get; set; }
    public decimal? Stamp { get; set; }
}

public class FestivalBonusProcessDto
{
    public List<string> EmployeeIds { get; set; } = new List<string>();
    public string BonusTypeId { get; set; }
    public string BonusDate { get; set; }
    public SalaryType SalaryType { get; set; }
    public decimal Stamp { get; set; }
    public List<ServiceLengthRangeDto> ServiceLengthRanges { get; set; } = new List<ServiceLengthRangeDto>();
}

public class ServiceLengthRangeDto
{
    public int MinServiceLength { get; set; }
    public int MaxServiceLength { get; set; }
    public double Percentage { get; set; }
}


public class DeleteBonusDto
{
    public string Id { get; set; }
}


public class SaveBonusTypeDto
{
    public string BonusTypeName { get; set; }
}

public class FestivalBonusFilterDto
{
    public string FilterType { get; set; } // "monthly", "quarterly", "annually"
    public int? Year { get; set; }
    public int? Month { get; set; }
    public string Quarter { get; set; } // "Q1", "Q2", "Q3", "Q4"
}