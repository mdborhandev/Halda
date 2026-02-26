using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Onboarding
{
    public class EmployeeTax : BaseModel
    {
        public string? TaxYear { get; set; }

        public string? TinNumber { get; set; }
        public string? Name { get; set; }
        public bool? ReturnSubmit { get; set; }
        public DateTime? ReturnSubmitDate { get; set; }
        public DateTime? AcknowledgmentSlipRecDate { get; set; }
        public bool? TaxCertificateReceive { get; set; }
        public bool? TaxApplicable { get; set; }
        public bool? TaxExtension { get; set; }
        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }


    public class EmployeeTaxDTO
    {
        public string? Id { get; set; }
        public string? TaxYear { get; set; }
        public string? TinNumber { get; set; }
        public bool? ReturnSubmit { get; set; }
        public DateTime? ReturnSubmitDate { get; set; }
        public DateTime? AcknowledgmentSlipRecDate { get; set; }
        public bool? TaxCertificateReceive { get; set; }
        public bool? TaxApplicable { get; set; }
        public bool? TaxExtension { get; set; }

        public string? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }  // Full name or however you'd like
    }


}
