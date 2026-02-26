using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class Employee_course_materialRepository : BaseRepository<EmployeeCourseMaterial, string>, IEmployee_course_materialRepository
    {
        public Employee_course_materialRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<bool> EmployeeCourseMaterialIfNotExists(string materialId, string employeeId)
        {
            // Check if EmployeeCourse with the same Employee_id and Course_id already exists
            var existingCourseMaterial = await _dbContext.Set<EmployeeCourseMaterial>()
                                                  .Where(ec => ec.Employee_id == employeeId && ec.Material_id == materialId)
                                               .FirstOrDefaultAsync();

            if (existingCourseMaterial != null)
            {
                // If the course already exists, return false to indicate no insert was made
                return false;
            }

            return true;
        }

        public async Task AddOrUpdateEmployeeCourseMaterial(EmployeeCourseMaterial newMaterial)
        {
            var existingMaterial = await _dbContext.employeeCourseMaterials
                .FirstOrDefaultAsync(e => e.Employee_id == newMaterial.Employee_id && e.Material_id == newMaterial.Material_id);

            if (existingMaterial != null)
            {

                if (newMaterial.Type == "Quiz")
                {
                    if (existingMaterial.Grade < newMaterial.Grade)
                    {
                        existingMaterial.Grade = newMaterial.Grade;
                        existingMaterial.Type = newMaterial.Type;
                        existingMaterial.Status = newMaterial.Status;
                        existingMaterial.Reviews = newMaterial.Reviews;

                    }
                }
                else
                {
                    existingMaterial.Grade = newMaterial.Grade;
                    existingMaterial.Type = newMaterial.Type;
                    existingMaterial.Status = newMaterial.Status;
                    existingMaterial.Reviews = newMaterial.Reviews;
                }
            }
            else
            {
                await _dbContext.employeeCourseMaterials.AddAsync(newMaterial);
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> AreAllModuleMaterialsCompleted(string moduleId)
        {
            // Get all Material IDs where Module_id = moduleId
            var materialIds = await _dbContext.courseMaterials
                .Where(m => m.Module_id == moduleId)
                .Select(m => m.Id)
                .ToListAsync();

            if (!materialIds.Any())
                return false; // No materials found for this module

            // Check if all materials have Status = true in EmployeeCourseMaterials
            foreach (var materialId in materialIds)
            {
                bool allCompleted = await _dbContext.employeeCourseMaterials
                    .Where(e => e.Material_id == materialId)
                    .AllAsync(e => e.Status == true);

                if (!allCompleted)
                    return false; // If any material is incomplete, return false
            }

            return true; // All materials are completed
        }


     

        public async Task DeleteByEmployeeAndMaterialIdAsync(string employeeId, string materialId)
        {
            var entity = await _dbContext.employeeCourseMaterials
                .FirstOrDefaultAsync(e => e.Employee_id == employeeId && e.Material_id == materialId);

            if (entity != null)
            {
                _dbContext.employeeCourseMaterials.Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }


        public async Task<List<(string MaterialId, bool Status)>> GetCourseMaterialsStatusAsync(string courseId)
        {
            // Step 1: Get all Module IDs where Course_id == courseId
            var moduleIds = await _dbContext.CourseModule
                .Where(cm => cm.Course_id == courseId)
                .Select(cm => cm.Id)
                .ToListAsync();

            if (!moduleIds.Any())
                return new List<(string MaterialId, bool Status)>(); // No modules found

            // Step 2: Get all Material IDs for the modules in this course
            var materialIds = await _dbContext.courseMaterials
                .Where(m => moduleIds.Contains(m.Module_id))
                .Select(m => m.Id)
                .ToListAsync();

            var materialStatuses = new List<(string MaterialId, bool Status)>();

            // Step 3: For each material, check if all related employeeCourseMaterials are completed
            foreach (var materialId in materialIds)
            {
                bool isCompleted = await _dbContext.employeeCourseMaterials
                    .Where(e => e.Material_id == materialId)
                    .AllAsync(e => e.Status == true);

                materialStatuses.Add((materialId, isCompleted));
            }

            return materialStatuses;
        }


    }
}
