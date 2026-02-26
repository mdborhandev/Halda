using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class Course_materialRepository : BaseRepository<CourseMaterial, string>, ICourse_materialRepository
    {
        public Course_materialRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public List<CourseMaterial> GetMaterialsByModuleIds(string moduleId)
        {
            return _dbContext.Set<CourseMaterial>()
                             .Where(m => m.Module_id == moduleId && m.IsDelete==false  )
                             .ToList();
        }

        public void Delete(CourseMaterial courseMaterial)
        {
            _dbContext.courseMaterials.Remove(courseMaterial);
        }
        public async Task<IEnumerable<CourseMaterial>> FindByModuleIdsAsync(List<string> moduleIds, CancellationToken cancellationToken)
        {
            return await _dbContext.courseMaterials
                .Where(cm => moduleIds.Contains(cm.Module_id))
                .ToListAsync(cancellationToken);
        }
    }
}
