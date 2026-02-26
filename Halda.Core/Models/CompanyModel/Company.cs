using Halda.Core.Models.Variable;
using Microsoft.AspNetCore.Http;

namespace Halda.Core.Models
{
    public class Company : SelfModel
    {
        public string? CompanySecretCode { get; set; }
        public string? AppKey { get; set; }
        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyNameBangla { get; set; }
        public string? CompanyShortName { get; set; }
        public string? PrimaryAddress { get; set; }
        public string? CompanyAddressBangla { get; set; }
        public string? SecoundaryAddress { get; set; }
        public string? comPhone { get; set; }
        public string? comPhone2 { get; set; }
        public string? comFax { get; set; }
        public string? comEmail { get; set; }
        public string? comWeb { get; set; }
        public string? BaseComId { get; set; }
        public string? CountryId { get; set; }
        public int? DecimalField { get; set; }
        public string? ContPerson { get; set; }
        public string? ContDesig { get; set; }
        public string? Rawdays { get; set; }
        public string? BusinessType { get; set; }
        public string? VoucherNoCreated { get; set; }
        public bool? IsShowCurrencySymbol { get; set; }
        public bool? IsInActive { get; set; }
        public bool? IsGroup { get; set; }
        public bool? IsDoller { get; set; }
        public bool? isBarcode { get; set; }
        public bool? isProduct { get; set; }
        public bool? isCorporate { get; set; }
        public bool? isPOSprint { get; set; }
        public bool? IsService { get; set; }
        public bool? isOldDue { get; set; }
        public bool? isShortcutSale { get; set; }
        public bool? isRestaurantSale { get; set; }
        public bool? isTouch { get; set; }
        public bool? isShoeSale { get; set; }
        public bool? isIMEISale { get; set; }
        public bool? isMultipleWh { get; set; }
        public bool? isMultiCurrency { get; set; }
        public bool? isMultiDebitCredit { get; set; }
        public bool? isVoucherDistributionEntry { get; set; }
        public bool? isChequeDetails { get; set; }
        public byte[]? ComImageHeader { get; set; }
        public string? HeaderImagePath { get; set; }
        public string? HeaderFileExtension { get; set; }
        public byte[]? ComLogo { get; set; }
        public string? LogoImagePath { get; set; }
        public string? LogoFileExtension { get; set; }
        public byte[]? ComSign { get; set; }
        public string? SignImagePath { get; set; }
        public string? SignFileExtension { get; set; }
        public string? Addvertise { get; set; }
        public string? EmployeeSize { get; set; }
        public string? CompanyType { get; set; }
        public string? ProbationMonth { get; set; }
        public bool? IsEPZ { get; set; }
        public virtual Country? Country { get; set; }
        public virtual ICollection<Milestone> Milestones { get; set; }
        public virtual ICollection<JobApplication> JobApplications { get; set; }
        public virtual ICollection<JobPost> JobPosts { get; set; }
        public virtual ICollection<Designation> Designations { get; set; }
        public virtual ICollection<Department> Departments { get; set; }
        public virtual ICollection<User> Users { get; set; }
    }

    public class CompanyDto
    {
        public string? Id { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyNameBangla { get; set; }
        public string? CompanyShortName { get; set; }
        public string? PrimaryAddress { get; set; }
        public string? CompanyAddressBangla { get; set; }
        public string? SecoundaryAddress { get; set; }
        public string? comPhone { get; set; }
        public string? comPhone2 { get; set; }
        public string? comFax { get; set; }
        public string? comEmail { get; set; }
        public string? comWeb { get; set; }
        public string? ContPerson { get; set; }
        public string? ContDesig { get; set; }

        public string Rawdays { get; set; }
        public string BusinessType { get; set; }
        public string VoucherNoCreated { get; set; }
        public string? CountryId { get; set; }
        public string Country { get; set; }
        public bool? IsEPZ { get; set; }
        public bool? IsShowCurrencySymbol { get; set; }
        public bool? IsInActive { get; set; }
        public bool? IsGroup { get; set; }
        public bool? IsDoller { get; set; }
        public bool? isBarcode { get; set; }
        public bool? isProduct { get; set; }
        public bool? isCorporate { get; set; }
        public bool? isPOSprint { get; set; }
        public bool? IsService { get; set; }
        public bool? isOldDue { get; set; }
        public bool? isShortcutSale { get; set; }
        public bool? isRestaurantSale { get; set; }
        public bool? isTouch { get; set; }
        public bool? isShoeSale { get; set; }
        public bool? isIMEISale { get; set; }
        public bool? isMultipleWh { get; set; }
        public bool? isMultiCurrency { get; set; }
        public bool? isMultiDebitCredit { get; set; }
        public bool? isVoucherDistributionEntry { get; set; }
        public bool? isChequeDetails { get; set; }
        public string? ProbationMonth { get; set; }

        public string? EmployeeSize { get; set; }
        public string? CompanyType { get; set; }
        // Existing file paths
        public string? LogoImagePath { get; set; }
        public string? HeaderImagePath { get; set; }
        public string? SignImagePath { get; set; }

        // Properties for file upload
        public IFormFile? LogoFile { get; set; }
        public IFormFile? HeaderFile { get; set; }
        public IFormFile? SignFile { get; set; }
    }


}
