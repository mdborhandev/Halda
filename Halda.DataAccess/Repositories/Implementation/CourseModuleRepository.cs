using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class CourseModuleRepository : BaseRepository<CourseModule, string>, ICourseModuleRepository
    {
        public CourseModuleRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public List<CourseModule> GetModulesByCourseAndCompany(string cid, string cmid)
        {
            return _dbContext.Set<CourseModule>()
                           .Where(m => m.Course_id == cid && m.CompanyId == cmid && m.IsDelete==false    )
                           .ToList();
        }

        public void Delete(CourseModule courseModule)
        {
            _dbContext.CourseModule.Remove(courseModule);
        }
        public async Task<IEnumerable<CourseModule>> FindByCourseIdAsync(string courseId, CancellationToken cancellationToken)
        {
            return await _dbContext.CourseModule
                .Where(cm => cm.Course_id == courseId)
                .ToListAsync(cancellationToken);
        }

    }
}
