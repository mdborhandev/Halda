using Halda.Core.Models.Offboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class OffboardDocRepository : BaseRepository<OffboardDoc, string>, IOffboardDocRepository
    {
        public OffboardDocRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
