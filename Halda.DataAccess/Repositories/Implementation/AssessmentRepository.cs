using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AssessmentRepository : BaseRepository<Assessment, string>, IAssessmentRepository
    {
        public AssessmentRepository(HaldaDbContext dbContext) : base(dbContext)
        {
            
        }
        public async Task<IEnumerable<Assessment>> GetFinalAssessmentsByCourseIdAsync(string courseId)
        {
            return await _dbContext.assessments
                .Where(a => a.Course_id == courseId && a.Module_id == "None" && a.IsDelete == false)
                .ToListAsync();
        }

        public async Task<IEnumerable<Assessment>> GetQuizByMaterialIdAsync(string materialId)
        {
            return await _dbContext.assessments
                .Where(a => a.Material_id == materialId && a.IsDelete == false)
                .ToListAsync();
        }


        public async Task<bool> UpdateTimeByCourseIdAsync(string courseId, int newTime)
        {
            var assessments = await _dbContext.assessments
                                            .Where(a => a.Course_id == courseId && a.IsDelete == false)
                                            .ToListAsync();

            if (!assessments.Any())
            {
                return false;
            }

            assessments.ForEach(a => a.time = newTime);

            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAssessmentByCourseIdAsync(string cid)
        {
            var assessments = await _dbContext.assessments
                                            .Where(a => a.Course_id == cid)
                                            .ToListAsync();

            if (assessments.Any())
            {
                _dbContext.assessments.RemoveRange(assessments);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> DeleteAssessmentByMaterialIdAsync(string cid)
        {
            var assessments = await _dbContext.assessments
                                            .Where(a => a.Material_id == cid)
                                            .ToListAsync();

            if (assessments.Any())
            {
                _dbContext.assessments.RemoveRange(assessments);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
