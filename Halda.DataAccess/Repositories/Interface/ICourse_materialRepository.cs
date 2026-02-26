using Halda.Core.Models.Learning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICourse_materialRepository : IBaseRepository<CourseMaterial, string> 
    {
        public List<CourseMaterial> GetMaterialsByModuleIds(string moduleId);
        void Delete(CourseMaterial courseMaterial);
        Task<IEnumerable<CourseMaterial>> FindByModuleIdsAsync(List<string> moduleIds, CancellationToken cancellationToken);
    }
}
