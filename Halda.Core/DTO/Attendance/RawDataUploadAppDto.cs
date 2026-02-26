namespace Halda.Core.DTO.Attendance
{
    // DTO for Raw Data Upload from Mobile App
    public class RawDataUploadAppDto
    {
        public string? CardNo { get; set; }// Card number of the employee
        public string? QRData { get; set; }// QR code data for the employee
        public string? Imei { get; set; }// IMEI number of the device used for check-in
        public string? Latitude { get; set; }// Latitude of the location where the check-in is made
        public string? Longitude { get; set; }// Longitude of the location where the check-in is made
        public string? LocationName { get; set; }// Name of the location where the check-in is made
        public string? PicBack { get; set; }// Picture taken at the back during check-in
        public string? PicFront { get; set; }// Picture taken at the front during check-in
        public bool? IsCheckIn { get; set; } = false;// Indicates if this is a check-in action
        public bool? IsAppCheckIn { get; set; } = false;// Indicates if the check-in is done via the app
        public bool? IsAppCheckOut { get; set; } = false;// Indicates if the check-out is done via the app
        public DateTime PunchDate { get; set; }// Date of the punch
        public DateTime PunchTime { get; set; }// Time of the punch
    }
}