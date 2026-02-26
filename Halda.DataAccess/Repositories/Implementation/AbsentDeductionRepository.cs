using Halda.Core.Models.Setting_Configuration;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AbsentDeductionRepository : BaseRepository<AbsentDeduction, string>, IAbsentDeductionRepository
    {
        public AbsentDeductionRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}