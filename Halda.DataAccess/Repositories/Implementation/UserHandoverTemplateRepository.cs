using Halda.Core.Models.Offboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class UserHandoverTemplateRepository : BaseRepository<UserHandoverTemplate, string>, IUserHandoverTemplateRepository
    {
        public UserHandoverTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
