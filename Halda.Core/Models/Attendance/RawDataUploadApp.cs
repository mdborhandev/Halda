using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Attendance
{
    public class RawDataUploadApp : BaseModel
    {
        public string? EmployeeId { get; set; }// Employee ID
        [ForeignKey("EmployeeId")]// Foreign key to Employee
        public Employee? Employee { get; set; }// Navigation property for Employee
        public string? CardNo { get; set; }// Card number of the employee
        public DateTime PunchDate { get; set; }// Date of the punch
        public DateTime PunchTime { get; set; }// Time of the punch
        public string? QRData { get; set; } // QR data associated with the punch
        [StringLength(20)]// Length of the QR data
        public string? Imei { get; set; }// IMEI number of the device used for the punch
        [StringLength(200)]// Length of the location data
        public string? Latitude { get; set; }// Latitude of the location where the punch was made
        [StringLength(20)]// Length of the longitude data
        public string? Longitude { get; set; }// Longitude of the location where the punch was made
        [StringLength(100)]// Length of the location name
        public string? LocationName { get; set; }// Name of the location where the punch was made
        public string? PicBack { get; set; }// Picture taken at the back during the punch
        public string? PicFront { get; set; }// Picture taken at the front during the punch
        public bool? IsCheckIn { get; set; } = false;// Indicates if the punch is a check-in
        public bool? IsAppCheckIn { get; set; } = false;// Indicates if the punch is an app check-in
        public bool? IsAppCheckOut { get; set; } = false;// Indicates if the punch is an app check-out
    }
}