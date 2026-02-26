namespace Halda.Core.DTO.Attendance
{

    public class RawDataUploadRequest
    {
        public List<RawDataExcelUploadDTO> RawDataRecords { get; set; }
        public double TimezoneOffset { get; set; }
    }

    public class RawDataUploadResponse
    {
        public string Message { get; set; }
        public int ProcessedCount { get; set; }
        public List<string> NotFoundCardNumbers { get; set; }
    }

    public class RawDataUploadCountResponse
    {
        public string Message { get; set; }
        public int ProcessedCount { get; set; }
    }

    public class ErrorResponse
    {
        public string Message { get; set; }
        public string Error { get; set; }
    }

    public class RawDataExcelUploadDTO
    {
        public string DeviceNo { get; set; } // Device number
        public string CardNo { get; set; } // Card number of the employee
        public DateOnly PunchDate { get; set; } // Date of the punch
        public TimeOnly PunchTime { get; set; } // Time of the punch
    }

}
