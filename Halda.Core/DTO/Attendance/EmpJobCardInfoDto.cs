namespace Halda.Core.DTO.Attendance
{
    // This DTO is used to transfer employee job card information
    public class EmpJobCardInfoDto
    {
        public string? EmployeeId { get; set; }// Employee code
        public string? EmployeeCode { get; set; }// Employee code
        public string? EmployeeType { get; set; }// Type of employee (e.g., full-time, part-time)
        public string? EmployeeStatus { get; set; }// Status of the employee (e.g., active, inactive)
        public string? Gender {get; set; }//gender of the employee
        public string? BloodGroup { get; set; }// Blood group of the employee
        public string? FirstName { get; set; }// First name of the employee
        public string? LastName { get; set; }// Last name of the employee
        public string FullName => $"{FirstName} {LastName}".Trim(); // Computed property for full name
        public string? Designation { get; set; }// Designation of the employee
        public string? Department { get; set; }
        public string? Section { get; set; }
        public string? Grade { get; set; }
        public string? Floor { get; set; }
        public string? Line { get; set; }
        public string? Nationality { get; set; }
        public string? OfficeLocation { get; set; }// Office location of the employee
        public string? Phone { get; set; }// Phone number of the employee
        public string? Email { get; set; }// Email address of the employee
        public DateTime? JoiningDate { get; set; }// Joining date of the employee
        public DateTime? ReleaseDate { get; set; }// Release date of the employee
    }
}