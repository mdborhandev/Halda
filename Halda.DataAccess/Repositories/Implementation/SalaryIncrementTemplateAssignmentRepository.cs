using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryIncrementTemplateAssignmentRepository : BaseRepository<SalaryIncrementTemplateAssignment, string>, ISalaryIncrementTemplateAssignmentRepository
    {
        public SalaryIncrementTemplateAssignmentRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
