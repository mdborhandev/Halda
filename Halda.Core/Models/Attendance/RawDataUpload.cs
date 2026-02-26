using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Attendance
{
    public class RawDataUpload : SelfModel
    {
        public string? EmployeeId { get; set; }// Employee ID
        [ForeignKey("EmployeeId")]// Foreign key to Employee
        public Employee? Employee { get; set; }// Navigation property for Employee
        public string? CardNo { get; set; }// Card number of the employee
        public DateTime PunchDate { get; set; }// Date of the punch
        public DateTime PunchTime { get; set; }// Time of the punch
        public string? DeviceNo { get; set; }// Device number from which the punch was recorded
        public string? DeviceType { get; set; }// Type of device used for the punch
        public string? CompanyId { get; set; }// Company ID
        [ForeignKey("CompanyId")]// Foreign key to Company
        public Company? Company { get; set; }// Navigation property for Company
        public string? DataSource { get; set; }// Source of the data upload (e.g., manual, automated)
        public string? CountryOfOrigin { get; set; }// Country of origin of the data
    }
}