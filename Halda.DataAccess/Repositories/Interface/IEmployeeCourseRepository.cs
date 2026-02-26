using Halda.Core.DTO.Learning;
using Halda.Core.DTO.LearningAdmin;
using Halda.Core.Models.Learning;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmployeeCourseRepository : IBaseRepository<EmployeeCourse, string>
    {
        Task<bool> EmployeeCourseIfNotExists(string courseId, string employeeId);

        Task<EmployeeCourse> GetEmployeeCourseAsync(string courseId, string employeeId);
        Task<IEnumerable<EmployeeCourse>> GetEmployeeCoursesByStatusAsync(string companyId);
        Task UpdateStatusAsync(string courseId, string employeeId, float result ,string status);


        //Task<IEnumerable<object>> GetEmployeeCoursesByRequestStatusAsync(string[] statuses, string comid);
        Task<(int EnrolledCount, int OngoingCount, int CompletedCount)> GetCourseStatusCountsAsync(string employeeId);
        Task<bool> UpdateCourseRequestStatusAsync(string cid, string eid, string newStatus, string Remark);
        Task<List<object>> GetEmployeeCourseDetailsAsync(string companyId);
        Task<List<object>> GetEmployeeCourseDetailsCompleteAsync(string companyId);

        Task<object> GetEmployeeCoursesWithDetailsAsync(string employeeId, string status);
        Task<IEnumerable<object>> GetEmployeeCoursesByRequestStatusAsync(string[] statuses, string comid, string searchQuery = "");
        Task<IEnumerable<object>> GetEmployeeCoursesByRequestStatusAsyncUser(string[] statuses, string comid, string employeeId, string searchQuery = "");
        void Update(EmployeeCourse employeeCourse);
        Task<int> CountByStatusAsync(string courseIds, string status);

        Task<EmployeeCourse> GetByEmployeeAndCourseAsync(string employeeId, string courseId, CancellationToken cancellationToken);
        //void Update(EmployeeCourse employeeCourse);
        void Delete(EmployeeCourse employeeCourse);
        bool IsEmployeeEnrolledInCourse(string eid, string cid);
        Task<IEnumerable<EmployeeCourse>> GetEmployeeCoursesByStatusAsync(string[] statuses, string companyId);
        Task<bool> DeleteEmployeeCourseAsync(string employeeId, string courseId);
        Task<double> CalculateAndSaveCourseProgress(string courseId, string employeeId);
        Task<List<EmployeeCourse>> GetEmployeeIdsByCourseIdAsync(string courseId);
        Task UpdateRemarkAsync(EmployeeCourse updatedEmployeeCourse, CancellationToken cancellationToken);
        Task<CourseApprovalDetails> GetEmployeeCourseDetailsForApprovalAsync(string id, CancellationToken cancellationToken);
        Task<bool> EmployeeCourseProcessApprovalDataAsync(string employeeId);
        Task<bool> UpdatesentRequest(string id,string status);
        Task<bool> IsCourseAssignedToEmployeeAsync(string courseId);
        Task<bool> EmployeeCourseProcessApprovalDataSingleAsync(string employeecourseId);
        Task<bool> DeleteEmployeeCourseAndCourseAsync(string employeeId, string courseId);

        Task UpdateStatustoCompleteandApprovedAsync(string employeecourseId, string status);
    }
}
