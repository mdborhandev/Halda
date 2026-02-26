using GTR.Halda.Models.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Attendance
{
    // This file contains DTOs related to attendance statistics and daily attendance records.

    // DepartmentStatisticsDTO: Represents statistics for a department, including employee counts and attendance percentages.
    public class DepartmentStatisticsDTO
    {
        public string? DepartmentId { get; set; }// Unique identifier for the department
        public string? DepartmentName { get; set; }// Name of the department
        public int TotalEmployees { get; set; }// Total number of employees in the department
        public int MaleCount { get; set; }// Count of Male employees
        public int FemaleCount { get; set; }// Count of Female employees
        public int OtherGenderCount { get; set; }// Count of Other Gender employees
        public int PresentCount { get; set; }// Count of employees present
        private string? _presentPercentage;// Percentage of employees present
        public string PresentPercentage
        {
            get => _presentPercentage ?? (TotalEmployees == 0
                ? "0%"
                : $"{(PresentCount / (float)TotalEmployees * 100):0.00}%");
            set => _presentPercentage = value;
        }// Percentage of employees present calated as a string

        public int AbsentCount { get; set; }// Count of employees absent
        private string? _absentPercentage;// Percentage of employees absent
        public string AbsentPercentage
        {
            get => _absentPercentage ?? (TotalEmployees == 0
                ? "0%"
                : $"{(AbsentCount / (float)TotalEmployees * 100):0.00}%");
            set => _absentPercentage = value;
        }// Percentage of employees absent calculated as a string

        public int LateCount { get; set; }// Count of employees who were late
        private string? _latePercentage;// Percentage of employees who were late
        public string LatePercentage
        {
            get => _latePercentage ?? (TotalEmployees == 0
                ? "0%"
                : $"{(LateCount / (float)TotalEmployees * 100):0.00}%");
            set => _latePercentage = value;
        }// Percentage of employees who were late calculated as a string

        public int LeaveCount { get; set; }// Count of employees on leave
        private string? _leavePercentage;// Percentage of employees on leave
        public string LeavePercentage
        {
            get => _leavePercentage ?? (TotalEmployees == 0
                ? "0%"
                : $"{(LeaveCount / (float)TotalEmployees * 100):0.00}%");
            set => _leavePercentage = value;
        }// Percentage of employees on leave calculated as a string

        public int OffDayCount { get; set; }// Count of employees on off days
        private string? _offDayPercentage;// Percentage of employees on off days
        public string OffDayPercentage
        {
            get => _offDayPercentage ?? (TotalEmployees == 0
                ? "0%"
                : $"{(OffDayCount / (float)TotalEmployees * 100):0.00}%");
            set => _offDayPercentage = value;
        }// Percentage of employees on off days calculated as a string
    }

    // DailyAttendanceDTO: Represents daily attendance records for employees, including their status, punch times, and other details.
    public class DailyAttendanceDTO
    {
        public string EmployeeId { get; set; }// Unique identifier for the employee
        public string EmployeeName { get; set; }// Name of the employee
        public string Status { get; set; }// Attendance status of the employee (e.g., Present, Absent, Late)
        public string PunchDate { get; set; }// Date of the attendance record
        public string TimeIn { get; set; }// Time when the employee checked in
        public string TimeOut { get; set; }// Time when the employee checked out
        public string ShiftName { get; set; }// Name of the shift the employee is assigned to
        public string WorkTime { get; set; }// Total work time for the day
        public string Remarks { get; set; }// Any remarks or notes related to the attendance record
        public string PhotoPath { get; set; }// Path to the employee's photo
        public string DesignationName { get; set; }// Name of the employee's designation
        public string DepartmentName { get; set; }// Name of the department the employee belongs to
        public string EmpCode { get; set; }// Employee code or ID
    }

    // PaginatedList<T>: Represents a paginated list of items of type T, including metadata about the pagination.
    public class PaginatedList<T>
    {
        public List<T> Items { get; }// List of items of type T in the current page
        public int TotalRecords { get; }// Total number of records across all pages
        public int PageNumber { get; }// Current page number
        public int PageSize { get; }// Size of each page (number of items per page)
        public int? LastPage { get; } // Total number of pages

        // Constructor to initialize the paginated list with items, total records, page number, page size, and last page
        public PaginatedList(List<T> items, int totalRecords, int pageNumber, int pageSize, int? lastPage)
        {
            Items = items;
            TotalRecords = totalRecords;
            PageNumber = pageNumber;
            PageSize = pageSize;
            LastPage = lastPage;
        }
    }

    // MAttendanceResponseModel: Represents a response model for attendance records, including member details, punch times, and status.
    public class MAttendanceResponseModel
    {
        public DateTime PunchDate { get; set; }// Date of the punch
        public MMemberModel Member { get; set; }// Details of the member associated with the attendance record
        public string? CheckIn { get; set; }// Time when the member checked in
        public string? CheckOut { get; set; }// Time when the member checked out
        public string? OverTime { get; set; }// Overtime duration for the member
        public DateStatusModel Status { get; set; }// Status of the attendance record, including whether the member is present, absent, or late
    }
}