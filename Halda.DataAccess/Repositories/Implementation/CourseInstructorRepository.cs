using Halda.Core.Models.Learning;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class CourseInstructorRepository : BaseRepository<CourseInstructor, string>, ICourseInstructorRepository
    {
        public CourseInstructorRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<List<Tuple<CourseInstructor, Employee>>> GetInstructorsByCourseIdAsync(string courseId)
        {
            // First query to get CourseInstructors by Course_id
            var instructors = await _dbContext.courseInstructors
                .Where(ci => ci.Course_id == courseId && ci.IsDelete==false )
                .ToListAsync();

            // Second query to get Employee data by Instructor_id (assuming Employee table exists)
            var instructorIds = instructors.Select(i => i.Instructor_id).ToList();
            var employees = await _dbContext.Employees
                .Where(e => instructorIds.Contains(e.Id) && e.IsDelete==false)
                .ToListAsync();

            // Combine the data into a list of tuples (CourseInstructor, Employee)
            var result = instructors
                .Join(employees, ci => ci.Instructor_id, e => e.Id, (ci, e) => Tuple.Create(ci, e))
                .ToList();

            return result;
        }

        public async Task<List<CourseInstructor>> GetExternalInstructorsByCourseId(string cid)
        {
            return await _dbContext.courseInstructors
                .Where(ci => ci.Type == "External" && ci.Course_id == cid && ci.IsDelete==false )
                .ToListAsync();
        }

        public async Task<List<CourseInstructor>> GetInstructorsByCourseId(string cid)
        {
            return await _dbContext.courseInstructors
                .Where(ci =>  ci.Course_id == cid && ci.IsDelete == false)
                .ToListAsync();
        }
        
        public async Task DeleteIfExists(string courseId, string instructorId)
        {
            // Find the record with the matching Course_id and Instructor_id
            var courseInstructor = await _dbContext.courseInstructors
                .FirstOrDefaultAsync(ci => ci.Course_id == courseId && ci.Instructor_id == instructorId && ci.IsDelete == false );

            // If the record exists, delete it
            if (courseInstructor != null)
            {
                _dbContext.courseInstructors.Remove(courseInstructor);
                await _dbContext.SaveChangesAsync(); // Commit the transaction
            }
        }
        public async Task DeleteIfExistsbymail(string courseId, string mail)
        {
            // Find the record with the matching Course_id and Instructor_id
            var courseInstructor = await _dbContext.courseInstructors
                .FirstOrDefaultAsync(ci => ci.Course_id == courseId && ci.Email == mail && ci.IsDelete == false);

            // If the record exists, delete it
            if (courseInstructor != null)
            {
                _dbContext.courseInstructors.Remove(courseInstructor);
                await _dbContext.SaveChangesAsync(); // Commit the transaction
            }
        }
    }

}
