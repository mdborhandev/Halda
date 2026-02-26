using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class UserRepository : BaseRepository<User, string>, IUserRepository
    {
        public UserRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
