using Halda.Core.DTO.Learning;
using Halda.Core.DTO.LearningUser;
using Halda.Core.Models.Learning;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICourseRepository : IBaseRepository<Course, string>
    {
        Task<Course?> GetCourseDataAsync(string cid, string cmid);
        Task<List<Course>> GetCourseByDesignationId(string dgid, string cmid);
        Task<List<ModuleMaterials>> GetModuleMaterialIds(string courseId);
        Task<List<Course>> GetAllCoursesAsync(string companyId, CancellationToken cancellationToken);
        Task<List<Course>> GetAllCoursesForEmployeeAsync(string companyId,string employeeid, CancellationToken cancellationToken);

        Task<Course?> GetCourseByIdAsync(string courseId, CancellationToken cancellationToken);

        void Update(Course course);
        void Delete(Course course);

       Task<bool> CourseExistsAsync(string courseId);
        Task UpdateCourseAsync(Course updatedCourse, CancellationToken cancellationToken);

        Task DeleteCourseAsync(string courseId);
        IQueryable<Course> Query();
        Task<IEnumerable<Course>> GetCoursesByCompanyIdAsync(string companyId);
    }
}
