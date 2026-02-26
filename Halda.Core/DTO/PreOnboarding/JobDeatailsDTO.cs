using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO
{

    public class JobDetailsDTO
    {
        public string? Id { get; set; }
        public string? JobDescriptionId { get; set; }
        public string? DesignationId { get; set; }
        public string? DepartmentId { get; set; }
        public string? DesignationName { get; set; }
        public string? DepartmentName { get; set; }
        public string JobTypeList => JobTypes != null ? string.Join(", ", JobTypes) : string.Empty;
        public string JobTagList => JobTags != null ? string.Join(", ", JobTags) : string.Empty;
        public string[]? JobTypes { get; set; }
        public string[]? JobTags { get; set; }
        public string? Email { get; set; }
        public string? LastDate { get; set; }
        public string? last_Date { get; set; }
        public string? SalaryMin { get; set; }
        public string? SalaryMax { get; set; }
        public bool IsNegotiable
        {
            get => string.IsNullOrEmpty(SalaryMin) && string.IsNullOrEmpty(SalaryMax);
        }
        public string SalaryRange
        {
            get => string.IsNullOrEmpty(SalaryMin) && string.IsNullOrEmpty(SalaryMax)
                    ? "Negotiable"
                    : $"{SalaryMin} - {SalaryMax}";
        }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
        public List<string>? Responsibilities { get; set; }
        public List<string>? Qualifications { get; set; }
        public List<string>? Benefits { get; set; }
        public List<string>? OtherInformation { get; set; }
        //convert Responsibilities, Qualifications, Benefits, OtherInformation to json string
        public string? ResponsibilitiesJson => Responsibilities != null ? string.Join(", ", Responsibilities) : string.Empty;
        public string? QualificationsJson => Qualifications != null ? string.Join(", ", Qualifications) : string.Empty;
        public string? BenefitsJson => Benefits != null ? string.Join(", ", Benefits) : string.Empty;
        public string? OtherInformationJson => OtherInformation != null ? string.Join(", ", OtherInformation) : string.Empty;


        public string[]? ResponsibilitiesArray => Responsibilities?.ToArray() ?? Array.Empty<string>();
        public string[]? QualificationsArray => Qualifications?.ToArray() ?? Array.Empty<string>();
        public string[]? BenefitsArray => Benefits?.ToArray() ?? Array.Empty<string>();
        public string[]? OtherInformationArray => OtherInformation?.ToArray() ?? Array.Empty<string>();


        public List<MilestoneViewModel>? Milestones { get; set; }
        public string? CompanyLogo { get; set; }
        public string? JobId { get; set; }
        public string? RefId { get; set; }
        public byte[]? SecondarycomLogo { get; set; } // Changed from `IFormFile` to `byte[]`
        public string? SecondaryLogoMimeType { get; set; }
        public IFormFile? SecondaryLogo { get; set; }
        public string? SecondaryLogoPath { get; set; }
        public List<DocumentDto>? DocumentArray { get; set; }
        public List<DocumentDto>? OptionalDocumentArray { get; set; }
        public string? Documents { get; set; }
        public string? OptionalDocs { get; set; }
        public string? PublishDate { get; set; }
        public bool? LogoRemoved { get; set; }
        public double? Applied { get; set; }
        public double? Rejected { get; set; }
        public double? Shortlisted { get; set; }
        public double? Interview { get; set; }
        public string? QRCodePath { get; set; }
        public string? Title { get; set; }
        public byte[]? CompanyLogos { get; set; }
        public string? CompanyLogoMimeType { get; set; }
        public byte[]? QRCode { get; set; }
        public string? QRCodeMimeType { get; set; }
        public string? MetaImagePath { get; set; }
        public string? CompanyLogoPath { get; set; }

    }


}
