using Halda.Core.Models.Onboarding;

namespace Halda.Core.Models.Attendance
{
    public class ShiftAdjust : BaseModel
    {
        public DateTime FromDate { get; set; }// Start date of the shift adjustment
        public DateTime ToDate { get; set; }// End date of the shift adjustment
        public string EmpId { get; set; } = string.Empty;// Employee ID
        public Employee? Emp { get; set; }// Navigation property for Employee
        public string ShiftId { get; set; } = string.Empty;// Shift ID
        public Shift? Shift { get; set; }// Navigation property for Shift
    }
    // DTO for ShiftAdjust model
    public class ShiftAdjustDTO
    {
        public string Id { get; set; }// Unique identifier for the shift adjustment
        public DateTime FromDate { get; set; }// Start date of the shift adjustment
        public DateTime ToDate { get; set; }// End date of the shift adjustment
        public string EmpId { get; set; }// Employee ID
        public string EmployeeFirstName { get; set; }// Employee's first name
        public string EmployeeLastName { get; set; }// Employee's last name
        public string EmployeeCode { get; set; }// Employee code
        public string SectionName { get; set; }// Section name of the employee
        public string DesignationName { get; set; }// Designation name of the employee
        public string FloorName { get; set; }// Floor name of the employee
        public string ShiftId { get; set; }// Shift ID
        public string MainShift { get; set; }// Main shift name
        public string AssignedShift { get; set; }// Assigned shift name
    }
}