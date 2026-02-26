using Halda.Core.Models.Learning;
using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICourseInstructorRepository : IBaseRepository<CourseInstructor, string> 
    {
        Task<List<Tuple<CourseInstructor, Employee>>> GetInstructorsByCourseIdAsync(string courseId);
        Task<List<CourseInstructor>> GetExternalInstructorsByCourseId(string cid);
        Task<List<CourseInstructor>> GetInstructorsByCourseId(string cid);
        Task DeleteIfExists(string courseId, string instructorId);
        Task DeleteIfExistsbymail(string courseId, string mail);
    }
}
