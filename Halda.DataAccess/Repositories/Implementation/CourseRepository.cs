using Halda.Core.DTO.LearningUser;
using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class CourseRepository : BaseRepository<Course, string>, ICourseRepository
    {
        public CourseRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<Course?> GetCourseDataAsync(string cid, string cmid)
        {
            return await _dbContext.Course
                .FirstOrDefaultAsync(c => c.Id == cid && c.CompanyId == cmid && c.IsDelete==false );
        }

        public async Task<List<Course>> GetCourseByDesignationId(string dgid, string cmid)
        {
            return await _dbContext.Course
                                   .Where(c => c.Designation_id == dgid && c.CompanyId == cmid && c.IsDelete == false)
                                   .ToListAsync();
        }


        public async Task<List<ModuleMaterials>> GetModuleMaterialIds(string courseId)
        {
    
            var modules = await _dbContext.Set<CourseModule>()
                                          .Where(m => m.Course_id == courseId   && m.IsDelete == false)
                                          .ToListAsync();

            var moduleMaterialsList = new List<ModuleMaterials>();

            foreach (var module in modules)
            {
                var materialIds = await _dbContext.Set<CourseMaterial>()
                                                  .Where(cm => cm.Module_id == module.Id && cm.IsDelete == false)
                                                  .Select(cm => cm.Id)
                                                  .ToListAsync();

                moduleMaterialsList.Add(new ModuleMaterials
                {
                    ModuleId = module.Id,
                    MaterialIds = materialIds
                });
            }

            return moduleMaterialsList;
        }

        public async Task<List<Course>> GetAllCoursesAsync(string companyId,CancellationToken cancellationToken)
        {
            if (_dbContext == null)
            {
                throw new InvalidOperationException("Database context (_dbContext) is not initialized.");
            }

            if (_dbContext.Course == null)
            {
                throw new InvalidOperationException("Course table is not initialized in DbContext.");
            }

            try
            {
                return await _dbContext.Course
                .AsNoTracking()
                    .Where(c => c.requested != true && c.CompanyId==companyId && c.IsDelete == false) // ✅ Exclude requested courses
                    .ToListAsync(cancellationToken);

            }
            catch (OperationCanceledException)
            {
                return new List<Course>(); // Prevents cancellation exceptions from crashing the app
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database query error: {ex.Message}");
                throw;
            }
        }
        

        public async Task<List<Course>> GetAllCoursesForEmployeeAsync(string companyId,string employeeId, CancellationToken cancellationToken)
        {
            if (_dbContext == null)
            {
                throw new InvalidOperationException("Database context (_dbContext) is not initialized.");
            }

            if (_dbContext.Course == null)
            {
                throw new InvalidOperationException("Course table is not initialized in DbContext.");
            }

            try
            {
                var statuses = new[] { "Ongoing", "Completed" };

                // Get Course IDs related to the employee with status 'Ongoing' or 'Completed'
                var coursesids = await _dbContext.EmployeeCourse
                    .Where(ec => ec.CompanyId == companyId
                                 && ec.Employee_id == employeeId
                                 && statuses.Contains(ec.Status) && ec.IsDelete == false)
                    .Select(ec => ec.Course_id)
                    .ToListAsync(cancellationToken);

                // Fetch all courses excluding the ones with IDs in 'coursesids'
                return  await _dbContext.Course
                    .AsNoTracking()
                    .Where(c => c.requested != true
                                && c.CompanyId == companyId
                                && !coursesids.Contains(c.Id) && c.IsDelete == false) // ✅ Exclude courses by ID
                    .ToListAsync(cancellationToken);


            }
            catch (OperationCanceledException)
            {
                return new List<Course>(); // Prevents cancellation exceptions from crashing the app
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database query error: {ex.Message}");
                throw;
            }
        }

        public async Task<Course?> GetCourseByIdAsync(string courseId, CancellationToken cancellationToken)
        {
            return await _dbContext.Course
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == courseId && c.IsDelete == false, cancellationToken);
        }


        public void Update(Course course)
        {
            _dbContext.Course.Update(course);
        }

        public void Delete(Course course)
        {
            _dbContext.Course.Remove(course);
        }

        public async Task<bool> CourseExistsAsync(string courseId)
        {
            // Check if a course with the given CourseId already exists
            return await _dbContext.Course
                .AnyAsync(c => c.Id == courseId && c.IsDelete == false);
        }
        public async Task UpdateCourseAsync(Course updatedCourse, CancellationToken cancellationToken )
        {
            if (updatedCourse == null)
                throw new ArgumentNullException(nameof(updatedCourse));

            var course = await _dbContext.Course.FindAsync(new object[] { updatedCourse.Id }, cancellationToken);

            if (course == null)
                throw new KeyNotFoundException($"Course with Id {updatedCourse.Id} was not found.");

            course.Title = updatedCourse.Title;
            course.Purpose = updatedCourse.Purpose;
            course.Duration = updatedCourse.Duration;
            course.Duration_unit = updatedCourse.Duration_unit;
            course.Orgname = updatedCourse.Orgname;
            course.Link = updatedCourse.Link;
            course.Fee = updatedCourse.Fee;
            course.currency = updatedCourse.currency;
            

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteCourseAsync(string courseId)
        {
            // Retrieve the course by id
            var course = await _dbContext.Course.FirstOrDefaultAsync(c => c.Id == courseId);

            if (course != null)
            {
                // Mark the course as deleted
                course.IsDelete = true;
                await _dbContext.SaveChangesAsync();
            }
            // Optionally, handle the case where the course is not found (e.g., throw an exception or return a result)
        }

        public IQueryable<Course> Query()
        {
            // Return the DbSet<Course> as IQueryable
            return _dbContext.Course;
        }

        public async Task<IEnumerable<Course>> GetCoursesByCompanyIdAsync(string companyId)
        {
            return await _dbContext.Course
                .Where(c => c.CompanyId == companyId)
                .ToListAsync();
        }
    }
}
