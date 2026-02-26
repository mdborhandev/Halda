using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryIncrementTemplateRuleRepository : BaseRepository<SalaryIncrementTemplateRule, string>, ISalaryIncrementTemplateRuleRepository
    {
        public SalaryIncrementTemplateRuleRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
