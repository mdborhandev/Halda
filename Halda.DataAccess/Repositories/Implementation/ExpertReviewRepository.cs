using Halda.Core.Models.Learning;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{

    public class ExpertReviewRepository : BaseRepository<ExpertReview, string>, IExpertReviewRepository
    {
        public ExpertReviewRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<object>> GetReviewsWithEmployeeDetailsByCourseIdAsync(string cid)
        {
            var reviews = await _dbContext.Set<ExpertReview>()
                                        .Where(er => er.course_id == cid)
                                        .ToListAsync();

            var employeeIds = reviews.Select(r => r.employee_id).Distinct().ToList();

            var employees = await _dbContext.Set<Employee>()
                                          .Where(e => employeeIds.Contains(e.Id))
                                          .ToListAsync();

            var designationIds = employees.Select(e => e.DesignationId).Distinct().ToList();

            var designations = await _dbContext.Set<Designation>()
                                             .Where(d => designationIds.Contains(d.Id))
                                             .ToListAsync();

            var result = from review in reviews
                         join employee in employees on review.employee_id equals employee.Id
                         join designation in designations on employee.DesignationId equals designation.Id into desigGroup
                         from designation in desigGroup.DefaultIfEmpty()
                         select new
                         {
                             employee.FirstName,
                             employee.LastName,
                             employee.DesignationId,
                             DesignationName = designation != null ? designation.DesigName : null,
                             review.rating,
                             review.reviewText
                         };

            return result.Cast<object>().ToList();
        }
    }
}