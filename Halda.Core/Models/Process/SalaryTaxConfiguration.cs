using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Process
{
    public class SalaryTaxConfiguration : BaseModel
    {
        public SalaryType? SalaryType { get; set; }
        public bool? IncludeFestivalBonus { get; set; }

        public decimal? FromAmount { get; set; }
        public decimal? ToAmount { get; set; }
        public decimal? TaxPercentage { get; set; }
        public bool? IncludeMinTax { get; set; }
        public decimal? MinTaxAmount { get; set; }
        public string? GenderId { get; set; }
        public VariableData? Genders { get; set; }
        public bool? IncludeExemption { get; set; }
        public string? ExemptionFraction { get; set; }  // e.g., "1/3"
        public decimal? ExemptionCap { get; set; }
        public bool? IncludeInvestRebate { get; set; }
        public decimal? InvestRebatePercent { get; set; }
    }

    public class EmployeeSalaryTax : BaseModel
    {
        public string? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public string? SalaryTaxConfigurationId { get; set; }
        public SalaryTaxConfiguration? SalaryTaxConfiguration { get; set; }
        public decimal? SalaryTaxAmount { get; set; }
        public decimal? MonthlySalaryTaxAmount { get; set; }
        public decimal? InvestmentRebateAmount { get; set; }
        public decimal? FinalTaxAmount { get; set; }
    }

    public class GenderTypeDto 
    {
        public string Id { get; set; }
        public string Value { get; set; }
        public string Type { get; set; }
    }

    public class EmployeeSalaryTaxDto
    {
        public string Id { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string SalaryType { get; set; }
        public decimal SalaryTaxAmount { get; set; }
        public DateTime DateAdded { get; set; }
        public string Gender { get; set; }
        public decimal MonthlySalaryTaxAmount { get; set; }
        public decimal InvestmentRebateAmount { get; set; }
        public decimal FinalTaxAmount { get; set; }
    }
    public class TaxConfigurationRequest
    {
        public string SalaryType { get; set; }
        public bool IncludeFestivalBonus { get; set; }
        public List<string> Genders { get; set; } // List of GenderIds
        public List<GenderSlabDto> GenderSlabs { get; set; } // Slabs organized by gender
        public bool IncludeMinTax { get; set; }
        public decimal MinTaxAmount { get; set; }
        public DateTime? SetupDate { get; set; }
        public bool IncludeExemption { get; set; }
        public string ExemptionFraction { get; set; }   // e.g., "1/3"
        public decimal? ExemptionCap { get; set; }
        public bool IncludeInvestmentAllowance { get; set; }
        public decimal InvestmentRebatePercent { get; set; }
    }

    public class TaxSlab
    {
        public decimal FromAmount { get; set; }
        public decimal ToAmount { get; set; }
        public decimal Percentage { get; set; }
    }

    public class GenderSlabDto
    {
        public string GenderId { get; set; }
        public string GenderName { get; set; }
        public List<TaxSlab> Slabs { get; set; }
    }

    public class ProcessSalaryTaxRequest
    {
        public List<string> EmployeeIds { get; set; }
        public TaxConfigurationRequest Configuration { get; set; }
    }

    public class DeleteRequest
    {
        public string Id { get; set; }
    }
}
