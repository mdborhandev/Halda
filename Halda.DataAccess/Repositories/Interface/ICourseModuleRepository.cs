using Halda.Core.Models.Learning;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICourseModuleRepository : IBaseRepository<CourseModule, string>
    {
        List<CourseModule> GetModulesByCourseAndCompany(string cid, string cmid);

        void Delete(CourseModule courseModule);
        Task<IEnumerable<CourseModule>> FindByCourseIdAsync(string courseId, CancellationToken cancellationToken);

    }
}
