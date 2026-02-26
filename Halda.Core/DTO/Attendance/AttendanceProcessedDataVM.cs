namespace Halda.Core.DTO.Attendance
{
    public class AttendanceProcessedDataVM
    {
        public Guid Id { get; set; }  // UUID as primary key
        public string EmployeeId { get; set; }  // VARCHAR(50)
        public string CompanyId { get; set; }  // VARCHAR(50)
        public string CompanyName { get; set; }  // VARCHAR(100)
        public string CardNo { get; set; }  // VARCHAR(50)
        public string DeviceNo { get; set; }  // VARCHAR(50)
        public DateTime? PunchDate { get; set; }  // timestamptz
        public DateTime? InPunchTime { get; set; }  // timestamptz
        public DateTime? OutPunchTime { get; set; }  // timestamptz
        public DateTime? InPunchTime2 { get; set; }  // timestamptz
        public DateTime? OutPunchTime2 { get; set; }  // timestamptz
        public TimeSpan? WorkedTime { get; set; }  // INTERVAL
        public TimeSpan? Overtime { get; set; }  // INTERVAL
        public TimeSpan? Overtime2 { get; set; }  // INTERVAL
        public string Status { get; set; }  // VARCHAR(10)
        public string DefaultStatus { get; set; }  // VARCHAR(10)
        public string Status2 { get; set; }  // VARCHAR(10)
        public float ContinuousLate { get; set; }  // REAL
        public float ContinuousAbsence { get; set; }  // REAL
        public bool IsOffday { get; set; }  // BOOLEAN
        public string Remarks { get; set; }  // VARCHAR(255)
        public string DepartmentId { get; set; }  // VARCHAR(50)
        public string DepartmentName { get; set; }  // VARCHAR(100)
        public string DesignationId { get; set; }  // VARCHAR(50)
        public string DesignationName { get; set; }  // VARCHAR(100)
        public string SectionId { get; set; }  // VARCHAR(50)
        public string SectionName { get; set; }  // VARCHAR(100)
        public string LineId { get; set; }  // VARCHAR(50)
        public string LineName { get; set; }  // VARCHAR(100)
        public string FloorId { get; set; }  // VARCHAR(50)
        public string FloorName { get; set; }  // VARCHAR(100)
        public string ShiftId { get; set; }  // VARCHAR(100)
        public string ShiftName { get; set; }  // VARCHAR(100)
        public string ShiftType { get; set; }  // VARCHAR(10)
        public float PayrollValue { get; set; }  // REAL
        public TimeSpan? LateDuration { get; set; } // INTERVAL
        public TimeSpan? RegularTime { get; set; } // INTERVAL
    }
}