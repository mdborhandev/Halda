using Halda.Core.Models.Learning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmployee_course_materialRepository : IBaseRepository<EmployeeCourseMaterial, string> 
    {
        
        Task<bool> EmployeeCourseMaterialIfNotExists(string materialId, string employeeId);
        Task AddOrUpdateEmployeeCourseMaterial(EmployeeCourseMaterial newMaterial);

        Task<bool> AreAllModuleMaterialsCompleted(string moduleId);
        Task DeleteByEmployeeAndMaterialIdAsync(string employeeId, string materialId);
        Task<List<(string MaterialId, bool Status)>> GetCourseMaterialsStatusAsync(string courseId);
    }
}
